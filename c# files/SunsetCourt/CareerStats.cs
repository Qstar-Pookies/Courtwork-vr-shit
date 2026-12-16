// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class CareerStats // TypeDefIndex: 2559
{
	// Fields
	private const string Key = "Courtwork.Stats.";

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Hook()
	{
		Il2CppClass *pIVar1;
		System_Action_bool__int__int__c *pSVar2;
		bool bVar3;
		System_Action_bool__int__int__o *pSVar4;
		System_Delegate_o *pSVar5;
		long lVar6;
		Il2CppClass *pIVar7;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;

		pSVar4 =  func_0x02615454(System_Action<bool,_int,_int>_TypeInfo);
		System_Action<bool,_int,_int>.ctor(pSVar4,0x0,(longlong)Method_SunsetCourt_CareerStats_OnShot__, 0x0);
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_ShotTracker.remove_ShotResolved(pSVar4);
		pSVar4 =  func_0x02615454(System_Action<bool,_int,_int>_TypeInfo);
		System_Action<bool,_int,_int>.ctor(pSVar4,0x0,(longlong)Method_SunsetCourt_CareerStats_OnShot__, 0x0);
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[7].interfaceType;
		do {
			pSVar5 = System_Delegate.Combine(a,pSVar4);
			pSVar2 = System_Action<bool,_int,_int>_TypeInfo;
			if (pSVar5 == null) {
				lVar6 = 0;
			}
			else {
				lVar6 = func_0x0261508c(pSVar5,System_Action<bool,_int,_int>_TypeInfo);
				if (lVar6 == 0) {
					FUN_026156ac(pSVar5,pSVar2);
				}
			}
			pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pIVar7 = func_0x02708750(a,lVar6,pIVar8 + 7);
			DataMemoryBarrier(2,3);
			pIVar1 = a;
			if (pIVar7 != a) {
				pIVar1 = pIVar7;
			}
			func_0x026166d0(pIVar8 + 7);
			bVar3 = pIVar1 != a;
			a = pIVar1;
		} while (bVar3);
		return;
	}

	private static void OnShot(bool made, int pts, int streak)
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Stats.Attempts",0);
		UnityEngine_PlayerPrefs.SetInt("Courtwork.Stats.Attempts",iVar1 + 1);
		if (made) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Stats.Made",0);
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Stats.Made",iVar1 + 1);
			iVar1 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Stats.Points",0);
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Stats.Points",iVar1 + pts);
		}
		iVar1 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Stats.Best",0);
		if (iVar1 < streak) {
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Stats.Best",streak);
		}
		if (pcRam00000000063b9948 == (code *)0x0) {
			pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam00000000063b9948)();
		return;
	}
}

