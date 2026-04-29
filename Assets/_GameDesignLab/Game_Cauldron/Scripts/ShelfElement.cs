using UnityEngine;

[System.Serializable]
public class ShelfElement{

	public int amount;
	public bool isGrams;
	public ColorEnum color;
	public bool isDecimal;

	public ShelfElement(int _amount, bool _isGrams, bool _isDecimal, ColorEnum _color){
		amount = _amount;
		isGrams = _isGrams;
		color = _color;
		isDecimal = _isDecimal;
	}

	public ShelfElement(int min, int max, bool includeSecondaries, bool randomGrams){
		amount = Random.Range(min, max);
		amount = amount / 25;
		amount *= 25;
		
		if(randomGrams){
			isGrams = (0.5f > Random.Range(0f, 1f));
		}else{
			isGrams = false;
		}
		isDecimal = (0.5f > Random.Range(0f, 1f));
		color = RandomColor(includeSecondaries);
	}

	//sums two elements via operator overload
	public static ShelfElement operator +(ShelfElement lhs, ShelfElement rhs){
		if(lhs.color == rhs.color){ return new ShelfElement(lhs.amount + rhs.amount, lhs.isGrams, lhs.isDecimal | rhs.isDecimal, lhs.color); }
		else{
			if(rhs.amount == 0){
				return new ShelfElement(lhs.amount, lhs.isGrams, lhs.isDecimal, lhs.color);
			}else if(lhs.amount == 0){
				return new ShelfElement(rhs.amount, rhs.isGrams, rhs.isDecimal, rhs.color);
			}else{
				return new ShelfElement(lhs.amount + rhs.amount, lhs.isGrams, lhs.isDecimal | rhs.isDecimal, SumColors(lhs.color, rhs.color));
			}
		}
	}

	//Are the elements compatible?
	public static bool CompareElements(ShelfElement lhs, ShelfElement rhs){
		if(lhs.isGrams != rhs.isGrams){
			return false;
		}else{
			return true;
		}
	}
	
	//Are the values of the elements the same
	public static bool Compare(ShelfElement a, ShelfElement b){
		if(a.amount == b.amount && a.isGrams == b.isGrams && a.color == b.color){
			return true;
		}else{
			return false;
		}
	}

	//sums two colors, if the sum is invalid, returns ColorEnum.invalid
	public static ColorEnum SumColors(ColorEnum lhs, ColorEnum rhs){
		
		if(lhs == ColorEnum.red && rhs == ColorEnum.blue || rhs == ColorEnum.red && lhs == ColorEnum.blue){
			return ColorEnum.violet;
		}else if(lhs == ColorEnum.red && rhs == ColorEnum.yellow || rhs == ColorEnum.red && lhs == ColorEnum.yellow){
			return ColorEnum.orange;
		}else if(lhs == ColorEnum.blue && rhs == ColorEnum.yellow || rhs == ColorEnum.blue && lhs == ColorEnum.yellow){
			return ColorEnum.green;
		}else{
			return ColorEnum.invalid;
		}
	}

	//returns a random color (may or not include secundary colors)
	public static ColorEnum RandomColor(bool includeSecondaries){

		int tmp;

		if(includeSecondaries){
			tmp = Random.Range(0, 5);
		}else{
			tmp = Random.Range(0, 3);
		}

		ColorEnum nc = (ColorEnum)tmp;

		return nc;
	}
}
