using System.Collections.Generic;
using Education.UI;
using TaleWorlds.SaveSystem;

namespace Education.Data;

// Released ids: append only, never reorder.
public class EducationSaveDefiner : SaveableTypeDefiner
{
    private const int SaveBaseId = 1885468684;
    private const int CompanionEducationDataId = 1;
    private const int CanReadMapNotificationId = 10;

    public EducationSaveDefiner() : base(SaveBaseId) { }

    protected override void DefineClassTypes()
    {
        AddClassDefinition(typeof(CompanionEducationData), CompanionEducationDataId);
        AddClassDefinition(typeof(CanReadMapNotification), CanReadMapNotificationId);
    }

    protected override void DefineContainerDefinitions()
    {
        ConstructContainerDefinition(typeof(List<CompanionEducationData>));
    }
}