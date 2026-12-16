// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class BoardRender // TypeDefIndex: 2558
{
	// Fields
	private static int frame; // 0x0

	// Methods

	public static bool TryTake()
	{
		int iVar1;
		int iVar2;
		int iVar3;

		iVar2 = UnityEngine_Time.get_frameCount();
		if (*(int *)&SunsetCourt_BoardRender_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BoardRender_TypeInfo);
		}
		iVar1 = *(int *)&SunsetCourt_BoardRender_TypeInfo.interfaceOffsets.interfaceType;
		if (iVar2 != iVar1) {
			iVar3 = UnityEngine_Time.get_frameCount();
			*(int *)&SunsetCourt_BoardRender_TypeInfo.interfaceOffsets.interfaceType = iVar3;
		}
		return iVar2 != iVar1;
	}

	private static void .cctor()
	{
		*(undefined4 *)&SunsetCourt_BoardRender_TypeInfo.interfaceOffsets.interfaceType = 0xffffffff;
		return;
	}
}

