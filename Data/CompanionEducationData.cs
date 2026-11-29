using Education.Core;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace Education.Data;

// Saved type (EducationSaveDefiner, id 1). Reading progress of one companion.
public class CompanionEducationData
{
    [SaveableField(1)]
    public MBGUID Id;

    [SaveableField(2)]
    public float CanRead;

    [SaveableField(3)]
    public float[] BookProgress;

    [SaveableField(4)]
    public int BookInProgress;

    // select next book automatically? 0 - no, 1 - random, 2 - by highest skill, 3 - by lowest skill
    [SaveableField(5)]
    public int AutoRead;

    public CompanionEducationData(MBGUID heroId)
    {
        Id = heroId;
        CanRead = 0;
        BookInProgress = -1;
        BookProgress = new float[EducationBalance.BookProgressSlots];
        AutoRead = 0;
    }
}