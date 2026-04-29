using FMOD.Studio;
using FMODUnity;

public static class FmodExtensions
{
    public static PARAMETER_ID GetID(EventInstance eventInstance, string paramName)
    {
        eventInstance.getDescription(out EventDescription eventDescription);
        eventDescription.getParameterDescriptionByName(paramName, out PARAMETER_DESCRIPTION paramDescription);
        return paramDescription.id;
    }

    public static PARAMETER_ID GetGlobalID(string paramName)
    {
        RuntimeManager.StudioSystem.getParameterDescriptionByName(paramName, out PARAMETER_DESCRIPTION paramDescription);
        return paramDescription.id;
    }
}