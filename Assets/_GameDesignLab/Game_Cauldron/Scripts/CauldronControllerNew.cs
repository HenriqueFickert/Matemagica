using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using DG.Tweening;
using FMODUnity;


[System.Serializable]
public struct Nivel{
	public Recipe2[] recipes;
}

[System.Serializable]
public struct ColunaCorujinhas{
	public GameObject[] corujinhas;
}

//main controller do jogo
public class CauldronControllerNew : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler {

    [Header("Elements Dictionary")]
    public List<ElementColor> elements;

    [Header("Positions, Prefab, Level Override, Containers")]
    public GameObject containerPrefab;
    public Transform[] shelfPositions;
    public GameObject containerFather;
    public List<Nivel> niveis;
    public ElementContainer targetContainer, resultContainer;
	public List<GameObject> shelf = new List<GameObject>();

    [Header("Pontuação")]
    public Sprite runeCorrect;
    public Sprite runeWrong;
    int acertos = 0;
    public int[] acertosPorNivel;
    public Image[] runes;
    public GameObject[] actionObjects;
    public TextMeshProUGUI pontosText;

    [Header("Mago")]
    public TextMeshProUGUI mageText;
    public Image balao;
	public Transform potionTurn;
	public Animator potionTurnAnimator;

    [Header("Timing")]
    public TextMeshProUGUI timeText;
    public float time = 180f;

    [Header("Running Settings")]
    public List<ShelfElement> onCauldron;
    public ShelfElement selected;
    public ShelfElement currentSum;
    public ShelfElement target;

    [Header("Menus")]
    public GameObject cheat;
    public GameObject pause;
    public GameObject relatorio;
    public GameObject end;

    [Header("Relatorio")]
    public Sprite pinGold;
    public Sprite pinSilver;
    public Sprite pinBronze;
    public Sprite badgeGold;
    public Sprite badgeSilver;
    public Sprite badgeBronze;

    public GameObject relatorioBox;

    public GameObject buttonRestart, buttonNext;
    public TextMeshProUGUI relatorioText;
    public TextMeshProUGUI scoreToAdd, scoreAtual;

    public Image badge;
    public Image[] pins;
    public ColunaCorujinhas[] colunas;
	public Tween t;

    private int internalScore = 0;


    public static bool displayAssists = false;
    public static bool overCauldron;

    private Canvas canvas;
    private int recipeIndex = 0;
    private int levelIndex = 0;
    private int actionPoints;
    private int erros = 0;
    private float timer;
    private bool paused = false;
    private Animator corujaAnim;

    private int pontos = 0, pontosNoNivel = 0;
    private float recipeTimer;

    private ControladorCrianca controladorCrianca;
    private MagoController controladorMago;
    public GameObject tutorial;
    public bool pronto;


    public StudioEventEmitter somApagandoVelas;
    public StudioEventEmitter somCorujinhas;
    public StudioEventEmitter somBadge;
    public StudioEventEmitter somBaloes;

    void Awake() {
        canvas = FindObjectOfType<Canvas>();
        corujaAnim = GameObject.Find("Coruja").GetComponent<Animator>();
    }

    void Start() {
        GetLevel();
        controladorCrianca = FindObjectOfType<ControladorCrianca>();
        controladorMago = FindObjectOfType<MagoController>();
        acertosPorNivel = new int[niveis.Count];
        BringMenu(false, "pause");
        //BringMenu(false, "end");
        BringMenu(false, "relatorio");
        BringMenu(false, "cheat");

        foreach (Image g in pins) {
            g.gameObject.SetActive(false);
        }

        ClearRunes();
    }

    void Update() {

        scoreAtual.text = internalScore.ToString();

        if (Input.GetKeyDown("r")) {
            BringMenu(true, "relatorio");
        }

        if (onCauldron.Count > 0) {
            CalculateSumImproved();
            //resultContainer.Set(currentSum);
        }

        /*if(Input.GetKeyDown("p") || Input.GetKeyDown(KeyCode.Escape)){
			if(paused){
				BringMenu(false, "pause");
				PauseGame(false);
				paused = false;
			}else{
				BringMenu(true, "pause");
				PauseGame(true);
				paused = true;
			}
		}*/

        time -= Time.deltaTime;
        timeText.text = ((int)time / 60).ToString() + ":" + (time % 60 >= 10 ? (time % 60f).ToString("##") : "0" + (time % 60f).ToString("##"));
        recipeTimer -= Time.deltaTime;
        pontosText.text = "Pontos: " + (pontosNoNivel).ToString();

        if (time <= 0f && acertos > 5) {
            //derrota-vitoria tempo
            print("passou por tempo");

            acertosPorNivel[levelIndex] = acertos;
            acertos = 0;
            levelIndex++;
            recipeIndex = 0;
            time = 180f;
			BringMenu(true, "relatorio");
            ClearRunes();
            Clear();
            GetLevel();

        } else if (time <= 0 && acertos < 6) {
            DerrotaAutomatica();
            controladorMago.estaDerrota = true;
        }

        if (pronto)
         UpdateActions();

        if (levelIndex > 0 || (levelIndex == 0 && recipeIndex > 0))
        {
            tutorial.SetActive(false);
        }

    }

    public void UpdateActions() {
        foreach (GameObject go in actionObjects) {
            go.GetComponent<ActionPointsController>().SetAnimatorValue(false);
        }

        for (int i = 0; i < actionPoints; i++) {
            actionObjects[i].GetComponent<ActionPointsController>().SetAnimatorValue(true);
        }
    }

    //fills the shelf with random potions (deprecated)
    public void PopulateShelf() {
        for (int i = 0; i < shelfPositions.Length; i++) {
            var go = Instantiate(containerPrefab, shelfPositions[i].position, Quaternion.identity, containerFather.transform);
            go.GetComponent<ElementContainer>().Set(new ShelfElement(Random.Range(1, 100), false, false, ShelfElement.RandomColor(false)));
        }
    }

    public void GetLevel() {
        var tmp = new List<ShelfElement>();

        if (recipeIndex > 0) {
            
        }

        tmp.AddRange(niveis[levelIndex].recipes[recipeIndex].elements);

        target = niveis[levelIndex].recipes[recipeIndex].target;
        actionPoints = niveis[levelIndex].recipes[recipeIndex].actionPoints;
        
        if (niveis[levelIndex].recipes[recipeIndex].ShelfElementNo > tmp.Count && niveis[levelIndex].recipes[recipeIndex].fillWithRandom) {
            while (tmp.Count < niveis[levelIndex].recipes[recipeIndex].ShelfElementNo) {
                tmp.Add(new ShelfElement(100, 500, false, false));
            }
        }

        if (niveis[levelIndex].recipes[recipeIndex].randomize) {
            tmp = tmp.OrderBy(x => Random.value).ToList();
        }

        for (int i = 0; i < tmp.Count; i++) {
            if (tmp[i] != null) {
                var go = Instantiate(containerPrefab, shelfPositions[i].position, Quaternion.identity, containerFather.transform);
                go.GetComponent<ElementContainer>().Set(tmp[i]);
				PopIn(go);
            }

        }

		TheMageAsks(target.color);
        pronto = false;
		//corujaAnim.SetTrigger("Pickup");
		
	}

	//calculates the sum of the elements onCauldron (call only if cauldron has more than one element) (deprecated)
	public void CalculateSum(){
		currentSum = onCauldron[0];
		for(int i = 1; i < onCauldron.Count; i++){
			if(ShelfElement.CompareElements(currentSum, onCauldron[i])){
				currentSum = currentSum + onCauldron[i];
				if(currentSum.color == ColorEnum.invalid){
					print("Nova cor invalida");
				}
			}else{
				print("Elementos Incompativeis");
			}
		}
	}

	//improved version of CaulculateSum, use the same way
	public void CalculateSumImproved(){

		var tmp = onCauldron[0].isGrams;

		for(int i = 1; i < onCauldron.Count; i++){
			if(onCauldron[i].isGrams != tmp){
                controladorMago.estaDerrota = true;
                controladorCrianca.estaDerrota = true;
                print("Elementos Incompativeis");
				return;
			}
		}

		ShelfElement redSum = new ShelfElement(0, tmp, false, ColorEnum.red);
		ShelfElement blueSum = new ShelfElement(0, tmp, false, ColorEnum.blue);
		ShelfElement yellowSum = new ShelfElement(0, tmp, false, ColorEnum.yellow);

		for(int i = 0; i < onCauldron.Count; i++){
			if(onCauldron[i].color == ColorEnum.red){
				redSum = redSum + onCauldron[i];
			}else if(onCauldron[i].color == ColorEnum.blue){
				blueSum = blueSum + onCauldron[i];
			}else{
				yellowSum = yellowSum + onCauldron[i];
			}
		}

		currentSum = redSum + blueSum + yellowSum;

		if(currentSum.color == ColorEnum.invalid){
			print("Nova Cor invalida");
            controladorMago.estaDerrota = true;
            controladorCrianca.estaDerrota = true;
            NextRecipe(false);
			return;
		}

		if(currentSum.amount > target.amount){
			print("OverSum");
            controladorMago.estaDerrota = true;
            controladorCrianca.estaDerrota = true;
            NextRecipe(false);
			return;
		}

		if(ShelfElement.Compare(currentSum, target)){
			print("resposta correta!!");
            controladorCrianca.estaVitoria = true;

            if (recipeTimer > 0){
				pontosNoNivel += 20;
			}else{
				pontosNoNivel += 10;
			}
			NextRecipe(true);

			return;
		}

		if(target.color == ColorEnum.violet){
			if(onCauldron.Exists(x => x.color == ColorEnum.yellow)){
				print("cor invalida");
				NextRecipe(false);
                controladorMago.estaDerrota = true;
                controladorCrianca.estaDerrota = true;
                return;
			}
		}else if(target.color == ColorEnum.green){
			if(onCauldron.Exists(x => x.color == ColorEnum.red)){
				print("cor invalida");
                controladorMago.estaDerrota = true;
                controladorCrianca.estaDerrota = true;
                NextRecipe(false);
				return;
			}
		}else if(target.color == ColorEnum.orange){
			if(onCauldron.Exists(x => x.color == ColorEnum.blue)){
				print("cor invalida");
                controladorMago.estaDerrota = true;
                controladorCrianca.estaDerrota = true;
                NextRecipe(false);
				return;
			}
		}else{
			if(onCauldron.Exists(x => x.color != target.color)){
				print("cor invalida - por primaria");
                controladorMago.estaDerrota = true;
                controladorCrianca.estaDerrota = true;
                NextRecipe(false);
				return;
			}
		}

		if(actionPoints <= 0){
			print("estourou pontos de ação");
            controladorMago.estaDerrota = true;
            controladorCrianca.estaDerrota = true;
            NextRecipe(false);
		}
	}

	//sets the display assist
	public void SetAssists(bool set){
		displayAssists = set;
	}

	//pauses the game on true, unpauses on false
	public void PauseGame(bool set){
		if(set){
			Time.timeScale = 0f;
		}else{
			Time.timeScale = 1f;
		}
	}

	public void RelatorioOut(){
		BringMenu(false, "relatorio");
	}

	public void SetDerrota(bool set){
		if(set){
			relatorioText.text = "Que pena, você não passou para o próximo nivel";
			buttonNext.SetActive(false);
		}else{
			relatorioText.text = "Parabéns, você passou para o próximo nivel";
			buttonNext.SetActive(true);
		}
	}

	public void TryAgain(){
		Clear();
		levelIndex--;
		GetLevel();
	}

	//tweens in the menu of choice
	public void BringMenu(bool set, string menu){
		switch(menu){
			case "pause":
				if(set){
					PauseGame(true);
					pause.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutQuart).SetUpdate(true);
				}else{
					PauseGame(false);
					pause.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.Linear).SetUpdate(true);
				}
			break;
			case "cheat":
				if(set){
					PauseGame(true);
					cheat.transform.DOLocalMove(Vector3.zero, 1f, false).SetEase(Ease.OutBack).SetUpdate(true);
				}else{
					PauseGame(false);
					cheat.transform.DOLocalMove(new Vector2(-1920, 0), 1f, false).SetEase(Ease.OutBack).SetUpdate(true);
				}
			break;
			case "relatorio":
				if(set){
					PauseGame(true);
					var tmp = pontosNoNivel;
					var c = scoreToAdd.color;
					c = new Color(c.r, c.g, c.b, 0f);
					scoreToAdd.color = c;
					relatorio.transform.DOLocalMove(Vector3.zero, 1f, false).SetEase(Ease.OutBack).SetUpdate(true).OnComplete(() => RelatorioStart(levelIndex - 1, tmp));
					badge.transform.localScale = Vector3.zero;
					buttonRestart.transform.localScale = Vector3.zero;
					buttonNext.transform.localScale = Vector3.zero;
					relatorioBox.transform.localScale = Vector3.zero;
				}else{
					PauseGame(false);
					relatorio.transform.DOLocalMove(new Vector2(0, -1080), 1f, false).SetEase(Ease.OutBack).SetUpdate(true);
				}
			break;
			case "end":
				if(set){
					PauseGame(true);
					end.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).SetUpdate(true);
				}else{
					PauseGame(false);
					end.transform.DOScale(Vector3.zero, 1f).SetEase(Ease.OutBack).SetUpdate(true);
				}
			break;
		}
	}

	public void RelatorioStart(int index, int pontosNivel){

		pins[index].transform.localScale = Vector3.zero;
		AnimateLilOwls(colunas[index], index, pontosNivel);
		
	}

    public void SoundCorujinha()
    {
        somCorujinhas.Play();
    }

	public void AnimateLilOwls(ColunaCorujinhas c, int index, int pontosNivel){

		foreach(var a in c.corujinhas){
			a.SetActive(false);
		}

		Sequence s = DOTween.Sequence();
		//caso elas tenham que aparecer ao contrario
		if(index % 2 == 0){
			for(int i = 0; i < acertosPorNivel[index]; i++){
				c.corujinhas[i].SetActive(true);
				c.corujinhas[i].transform.localScale = Vector3.zero;
				s.Append(c.corujinhas[i].transform.DOScale(Vector3.one, 0.2f).SetUpdate(true).SetEase(Ease.OutBack).OnStart(() => SoundCorujinha()));
			}
		}else{
			for(int i = 9; i >= 10 - acertosPorNivel[index]; i--){
				c.corujinhas[i].SetActive(true);
				c.corujinhas[i].transform.localScale = Vector3.zero;
				s.Append(c.corujinhas[i].transform.DOScale(Vector3.one, 0.2f).SetUpdate(true).SetEase(Ease.OutBack));
			}
		}
		
		s.Play().OnComplete(() => DoBadgeAndScore(index, pontosNivel)).SetUpdate(true);
	}

	public void DoBadgeAndScore(int index, int pontosNivel){

		pins[index].gameObject.SetActive(true);
		scoreToAdd.text = "+" + pontosNivel.ToString();

		if(pontosNivel > 200){
			badge.sprite = badgeGold;
			pins[index].sprite = pinGold;
		}else if(pontosNivel > 149){
			badge.sprite = badgeSilver;
			pins[index].sprite = pinSilver;
		}else{
			badge.sprite = badgeBronze;
			pins[index].sprite = pinBronze;
		}

		
		DOTween.ToAlpha(() => scoreToAdd.color, x => scoreToAdd.color = x, 1f, 0.3f).SetUpdate(true);
		DOTween.To(() => internalScore, x => internalScore = x, internalScore + pontosNivel, 1f).SetUpdate(true).OnComplete(
			() => badge.transform.DOScale(Vector3.one, 0.8f).SetUpdate(true).OnStart(() => SomBadge()).SetEase(Ease.OutBounce).OnComplete(() => pins[index].transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBounce).SetUpdate(true).OnComplete(() => DoText()))
		);
	}


    public void SomBadge()
    {
        somBadge.Play();
    }
	public void DoText(){
		
		relatorioBox.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).SetUpdate(true).OnComplete(
			() => DoButtons()
		);
	}

	public void DoButtons(){
		
		if(buttonNext.active){
			
			buttonNext.transform.DOScale(Vector3.one, 0.6f).SetUpdate(true).SetEase(Ease.OutBack).OnComplete(
				() => buttonRestart.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack).SetUpdate(true)
			);
		}else{
			buttonRestart.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack).SetUpdate(true);
		}
	}

	public void TheMageAsks(ColorEnum potionColor){
		var size = elements.Find(x => x.color == potionColor).askTexts.Count;
		mageText.text = elements.Find(x => x.color == potionColor).askTexts[Random.Range(0, size)];
		balao.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).OnStart(() => SomBalao()).OnComplete(
			() => {targetContainer.Set(target);corujaAnim.SetTrigger("Pickup"); balao.transform.DOScale(Vector3.zero, 0.3f).SetDelay(3f);}
		);
		
		Invoke("MageLightsUp", 1.3f);
		
	}


    public void SomBalao()
    {
        somBaloes.Play();
    }
	public void TheMageGivesFeedback(bool certo, ColorEnum potionColor){

		if(certo){
			var size = elements.Find(x => x.color == potionColor).positiveFeedbacks.Count;
			mageText.text = elements.Find(x => x.color == potionColor).positiveFeedbacks[Random.Range(0, size)];
			balao.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).SetUpdate(true).OnStart(() => SomBalao()).OnComplete(() => {balao.transform.DOScale(Vector3.zero, 0.3f).SetDelay(3f).SetUpdate(true);});
		}else{
			//var size = elements.Find(x => x.color == potionColor).negativeFeedbacks.Count;
			//mageText.text = elements.Find(x => x.color == potionColor).negativeFeedbacks[Random.Range(0, size)];
		}

		//balao.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).SetUpdate(true).OnComplete(() => {balao.transform.DOScale(Vector3.zero, 0.3f).SetDelay(3f).SetUpdate(true);});
		//feedback
		//somem
	}

	public void PopOut(GameObject go){
		go.transform.DOScale(Vector3.zero, 0.5f).OnComplete(() => Destroy(go, 1.2f)).SetDelay(0f);
	}

	public void PopIn(GameObject go){
		go.transform.DOScale(Vector3.zero, 0.5f).From();
	}

	public void MageLightsUp(){
		controladorMago.estaMagia = true;
	}

    public void SetReadyActionPoints()
    {
        UpdateActions();
        pronto = true;
    }


	public void OnBalaoUp(){

	}

	public void TurnPotion(ColorEnum potionColor){

	}

	

	public void DerrotaAutomatica(){
		print("perdi automaticamente");
		acertosPorNivel[levelIndex] = acertos;
		levelIndex++;
		SetDerrota(true);
		BringMenu(true, "relatorio");
		recipeIndex = 0;
		erros = 0;
		acertos = 0;
		ClearRunes();
		time = 180f;
		Clear();
		GetLevel();
		pontosNoNivel = 0;
	}

	//loads the next recipe, if its the last recipe, also loads the next level
	public void NextRecipe(bool certo){
		runes[recipeIndex].gameObject.SetActive(true);
		TheMageGivesFeedback(certo, target.color);
		
		if(certo){
			runes[recipeIndex].sprite = runeCorrect;
			acertos++;
			
			
		}else{
			t.Kill(false);
			runes[recipeIndex].sprite = runeWrong;
			erros++;
			if(erros >= 5){
				DerrotaAutomatica();
				return;
			}
		}

		recipeIndex++;
		recipeTimer = 15f;
		Clear();

		if(recipeIndex > niveis[levelIndex].recipes.Length - 1){

			recipeIndex = 0;
			erros = 0;
			ClearRunes();

			if(acertos < 6){
				acertos = 0;
				Clear();
				GetLevel();
				pontosNoNivel = 0;
				time = 180f;
				SetDerrota(true);
				return;
			}

			pontos += (int)(time/180 * 10);
			time = 180f;
			acertosPorNivel[levelIndex] = acertos;
			acertos = 0;
			pontos += pontosNoNivel;
			SetDerrota(false);
			BringMenu(true, "relatorio");
			levelIndex++;
			pontosNoNivel = 0;
			
		}

		//GetLevel();
		Invoke("GetLevel", 4f);
	}

	public void Clear(){
		var a = GameObject.FindGameObjectsWithTag("ElementContainer");
		foreach(var go in a){
			PopOut(go);
		}
		onCauldron.Clear();
	}

	public void OnDrop(PointerEventData eventData)                     
	{
		print("Item dropado no calderão");
		actionPoints--;
		onCauldron.Add(selected);
        somApagandoVelas.Play();
        

    }

	public void OnPointerEnter(PointerEventData eventData)
	{
		overCauldron = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		overCauldron = false;
	}

	public void ClearRunes(){
		foreach(Image s in runes){
			s.gameObject.SetActive(false);
		}
	}

	

	
}