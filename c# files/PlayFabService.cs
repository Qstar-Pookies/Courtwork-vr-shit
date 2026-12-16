// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class PlayFabService.<>c // TypeDefIndex: 1843
{
	// Fields
	public static readonly PlayFabService.<>c <>9; // 0x0
	public static Action<UpdateUserDataResult> <>9__10_0; // 0x8
	public static Action<PlayFabError> <>9__10_1; // 0x10
	public static Action<UpdatePlayerStatisticsResult> <>9__12_0; // 0x18
	public static Action<PlayFabError> <>9__12_1; // 0x20

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(PlayFabService_<>c_TypeInfo);
		System_Object.ctor(this);
		PlayFabService_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)PlayFabService_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)PlayFabService_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal void <SaveData>b__10_0(UpdateUserDataResult _)
	{
		return;
	}

	internal void <SaveData>b__10_1(PlayFabError e)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		long *plVar7;

		if (e == null) {
			ThrowNullReferenceException(this);
		}
		pSVar1 = System_String.Concat("[PlayFab] save: ",e.ErrorMessage);
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar3 = extraout_x1_00;
		}
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		plVar7 = *(long **)&UnityEngine_Debug_TypeInfo.interfaceOffsets.offset;
		lVar4 = *plVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x126);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0x90) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x130);
					goto LAB_058cb8c4;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x0265150c(plVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_058cb8c4:
		(*(code *)*puVar2)(plVar7,2,pSVar1,puVar2[1]);
		return;
	}

	internal void <SetStat>b__12_0(UpdatePlayerStatisticsResult _)
	{
		return;
	}

	internal void <SetStat>b__12_1(PlayFabError e)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		long *plVar7;

		if (e == null) {
			ThrowNullReferenceException(this);
		}
		pSVar1 = System_String.Concat("[PlayFab] stat: ",e.ErrorMessage);
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar3 = extraout_x1_00;
		}
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		plVar7 = *(long **)&UnityEngine_Debug_TypeInfo.interfaceOffsets.offset;
		lVar4 = *plVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x126);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0x90) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x130);
					goto LAB_058cb8c4;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x0265150c(plVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_058cb8c4:
		(*(code *)*puVar2)(plVar7,2,pSVar1,puVar2[1]);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayFabService.<>c__DisplayClass11_0 // TypeDefIndex: 1844
{
	// Fields
	public Action<string> done; // 0x10
	public string key; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <LoadData>b__0(GetUserDataResult r)
	{
		bool bVar1;
		void *pvVar2;
		System_Action_string__o *pSVar3;
		System___Canon_o *pSStack_28;

		pSVar3 = this.done;
		pSStack_28 = 0x0;
		if (pSVar3 == null) {
			return;
		}
		if (r != null) {
			if ((r.Data == null) || (bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(r.Data, this.key,&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_UserDataRecord>_TryGetValue__), !bVar1)) {
				pvVar2 = (void *)0x0;
			}
			else {
				if (pSStack_28 == null) goto LAB_027944c8;
				pvVar2 = pSStack_28[1].monitor;
			}
			(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pvVar2,pSVar3.method);
			return;
		}
		LAB_027944c8:
		ThrowNullReferenceException();
	}

	internal void <LoadData>b__1(PlayFabError e)
	{
		System_String_o *message;
		System_Action_string__o *pSVar1;

		message = System_String.Concat("[PlayFab] load: ",e.ErrorMessage);
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(message);
		pSVar1 = this.done;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,0,pSVar1.method);
			return;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayFabService.<>c__DisplayClass9_0 // TypeDefIndex: 1845
{
	// Fields
	public Action<bool> done; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Login>b__0(LoginResult r)
	{
		System_String_o **ppSVar1;
		PlayFabService_c *pPVar2;
		System_Action_bool__o *pSVar3;
		System_String_o *pSVar4;

		*(undefined1 *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType = 1;
		pSVar4 = r.PlayFabId;
		pPVar2 = PlayFabService_TypeInfo;
		*(System_String_o **)&PlayFabService_TypeInfo.interfaceOffsets.offset = pSVar4;
		func_0x02614f88(&pPVar2.interfaceOffsets.offset,pSVar4);
		ppSVar1 = &"";
		if (r.NewlyCreated != false) {
			ppSVar1 = &" (new)";
		}
		pSVar4 = System_String.Concat("[PlayFab] logged in ", *(System_String_o **)&PlayFabService_TypeInfo.interfaceOffsets.offset, *ppSVar1);
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar4);
		pSVar3 = this.done;
		if (pSVar3 != null) {
			(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,1,pSVar3.method);
			return;
		}
		return;
	}

	internal void <Login>b__1(PlayFabError e)
	{
		System_String_o *pSVar1;
		System_Action_bool__o *pSVar2;

		*(undefined1 *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType = 0;
		if (e != null) {
			pSVar1 = PlayFab_PlayFabError.GenerateErrorReport(e);
			pSVar1 = System_String.Concat("[PlayFab] login failed: ",pSVar1);
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar1);
			pSVar2 = this.done;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,0,pSVar2.method);
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
public static class PlayFabService // TypeDefIndex: 1846
{
	// Fields
	[CompilerGenerated]
	private static bool <LoggedIn>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <PlayFabId>k__BackingField; // 0x8

	// Properties
	public static bool LoggedIn { get; set; }
	public static string PlayFabId { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_LoggedIn()
	{
		return (bool)*(undefined1 *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_LoggedIn(bool value)
	{
		*(bool *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType = value;
		return;
	}

	[CompilerGenerated]
	public static string get_PlayFabId()
	{
		return *(System_String_o **)&PlayFabService_TypeInfo.interfaceOffsets.offset;
	}

	[CompilerGenerated]
	private static void set_PlayFabId(string value)
	{
		int *piVar1;
		PlayFabService_c *pPVar2;

		pPVar2 = PlayFabService_TypeInfo;
		*(System_String_o **)&PlayFabService_TypeInfo.interfaceOffsets.offset = value;
		piVar1 = &pPVar2.interfaceOffsets.offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private static bool Configure()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_String_o *pSVar2;
		long *plVar3;

		x =  UnityEngine_Resources.Load<__Canon>("PlayFabTitle", Method_UnityEngine_Resources_Load<TextAsset>__);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pSVar2 = "";
		if (bVar1) {
			if ((x == null) || (pSVar2 = UnityEngine_TextAsset.get_text(x), pSVar2 == null)) goto LAB_027937e8;
			pSVar2 = System_String.Trim(pSVar2);
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar2);
		if ((bVar1) || (bVar1 = System_String.op_Equality(pSVar2,"XXXX"), bVar1)) {
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Debug.LogWarning("[PlayFab] no Title ID in Resources/PlayFabTitle.txt");
			bVar1 = false;
		}
		else {
			if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			plVar3 = *(long **)&PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets.offset;
			if (plVar3 == (long *)0x0) {
		LAB_027937e8:
				ThrowNullReferenceException();
			}
			(**(code **)(*plVar3 + 0x1b0))(plVar3,pSVar2,*(undefined8 *)(*plVar3 + 0x1b8));
			bVar1 = true;
		}
		return bVar1;
	}

	public static void Login(string customId, Action<bool> done)
	{
		PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_c *pPVar1;
		bool bVar2;
		Il2CppObject *this;
		PlayFab_ClientModels_LoginWithCustomIDRequest_o *__this_00;
		PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_o *__this_01;
		System_Action_T__o *__this_02;
		System_Action_PlayFabError__o *errorCallback;
		Il2CppClass *pIVar3;
		Il2CppObject *pIVar4;
		System_Nullable_bool__o aSStack_34 [2];

		this = func_0x02615454(PlayFabService_<>c__DisplayClass9_0_TypeInfo);
		System_Object.ctor(this);
		if (this != null) {
			pIVar4 = this + 1;
			pIVar4.klass = done;
			func_0x02614f88(pIVar4,done);
			bVar2 = System_String.IsNullOrEmpty(customId);
			if ((bVar2) || (bVar2 = PlayFabService.Configure(), !bVar2)) {
				pIVar3 = pIVar4.klass;
				if (pIVar3 == null) {
					return;
				}
				(*(code *)pIVar3.namespaze)(pIVar3.element_class,0,*(undefined8 *)&(pIVar3.byval_arg).bits);
				return;
			}
			__this_00 =  func_0x02615454(PlayFab_ClientModels_LoginWithCustomIDRequest_TypeInfo);
			PlayFab_ClientModels_LoginWithCustomIDRequest.ctor(__this_00);
			if (__this_00 != null) {
				*(System_String_o **)(__this_00 + 0x20) = customId;
				func_0x02614f88(__this_00 + 0x20,customId);
				aSStack_34[0].hasValue = false;
				aSStack_34[0].value = false;
				System_Nullable<bool>.ctor(aSStack_34,true,null);
				pPVar1 = PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_TypeInfo;
				*(__this_00 + 0x18) = aSStack_34[0];
				__this_01 =  func_0x02615454(pPVar1);
				PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams.ctor(__this_01);
				if (__this_01 != null) {
					__this_01[0x16] = (PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_o)0x1;
					__this_01[0x13] = (PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_o)0x1;
					*(PlayFab_ClientModels_GetPlayerCombinedInfoRequestParams_o **)(__this_00 + 0x38) = __this_01;
					func_0x02614f88(__this_00 + 0x38,__this_01);
					__this_02 = func_0x02615454(System_Action<LoginResult>_TypeInfo);
					System_Action<__Canon>.ctor(__this_02,this, (longlong)Method_PlayFabService_<>c__DisplayClass9_0_<Login>b__0__, 0x0);
					errorCallback = func_0x02615454(System_Action<PlayFabError>_TypeInfo);
					System_Action<__Canon>.ctor(errorCallback,this, (longlong)Method_PlayFabService_<>c__DisplayClass9_0_<Login>b__1__, 0x0);
					if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xdc) == 0) {
						func_0x02615088();
					}
					PlayFab_PlayFabClientAPI.LoginWithCustomID(__this_00,__this_02,errorCallback, 0x0, 0x0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void SaveData(string key, string value)
	{
		PlayFabService___c_c *pPVar1;
		PlayFab_ClientModels_UpdateUserDataRequest_o *this;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		ulong uVar2;
		undefined8 uVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		System_Action_T__o *__this_01;
		Il2CppClass *pIVar5;
		Il2CppClass *pIVar6;
		undefined8 uVar7;

		if (*(char *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType == '\0') {
			return;
		}
		this =  func_0x02615454(PlayFab_ClientModels_UpdateUserDataRequest_TypeInfo);
		PlayFab_ClientModels_UpdateUserDataRequest.ctor(this);
		__this_00 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
		*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(this + 0x20) = __this_00;
		func_0x02614f88(this + 0x20,__this_00);
		if (*(int *)&PlayFabService_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = PlayFabService_<>c_TypeInfo.interfaceOffsets;
		__this_01 = *(System_Action_T__o **)&pIVar4.offset;
		if (__this_01 == null) {
			pIVar5 = pIVar4.interfaceType;
			__this_01 = func_0x02615454(System_Action<UpdateUserDataResult>_TypeInfo);
			System_Action<__Canon>.ctor(__this_01,pIVar5, (longlong)Method_PlayFabService_<>c_<SaveData>b__10_0__,null);
			pPVar1 = PlayFabService_<>c_TypeInfo;
			*(System_Action_T__o **)&PlayFabService_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
			func_0x02614f88(&pPVar1.interfaceOffsets.offset,__this_01);
			pIVar4 = PlayFabService_<>c_TypeInfo.interfaceOffsets;
		}
		pIVar5 = pIVar4[1].interfaceType;
		if (pIVar5 == null) {
			pIVar6 = pIVar4.interfaceType;
			pIVar5 = func_0x02615454(System_Action<PlayFabError>_TypeInfo);
			System_Action<__Canon>.ctor(pIVar5,pIVar6, (longlong)Method_PlayFabService_<>c_<SaveData>b__10_1__,null);
			pPVar1 = PlayFabService_<>c_TypeInfo;
			PlayFabService_<>c_TypeInfo.interfaceOffsets[1].interfaceType = pIVar5;
			func_0x02614f88(pPVar1.interfaceOffsets + 1,pIVar5);
		}
		if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xdc) == 0) {
			func_0x02615088();
		}
		if ((this == null) || (pIVar6 = *(Il2CppClass **)(this + 0x10), pIVar6 == null)) {
			if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
			pIVar6 = pIVar4[1].interfaceType;
		}
		else {
			if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
		}
		uVar7 = *(undefined8 *)&pIVar4.offset;
		uVar2 = FUN_04a57f44(pIVar6,0);
		if ((uVar2 & 1) != 0) {
			if (*(int *)&PlayFab_Internal_PlayFabHttp_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			FUN_031b040c("/Client/UpdateUserData",this,2,__this_01,pIVar5,0,0,pIVar6,uVar7,0, Method_PlayFab_Internal_PlayFabHttp_MakeApiCall<UpdateUserDataResult>__);
			return;
		}
		func_0x02614fe8(&PlayFab_PlayFabException_TypeInfo);
		uVar7 = func_0x02615454();
		uVar3 = func_0x02614fe8(&"Must be logged in to call this method");
		FUN_04a4756c(uVar7,4,uVar3,0);
		uVar3 = func_0x02614fe8(&Method_PlayFab_PlayFabClientAPI_UpdateUserData__);
		FUN_02615078(uVar7,uVar3);
	}

	public static void LoadData(string key, Action<string> done)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *this;
		PlayFab_ClientModels_GetUserDataRequest_o *__this_00;
		System_Collections_Generic_List_T__o *__this_01;
		System_Action_T__o *__this_02;
		System_Action_T__o *__this_03;
		ulong uVar3;
		undefined8 uVar4;
		System___Canon_o *item;
		System_Object_array *pSVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		void **ppvVar7;
		Il2CppObject *pIVar8;
		Il2CppClass *pIVar9;
		undefined8 uVar10;

		this = func_0x02615454(PlayFabService_<>c__DisplayClass11_0_TypeInfo);
		System_Object.ctor(this);
		if (this != null) {
			pIVar8 = this + 1;
			pIVar8.klass = done;
			func_0x02614f88(pIVar8,done);
			ppvVar7 = &this[1].monitor;
			*ppvVar7 = key;
			func_0x02614f88(ppvVar7,key);
			if (*(char *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType == '\0') {
				pIVar9 = pIVar8.klass;
				if (pIVar9 != null) {
					(*(code *)pIVar9.namespaze) (pIVar9.element_class,0,*(undefined8 *)&(pIVar9.byval_arg).bits);
					return;
				}
				return;
			}
			__this_00 =  func_0x02615454(PlayFab_ClientModels_GetUserDataRequest_TypeInfo);
			PlayFab_ClientModels_GetUserDataRequest.ctor(__this_00);
			__this_01 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<__Canon>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (__this_01 != null) {
				pSVar5 = __this_01._items;
				item = *ppvVar7;
				__this_01._version = __this_01._version + 1;
				if (pSVar5 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_01._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item;
						func_0x02614f88();
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,item,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
					}
					if (__this_00 != null) {
						*(System_Collections_Generic_List_T__o **)(__this_00 + 0x20) = __this_01;
						func_0x02614f88(__this_00 + 0x20,__this_01);
						__this_02 =  func_0x02615454(System_Action<GetUserDataResult>_TypeInfo);
						System_Action<__Canon>.ctor(__this_02,this, (longlong)Method_PlayFabService_<>c__DisplayClass11_0_<LoadData>b__0__, 0x0);
						__this_03 = func_0x02615454(System_Action<PlayFabError>_TypeInfo);
						System_Action<__Canon>.ctor(__this_03,this, (longlong)Method_PlayFabService_<>c__DisplayClass11_0_<LoadData>b__1__, 0x0);
						if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xdc) == 0) {
							func_0x02615088();
						}
						if ((__this_00 == null) || (pIVar9 = *(Il2CppClass **)(__this_00 + 0x10), pIVar9 == null)) {
							if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar6 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
							pIVar9 = pIVar6[1].interfaceType;
						}
						else {
							if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar6 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
						}
						uVar10 = *(undefined8 *)&pIVar6.offset;
						uVar3 = FUN_04a57f44(pIVar9,0);
						if ((uVar3 & 1) != 0) {
							if (*(int *)&PlayFab_Internal_PlayFabHttp_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							FUN_031b040c("/Client/GetUserData",__this_00,2,__this_02,__this_03,0,0,pIVar9,uVar10,0, Method_PlayFab_Internal_PlayFabHttp_MakeApiCall<GetUserDataResult>__);
							return;
						}
						func_0x02614fe8(&PlayFab_PlayFabException_TypeInfo);
						uVar10 = func_0x02615454();
						uVar4 = func_0x02614fe8(&"Must be logged in to call this method");
						FUN_04a4756c(uVar10,4,uVar4,0);
						uVar4 = func_0x02614fe8(&Method_PlayFab_PlayFabClientAPI_GetUserData__);
						FUN_02615078(uVar10,uVar4);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void SetStat(string name, int value)
	{
		uint uVar1;
		PlayFabService___c_c *pPVar2;
		MethodInfo *pMVar3;
		PlayFab_ClientModels_UpdatePlayerStatisticsRequest_o *this;
		System_Collections_Generic_List_T__o *__this_00;
		System___Canon_o *item;
		ulong uVar4;
		undefined8 uVar5;
		System_Object_array *pSVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		System_Action_T__o *__this_01;
		Il2CppClass *pIVar8;
		Il2CppClass *pIVar9;
		undefined8 uVar10;

		if (*(char *)&PlayFabService_TypeInfo.interfaceOffsets.interfaceType == '\0') {
			return;
		}
		this =  func_0x02615454(PlayFab_ClientModels_UpdatePlayerStatisticsRequest_TypeInfo);
		PlayFab_ClientModels_UpdatePlayerStatisticsRequest.ctor(this);
		__this_00 =  func_0x02615454(System_Collections_Generic_List<StatisticUpdate>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<StatisticUpdate>__ctor__);
		item = func_0x02615454(PlayFab_ClientModels_StatisticUpdate_TypeInfo);
		PlayFab_ClientModels_StatisticUpdate.ctor(item);
		if (item != null) {
			*(System_String_o **)&item.field_0x10 = name;
			func_0x02614f88(&item.field_0x10,name);
			*(int *)&item[1].klass = value;
			pMVar3 = Method_System_Collections_Generic_List<StatisticUpdate>_Add__;
			if (__this_00 != null) {
				pSVar6 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar6 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar6.Length) {
						__this_00._size = uVar1 + 1;
						pSVar6[(int)uVar1] = item;
						func_0x02614f88(pSVar6.m_Items + (int)uVar1,item);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,item,*(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					if (this != null) {
						*(System_Collections_Generic_List_T__o **)(this + 0x20) = __this_00;
						func_0x02614f88(this + 0x20,__this_00);
						if (*(int *)&PlayFabService_<>c_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar7 = PlayFabService_<>c_TypeInfo.interfaceOffsets;
						__this_01 = *(System_Action_T__o **)&pIVar7[1].offset;
						if (__this_01 == null) {
							pIVar8 = pIVar7.interfaceType;
							__this_01 =  func_0x02615454(System_Action<UpdatePlayerStatisticsResult>_TypeInfo);
							System_Action<__Canon>.ctor(__this_01,pIVar8, (longlong)Method_PlayFabService_<>c_<SetStat>b__12_0__, 0x0);
							pPVar2 = PlayFabService_<>c_TypeInfo;
							*(System_Action_T__o **)&PlayFabService_<>c_TypeInfo.interfaceOffsets[1].offset = __this_01;
							func_0x02614f88(&pPVar2.interfaceOffsets[1].offset,__this_01);
							pIVar7 = PlayFabService_<>c_TypeInfo.interfaceOffsets;
						}
						pIVar8 = pIVar7[2].interfaceType;
						if (pIVar8 == null) {
							pIVar9 = pIVar7.interfaceType;
							pIVar8 = func_0x02615454(System_Action<PlayFabError>_TypeInfo);
							System_Action<__Canon>.ctor(pIVar8,pIVar9, (longlong)Method_PlayFabService_<>c_<SetStat>b__12_1__, 0x0);
							pPVar2 = PlayFabService_<>c_TypeInfo;
							PlayFabService_<>c_TypeInfo.interfaceOffsets[2].interfaceType = pIVar8;
							func_0x02614f88(pPVar2.interfaceOffsets + 2,pIVar8);
						}
						if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xdc) == 0) {
							func_0x02615088();
						}
						if ((this == null) || (pIVar9 = *(Il2CppClass **)(this + 0x10), pIVar9 == null)) {
							if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar7 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
							pIVar9 = pIVar7[1].interfaceType;
						}
						else {
							if (*(int *)&PlayFab_PlayFabSettings_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar7 = PlayFab_PlayFabSettings_TypeInfo.interfaceOffsets;
						}
						uVar10 = *(undefined8 *)&pIVar7.offset;
						uVar4 = FUN_04a57f44(pIVar9,0);
						if ((uVar4 & 1) != 0) {
							if (*(int *)&PlayFab_Internal_PlayFabHttp_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							FUN_031b040c("/Client/UpdatePlayerStatistics",this,2,__this_01,pIVar8,0,0,pIVar9,uVar10,0, Method_PlayFab_Internal_PlayFabHttp_MakeApiCall<UpdatePlayerStatisticsResult>__);
							return;
						}
						func_0x02614fe8(&PlayFab_PlayFabException_TypeInfo);
						uVar10 = func_0x02615454();
						uVar5 = func_0x02614fe8(&"Must be logged in to call this method");
						FUN_04a4756c(uVar10,4,uVar5,0);
						uVar5 = func_0x02614fe8(&Method_PlayFab_PlayFabClientAPI_UpdatePlayerStatistics__);
						FUN_02615078(uVar10,uVar5);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

