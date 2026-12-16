// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum VoiceModeration.Severity // TypeDefIndex: 2439
{
	// Fields
	public int value__; // 0x0
	public const VoiceModeration.Severity None = 0;
	public const VoiceModeration.Severity Disrespect = 1;
	public const VoiceModeration.Severity ToxicHate = 2;
	public const VoiceModeration.Severity Slur = 3;
}

// Namespace: 
private class VoiceModeration.Heard // TypeDefIndex: 2440
{
	// Fields
	public float next; // 0x10
	public VoiceModeration.Severity sev; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: SunsetCourt
public class VoiceModeration : MonoBehaviour // TypeDefIndex: 2441
{
	// Fields
	public const int ToxicHateMins = 30;
	public const int DisrespectMins = 10;
	private const int SlurPeerSilenceMins = 15;
	private const string UntilKey = "Courtwork.Voice.Until";
	private const string MinsKey = "Courtwork.Voice.Mins";
	private const string RuleKey = "Courtwork.Voice.Rule";
	private const string SevKey = "Courtwork.Voice.Sev";
	private static readonly HashSet<string> SlurWords; // 0x0
	private static readonly HashSet<string> ToxicHateWords; // 0x8
	private static readonly HashSet<string> DisrespectWords; // 0x10
	private static VoiceModeration I; // 0x18
	private static long untilMs; // 0x20
	private static int shownMins; // 0x28
	private static string shownRule; // 0x30
	private static VoiceModeration.Severity shownSev; // 0x38
	private static float nextSelf; // 0x3C
	[TupleElementNames(new[] { "text", "senderId", "fromSelf" })]
	private static readonly ConcurrentQueue<ValueTuple<string, string, bool>> inbox; // 0x40
	private static readonly Dictionary<string, VoiceModeration.Heard> heard; // 0x48
	public const string Disclosure = "Voice chat is moderated: slurs kick, toxic/hate mutes 30m, disrespect mutes 10m";

	// Properties
	public static bool InputBlocked { get; }
	public static int RemainingMins { get; }
	public static bool Active { get; }
	public static string StatusText { get; }
	private static long NowMs { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_VoiceModeration_c *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Il2CppClass *__this_00;
		System_ValueTuple___Canon____Canon__bool__o SStack_38;

		SStack_38.Item2 = 0x0;
		SStack_38.Item1 = 0x0;
		SStack_38.Item3 = false;
		SStack_38._17_7_ = 0;
		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_VoiceModeration_TypeInfo;
		*(undefined8 *)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1].offset = 0;
		func_0x02614f88(&pSVar1.interfaceOffsets[1].offset,0);
		pSVar2 = "";
		pSVar1 = SunsetCourt_VoiceModeration_TypeInfo;
		SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[2].interfaceType = 0x0;
		pSVar1.interfaceOffsets[2].offset = 0;
		pSVar1.interfaceOffsets[3].interfaceType = pSVar2;
		func_0x02614f88(pSVar1.interfaceOffsets + 3);
		pSVar1 = SunsetCourt_VoiceModeration_TypeInfo;
		SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].offset = 0;
		*(undefined4 *)&pSVar1.interfaceOffsets[3].field_0xc = 0;
		this = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &pSVar1.interfaceOffsets[4].offset;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this,null);
			while( true ) {
				__this_00 = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].interfaceType;
				if (__this_00 == null) break;
				bVar3 = System_Collections_Concurrent_ConcurrentQueue<ValueTuple<__Canon,___Canon,_bool>>.TryDequeue(__this_00,&SStack_38, 0x0);
				if (!bVar3) {
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static bool get_InputBlocked()
	{
		longlong lVar1;
		Il2CppClass *pIVar2;

		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar2 = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[2].interfaceType;
		lVar1 = SunsetCourt_VoiceModeration.get_NowMs(SunsetCourt_VoiceModeration_TypeInfo);
		return lVar1 < (long)pIVar2;
	}

	public static int get_RemainingMins()
	{
		longlong lVar1;
		int iVar2;
		long lVar3;
		Il2CppClass *pIVar4;

		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[2].interfaceType;
		lVar1 = SunsetCourt_VoiceModeration.get_NowMs(SunsetCourt_VoiceModeration_TypeInfo);
		lVar3 = (long)pIVar4 - lVar1;
		if (lVar3 < 1) {
			iVar2 = 0;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = (int)(float)(int)((float)lVar3 / 60000.0);
			if (iVar2 < 2) {
				iVar2 = 1;
			}
		}
		return iVar2;
	}

	public static bool get_Active()
	{
		Il2CppObject *a;
		bool bVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_50;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (!bVar2) {
			return false;
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
		SStack_50._getEnumeratorRetType = 0;
		SStack_50._36_4_ = 0;
		SStack_50._version = 0;
		SStack_50._index = 0;
		SStack_50._dictionary = 0x0;
		SStack_50._current.value = 0x0;
		SStack_50._current.key = 0x0;
		if (*(System_Collections_Generic_Dictionary_TKey__TValue__o **)&pIVar3.field_0xb8 == null) {
			ThrowNullReferenceException(0,0);
		}
		System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(&SStack_50, *(System_Collections_Generic_Dictionary_TKey__TValue__o **)&pIVar3.field_0xb8, 0x0);
		while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext(&SStack_50,null), a = SStack_50._current.key, bVar2) {
			if ((*(char *)&SStack_50._current.value[1].klass != '\0') && ((bVar1 = System_String.op_Equality(SStack_50._current.key, pIVar3.castClass), bVar1 || (bVar1 = System_String.op_Equality(a,*(System_String_o **)&pIVar3.field_0x58), bVar1)))) break;
		}
		System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(&SStack_50,null);
		return bVar2;
	}

	public static string get_StatusText()
	{
		bool bVar1;
		SunsetCourt_VoiceModeration_c *method_00;
		System_String_o **ppSVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (!bVar1) {
			if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
			bVar1 = SunsetCourt_VoiceChat.get_InVoice(pIVar3);
			if (bVar1) {
				method_00 = SunsetCourt_VoiceModeration_TypeInfo;
				if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_VoiceModeration.get_Active(method_00);
				ppSVar2 = &"VOICE CHECK ON";
				if (!bVar1) {
					ppSVar2 = &"VOICE CHECK OFF";
				}
				goto LAB_028c1004;
			}
		}
		ppSVar2 = &"";
		LAB_028c1004:
		return *ppSVar2;
	}

	private static long get_NowMs()
	{
		longlong lVar1;
		System_DateTimeOffset_o SStack_30;

		if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SStack_30 = System_DateTimeOffset.get_UtcNow();
		lVar1 = System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_30);
		return lVar1;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		int *piVar1;
		SunsetCourt_VoiceModeration_c *pSVar2;
		bool bVar3;
		System___Canon_o *pSVar4;
		UnityEngine_Object_o *pUVar5;

		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar5 = *(UnityEngine_Object_o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if ((!bVar3) && (bVar3 = SunsetCourt_GameServer.get_Active(), !bVar3)) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Application.get_isBatchMode();
			if (!bVar3) {
				pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar5,"VoiceModeration");
				UnityEngine_Object.DontDestroyOnLoad(pUVar5);
				if (pUVar5 != null) {
					pSVar4 = UnityEngine_GameObject.AddComponent<__Canon>(pUVar5,  Method_UnityEngine_GameObject_AddComponent<VoiceModeration>__);
					pSVar2 = SunsetCourt_VoiceModeration_TypeInfo;
					*(System___Canon_o **)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1].offset = pSVar4;
					piVar1 = &pSVar2.interfaceOffsets[1].offset;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Awake()
	{
		System_String_o *defaultValue;
		bool bVar1;
		int iVar2;
		uint uVar3;
		System_String_o *pSVar4;
		SunsetCourt_VoiceModeration_c *pSVar5;
		longlong lVar6;
		Il2CppClass *pIVar7;
		MethodInfo *method_00;
		Il2CppClass *pIStack_38;

		pIStack_38 = 0x0;
		pSVar4 = UnityEngine_PlayerPrefs.GetString("Courtwork.Voice.Until","0");
		System_Int64.TryParse(pSVar4,(longlong *)&pIStack_38);
		pIVar7 = pIStack_38;
		pSVar5 = SunsetCourt_VoiceModeration_TypeInfo;
		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			pSVar5 = func_0x02615088();
		}
		lVar6 = SunsetCourt_VoiceModeration.get_NowMs(pSVar5);
		pSVar4 = "Courtwork.Voice.Mins";
		if (lVar6 < (long)pIVar7) {
			SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[2].interfaceType = pIStack_38;
			iVar2 = UnityEngine_PlayerPrefs.GetInt(pSVar4,10);
			defaultValue = "Disrespectful Language";
			pSVar4 = "Courtwork.Voice.Rule";
			if (iVar2 < 2) {
				iVar2 = 1;
			}
			SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[2].offset = iVar2;
			pIVar7 =  UnityEngine_PlayerPrefs.GetString(pSVar4,defaultValue);
			pSVar5 = SunsetCourt_VoiceModeration_TypeInfo;
			SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].interfaceType = pIVar7;
			func_0x02614f88(pSVar5.interfaceOffsets + 3,pIVar7);
			bVar1 = System_String.IsNullOrEmpty( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].interfaceType);
			pSVar5 = SunsetCourt_VoiceModeration_TypeInfo;
			if (bVar1) {
				SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].interfaceType = "Disrespectful Language";
				func_0x02614f88(pSVar5.interfaceOffsets + 3);
			}
			method_00 = 0x0;
			uVar3 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Voice.Sev",1);
			iVar2 = 1;
			if (1 < (int)uVar3) {
				iVar2 = 2;
			}
			SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].offset = iVar2;
			iVar2 = SunsetCourt_VoiceModeration.get_RemainingMins((ulong)uVar3);
			pSVar4 = SunsetCourt_VoiceModeration.Line(iVar2, SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3]. interfaceType,method_00);
			SunsetCourt_MutePopup.Show(pSVar4,(uint)(SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].offset == 2), "YOUR MIC IS MUTED");
		}
		return;
	}

	private void OnDestroy()
	{
		int *piVar1;
		SunsetCourt_VoiceModeration_c *pSVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Object_o *x;

		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceModeration_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		pSVar2 = SunsetCourt_VoiceModeration_TypeInfo;
		if (bVar3) {
			*(undefined8 *)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1].offset = 0;
			piVar1 = &pSVar2.interfaceOffsets[1].offset;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		Il2CppClass *__this_00;
		MethodInfo *in_x3;
		int iVar3;
		System_ValueTuple___Canon____Canon__bool__o SStack_38;

		SStack_38.Item2 = 0x0;
		bVar1 = false;
		iVar3 = 0x10;
		SStack_38.Item1 = 0x0;
		SStack_38.Item3 = false;
		SStack_38._17_7_ = 0;
		do {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			__this_00 = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].interfaceType;
			bVar2 = System_Collections_Concurrent_ConcurrentQueue<ValueTuple<__Canon,___Canon,_bool>>.TryDequeue(__this_00,&SStack_38, 0x0);
			if (!bVar2) {
				return;
			}
			SunsetCourt_VoiceModeration.ProcessTranscript(SStack_38.Item1,SStack_38.Item2, (bool)(SStack_38.Item3 & 1),in_x3);
			iVar3 = iVar3 + -1;
		} while (iVar3 != 0);
		return;
	}

	public static void OnTranscript(VivoxMessage msg)
	{
		System_String_o *item2;
		bool bVar1;
		Il2CppClass *this;
		System_ValueTuple___Canon____Canon__bool__o SStack_58;
		System_ValueTuple___Canon____Canon__bool__o SStack_40;

		if ((msg != null) && (bVar1 = System_String.IsNullOrEmpty(msg._MessageText_k__BackingField), !bVar1)) {
			if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].interfaceType;
			SStack_58.Item1 = 0x0;
			SStack_58.Item2 = 0x0;
			SStack_58.Item3 = false;
			SStack_58._17_7_ = 0;
			item2 = "";
			if (msg._SenderPlayerId_k__BackingField != null) {
				item2 = msg._SenderPlayerId_k__BackingField;
			}
			System_ValueTuple<__Canon,___Canon,_bool>.ctor(&SStack_58,msg._MessageText_k__BackingField, item2,msg._FromSelf_k__BackingField,null);
			SStack_40.Item2 = SStack_58.Item2;
			SStack_40.Item1 = SStack_58.Item1;
			SStack_40.Item3 = SStack_58.Item3;
			SStack_40._17_7_ = SStack_58._17_7_;
			System_Collections_Concurrent_ConcurrentQueue<ValueTuple<__Canon,___Canon,_bool>>.Enqueue(this,&SStack_40,  Method_System_Collections_Concurrent_ConcurrentQueue<ValueTuple<string,_string,_bool>>_Enqueue__);
		}
		return;
	}

	public static void ProcessTranscript(string text, string senderId, bool fromSelf)
	{
		int mins;
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		SunsetCourt_NetPlayer_o *this;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar4;
		System___Canon_o *pSVar5;
		SunsetCourt_VoiceChat_o *__this_00;
		MethodInfo *method_00;
		int iVar6;
		Il2CppImage *pIVar7;
		ulong uVar8;
		int *piVar9;
		Il2CppClass *pIVar10;
		UnityEngine_Object_o *x;
		float fVar11;
		System___Canon_o *pSStack_50;
		System_String_o *pSStack_48;
		int iStack_34;

		iStack_34 = 0;
		pSStack_50 = 0x0;
		pSStack_48 = 0x0;
		bVar1 = System_String.IsNullOrEmpty(text);
		if (bVar1) {
			return;
		}
		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = &pSStack_48;
		bVar1 = SunsetCourt_VoiceModeration.Judge(text,&iStack_34,(System_String_o **)method_00,method);
		if (!bVar1) {
			return;
		}
		if (fromSelf) {
		LAB_028c1780:
			fVar11 = UnityEngine_Time.get_unscaledTime();
			iVar2 = iStack_34;
			if ((*(float *)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].field_0xc <= fVar11) || (SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].offset < iStack_34)) {
				fVar11 = UnityEngine_Time.get_unscaledTime();
				*(float *)&SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].field_0xc = fVar11 + 6.0;
				SunsetCourt_VoiceModeration.ApplySelf(iVar2,pSStack_48,method_00);
			}
			return;
		}
		pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		pSVar3 = 0x0;
		if (pIVar10 != null) {
			pIVar7 = pIVar10.image;
			uVar8 = (ulong)*(ushort *)(pIVar7 + 0x126);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(pIVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar9 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar7 = pIVar7 + (long)(*piVar9 + 0x2c) * 0x10 + 0x130;
						goto LAB_028c1868;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pIVar7 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2c);
		LAB_028c1868:
			uVar8 = (**(code **)pIVar7)(pIVar10,*(undefined8 *)(pIVar7 + 8));
			if ((uVar8 & 1) == 0) {
				pSVar3 = 0x0;
			}
			else {
				pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pIVar7 = pIVar10.image;
				uVar8 = (ulong)*(ushort *)(pIVar7 + 0x126);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(pIVar7 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar9 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar7 = pIVar7 + (long)(*piVar9 + 0x2d) * 0x10 + 0x130;
							goto LAB_028c18f4;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				pIVar7 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2d);
		LAB_028c18f4:
				pSVar3 = (**(code **)pIVar7)(pIVar10,*(undefined8 *)(pIVar7 + 8));
			}
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar3);
		if (!bVar1) {
			method_00 = 0x0;
			bVar1 = System_String.op_Equality(senderId,pSVar3);
			if (bVar1) goto LAB_028c1780;
		}
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets[2].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((bVar1) && (bVar1 = System_String.IsNullOrEmpty(senderId), !bVar1)) {
			if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(SunsetCourt_NetPlayer_o **) &SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets[2].offset;
			if (this == null) goto LAB_028c1c24;
			pSVar3 = SunsetCourt_NetPlayer.get_AuthId(this);
			method_00 = 0x0;
			bVar1 = System_String.op_Equality(senderId,pSVar3);
			if (bVar1) goto LAB_028c1780;
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality( SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType, 0x0);
		if (!bVar1) {
			return;
		}
		bVar1 = System_String.IsNullOrEmpty(senderId);
		if (bVar1) {
			return;
		}
		pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].offset;
		if (pSVar4 == null) goto LAB_028c1c24;
		bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pSVar4,senderId,&pSStack_50,  Method_System_Collections_Generic_Dictionary<string,_VoiceModeration_Heard>_TryGetValue__);
		if (!bVar1) {
			pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].offset;
			if (pSVar4 == null) goto LAB_028c1c24;
			iVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pSVar4,null);
			if (0xff < iVar2) {
				pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].offset;
				if (pSVar4 == null) goto LAB_028c1c24;
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(pSVar4,null);
			}
			pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[4].offset;
			pSVar5 = func_0x02615454(SunsetCourt_VoiceModeration_Heard_TypeInfo);
			System_Object.ctor(pSVar5);
			pSStack_50 = pSVar5;
			if (pSVar4 == null) goto LAB_028c1c24;
			System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar4,senderId,pSVar5,  Method_System_Collections_Generic_Dictionary<string,_VoiceModeration_Heard>_set_Item__);
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		pSVar5 = pSStack_50;
		if (pSStack_50 != null) {
			if ((fVar11 < *(float *)&pSStack_50.field_0x10) && (iStack_34 <= *(int *)&pSStack_50.field_0x14)) {
				return;
			}
			fVar11 = UnityEngine_Time.get_unscaledTime();
			iVar2 = iStack_34;
			*(float *)&pSVar5.field_0x10 = fVar11 + 6.0;
			if (pSStack_50 != null) {
				*(int *)&pSStack_50.field_0x14 = iStack_34;
				__this_00 = func_0x028d6a70(0);
				if (__this_00 != null) {
					iVar6 = 0x1e;
					if (iVar2 != 2) {
						iVar6 = 10;
					}
					mins = 0xf;
					if (iVar2 != 3) {
						mins = iVar6;
					}
					SunsetCourt_VoiceChat.Silence(__this_00,senderId,mins);
					return;
				}
			}
		}
		LAB_028c1c24:
		ThrowNullReferenceException();
	}

	private static void ApplySelf(VoiceModeration.Severity sev, string rule)
	{
		System_String_o **ppSVar1;
		SunsetCourt_PhotonNet_c *pSVar2;
		SunsetCourt_VoiceModeration_c *pSVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		longlong lVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		MethodInfo *method_00;
		int value;
		Il2CppImage *pIVar9;
		ulong uVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		int *piVar12;
		Il2CppType *pIVar13;
		UnityEngine_Object_o *x;
		Il2CppClass *pIVar14;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;

		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar3 = SunsetCourt_VoiceModeration_TypeInfo;
		SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[3].offset = sev;
		pSVar3.interfaceOffsets[3].interfaceType = rule;
		pMVar5 = func_0x02614f88(pSVar3.interfaceOffsets + 3,rule);
		if (sev == 3) {
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar14 != null) {
				pIVar9 = pIVar14.image;
				uVar10 = (ulong)*(ushort *)(pIVar9 + 0x126);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar12 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar9 = pIVar9 + (long)(*piVar12 + 0x2c) * 0x10 + 0x130;
							goto LAB_028c238c;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2c);
		LAB_028c238c:
				uVar10 = (**(code **)pIVar9)(pIVar14,*(undefined8 *)(pIVar9 + 8));
				if ((uVar10 & 1) != 0) {
					pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
					pIVar9 = pIVar14.image;
					uVar10 = (ulong)*(ushort *)(pIVar9 + 0x126);
					if (uVar10 != 0) {
						piVar12 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
						do {
							if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar12 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
								pIVar9 = pIVar9 + (long)(*piVar12 + 0x58) * 0x10 + 0x130;
								goto LAB_028c24a4;
							}
							uVar10 = uVar10 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar10 != 0);
					}
					pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x58);
		LAB_028c24a4:
					(**(code **)pIVar9)(pIVar14,*(undefined8 *)(pIVar9 + 8));
				}
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_ModGuard.ReportVoiceOffense("slur",rule);
			pSVar7 = SunsetCourt_VoiceModeration.KickLine(rule,method_00);
			SunsetCourt_MutePopup.Show(pSVar7,2,"SLURS ARE NOT ALLOWED IN COURTWORK VR");
			pSVar7 = System_String.Concat("[Voice] KICKED from lobby for ",rule);
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar7);
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar14 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pIVar14,null);
			if (bVar4) {
				bVar4 = SunsetCourt_NetSession.get_IsOnline(pIVar14);
				if (bVar4) {
					pSVar7 = System_String.Concat("voice_kick:",rule);
					if (*(long *)&pIVar14.field_0x60 != 0) {
						if (*(int *)&SunsetCourt_PhotonNet_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (*(int *)&SunsetCourt_PhotonNet_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar14 = SunsetCourt_PhotonNet_TypeInfo.interfaceOffsets.interfaceType;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Equality(pIVar14,null);
						if (!bVar4) {
							if (*(int *)&SunsetCourt_PhotonNet_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar14 = SunsetCourt_PhotonNet_TypeInfo.interfaceOffsets.interfaceType;
							if (*(int *)&SunsetCourt_PhotonNet_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (*(int *)&SunsetCourt_PhotonNet_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pSVar2 = SunsetCourt_PhotonNet_TypeInfo;
							*(System_String_o **)&SunsetCourt_PhotonNet_TypeInfo.interfaceOffsets.offset = pSVar7;
							func_0x02614f88(&pSVar2.interfaceOffsets.offset,pSVar7);
							pIVar13 = &pIVar14.byval_arg;
							x = pIVar13.data;
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = UnityEngine_Object.op_Equality(x,null);
							if (bVar4) {
								return;
							}
							pIVar13.data = (void *)0x0;
							func_0x02614f88(pIVar13,0);
							if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_68);
							func_0x02614f88((ulong)&stack0xffffffffffffffb0 | 8,0);
							func_0x02614f88(&stack0xffffffffffffffd0,x);
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<PhotonNet_<ShutdownThen>d__30>( ((ulong)&stack0xffffffffffffffb0 | 8), &stack0xffffffffffffffb0, 0x0);
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&stack0xffffffffffffffb0 | 8));
							return;
						}
					}
					return;
				}
			}
		}
		else {
			value = 0x1e;
			if (sev != 2) {
				value = 10;
			}
			SStack_68.m_builder.m_task._4_4_ = value;
			lVar6 = SunsetCourt_VoiceModeration.get_NowMs(pMVar5);
			pSVar3 = SunsetCourt_VoiceModeration_TypeInfo;
			pIVar11 = SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets;
			pIVar14 = (lVar6 + (ulong)(uint)(value * 60000));
			if ((long)pIVar11[2].interfaceType < (long)pIVar14) {
				pIVar11[2].interfaceType = pIVar14;
				pIVar11 = pSVar3.interfaceOffsets;
			}
			pIVar11[2].offset = value;
			pSVar7 = System_Int64.ToString((longlong)(pSVar3.interfaceOffsets + 2));
			UnityEngine_PlayerPrefs.SetString("Courtwork.Voice.Until",pSVar7);
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Voice.Mins",value);
			UnityEngine_PlayerPrefs.SetString("Courtwork.Voice.Rule",rule);
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Voice.Sev",sev);
			UnityEngine_PlayerPrefs.Save();
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar14 != null) {
				pIVar9 = pIVar14.image;
				uVar10 = (ulong)*(ushort *)(pIVar9 + 0x126);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar12 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar9 = pIVar9 + (long)(*piVar12 + 0x2c) * 0x10 + 0x130;
							goto LAB_028c2418;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2c);
		LAB_028c2418:
				uVar10 = (**(code **)pIVar9)(pIVar14,*(undefined8 *)(pIVar9 + 8));
				if ((uVar10 & 1) != 0) {
					pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
					pIVar9 = pIVar14.image;
					uVar10 = (ulong)*(ushort *)(pIVar9 + 0x126);
					if (uVar10 != 0) {
						piVar12 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
						do {
							if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar12 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
								pIVar9 = pIVar9 + (long)(*piVar12 + 0x58) * 0x10 + 0x130;
								goto LAB_028c262c;
							}
							uVar10 = uVar10 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar10 != 0);
					}
					pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x58);
		LAB_028c262c:
					(**(code **)pIVar9)(pIVar14,*(undefined8 *)(pIVar9 + 8));
				}
			}
			ppSVar1 = &"toxic";
			if (sev != 2) {
				ppSVar1 = &"disrespect";
			}
			pSVar7 = *ppSVar1;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pMVar5 = 0x0;
			SunsetCourt_ModGuard.ReportVoiceOffense(pSVar7,rule);
			pSVar7 = SunsetCourt_VoiceModeration.Line(value,rule,pMVar5);
			pSVar8 = System_Int32.ToString((int)&SStack_68 + 0x14);
			pSVar8 = System_String.Concat("YOUR MIC IS MUTED FOR ",pSVar8," MINS");
			SunsetCourt_MutePopup.Show(pSVar7,(uint)(sev == 2),pSVar8);
			pSVar7 = System_Int32.ToString((int)&SStack_68 + 0x14);
			pSVar7 = System_String.Concat("[Voice] muted ",pSVar7," min for ",rule);
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar7);
		}
		return;
	}

	public static string Line(int mins, string rule)
	{
		System_String_o **ppSVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		int iStack_34;

		iStack_34 = mins;
		ppSVar1 = &"min";
		if (mins != 1) {
			ppSVar1 = &"mins";
		}
		pSVar3 = *ppSVar1;
		values = func_0x02614ff8(string___TypeInfo,6);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "You've been muted for ";
				func_0x02614f88(values.m_Items);
				pSVar2 = System_Int32.ToString((int)&iStack_34);
				if ((values.Length & 0xfffffffe) != 0) {
					values[1] = pSVar2;
					func_0x02614f88(values.m_Items + 1,pSVar2);
					if (2 < (uint)values.Length) {
						values[2] = " ";
						func_0x02614f88(values.m_Items + 2);
						if ((values.Length & 0xfffffffc) != 0) {
							values[3] = pSVar3;
							func_0x02614f88(values.m_Items + 3,pSVar3);
							if (4 < (uint)values.Length) {
								values[4] = " for ";
								func_0x02614f88(values.m_Items + 4);
								if (5 < (uint)values.Length) {
									values[5] = rule;
									func_0x02614f88(values.m_Items + 5,rule);
									pSVar3 = System_String.Concat(values);
									return pSVar3;
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static string KickLine(string rule)
	{
		Il2CppClass *pIVar1;
		int iVar2;
		System_String_o *pSVar3;
		bool bVar4;
		Il2CppClass *pIVar5;

		bVar4 = System_String.IsNullOrEmpty(rule);
		pSVar3 = "You've been kicked from the lobby for ";
		pIVar1 = "Slurs";
		if (!bVar4) {
			pIVar1 = rule;
		}
		if (("You've been kicked from the lobby for " == null) || (iVar2 = "You've been kicked from the lobby for "._stringLength, iVar2 == 0)) {
			if ((pIVar1 == null) || (pIVar5 = pIVar1, *(int *)&pIVar1.name == 0)) {
				pIVar5 = string_TypeInfo.interfaceOffsets.interfaceType;
			}
		}
		else {
			pIVar5 = "You've been kicked from the lobby for ";
			if ((pIVar1 != null) && (*(int *)&pIVar1.name != 0)) {
				pIVar5 = func_0x0262c958(*(int *)&pIVar1.name + iVar2,pIVar1,0);
				FUN_047d481c(pIVar5,0,pSVar3);
				FUN_047d481c(pIVar5,iVar2,pIVar1);
			}
		}
		return pIVar5;
	}

	public static bool Judge(string text, out bool racism, out bool hardR)
	{
		bool bVar1;
		System_String_o *pSStack_40;
		int iStack_34;

		*racism = false;
		*hardR = false;
		iStack_34 = 0;
		pSStack_40 = 0x0;
		if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_VoiceModeration.Judge(text,&iStack_34,&pSStack_40,method);
		if (bVar1) {
			*racism = iStack_34 == 3;
			*hardR = iStack_34 == 3;
		}
		return bVar1;
	}

	public static bool Judge(string text, out VoiceModeration.Severity severity, out string rule)
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_string__o *words;
		System_String_o *w;
		System_String_o *w_00;
		System_String_o *w_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		int iVar5;
		System_String_o **ppSVar6;
		bool bStack_41;

		*severity = 0;
		*rule = "";
		func_0x02614f88(rule);
		bVar1 = System_String.IsNullOrEmpty(text);
		bVar2 = false;
		if (!bVar1) {
			pMVar4 = extraout_x1;
			if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar4 = extraout_x1_00;
			}
			iVar3 = SunsetCourt_VoiceModeration.CheckCensoredTokens(text,pMVar4);
			if (*severity < iVar3) {
				*severity = iVar3;
			}
			words = SunsetCourt_VoiceModeration.Words(text,method_00);
			if (0 < words._size) {
				iVar3 = 0;
				do {
					pMVar4 = 0x0;
					w =  System_Collections_Generic_List<__Canon>.get_Item(words,iVar3,null);
					w_00 = SunsetCourt_VoiceModeration.Squeeze(w,2,pMVar4);
					w_01 = SunsetCourt_VoiceModeration.Squeeze(w,1,pMVar4);
					bVar1 = SunsetCourt_VoiceModeration.IsNWord(w,&bStack_41,pMVar4);
					if (((bVar1) || (bVar1 = SunsetCourt_VoiceModeration.IsNWord(w_00,&bStack_41,pMVar4), bVar1)) || (((bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets. interfaceType,w,pMVar4), bVar1 || ((bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets. interfaceType,w_00,pMVar4), bVar1 || (bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets. interfaceType,w_01,pMVar4), bVar1)))) && (bVar1 = SunsetCourt_VoiceModeration.Harmless(words,iVar3,pMVar4), !bVar1)))) {
						ppSVar6 = &"Slurs";
						*severity = 3;
						goto LAB_028c2018;
					}
					if (*severity < 2) {
						bVar1 = SunsetCourt_VoiceModeration.Listed(*(System_Collections_Generic_HashSet_string__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets.offset,w, pMVar4);
						if ((((bVar1) || (bVar1 = SunsetCourt_VoiceModeration.Listed(*(System_Collections_Generic_HashSet_string__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets.offset, w_00,pMVar4), bVar1)) || (bVar1 = SunsetCourt_VoiceModeration.Listed(*(System_Collections_Generic_HashSet_string__o **) &SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets.offset, w_01,pMVar4), bVar1)) || (bVar1 = SunsetCourt_VoiceModeration.IsToxicHatePhrase(words,iVar3,pMVar4), bVar1)) {
							iVar5 = 2;
						}
						else {
							if (((0 < *severity) || (((bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1]. interfaceType,w,pMVar4), !bVar1 && (bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1]. interfaceType,w_00,pMVar4), !bVar1)) && ((bVar1 = SunsetCourt_VoiceModeration.Listed( SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets[1]. interfaceType,w_01,pMVar4), !bVar1 && (bVar1 = SunsetCourt_VoiceModeration.IsDisrespectPhrase(words,iVar3,pMVar4), !bVar1)))))) || (bVar1 = SunsetCourt_VoiceModeration.HarmlessDisrespect(words,iVar3,pMVar4), bVar1)) goto LAB_028c1f58;
							iVar5 = 1;
						}
						*severity = iVar5;
					}
		LAB_028c1f58:
					iVar3 = iVar3 + 1;
				} while (iVar3 < words._size);
			}
			if (*severity - 1U < 3) {
				ppSVar6 = *(System_String_o ***)(&UNK_05c39f48 + (ulong)(*severity - 1U) * 8);
		LAB_028c2018:
				*rule = *ppSVar6;
				func_0x02614f88(rule);
				bVar2 = true;
			}
			else {
				bVar2 = false;
			}
		}
		return bVar2;
	}

	private static bool IsToxicHatePhrase(List<string> words, int i)
	{
		bool bVar1;
		System_String_o *a;
		System_String_o *a_00;
		System_String_o *a_01;
		System_String_o *a_02;
		System_String_o *pSVar2;
		int iVar3;

		a =  System_Collections_Generic_List<__Canon>.get_Item(words,i,null);
		iVar3 = words._size;
		a_00 = "";
		if (i + 1 < iVar3) {
			a_00 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 1,null);
			iVar3 = words._size;
		}
		a_01 = "";
		if (i + 2 < iVar3) {
			a_01 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 2,null);
			iVar3 = words._size;
		}
		a_02 = "";
		if (i + 3 < iVar3) {
			a_02 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 3,null);
		}
		bVar1 = System_String.op_Equality(a,"kill");
		if ((((bVar1) || (bVar1 = System_String.op_Equality(a,"killing"), bVar1)) || (bVar1 = System_String.op_Equality(a,"neck"), bVar1)) || (((bVar1 = System_String.op_Equality(a,"hang"), bVar1 || (bVar1 = System_String.op_Equality(a,"shoot"), bVar1)) || ((bVar1 = System_String.op_Equality(a,"end"), bVar1 || (bVar1 = System_String.op_Equality(a,"off"), bVar1)))))) {
			bVar1 = System_String.op_Equality(a_00,"yourself");
			if (bVar1) {
				return true;
			}
			bVar1 = System_String.op_Equality(a_00,"urself");
			if (bVar1) {
				return true;
			}
			bVar1 = System_String.op_Equality(a_00,"your");
			if ((bVar1) && (bVar1 = System_String.op_Equality(a_01,"self"), bVar1)) {
				return true;
			}
		}
		bVar1 = System_String.op_Equality(a,"go");
		if (bVar1) {
			bVar1 = System_String.op_Equality(a_00,"die");
			if (bVar1) {
				return true;
			}
			bVar1 = System_String.op_Equality(a_00,"kill");
			if (bVar1) {
				bVar1 = System_String.op_Equality(a_01,"yourself");
				if (bVar1) {
					return true;
				}
				bVar1 = System_String.op_Equality(a_01,"urself");
				if (bVar1) {
					return true;
				}
			}
		}
		bVar1 = System_String.op_Equality(a,"hope");
		if ((bVar1) && (bVar1 = System_String.op_Equality(a_00,"you"), bVar1)) {
			bVar1 = System_String.op_Equality(a_01,"die");
			if (bVar1) {
				return true;
			}
			bVar1 = System_String.op_Equality(a_01,"get");
			if ((bVar1) && (bVar1 = System_String.op_Equality(a_02,"cancer"), bVar1)) {
				return true;
			}
		}
		bVar1 = System_String.op_Equality(a,"drink");
		if ((bVar1) && (bVar1 = System_String.op_Equality(a_00,"bleach"), bVar1)) {
			return true;
		}
		bVar1 = System_String.op_Equality(a,"will");
		if ((((bVar1) || (bVar1 = System_String.op_Equality(a,"gonna"), bVar1)) || (bVar1 = System_String.op_Equality(a,"going"), bVar1)) && ((bVar1 = System_String.op_Equality(a_00,"kill"), bVar1 && (bVar1 = System_String.op_Equality(a_01,"you"), bVar1)))) {
			return true;
		}
		bVar1 = System_String.op_Equality(a,"kill");
		if (bVar1) {
			bVar1 = System_String.op_Equality(a_00,"you");
			if ((0 < i) && (bVar1)) {
				pSVar2 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + -1, 0x0);
				bVar1 = System_String.op_Equality(pSVar2,"ill");
				if (bVar1) {
					return true;
				}
				pSVar2 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + -1, 0x0);
				bVar1 = System_String.op_Equality(pSVar2,"i");
				if (bVar1) {
					return true;
				}
			}
		}
		bVar1 = System_String.op_Equality(a,"cotton");
		if ((((((!bVar1) || ((bVar1 = System_String.op_Equality(a_00,"picker"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"pickers"), !bVar1)))) && ((bVar1 = System_String.op_Equality(a,"white"), !bVar1 || ((bVar1 = System_String.op_Equality(a_00,"power"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"supremacy"), !bVar1)))))) && (((bVar1 = System_String.op_Equality(a,"go"), !bVar1 || ((bVar1 = System_String.op_Equality(a_00,"back"), !bVar1 || (bVar1 = System_String.op_Equality(a_01,"to"), !bVar1)))) || ((bVar1 = System_String.op_Equality(a_02,"your"), !bVar1 && ((bVar1 = System_String.op_Equality(a_02,"africa"), !bVar1 && (bVar1 = System_String.op_Equality(a_02,"mexico"), !bVar1)))))))) && ((bVar1 = System_String.op_Equality(a,"hate"), !bVar1 || (((((bVar1 = System_String.op_Equality(a_00,"black"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"blacks"), !bVar1)) && (bVar1 = System_String.op_Equality(a_00,"jews"), !bVar1)) && (((bVar1 = System_String.op_Equality(a_00,"jewish"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"gay"), !bVar1)) && ((bVar1 = System_String.op_Equality(a_00,"gays"), !bVar1 && ((bVar1 = System_String.op_Equality(a_00,"mexicans"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"asians"), !bVar1)))))))) && ((bVar1 = System_String.op_Equality(a_00,"muslims"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"trans"), !bVar1)))))))) && ((((bVar1 = System_String.op_Equality(a,"piece"), !bVar1 || (bVar1 = System_String.op_Equality(a_00,"of"), !bVar1)) || (bVar1 = System_String.op_Equality(a_01,"shit"), !bVar1)) && (((bVar1 = System_String.op_Equality(a,"nobody"), !bVar1 || ((bVar1 = System_String.op_Equality(a_00,"loves"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"likes"), !bVar1)))) || (bVar1 = System_String.op_Equality(a_01,"you"), !bVar1)))))) {
			return false;
		}
		return true;
	}

	private static bool IsDisrespectPhrase(List<string> words, int i)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *a;
		System_String_o *a_00;
		System_String_o *a_01;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;
		int iVar9;

		a =  System_Collections_Generic_List<__Canon>.get_Item(words,i,null);
		iVar9 = words._size;
		a_00 = "";
		if (i + 1 < iVar9) {
			a_00 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 1,null);
			iVar9 = words._size;
		}
		a_01 = "";
		if (i + 2 < iVar9) {
			a_01 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 2,null);
		}
		bVar3 = System_String.op_Equality(a,"shut");
		if ((((bVar3) && (((bVar3 = System_String.op_Equality(a_00,"up"), bVar3 || ((bVar3 = System_String.op_Equality(a_00,"the"), bVar3 && (bVar3 = System_String.op_Equality(a_01,"fuck"), bVar3)))) || ((bVar3 = System_String.op_Equality(a_00,"your"), bVar3 && (bVar3 = System_String.op_Equality(a_01,"mouth"), bVar3)))))) || (((bVar3 = System_String.op_Equality(a,"you"), bVar3 && ((((bVar3 = System_String.op_Equality(a_00,"suck"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"stink"), bVar3)) || (bVar3 = System_String.op_Equality(a_00,"stupid"), bVar3)) || (((bVar3 = System_String.op_Equality(a_00,"dumb"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"trash"), bVar3)) || (bVar3 = System_String.op_Equality(a_00,"ass"), bVar3)))))) || ((bVar3 = System_String.op_Equality(a,"youre"), bVar3 && (((bVar3 = System_String.op_Equality(a_00,"trash"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"stupid"), bVar3)) || (((bVar3 = System_String.op_Equality(a_00,"dumb"), bVar3 || (((bVar3 = System_String.op_Equality(a_00,"ass"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"terrible"), bVar3)) || (bVar3 = System_String.op_Equality(a_00,"dogwater"), bVar3)))) || (bVar3 = System_String.op_Equality(a_00,"horrible"), bVar3)))))))))) || (((bVar3 = System_String.op_Equality(a,"suck"), bVar3 && (((bVar3 = System_String.op_Equality(a_00,"my"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"a"), bVar3)) || (bVar3 = System_String.op_Equality(a_00,"it"), bVar3)))) || (((bVar3 = System_String.op_Equality(a,"eat"), bVar3 && ((bVar3 = System_String.op_Equality(a_00,"shit"), bVar3 || (bVar3 = System_String.op_Equality(a_00,"my"), bVar3)))) || (((bVar3 = System_String.op_Equality(a,"dog"), bVar3 && (bVar3 = System_String.op_Equality(a_00,"water"), bVar3)) || ((bVar3 = System_String.op_Equality(a,"dogwater"), bVar3 || (((bVar3 = System_String.op_Equality(a,"get"), bVar3 && (bVar3 = System_String.op_Equality(a_00,"good"), bVar3)) && (bVar3 = System_String.op_Equality(a_01,"loser"), bVar3)))))))))))) {
			return true;
		}
		if (a == "uninstall") {
			return true;
		}
		if (a == null) {
			return false;
		}
		if ("uninstall" == null) {
			return false;
		}
		if (a._stringLength == "uninstall"._stringLength) {
			lVar8 = (long)a._stringLength << 1;
			puVar1 = &a._firstChar;
			puVar2 = &"uninstall"._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar8,0);
				uVar5 = FUN_048f03c8(lVar8,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar8,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	private static VoiceModeration.Severity CheckCensoredTokens(string text)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		ushort uVar4;
		ushort uVar5;
		int iVar6;
		int iVar7;
		int index;
		int index_00;
		int iVar8;

		iVar6 = System_String.IndexOf(text,0x2a);
		if (iVar6 < 0) {
			iVar6 = 0;
		}
		else {
			iVar1 = text._stringLength;
			bVar2 = false;
			iVar7 = 0;
			iVar6 = 0;
		LAB_028c29c4:
			index_00 = iVar7;
			if (iVar7 < iVar1) {
				do {
					uVar4 = System_String.get_Chars(text,index_00);
					if (!bVar2) {
						if (*(int *)&char_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = System_Char.IsLetter(uVar4);
					if ((bVar3) || (uVar4 = System_String.get_Chars(text,index_00), uVar4 == 0x2a)) {
						if (index_00 < iVar1) {
							iVar8 = 0;
							index = index_00;
							goto LAB_028c2a50;
						}
						iVar8 = 0;
						iVar7 = index_00;
						goto LAB_028c2ac0;
					}
					index_00 = index_00 + 1;
				} while (iVar1 != index_00);
				iVar8 = 0;
				iVar7 = iVar1;
				index_00 = iVar1;
				goto LAB_028c2ac0;
			}
		}
		return iVar6;
		while( true ) {
			uVar4 = System_String.get_Chars(text,index);
			index = index + 1;
			if (uVar4 == 0x2a) {
				iVar8 = iVar8 + 1;
			}
			iVar7 = iVar1;
			if (iVar1 == index) break;
		LAB_028c2a50:
			uVar4 = System_String.get_Chars(text,index);
			bVar3 = System_Char.IsLetter(uVar4);
			if ((!bVar3) && (uVar4 = System_String.get_Chars(text,index), iVar7 = index, uVar4 != 0x2a)) break;
		}
		LAB_028c2ac0:
		if ((iVar8 < 2) || (iVar8 = iVar7 - index_00, iVar8 < 4)) goto LAB_028c29c4;
		uVar4 = System_String.get_Chars(text,index_00);
		uVar4 = System_Char.ToLowerInvariant(uVar4);
		uVar5 = System_String.get_Chars(text,index_00 + 1);
		uVar5 = System_Char.ToLowerInvariant(uVar5);
		if ((iVar8 - 8U < 0xfffffffd) || (uVar4 != 0x6e)) {
			bVar3 = uVar4 == 0x66;
			if ((iVar8 == 6) && (uVar4 == 0x66)) {
				if (uVar5 == 0x2a) {
					return 3;
				}
				if (uVar5 == 0x61) {
					return 3;
				}
				bVar3 = true;
				goto LAB_028c2bac;
			}
			if ((iVar8 != 6) || (uVar4 != 0x72)) goto LAB_028c2bac;
			if (uVar5 == 0x2a) {
				return 3;
			}
			if (uVar5 == 0x65) {
				return 3;
			}
		}
		else {
			if (uVar5 == 0x2a) {
				return 3;
			}
			if (uVar5 == 0x69) {
				return 3;
			}
		}
		bVar3 = false;
		LAB_028c2bac:
		if (uVar4 == 0x62) {
			bVar3 = true;
		}
		if ((uVar4 & 0xffef) == 99) {
			bVar3 = true;
		}
		if (uVar4 == 0x61) {
			bVar3 = true;
		}
		if (uVar4 == 100) {
			bVar3 = true;
		}
		if ((bool)(bVar3 & iVar6 == 0)) {
			iVar6 = 1;
		}
		goto LAB_028c29c4;
	}

	private static bool Harmless(List<string> words, int i)
	{
		bool bVar1;
		System_String_o *a;
		System_String_o *a_00;
		System_String_o *a_01;
		System_String_o *w;
		System_String_o *w_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar2;

		a =  System_Collections_Generic_List<__Canon>.get_Item(words,i,null);
		a_00 = "";
		if (0 < i) {
			a_00 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + -1,null);
		}
		iVar2 = words._size;
		a_01 = "";
		if (i + 1 < iVar2) {
			a_01 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 1,null);
			iVar2 = words._size;
		}
		w = "";
		if (i + 2 < iVar2) {
			w =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 2,null);
			iVar2 = words._size;
		}
		w_00 = "";
		if (i + 3 < iVar2) {
			w_00 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 3,null);
		}
		bVar1 = System_String.op_Equality(a,"coon");
		if (((!bVar1) && (bVar1 = System_String.op_Equality(a,"coons"), !bVar1)) || (bVar1 = System_String.op_Equality(a_00,"maine"), !bVar1)) {
			bVar1 = System_String.op_Equality(a,"chink");
			if (((bVar1) || (bVar1 = System_String.op_Equality(a,"chinks"), bVar1)) && (bVar1 = System_String.op_Equality(a_01,"in"), bVar1)) {
				method_00 = extraout_x1;
				if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_00;
				}
				bVar1 = SunsetCourt_VoiceModeration.IsArmor(w,method_00);
				if (bVar1) {
					return true;
				}
				bVar1 = SunsetCourt_VoiceModeration.IsArmor(w_00,method_01);
				if (bVar1) {
					return true;
				}
			}
			bVar1 = System_String.op_Equality(a,"spic");
			if (((!bVar1) || ((bVar1 = System_String.op_Equality(a_01,"span"), !bVar1 && (((bVar1 = System_String.op_Equality(a_01,"and"), !bVar1 && (bVar1 = System_String.op_Equality(a_01,"an"), !bVar1)) || (bVar1 = System_String.op_Equality(w,"span"), !bVar1)))))) && ((bVar1 = System_String.op_Equality(a,"cracker"), !bVar1 || (((((bVar1 = System_String.op_Equality(a_00,"graham"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"cheese"), !bVar1)) && (bVar1 = System_String.op_Equality(a_00,"saltine"), !bVar1)) && ((bVar1 = System_String.op_Equality(a_00,"animal"), !bVar1 && (bVar1 = System_String.op_Equality(a_00,"christmas"), !bVar1)))) && (bVar1 = System_String.op_Equality(a_01,"barrel"), !bVar1)))))) {
				return false;
			}
		}
		return true;
	}

	private static bool HarmlessDisrespect(List<string> words, int i)
	{
		bool bVar1;
		System_String_o *a;
		System_String_o *a_00;
		System_String_o *a_01;

		a =  System_Collections_Generic_List<__Canon>.get_Item(words,i,null);
		a_00 = "";
		if (0 < i) {
			a_00 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + -1,null);
		}
		a_01 = "";
		if (i + 1 < words._size) {
			a_01 =  System_Collections_Generic_List<__Canon>.get_Item(words,i + 1,null);
		}
		bVar1 = System_String.op_Equality(a,"garbage");
		if ((((bVar1) && (((bVar1 = System_String.op_Equality(a_01,"time"), bVar1 || (bVar1 = System_String.op_Equality(a_01,"can"), bVar1)) || (bVar1 = System_String.op_Equality(a_01,"truck"), bVar1)))) || ((bVar1 = System_String.op_Equality(a,"hoe"), bVar1 && ((bVar1 = System_String.op_Equality(a_00,"garden"), bVar1 || (bVar1 = System_String.op_Equality(a_01,"down"), bVar1)))))) || ((bVar1 = System_String.op_Equality(a,"prick"), bVar1 && (bVar1 = System_String.op_Equality(a_00,"pin"), bVar1)))) {
			bVar1 = true;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static bool IsArmor(string w)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.op_Equality(w,"armor");
		if (((bVar3) || (bVar3 = System_String.op_Equality(w,"armour"), bVar3)) || (bVar3 = System_String.op_Equality(w,"armors"), bVar3)) {
			return true;
		}
		if (w == "armours") {
			return true;
		}
		if (w != null) {
			if ("armours" == null) {
				return false;
			}
			if (w._stringLength != "armours"._stringLength) {
				return false;
			}
			lVar8 = (long)w._stringLength << 1;
			puVar1 = &w._firstChar;
			puVar2 = &"armours"._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar8,0);
				uVar5 = FUN_048f03c8(lVar8,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar8,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	private static bool Listed(HashSet<string> set, string w)
	{
		bool bVar1;
		ushort uVar2;
		System_String_o *item;

		bVar1 = System_String.IsNullOrEmpty(w);
		if (bVar1) goto LAB_028c3544;
		if (set == null) {
		LAB_028c35d8:
			ThrowNullReferenceException();
		}
		bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(set,w,  Method_System_Collections_Generic_HashSet<string>_Contains__);
		if (bVar1) {
		LAB_028c356c:
			bVar1 = true;
		}
		else {
			if (w == null) goto LAB_028c35d8;
			if ((4 < w._stringLength) && (uVar2 = System_String.get_Chars(w,w._stringLength + -1), uVar2 == 0x73))
			{
				item = System_String.Substring(w,0,w._stringLength + -1);
				bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(set,item,  Method_System_Collections_Generic_HashSet<string>_Contains__);
				if (bVar1) goto LAB_028c356c;
			}
		LAB_028c3544:
			bVar1 = false;
		}
		return bVar1;
	}

	private static string Squeeze(string w, int maxRun)
	{
		int iVar1;
		bool bVar2;
		ushort uVar3;
		ushort uVar4;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar5;
		int iVar6;
		int iVar7;

		bVar2 = System_String.IsNullOrEmpty(w);
		if (bVar2) {
			return w;
		}
		if (w != null) {
			iVar6 = w._stringLength;
			if (iVar6 <= maxRun) {
				return w;
			}
			this = func_0x02615454(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this,iVar6);
			if (0 < w._stringLength) {
				iVar7 = 0;
				iVar6 = 0;
				do {
					if (iVar6 == 0) {
						iVar1 = 1;
					}
					else {
						uVar3 = System_String.get_Chars(w,iVar6);
						uVar4 = System_String.get_Chars(w,iVar6 + -1);
						iVar1 = 1;
						if (uVar3 == uVar4) {
							iVar1 = iVar7 + 1;
						}
					}
					iVar7 = iVar1;
					if (iVar7 <= maxRun) {
						uVar3 = System_String.get_Chars(w,iVar6);
						if (this == null) goto LAB_028c3148;
						System_Text_StringBuilder.Append(this,uVar3);
					}
					iVar6 = iVar6 + 1;
				} while (iVar6 < w._stringLength);
			}
			if (this != null) {
				pSVar5 =  (*(code *)(this.klass.vtable)._2_GetHashCode.method) (this,(this.klass.vtable)._3_ToString.methodPtr);
				return pSVar5;
			}
		}
		LAB_028c3148:
		ThrowNullReferenceException();
	}

	private static bool IsNWord(string w, out bool hardR)
	{
		bool bVar1;
		ushort uVar2;
		ushort uVar3;
		System_String_o *a;
		int iVar4;
		int index;
		int index_00;

		*hardR = false;
		if (w != null) {
			if (w._stringLength - 4U < 7) {
				uVar2 = System_String.get_Chars(w,w._stringLength + -1);
				if ((uVar2 == 0x73) && (w = System_String.Substring(w,0,w._stringLength + -1), w == null)) goto LAB_028c3500;
				if (3 < w._stringLength) {
					uVar2 = System_String.get_Chars(w,0);
					if (uVar2 != 0x6e) {
						return false;
					}
					if ((1 < w._stringLength) && ((uVar2 = System_String.get_Chars(w,1), uVar2 == 0x69 || (uVar2 = System_String.get_Chars(w,1), uVar2 == 0x65)))) {
						index = 1;
						uVar2 = System_String.get_Chars(w,1);
						iVar4 = w._stringLength;
						if (1 < iVar4) {
							index = 1;
							do {
								uVar3 = System_String.get_Chars(w,index);
								iVar4 = w._stringLength;
								if (uVar3 != uVar2) break;
								index = index + 1;
							} while (index < iVar4);
						}
						if ((index < iVar4) && (((uVar2 = System_String.get_Chars(w,index), uVar2 == 0x67 || (uVar2 == 0x62)) && (index < w._stringLength)))) {
							iVar4 = 0;
							do {
								index_00 = index + iVar4;
								uVar3 = System_String.get_Chars(w,index_00);
								if (uVar3 != uVar2) break;
								iVar4 = iVar4 + 1;
								index_00 = index + iVar4;
							} while (index_00 < w._stringLength);
							if (1 < iVar4) {
								a = System_String.Substring(w,index_00);
								bVar1 = System_String.op_Equality(a,"a");
								if ((((bVar1) || (bVar1 = System_String.op_Equality(a,"ah"), bVar1)) || ((bVar1 = System_String.op_Equality(a,"e"), bVar1 || ((bVar1 = System_String.op_Equality(a,"u"), bVar1 || (bVar1 = System_String.op_Equality(a,"uh"), bVar1)))))) || (bVar1 = System_String.op_Equality(a,"o"), bVar1)) {
									return true;
								}
								bVar1 = System_String.op_Equality(a,"er");
								if ((((bVar1) || (bVar1 = System_String.op_Equality(a,"ur"), bVar1)) || (bVar1 = System_String.op_Equality(a,"ar"), bVar1)) || ((bVar1 = System_String.op_Equality(a,"r"), bVar1 || (bVar1 = System_String.op_Equality(a,"ers"), bVar1))))
								{
									*hardR = true;
									return true;
								}
							}
						}
					}
				}
			}
			return false;
		}
		LAB_028c3500:
		ThrowNullReferenceException();
	}

	private static List<string> Words(string text)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		ushort uVar4;
		int iVar5;
		int iVar6;
		System_Collections_Generic_List_T__o *this;
		System_Text_StringBuilder_o *pSVar7;
		System___Canon_o *pSVar8;
		System_Collections_Generic_List_string__o *words;
		System_String_o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar10;
		System_Object_array *pSVar11;
		System_String_array *pSVar12;

		this =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar7 = func_0x02615454(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar7);
		if (text != null) {
			if (text._stringLength < 1) {
				bVar2 = false;
			}
			else {
				bVar2 = false;
				iVar6 = 0;
				do {
					uVar4 = System_String.get_Chars(text,iVar6);
					if ((uVar4 != 0x27) && (uVar4 != 0x2019)) {
						pMVar10 = extraout_x1_00;
						if (!bVar2) {
							if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								pMVar10 = extraout_x1_01;
							}
							bVar2 = true;
						}
						uVar4 = SunsetCourt_VoiceModeration.Map(uVar4,pMVar10);
						if ((ushort)(uVar4 - 0x7b) < 0xffe6) {
							if (pSVar7 == null) goto LAB_028c2e94;
							iVar5 = System_Text_StringBuilder.get_Length(pSVar7);
							if (0 < iVar5) {
								pSVar8 =  (*(code *)(pSVar7.klass.vtable)._2_GetHashCode.method) (pSVar7,(pSVar7.klass.vtable)._3_ToString.methodPtr);
								pMVar10 = Method_System_Collections_Generic_List<string>_Add__;
								if (this == null) goto LAB_028c2e94;
								pSVar11 = this._items;
								this._version = this._version + 1;
								if (pSVar11 == null) goto LAB_028c2e94;
								uVar1 = this._size;
								if (uVar1 < (uint)pSVar11.Length) {
									this._size = uVar1 + 1;
									if ((uint)pSVar11.Length <= uVar1) goto LAB_028c3028;
									pSVar11[(int)uVar1] = pSVar8;
									func_0x02614f88();
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(this,pSVar8,*(MethodInfo_35D41F4 **)(*(long *)(pMVar10 + 0x38) + 0x58));
								}
								System_Text_StringBuilder.set_Length(pSVar7,0);
							}
						}
						else {
							if (pSVar7 == null) goto LAB_028c2e94;
							System_Text_StringBuilder.Append(pSVar7,uVar4);
						}
					}
					iVar6 = iVar6 + 1;
				} while (iVar6 < text._stringLength);
			}
			if (pSVar7 != null) {
				iVar6 = System_Text_StringBuilder.get_Length(pSVar7);
				if (iVar6 < 1) {
					if (this != null) {
		LAB_028c2ea8:
						iVar6 = this._size;
						words =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
						pMVar10 = Method_System_Collections_Generic_List<string>__ctor__;
						System_Collections_Generic_List<__Canon>.ctor(words,iVar6, Method_System_Collections_Generic_List<string>__ctor__);
						pSVar7 =  func_0x02615454(System_Text_StringBuilder_TypeInfo);
						System_Text_StringBuilder.ctor(pSVar7);
						if (0 < this._size) {
							iVar6 = 0;
							do {
								pMVar10 = 0x0;
								pSVar8 = System_Collections_Generic_List<__Canon>.get_Item(this,iVar6,null);
								if (pSVar8 == null) goto LAB_028c2e94;
								if (*(int *)&pSVar8.field_0x10 == 1) {
									pSVar9 =  System_Collections_Generic_List<__Canon>.get_Item(this,iVar6,null);
									if (pSVar7 == null) goto LAB_028c2e94;
									pMVar10 = 0x0;
									System_Text_StringBuilder.Append(pSVar7,pSVar9);
								}
								else {
									if (!bVar2) {
										if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar2 = true;
									}
									SunsetCourt_VoiceModeration.Flush(pSVar7,words,pMVar10);
									pMVar10 = 0x0;
									pSVar9 =  System_Collections_Generic_List<__Canon>.get_Item(this,iVar6,null);
									pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
									if (words == null) goto LAB_028c2e94;
									pSVar12 = words._items;
									words._version = words._version + 1;
									if (pSVar12 == null) goto LAB_028c2e94;
									uVar1 = words._size;
									if (uVar1 < (uint)pSVar12.Length) {
										words._size = uVar1 + 1;
										if ((uint)pSVar12.Length <= uVar1) goto LAB_028c3028;
										pSVar12[(int)uVar1] = pSVar9;
										func_0x02614f88();
									}
									else {
										pMVar10 = *(MethodInfo **)(*(long *)(pMVar3 + 0x38) + 0x58);
										System_Collections_Generic_List<__Canon>.AddWithResize(words, pSVar9,pMVar10);
									}
								}
								iVar6 = iVar6 + 1;
							} while (iVar6 < this._size);
						}
						if ((!bVar2) && (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						SunsetCourt_VoiceModeration.Flush(pSVar7,words,pMVar10);
						return words;
					}
				}
				else {
					pSVar8 =  (*(code *)(pSVar7.klass.vtable)._2_GetHashCode.method) (pSVar7,(pSVar7.klass.vtable)._3_ToString.methodPtr);
					pMVar10 = Method_System_Collections_Generic_List<string>_Add__;
					if (this != null) {
						pSVar11 = this._items;
						this._version = this._version + 1;
						if (pSVar11 != null) {
							uVar1 = this._size;
							if (uVar1 < (uint)pSVar11.Length) {
								this._size = uVar1 + 1;
								if ((uint)pSVar11.Length <= uVar1) {
		LAB_028c3028:
									ThrowIndexOutOfRangeException();
								}
								pSVar11[(int)uVar1] = pSVar8;
								func_0x02614f88();
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(this,pSVar8,*(MethodInfo_35D41F4 **)(*(long *)(pMVar10 + 0x38) + 0x58));
							}
							goto LAB_028c2ea8;
						}
					}
				}
			}
		}
		LAB_028c2e94:
		ThrowNullReferenceException();
	}

	private static void Flush(StringBuilder singles, List<string> words)
	{
		bool bVar1;
		long lVar2;
		System_Text_StringBuilder_o **ppSVar3;
		int iVar4;
		uint uVar5;
		MethodInfo *pMVar6;
		int iVar7;
		undefined4 uVar8;
		System_String_o *item;
		undefined8 uVar9;
		undefined8 uVar10;
		System_String_o **ppSVar11;
		undefined8 uVar12;
		int iVar13;
		uint uVar14;
		System_String_array *pSVar15;
		System_Char_array *pSVar16;
		System_Char_array **ppSVar17;
		System_Text_StringBuilder_o *pSVar18;

		if (singles == null) goto LAB_028c4f04;
		iVar7 = System_Text_StringBuilder.get_Length(singles);
		if (2 < iVar7) {
			item =  (*(code *)(singles.klass.vtable)._2_GetHashCode.method) (singles,(singles.klass.vtable)._3_ToString.methodPtr);
			pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
			if (words == null) {
		LAB_028c4f04:
				ThrowNullReferenceException();
			}
			pSVar15 = words._items;
			words._version = words._version + 1;
			if (pSVar15 == null) goto LAB_028c4f04;
			uVar14 = words._size;
			if (uVar14 < (uint)pSVar15.Length) {
				words._size = uVar14 + 1;
				pSVar15[(int)uVar14] = item;
				func_0x02614f88();
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(words,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
			}
		}
		if (singles.m_MaxCapacity < 0) {
			func_0x02614fe8(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar9 = func_0x02615454();
			uVar10 = func_0x02614fe8(&"value");
			uVar12 = func_0x02614fe8(&"capacity was less than the current size.");
			FUN_04876a5c(uVar9,uVar10,uVar12,0);
			uVar10 = func_0x02614fe8(&Method_System_Text_StringBuilder_set_Length__);
			FUN_02615078(uVar9,uVar10);
		}
		if (singles.m_ChunkPrevious == null) {
			singles.m_ChunkLength = 0;
			singles.m_ChunkOffset = 0;
			return;
		}
		iVar4 = singles.m_ChunkOffset;
		iVar7 = singles.m_ChunkLength + iVar4;
		iVar13 = -iVar7;
		pSVar18 = singles;
		if (iVar13 < 1) {
			do {
				iVar13 = pSVar18.m_ChunkOffset;
				if (iVar13 < 1) {
					if (pSVar18 != singles) {
						ppSVar17 = &singles.m_ChunkChars;
						if (*ppSVar17 == null) break;
						iVar13 = (int)(*ppSVar17).Length;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						uVar8 = FUN_048a8ca8((iVar7 * 6) / 5,iVar13,0);
						iVar7 = FUN_048a8df8(iVar4 + iVar13,uVar8,0);
						pSVar16 = pSVar18.m_ChunkChars;
						if (pSVar16 == null) break;
						iVar7 = iVar7 - pSVar18.m_ChunkOffset;
						if ((int)pSVar16.Length < iVar7) {
							pSVar16 = func_0x02614ff8(char___TypeInfo,iVar7);
							FUN_048c84ac(pSVar18.m_ChunkChars,0,pSVar16,0,pSVar18.m_ChunkLength,0);
							*ppSVar17 = pSVar16;
						}
						else {
							*ppSVar17 = pSVar16;
						}
						func_0x02614f88(ppSVar17,pSVar16);
						singles.m_ChunkPrevious = pSVar18.m_ChunkPrevious;
						func_0x02614f88(&singles.m_ChunkPrevious);
						iVar13 = pSVar18.m_ChunkOffset;
						singles.m_ChunkOffset = iVar13;
					}
					singles.m_ChunkLength = -iVar13;
					return;
				}
				ppSVar3 = &pSVar18.m_ChunkPrevious;
				pSVar18 = *ppSVar3;
			} while (*ppSVar3 != null);
			ThrowNullReferenceException();
		}
		if (-1 < iVar13) {
			if (iVar13 != 0) {
				uVar14 = singles.m_ChunkLength;
				iVar7 = singles.m_ChunkOffset + iVar13 + uVar14;
				if ((singles.m_MaxCapacity < iVar7) || (iVar7 < iVar13)) {
					func_0x02614fe8(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar9 = func_0x02615454();
					uVar10 = func_0x02614fe8(&"repeatCount");
					ppSVar11 = &"The length cannot be greater than the capacity.";
					goto LAB_04710014;
				}
				do {
					pSVar16 = singles.m_ChunkChars;
					while( true ) {
						uVar5 = (uint)pSVar16.Length;
						if ((int)uVar14 < (int)uVar5) break;
						singles.m_ChunkLength = uVar14;
						FUN_047101ac(singles,iVar13);
						pSVar16 = singles.m_ChunkChars;
						uVar14 = 0;
					}
					lVar2 = (long)(int)uVar14;
					uVar14 = uVar14 + 1;
					pSVar16[lVar2] = 0;
					bVar1 = 1 < iVar13;
					iVar13 = iVar13 + -1;
				} while (bVar1);
				singles.m_ChunkLength = uVar14;
			}
			return;
		}
		func_0x02614fe8(&System_ArgumentOutOfRangeException_TypeInfo);
		uVar9 = func_0x02615454();
		uVar10 = func_0x02614fe8(&"repeatCount");
		ppSVar11 = &"Count cannot be less than zero.";
		LAB_04710014:
		uVar12 = func_0x02614fe8(ppSVar11);
		FUN_04876a5c(uVar9,uVar10,uVar12,0);
		uVar10 = func_0x02614fe8(&Method_System_Text_StringBuilder_Append__);
		FUN_02615078(uVar9,uVar10);
	}

	private static char Map(char c)
	{
		ushort uVar1;

		if (*(int *)&char_TypeInfo.field_0xdc == 0) {
			func_0x02615088(char_TypeInfo);
		}
		uVar1 = System_Char.ToLowerInvariant(c);
		if (uVar1 < 0x25) {
			if (uVar1 != 0x21) {
				if (uVar1 == 0x24) {
					return 0x73;
				}
				return uVar1;
			}
		}
		else if (uVar1 < 0x37) {
			if (0x32 < uVar1) {
				if (uVar1 == 0x33) {
					return 0x65;
				}
				if (uVar1 == 0x34) {
					return 0x61;
				}
				if (uVar1 == 0x35) {
					return 0x73;
				}
				return uVar1;
			}
			if (uVar1 == 0x30) {
				return 0x6f;
			}
			if (uVar1 != 0x31) {
				return uVar1;
			}
		}
		else {
			if (uVar1 < 0x39) {
				if (uVar1 == 0x37) {
					return 0x74;
				}
				if (uVar1 == 0x38) {
					return 0x62;
				}
				return uVar1;
			}
			if (uVar1 == 0x39) {
				return 0x67;
			}
			if (uVar1 == 0x40) {
				return 0x61;
			}
			if (uVar1 != 0x7c) {
				return uVar1;
			}
		}
		return 0x69;
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(this, Method_System_Collections_Generic_HashSet<string>__ctor__);
		if (this != null) {
			System_Collections_Generic_HashSet<__Canon>.Add(this, "faggot", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "fagot", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "fag", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "fags", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "dyke", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "chink", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "spic", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "spick", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "kike", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "wetback", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "gook", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "beaner", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "raghead", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "towelhead", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "cameljockey", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "coon", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "darkie", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "darky", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "jigaboo", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "sambo", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "paki", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "tranny", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "trannie", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "shemale", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "retard", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "retarded", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "retards", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "spastic", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "cracker", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "honky", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "redskin", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "zipperhead", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "chinaman", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "wop", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "dago", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "guinea", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "kraut", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "kyke", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "heeb", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "negro", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "porchmonkey", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(this, "sandnigger", Method_System_Collections_Generic_HashSet<string>_Add__);
			SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets.interfaceType = this;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_VoiceModeration_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

