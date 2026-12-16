// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class StudioPowers // TypeDefIndex: 2487
{
	// Fields
	private static readonly Dictionary<string, bool> cache; // 0x0

	// Properties
	public static bool Assist { get; set; }
	public static bool HideMe { get; set; }
	public static bool Letterbox { get; set; }

	// Methods

	private static bool Get(string k)
	{
		bool bVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		System_String_o *key;
		MethodInfo *extraout_x1;
		bool abStack_24 [4];

		abStack_24[0] = false;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Edition_TypeInfo,method);
		}
		bVar1 = SunsetCourt_Edition.get_IsProduction();
		if ((bVar1) || (bVar1 = SunsetCourt_Edition.get_IsOwner(), bVar1)) {
			if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) {
		LAB_028e59a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(pIVar3, k,abStack_24,  Method_System_Collections_Generic_Dictionary<string,_bool>_TryGetValue__);
			if (!bVar1) {
				pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
				key = System_String.Concat("Courtwork.Studio.",k);
				iVar2 = UnityEngine_PlayerPrefs.GetInt(key,0);
				abStack_24[0] = iVar2 == 1;
				if (pIVar3 == null) goto LAB_028e59a8;
				System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(pIVar3, k,abStack_24[0],  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			}
			bVar1 = abStack_24[0] != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static void Set(string k, bool v)
	{
		Il2CppClass *this;
		System_String_o *key;

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(this,k,v, Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			key = System_String.Concat("Courtwork.Studio.",k);
			UnityEngine_PlayerPrefs.SetInt(key,(uint)v);
			if (pcRam00000000063b9948 == (code *)0x0) {
				pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
			}
			(*pcRam00000000063b9948)();
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool get_Assist()
	{
		System_String_o *str1;
		bool bVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		System_String_o *key;
		bool abStack_24 [4];

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_IsProduction();
		if (!bVar1) {
			return false;
		}
		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		str1 = "Assist";
		abStack_24[0] = false;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_IsProduction();
		if ((bVar1) || (bVar1 = SunsetCourt_Edition.get_IsOwner(), bVar1)) {
			if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) {
		LAB_028e59a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(pIVar3, str1,abStack_24,  Method_System_Collections_Generic_Dictionary<string,_bool>_TryGetValue__);
			if (!bVar1) {
				pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
				key = System_String.Concat("Courtwork.Studio.",str1);
				iVar2 = UnityEngine_PlayerPrefs.GetInt(key,0);
				abStack_24[0] = iVar2 == 1;
				if (pIVar3 == null) goto LAB_028e59a8;
				System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(pIVar3, str1,abStack_24[0],  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			}
			bVar1 = abStack_24[0] != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static void set_Assist(bool value)
	{
		Il2CppClass *this;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StudioPowers_TypeInfo,method);
		}
		pSVar1 = "Assist";
		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(this, pSVar1,value,  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			pSVar1 = System_String.Concat("Courtwork.Studio.",pSVar1);
			UnityEngine_PlayerPrefs.SetInt(pSVar1,(uint)value);
			if (pcRam00000000063b9948 == (code *)0x0) {
				pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
			}
			(*pcRam00000000063b9948)();
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool get_HideMe()
	{
		System_String_o *str1;
		bool bVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		System_String_o *key;
		bool abStack_24 [4];

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		str1 = "HideMe";
		abStack_24[0] = false;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_IsProduction();
		if ((bVar1) || (bVar1 = SunsetCourt_Edition.get_IsOwner(), bVar1)) {
			if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) {
		LAB_028e59a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(pIVar3, str1,abStack_24,  Method_System_Collections_Generic_Dictionary<string,_bool>_TryGetValue__);
			if (!bVar1) {
				pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
				key = System_String.Concat("Courtwork.Studio.",str1);
				iVar2 = UnityEngine_PlayerPrefs.GetInt(key,0);
				abStack_24[0] = iVar2 == 1;
				if (pIVar3 == null) goto LAB_028e59a8;
				System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(pIVar3, str1,abStack_24[0],  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			}
			bVar1 = abStack_24[0] != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static void set_HideMe(bool value)
	{
		Il2CppClass *this;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StudioPowers_TypeInfo,method);
		}
		pSVar1 = "HideMe";
		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(this, pSVar1,value,  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			pSVar1 = System_String.Concat("Courtwork.Studio.",pSVar1);
			UnityEngine_PlayerPrefs.SetInt(pSVar1,(uint)value);
			if (pcRam00000000063b9948 == (code *)0x0) {
				pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
			}
			(*pcRam00000000063b9948)();
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool get_Letterbox()
	{
		System_String_o *str1;
		bool bVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		System_String_o *key;
		bool abStack_24 [4];

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		str1 = "Letterbox";
		abStack_24[0] = false;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_IsProduction();
		if ((bVar1) || (bVar1 = SunsetCourt_Edition.get_IsOwner(), bVar1)) {
			if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) {
		LAB_028e59a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(pIVar3, str1,abStack_24,  Method_System_Collections_Generic_Dictionary<string,_bool>_TryGetValue__);
			if (!bVar1) {
				pIVar3 = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
				key = System_String.Concat("Courtwork.Studio.",str1);
				iVar2 = UnityEngine_PlayerPrefs.GetInt(key,0);
				abStack_24[0] = iVar2 == 1;
				if (pIVar3 == null) goto LAB_028e59a8;
				System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(pIVar3, str1,abStack_24[0],  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			}
			bVar1 = abStack_24[0] != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static void set_Letterbox(bool value)
	{
		Il2CppClass *this;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StudioPowers_TypeInfo,method);
		}
		pSVar1 = "Letterbox";
		if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(this, pSVar1,value,  Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
			pSVar1 = System_String.Concat("Courtwork.Studio.",pSVar1);
			UnityEngine_PlayerPrefs.SetInt(pSVar1,(uint)value);
			if (pcRam00000000063b9948 == (code *)0x0) {
				pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
			}
			(*pcRam00000000063b9948)();
			return;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this =  func_0x02615454(System_Collections_Generic_Dictionary<string,_bool>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_bool>.ctor(this,  Method_System_Collections_Generic_Dictionary<string,_bool>__ctor__);
		SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_StudioPowers_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

