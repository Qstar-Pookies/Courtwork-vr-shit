// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class VoiceSpeakerHud.SpeakerSlot // TypeDefIndex: 2442
{
	// Fields
	public string key; // 0x10
	public string name; // 0x18
	public float level; // 0x20
	public float lastAt; // 0x24
	public bool isSelf; // 0x28
	public Vector3 pos; // 0x2C
	public bool hasPos; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private sealed class VoiceSpeakerHud.RowUI // TypeDefIndex: 2443
{
	// Fields
	public GameObject go; // 0x10
	public CanvasGroup group; // 0x18
	public Image border; // 0x20
	public Image bg; // 0x28
	public Image dot; // 0x30
	public Image[] bars; // 0x38
	public TextMeshProUGUI nameText; // 0x40
	public TextMeshProUGUI distText; // 0x48
	public Image arrow; // 0x50
	public int metres; // 0x58
	public float alpha; // 0x5C

	// Methods

	public void .ctor()
	{
		UnityEngine_UI_Image_array *pUVar1;

		pUVar1 = func_0x02614ff8(UnityEngine_UI_Image___TypeInfo,3);
		this.bars = pUVar1;
		func_0x02614f88();
		this.metres = -1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class VoiceSpeakerHud.<>c // TypeDefIndex: 2444
{
	// Fields
	public static readonly VoiceSpeakerHud.<>c <>9; // 0x0
	public static Comparison<VoiceSpeakerHud.SpeakerSlot> <>9__18_0; // 0x8

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal int <LateUpdate>b__18_0(VoiceSpeakerHud.SpeakerSlot a, VoiceSpeakerHud.SpeakerSlot b)
	{
		int iVar1;
		float fVar2;
		float fVar3;

		if (a.isSelf != b.isSelf) {
			iVar1 = 1;
			if (a.isSelf == false) {
				iVar1 = -1;
			}
			return iVar1;
		}
		fVar2 = a.lastAt;
		fVar3 = b.lastAt;
		if (fVar3 < fVar2) {
			return -1;
		}
		if (fVar3 <= fVar2) {
			if (fVar3 == fVar2) {
				return 0;
			}
			if (0x7f800000 < (uint)ABS(fVar3)) {
				return -(uint)((uint)ABS(fVar2) < 0x7f800001);
			}
		}
		return 1;
	}
}

// Namespace: SunsetCourt
public sealed class VoiceSpeakerHud : MonoBehaviour // TypeDefIndex: 2445
{
	// Fields
	private const int MaxRows = 4;
	private const float HoldSecs = 0.85;
	private const float TalkThreshold = 0.06;
	private static readonly Color TalkGreen; // 0x0
	private static readonly Color RowBg; // 0x10
	private static readonly Color RowBorder; // 0x20
	private static VoiceSpeakerHud I; // 0x30
	private Canvas canvas; // 0x20
	private readonly VoiceSpeakerHud.RowUI[] rows; // 0x28
	private readonly Dictionary<string, VoiceSpeakerHud.SpeakerSlot> active; // 0x30
	private readonly List<VoiceSpeakerHud.SpeakerSlot> sorted; // 0x38
	private readonly List<string> expired; // 0x40
	private bool anyVisible; // 0x48
	private static Sprite arrowSprite; // 0x38

	// Properties
	private static Sprite ArrowSprite { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_VoiceSpeakerHud_c *pSVar1;

		if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_VoiceSpeakerHud_TypeInfo;
		SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].interfaceType = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		SunsetCourt_VoiceSpeakerHud_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if ((!bVar2) && (bVar2 = SunsetCourt_GameServer.get_Active(), !bVar2)) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Application.get_isBatchMode();
			if (!bVar2) {
				target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(target,"VoiceSpeakerHud");
				UnityEngine_Object.DontDestroyOnLoad(target);
				if (target != null) {
					pIVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerHud>__);
					pSVar1 = SunsetCourt_VoiceSpeakerHud_TypeInfo;
					SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].interfaceType = pIVar3;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		SunsetCourt_VoiceSpeakerHud_c *pSVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar4;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		longlong lVar5;
		Il2CppClass *x;

		if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceSpeakerHud_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,this);
		pSVar1 = SunsetCourt_VoiceSpeakerHud_TypeInfo;
		if (bVar2) {
			SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].interfaceType = 0x0;
			func_0x02614f88(pSVar1.interfaceOffsets + 3,0);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.canvas,null);
		if (bVar2) {
			if (this.canvas != null) {
				pUVar3 = UnityEngine_Component.get_gameObject(this.canvas);
				uVar4 = 0;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					uVar4 = extraout_x1_02;
				}
				lVar5 = 0;
				if (pUVar3 != null) {
					lVar5 = pUVar3.m_CachedPtr;
				}
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pcRam00000000063b9db8 == (code *)0x0) {
					pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam00000000063b9db8)(0,lVar5);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void LateUpdate()
	{
		uint uVar1;
		SunsetCourt_VoiceSpeakerHud___c_c *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		System___Canon_o *pSVar9;
		TMPro_TextMeshProUGUI_o *pTVar10;
		System_String_o *pSVar11;
		UnityEngine_RectTransform_o *pUVar12;
		UnityEngine_GameObject_o *pUVar13;
		SunsetCourt_VoiceChat_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_VoiceSpeakerHud_SpeakerSlot__o *pSVar14;
		SunsetCourt_VoiceSpeakerHud_SpeakerSlot_array *pSVar15;
		SunsetCourt_VoiceSpeakerHud_RowUI_array *pSVar16;
		Il2CppRuntimeInterfaceOffsetPair *pIVar17;
		UnityEngine_Canvas_o *x_00;
		uint uVar18;
		System_Comparison_T__o *__this_01;
		SunsetCourt_VoiceSpeakerHud_RowUI_o *pSVar19;
		uint uVar20;
		Il2CppClass *pIVar21;
		long lVar22;
		byte bVar23;
		System___Canon_c *str0;
		UnityEngine_UI_Image_o *pUVar24;
		UnityEngine_UI_Image_array *pUVar25;
		float now;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		double dVar32;
		undefined1 auVar33 [8];
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		double dVar39;
		float fVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_Vector2_o value;
		undefined1 auStack_100 [8];
		void *pvStack_f8;
		char cStack_f0;
		undefined7 uStack_ef;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_e8;
		int iStack_e0;
		int iStack_dc;
		int iStack_d4;
		undefined1 auStack_d0 [8];
		void *pvStack_c8;
		System_Int32_array *pSStack_c0;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_b8;
		undefined8 uStack_b0;

		uStack_b0._0_4_ = 0;
		uStack_b0._4_4_ = 0;
		iStack_d4 = 0;
		pvStack_c8 = (void *)0x0;
		auStack_d0 = (undefined1  [8])0x0;
		pSStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NameTag_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(char *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType == '\0') {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
				method = extraout_x1_01;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
			}
			if ((*(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) != '\0') || (bVar4 = SunsetCourt_WaitingRoom.get_InHall(), bVar4)) goto LAB_028c677c;
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar21 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pIVar21,null);
			if (!bVar4) goto LAB_028c7394;
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar21 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar21 == null) goto LAB_028c73a0;
			bVar4 = SunsetCourt_NetSession.get_IsOnline(pIVar21);
			if (bVar4) {
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar4 = UnityEngine_Object.op_Inequality( SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType, 0x0);
				if (!bVar4) goto LAB_028c7394;
				__this_00 = func_0x028d6a70(0);
				if (__this_00 == null) goto LAB_028c73a0;
				bVar5 = SunsetCourt_VoiceChat.get_InVoice(__this_00);
				bVar4 = false;
			}
			else {
		LAB_028c7394:
				bVar4 = false;
				bVar5 = false;
			}
		}
		else {
		LAB_028c677c:
			bVar5 = false;
			bVar4 = true;
		}
		now = UnityEngine_Time.get_unscaledTime();
		fVar26 = UnityEngine_Time.get_unscaledDeltaTime();
		if (bVar5 == false) {
			if (this.active == null) goto LAB_028c73a0;
			System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.active, 0x0);
		}
		else {
			SunsetCourt_VoiceSpeakerHud.CollectSpeakers(this,now,method_00);
		}
		if (this.active != null) {
			iVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.active, 0x0);
			if ((iVar6 == 0) && (this.anyVisible == false)) {
				return;
			}
			x_00 = this.canvas;
			if ((bVar4) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar4) {
				SunsetCourt_VoiceSpeakerHud.Build(this,method_01);
			}
			x = SunsetCourt_HeadCam.Get();
			bVar4 = UnityEngine_Object.op_Equality(x,null);
			if (bVar4) {
				return;
			}
			if (((this.canvas != null) && (pUVar7 = UnityEngine_Component.get_transform(this.canvas), pUVar7 != null)) && (pUVar7 = UnityEngine_Transform.get_parent(pUVar7), x != null)) {
				pUVar8 = UnityEngine_Component.get_transform(x);
				bVar4 = UnityEngine_Object.op_Inequality(pUVar7,pUVar8);
				if (bVar4) {
					if (this.canvas == null) goto LAB_028c73a0;
					pUVar7 = UnityEngine_Component.get_transform(this.canvas);
					pUVar8 = UnityEngine_Component.get_transform(x);
					if (pUVar7 == null) goto LAB_028c73a0;
					UnityEngine_Transform.SetParent(pUVar7,pUVar8,false);
					if ((this.canvas == null) || (pUVar7 = UnityEngine_Component.get_transform(this.canvas), pUVar7 == null)) goto LAB_028c73a0;
					UVar41.z = 1.18;
					UVar41.x = -0.37;
					UVar41.y = 0.21;
					UnityEngine_Transform.set_localPosition(pUVar7,UVar41);
					if (this.canvas == null) goto LAB_028c73a0;
					pUVar7 = UnityEngine_Component.get_transform(this.canvas);
					pvStack_f8 = (void *)((ulong)pvStack_f8 & 0xffffffff00000000);
					auStack_100 = (undefined1  [8])0xbe7a35ddbd8efa35;
					UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_100);
					if (pUVar7 == null) goto LAB_028c73a0;
					UnityEngine_Transform.set_localRotation(pUVar7,UVar42);
				}
				pSVar14 = this.sorted;
				if (pSVar14 != null) {
					iVar6 = pSVar14._size;
					pSVar14._size = 0;
					pSVar14._version = pSVar14._version + 1;
					if (0 < iVar6) {
						System_Array.Clear(pSVar14._items,0,iVar6);
					}
					if (this.active != null) {
						System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_100,this.active, 0x0);
						pvStack_c8 = pvStack_f8;
						pSStack_c0 = CONCAT71(uStack_ef,cStack_f0);
						pvStack_f8 = (void *)0x0;
						auStack_d0 = auStack_100;
						pSStack_b8 = pSStack_e8;
						uStack_b0._0_4_ = iStack_e0;
						uStack_b0._4_4_ = iStack_dc;
						cStack_f0 = '\0';
						auStack_100 = (undefined1  [8])auStack_d0;
						while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext(auStack_d0,null), pMVar3 = Method_System_Collections_Generic_List<VoiceSpeakerHud_SpeakerSlot>_Add__, bVar4) {
							pSVar14 = this.sorted;
							if (pSVar14 == null) {
		LAB_028c73a8:
								ThrowNullReferenceException();
							}
							pSVar15 = pSVar14._items;
							pSVar14._version = pSVar14._version + 1;
							if (pSVar15 == null) goto LAB_028c73a8;
							uVar18 = pSVar14._size;
							if (uVar18 < (uint)pSVar15.Length) {
								pSVar14._size = uVar18 + 1;
								pSVar15[(int)uVar18] = pSStack_b8;
								func_0x02614f88();
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar14, pSStack_b8, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
							}
						}
						System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_100,null);
						if (cStack_f0 != '\0') {
							FUN_0264fc44();
						}
						pSVar14 = this.sorted;
						if (*(int *)&SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						__this_01 = *(System_Comparison_T__o **) &SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets.offset;
						if (__this_01 == null) {
							pIVar21 = SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets.interfaceType;
							__this_01 =  func_0x02615454(System_Comparison<VoiceSpeakerHud_SpeakerSlot>_TypeInfo);
							System_Comparison<__Canon>.ctor(__this_01,pIVar21, (longlong)Method_SunsetCourt_VoiceSpeakerHud_<>c_<LateUpdate>b__18_0__, 0x0);
							pSVar2 = SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo;
							*(System_Comparison_T__o **) &SunsetCourt_VoiceSpeakerHud_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
							func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_01);
						}
						if (pSVar14 != null) {
							System_Collections_Generic_List<__Canon>.Sort(pSVar14,__this_01,  Method_System_Collections_Generic_List<VoiceSpeakerHud_SpeakerSlot>_Sort__);
							uVar18 = 0;
							bVar4 = false;
							this.anyVisible = false;
							do {
								pSVar16 = this.rows;
								if (pSVar16 == null) goto LAB_028c73a0;
								if ((uint)pSVar16.Length <= uVar18) {
		LAB_028c73a4:
									ThrowIndexOutOfRangeException();
								}
								if ((this.sorted == null) || (pSVar19 = pSVar16[uVar18], pSVar19 == null)) goto LAB_028c73a0;
								iVar6 = this.sorted._size;
								fVar34 = 1.0;
								if (iVar6 <= (int)uVar18) {
									fVar34 = 0.0;
								}
								fVar35 = pSVar19.alpha;
								fVar27 = 11.0;
								if (iVar6 <= (int)uVar18) {
									fVar27 = 4.5;
								}
								fVar37 = -(fVar26 * fVar27);
								if (0.0 <= fVar34 - fVar35) {
									fVar37 = fVar26 * fVar27;
								}
								fVar37 = fVar35 + fVar37;
								if (ABS(fVar34 - fVar35) <= fVar26 * fVar27) {
									fVar37 = fVar34;
								}
								pSVar19.alpha = fVar37;
								if (pSVar19.go == null) goto LAB_028c73a0;
								bVar5 = UnityEngine_GameObject.get_activeSelf(pSVar19.go);
								if (0.005 < fVar37 != bVar5) {
									if (pSVar19.go == null) goto LAB_028c73a0;
									UnityEngine_GameObject.SetActive(pSVar19.go,0.005 < fVar37);
								}
								if (0.005 < fVar37) {
									this.anyVisible = true;
									if (pSVar19.group == null) goto LAB_028c73a0;
									UnityEngine_CanvasGroup.set_alpha(pSVar19.group,pSVar19.alpha);
									if ((int)uVar18 < iVar6) {
										if ((this.sorted == null) || (pSVar9 = System_Collections_Generic_List<__Canon>.get_Item(this.sorted, uVar18,null), pSVar9 == null)) goto LAB_028c73a0;
										str0 = pSVar9[1].klass;
										if (pSVar9[1].field_0x10 != '\0') {
											str0 =  System_String.Concat(str0,"  (YOU)");
										}
										pTVar10 = pSVar19.nameText;
										if (pTVar10 == null) goto LAB_028c73a0;
										pSVar11 =  (*(code *)(pTVar10.klass.vtable)._62_RecalculateMasking.method) (pTVar10,(pTVar10.klass.vtable)._63_get_text.methodPtr);
										bVar5 = System_String.op_Inequality(pSVar11,str0);
										if (bVar5) {
											pTVar10 = pSVar19.nameText;
											if (pTVar10 == null) goto LAB_028c73a0;
											(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,str0,(pTVar10.klass.vtable)._64_set_text.methodPtr);
										}
										fVar27 = *(float *)&pSVar9[1].monitor * 1.5;
										fVar34 = 0.0;
										if ((0.0 <= fVar27) && (fVar34 = fVar27, 1.0 < fVar27)) {
											fVar34 = 1.0;
										}
										fVar27 = (float)func_0x05c33a30(now * 11.0 + (float)(int)uVar18);
										pUVar24 = pSVar19.border;
										if (!bVar4) {
											if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar4 = true;
										}
										if (pUVar24 == null) goto LAB_028c73a0;
										pIVar17 = SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets;
										(*(code *)(pUVar24.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar17[2].interfaceType, *(undefined4 *)((long)&pIVar17[2].interfaceType + 4),pIVar17[2].offset, (fVar27 * 0.22 + 0.78) * *(float *)&pIVar17[2].field_0xc,pUVar24, (pUVar24.klass.vtable)._23_set_color.methodPtr);
										if (*(char *)&pSVar9[2].monitor == '\0') {
											bVar23 = 0;
										}
										else {
											bVar23 = pSVar9[1].field_0x10 ^ 1;
										}
										if (pSVar19.arrow == null) goto LAB_028c73a0;
										bVar5 = UnityEngine_Behaviour.get_enabled(pSVar19.arrow);
										if ((bVar23 != 0) != bVar5) {
											if (pSVar19.arrow == null) goto LAB_028c73a0;
											UnityEngine_Behaviour.set_enabled(pSVar19.arrow,bVar23 != 0);
											if (pSVar19.distText == null) goto LAB_028c73a0;
											UnityEngine_Behaviour.set_enabled(pSVar19.distText,bVar23 != 0);
										}
										if (bVar23 != 0) {
											fVar27 = *(float *)&pSVar9[1].field_0x14;
											fVar35 = *(float *)((long)&pSVar9[2].klass + 4);
											pUVar7 = UnityEngine_Component.get_transform(x);
											if (pUVar7 == null) goto LAB_028c73a0;
											UVar41 = UnityEngine_Transform.get_position(pUVar7);
											pUVar7 = UnityEngine_Component.get_transform(x);
											if (pUVar7 == null) goto LAB_028c73a0;
											fVar27 = fVar27 - UVar41.x;
											fVar35 = fVar35 - UVar41.z;
											UVar41 = UnityEngine_Transform.get_forward(pUVar7);
											fVar38 = UVar41.z;
											fVar28 = UVar41.x;
											fVar29 = fVar27 * fVar27 + fVar35 * fVar35;
											fVar37 = 0.0;
											if ((0.0001 < fVar29) && (fVar40 = fVar28 * fVar28 + fVar38 * fVar38, 0.0001 < fVar40)) {
												pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
												fVar36 = (float)pIVar17[1].offset;
												fVar30 = *(float *)&pIVar17[1].field_0xc;
												fVar31 = *(float *)&pIVar17[2].interfaceType;
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												fVar37 = SQRT(fVar29 * fVar40);
												fVar40 = 0.0;
												if (1e-15 <= fVar37) {
													fVar37 = (fVar35 * fVar38 + fVar27 * fVar28 + 0.0) / fVar37;
													fVar40 = -1.0;
													if ((-1.0 <= fVar37) && (fVar40 = fVar37, 1.0 < fVar37)) {
														fVar40 = 1.0;
													}
													dVar32 = (double)FUN_05c33ae0((double)fVar40);
													fVar40 = (float)dVar32 * 57.29578;
												}
												fVar37 = -fVar40;
												if (0.0 <= (fVar28 * 0.0 - fVar27 * 0.0) * fVar31 + (fVar35 * 0.0 - fVar38 * 0.0) * fVar36 + (fVar27 * fVar38 - fVar35 * fVar28) * fVar30) {
													fVar37 = fVar40;
												}
											}
											if (pSVar19.arrow == null) goto LAB_028c73a0;
											pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(pSVar19.arrow);
											auStack_100 = (undefined1  [8])0x0;
											pvStack_f8 = (void *)CONCAT44(pvStack_f8._4_4_,fVar37 * -0.017453292);
											UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_100);
											if (pUVar12 == null) goto LAB_028c73a0;
											UnityEngine_Transform.set_localRotation(pUVar12,UVar42);
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											dVar39 = (double)SQRT(fVar29);
											dVar32 = (double)func_0x05c33aa0(dVar39,auStack_100);
											if (0.0 <= SQRT(fVar29)) {
												if (dVar32 == 0.5) {
													dVar32 = 1.0;
													goto LAB_028c7084;
												}
												auVar33 = (undefined1  [8])(long)(dVar39 + 0.5);
											}
											else if (dVar32 == -0.5) {
												dVar32 = -1.0;
		LAB_028c7084:
												auVar33 = auStack_100;
												if (((long)(double)auStack_100 & 1U) != 0) {
													auVar33 = (undefined1  [8])((double)auStack_100 + dVar32);
												}
											}
											else {
												auVar33 = (undefined1  [8])(long)(dVar39 + -0.5);
											}
											iStack_d4 = (int)(double)auVar33;
											if (iStack_d4 != pSVar19.metres) {
												pTVar10 = pSVar19.distText;
												pSVar19.metres = iStack_d4;
												pSVar11 = System_Int32.ToString((int)&iStack_d4);
												pSVar11 = System_String.Concat(pSVar11,"m");
												if (pTVar10 == null) goto LAB_028c73a0;
												(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar11,(pTVar10.klass.vtable)._64_set_text.methodPtr);
											}
										}
										pUVar25 = pSVar19.bars;
										if (pUVar25 == null) goto LAB_028c73a0;
										lVar22 = 0;
										fVar27 = 0.35;
										if (0.35 <= fVar34) {
											fVar27 = fVar34;
										}
										while( true ) {
											uVar1 = (uint)pUVar25.Length;
											uVar20 = (uint)lVar22;
											if ((int)uVar1 <= (int)uVar20) break;
											fVar34 = 1.0;
											if (uVar20 != 1) {
												fVar34 = 0.72;
											}
											fVar35 = (float)func_0x05c33a30(now * 14.0 + (float)(int)uVar20 * 1.9 + (float)(int)uVar18);
											if (uVar1 <= uVar20) goto LAB_028c73a4;
											if ((pUVar25[lVar22] == null) || (pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(pUVar25[lVar22]), pUVar12 == null)) goto LAB_028c73a0;
											value.y = fVar27 * 26.0 * fVar34 * (fVar35 * 0.35 + 0.65) + 10.0;
											value.x = 6.0;
											UnityEngine_RectTransform.set_sizeDelta(pUVar12,value);
											pUVar25 = pSVar19.bars;
											lVar22 = lVar22 + 1;
											if (pUVar25 == null) goto LAB_028c73a0;
										}
									}
								}
								uVar18 = uVar18 + 1;
							} while (uVar18 != 4);
							if ((this.canvas != null) && (pUVar13 = UnityEngine_Component.get_gameObject(this.canvas), pUVar13 != null)) {
								bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar13);
								if (this.anyVisible != bVar4) {
									if ((this.canvas == null) || (pUVar13 = UnityEngine_Component.get_gameObject(this.canvas), pUVar13 == null)) goto LAB_028c73a0;
									UnityEngine_GameObject.SetActive(pUVar13,this.anyVisible);
								}
								return;
							}
						}
					}
				}
			}
		}
		LAB_028c73a0:
		ThrowNullReferenceException();
	}

	private void CollectSpeakers(float now)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSVar6;
		bool bVar7;
		bool bVar8;
		SunsetCourt_NetPlayer_o *__this_00;
		Il2CppClass *__this_01;
		System_Collections_Generic_Dictionary_TKey__TValue__o *key;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSVar9;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__c *pSVar10;
		System___Canon_o *pSVar11;
		System_String_o *pSVar12;
		System___Canon_c *pSVar13;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_string__o *pSVar14;
		System_String_array *pSVar15;
		int iVar16;
		Il2CppClass *pIVar17;
		System_Collections_Generic_Dictionary_string__VoiceSpeakerHud_SpeakerSlot__o *pSVar18;
		int index;
		ulonglong clientId;
		UnityEngine_Vector3_o UVar19;
		undefined1 auStack_d8 [8];
		void *pvStack_d0;
		char cStack_c8;
		undefined7 uStack_c7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_c0;
		int iStack_b8;
		int iStack_b4;
		undefined1 auStack_b0 [8];
		void *pvStack_a8;
		System_Int32_array *pSStack_a0;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_98;
		undefined8 uStack_90;
		System___Canon_o *pSStack_88;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSStack_80;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_78;

		pSStack_80 = 0x0;
		pSStack_78 = 0x0;
		uStack_90._0_4_ = 0;
		uStack_90._4_4_ = 0;
		pSStack_88 = 0x0;
		pvStack_a8 = (void *)0x0;
		auStack_b0 = (undefined1  [8])0x0;
		pSStack_98 = 0x0;
		pSStack_a0 = 0x0;
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetPlayer_TypeInfo,method);
		}
		pIVar17 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar17 == null) goto LAB_028c7cc0;
		iVar16 = *(int *)&pIVar17.namespaze;
		if (iVar16 < 1) {
			bVar8 = false;
		}
		else {
			bVar2 = false;
			bVar8 = false;
			index = 0;
			bVar4 = false;
			bVar3 = false;
			do {
				__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar17,index, 0x0);
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar7 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar7) {
					if (__this_00 == null) goto LAB_028c7cc0;
					if ((*(char *)((long)&(__this_00._NPic)._data._data508 + 2) == '\0') && (*(char *)&__this_00.shownAt == '\0')) {
						bVar7 = SunsetCourt_NetPlayer.get_StaffInvisible(__this_00);
						if (bVar7) {
							if (!bVar3) {
								if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = true;
							}
							bVar7 = SunsetCourt_StaffMods.get_ViewerIsStaff();
							if (!bVar7) goto LAB_028c7600;
						}
						if (!bVar8) {
							if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar8 = true;
						}
						if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar7 = UnityEngine_Object.op_Inequality( SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType, 0x0);
						if (bVar7) {
							if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							__this_01 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
							if (__this_01 == null) goto LAB_028c7cc0;
							bVar7 = SunsetCourt_VoiceChat.IsMuted(__this_01,__this_00);
							if (bVar7) goto LAB_028c7600;
						}
						clientId._0_4_ = (__this_00._NPic)._data._data509;
						clientId._4_4_ = (__this_00._NPic)._data._data510;
						if (!bVar4) {
							if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						bVar7 = SunsetCourt_ServerLink.IsMuted(clientId);
						if (((!bVar7) && (bVar7 = SunsetCourt_Social.Blocks(__this_00), !bVar7)) && (0.06 < (float)(__this_00.authSeen)._data._data58)) {
							pSVar12 = SunsetCourt_NetPlayer.get_AuthId(__this_00);
							bVar7 = System_String.IsNullOrEmpty(pSVar12);
							if (bVar7) {
								pSStack_80 = *(System_Collections_Generic_IEqualityComparer_TKey__o **) &(__this_00._NPic)._data._data509;
								pSVar12 = System_UInt64.ToString((ulonglong)&pSStack_80);
								key =  System_String.Concat("c",pSVar12);
							}
							else {
								key =  SunsetCourt_NetPlayer.get_AuthId(__this_00);
							}
							if (this.active == null) goto LAB_028c7cc0;
							bVar7 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.active,key, (System___Canon_o **)&pSStack_78,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_TryGetValue__);
							if (!bVar7) {
								pSVar18 = this.active;
								pSVar9 =  func_0x02615454(SunsetCourt_VoiceSpeakerHud_SpeakerSlot_TypeInfo);
								System_Object.ctor(pSVar9);
								if (pSVar9 ==  0x0) goto LAB_028c7cc0;
								pSVar9._dictionary = key;
								func_0x02614f88(&pSVar9._dictionary,key);
								pSStack_78 = pSVar9;
								if (pSVar18 ==  0x0) goto LAB_028c7cc0;
								System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar18, key,pSVar9,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_set_Item__);
							}
							pSVar9 = pSStack_78;
							pSVar12 = SunsetCourt_NetPlayer.get_DisplayName(__this_00);
							bVar7 = System_String.IsNullOrEmpty(pSVar12);
							pSVar10 =  "PLAYER";
							if (!bVar7) {
								pSVar10 =  SunsetCourt_NetPlayer.get_DisplayName(__this_00);
							}
							if (pSVar9 == null) goto LAB_028c7cc0;
							pSVar9 = pSVar9 + 1;
							pSVar9.klass = pSVar10;
							func_0x02614f88(pSVar9);
							pSVar9 = pSStack_78;
							if (pSStack_78 == null) goto LAB_028c7cc0;
							*(uint *)&pSStack_78[1].monitor = (__this_00.authSeen)._data._data58;
							*(float *)((long)&pSStack_78[1].monitor + 4) = now;
							bVar7 = UnityEngine_Object.op_Inequality(__this_00.ownAvatar, 0x0);
							pSVar6 = pSStack_78;
							*(bool *)&pSVar9[2].monitor = bVar7;
							if (pSStack_78 == null) goto LAB_028c7cc0;
							if (*(char *)&pSStack_78[2].monitor != '\0') {
								if (__this_00.ownAvatar == null) goto LAB_028c7cc0;
								UVar19 = UnityEngine_Transform.get_position(__this_00.ownAvatar);
								*(float *)((long)&pSVar6[1]._dictionary + 4) = UVar19.x;
								*(float *)&pSVar6[2].klass = UVar19.y;
								*(float *)((long)&pSVar6[2].klass + 4) = UVar19.z;
								if (pSStack_78 == null) goto LAB_028c7cc0;
							}
							*(undefined1 *)&pSStack_78[1]._dictionary = 0;
						}
					}
				}
		LAB_028c7600:
				index = index + 1;
			} while (index < *(int *)&pIVar17.namespaze);
		}
		if ((!bVar8) && (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar17 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
		if ((iVar16 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pIVar17,null);
		if (bVar8) {
			if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar17 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar17 == null) goto LAB_028c7cc0;
			if ((pIVar17.this_arg).field_0xc != '\0') {
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar17 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
				if (pIVar17 == null) goto LAB_028c7cc0;
				if (0.06 < (float)(pIVar17.this_arg).bits) {
					if (this.active == null) goto LAB_028c7cc0;
					bVar8 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.active, "__self__",&pSStack_88,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_TryGetValue__);
					if (!bVar8) {
						pSVar18 = this.active;
						pSVar11 =  func_0x02615454(SunsetCourt_VoiceSpeakerHud_SpeakerSlot_TypeInfo);
						System_Object.ctor(pSVar11);
						if (pSVar11 == null) goto LAB_028c7cc0;
						*(System_String_o **)&pSVar11.field_0x10 = "__self__";
						func_0x02614f88();
						pSVar11[1].field_0x10 = 1;
						pSStack_88 = pSVar11;
						if (pSVar18 == null) goto LAB_028c7cc0;
						System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar18, "__self__",pSVar11,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_set_Item__);
					}
					pSVar11 = pSStack_88;
					if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar12 = SunsetCourt_PlayerProfile.get_Name();
					bVar8 = System_String.IsNullOrEmpty(pSVar12);
					pSVar13 = "YOU";
					if (!bVar8) {
						pSVar13 = SunsetCourt_PlayerProfile.get_Name();
					}
					if (pSVar11 == null) goto LAB_028c7cc0;
					pSVar11 = pSVar11 + 1;
					pSVar11.klass = pSVar13;
					func_0x02614f88(pSVar11);
					pSVar11 = pSStack_88;
					if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar17 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
					if (((pIVar17 == null) || (pSVar11 == null)) || (*(uint *)&pSVar11[1].monitor = (pIVar17.this_arg).bits, pSStack_88 == null)) goto LAB_028c7cc0;
					*(float *)((long)&pSStack_88[1].monitor + 4) = now;
				}
			}
		}
		pSVar14 = this.expired;
		if (pSVar14 != null) {
			iVar16 = pSVar14._size;
			pSVar14._size = 0;
			pSVar14._version = pSVar14._version + 1;
			if (0 < iVar16) {
				System_Array.Clear(pSVar14._items,0,iVar16);
			}
			if (this.active != null) {
				System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_d8, this.active, 0x0);
				pvStack_a8 = pvStack_d0;
				pSStack_a0 = CONCAT71(uStack_c7,cStack_c8);
				pvStack_d0 = (void *)0x0;
				uStack_90._0_4_ = iStack_b8;
				uStack_90._4_4_ = iStack_b4;
				auStack_b0 = auStack_d8;
				pSStack_98 = pSStack_c0;
				cStack_c8 = '\0';
				auStack_d8 = (undefined1  [8])auStack_b0;
		LAB_028c7bc4:
				bVar8 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_b0,null);
				pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				if (bVar8) {
					if (0.85 < now - (float)pSStack_98[0].next) {
						pSVar14 = this.expired;
						if (pSVar14 != null) {
							pSVar15 = pSVar14._items;
							pSVar14._version = pSVar14._version + 1;
							if (pSVar15 != null) {
								uVar1 = pSVar14._size;
								if (uVar1 < (uint)pSVar15.Length) {
									pSVar14._size = uVar1 + 1;
									pSVar15[(int)uVar1] = pSStack_a0;
									func_0x02614f88();
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar14, pSStack_a0, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
								}
								goto LAB_028c7bc4;
							}
						}
						ThrowNullReferenceException();
					}
					goto LAB_028c7bc4;
				}
				System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_d8, 0x0);
				if (cStack_c8 != '\0') {
					FUN_0264fc44();
				}
				pSVar14 = this.expired;
				if (pSVar14 != null) {
					iVar16 = 0;
					do {
						if (pSVar14._size <= iVar16) {
							return;
						}
						pSVar18 = this.active;
						pSVar11 = System_Collections_Generic_List<__Canon>.get_Item(pSVar14,iVar16, 0x0);
						if (pSVar18 == null) break;
						System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pSVar18,pSVar11,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_Remove__);
						pSVar14 = this.expired;
						iVar16 = iVar16 + 1;
					} while (pSVar14 != null);
				}
			}
		}
		LAB_028c7cc0:
		ThrowNullReferenceException();
	}

	private static Material OverlayMat(int queue)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *this;

		x = UnityEngine_Shader.Find("UI/Default");
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		this = 0x0;
		if (!bVar1) {
			this = func_0x02615454(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(this,x);
			UnityEngine_Material.set_renderQueue(this,queue);
			UnityEngine_Material.SetInt(this,"unity_GUIZTestMode",8);
		}
		return this;
	}

	private static Sprite get_ArrowSprite()
	{
		SunsetCourt_VoiceSpeakerHud_c *pSVar1;
		bool bVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		UnityEngine_Sprite_o *pUVar3;
		long lVar4;
		long lVar5;
		UnityEngine_Color32_o *pUVar6;
		long lVar7;
		UnityEngine_Object_o *x;
		float fVar8;
		float fVar9;
		float fVar10;

		if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(this,0x40,0x40,4,false);
			if (this == null) {
		LAB_028c8ffc:
				ThrowNullReferenceException();
			}
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x1000);
			lVar4 = 0;
			lVar5 = 0;
			pUVar6 = colors.m_Items;
			do {
				lVar7 = 0;
				fVar8 = ((float)(int)lVar5 + 0.5) * 0.015625;
				do {
					fVar9 = ABS(((float)(int)lVar7 + 0.5) * 0.015625 + -0.5);
					fVar10 = ((0.96 - fVar8) * 0.5 - fVar9) * 64.0;
					fVar9 = (fVar8 - (fVar9 * -0.62 + 0.34)) * 64.0;
					if (fVar9 <= fVar10) {
						fVar10 = fVar9;
					}
					fVar10 = fVar10 + 0.5;
					fVar9 = 0.0;
					if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
						fVar9 = 1.0;
					}
					if (colors == null) goto LAB_028c8ffc;
					(&pUVar6.rgba)[lVar7] = (int)(fVar9 * 255.0) << 0x18 | 0xffffff;
					lVar7 = lVar7 + 1;
				} while (lVar7 != 0x40);
				lVar5 = lVar5 + 1;
				lVar4 = lVar4 + 0x40;
				pUVar6 = pUVar6 + 0x20;
			} while (lVar5 != 0x40);
			UnityEngine_Texture2D.SetPixels32(this,colors);
			UnityEngine_Texture2D.Apply(this,false,true);
			pUVar3 = UnityEngine_Sprite.Create(this, (UnityEngine_Rect_o)(ZEXT816(0x4280000042800000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0);
			pSVar1 = SunsetCourt_VoiceSpeakerHud_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[3].offset,pUVar3);
		}
		return *(UnityEngine_Sprite_o **)&SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets[3].offset;
	}

	private void Build()
	{
		UnityEngine_Vector2_o value;
		bool bVar1;
		System_RuntimeTypeHandle_o handle;
		uint uVar2;
		bool bVar3;
		System_Type_array *pSVar4;
		System_Type_o *pSVar5;
		long lVar6;
		UnityEngine_Object_o *target;
		UnityEngine_Canvas_o *pUVar7;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_Material_o *x;
		UnityEngine_Material_o *x_00;
		UnityEngine_Material_o *x_01;
		System_String_o *pSVar8;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_RectTransform_o *pUVar10;
		UnityEngine_CanvasGroup_o *__this_02;
		UnityEngine_UI_Image_o *pUVar11;
		UnityEngine_RectTransform_o *pUVar12;
		UnityEngine_UI_Image_o *__this_03;
		UnityEngine_Sprite_o *pUVar13;
		UnityEngine_UI_Image_o *__this_04;
		SunsetCourt_VoiceSpeakerHud_RowUI_o *__this_05;
		TMPro_TextMeshProUGUI_o *pTVar14;
		UnityEngine_Material_o *pUVar15;
		MethodInfo *pMVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_UI_Image_array *pUVar17;
		SunsetCourt_VoiceSpeakerHud_RowUI_array *pSVar18;
		UnityEngine_Canvas_o **ppUVar19;
		long lVar20;
		undefined8 uVar21;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector2_o value_01;
		UnityEngine_Color_o UVar22;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		undefined1 auVar23 [16];
		uint uStack_a8;
		uint uStack_a4;

		uStack_a4 = 0;
		uStack_a8 = 0;
		pSVar4 = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar5 = System_Type.GetTypeFromHandle(handle);
		if (pSVar4 != null) {
			if ((pSVar5 != null) && (lVar6 = func_0x0261508c(pSVar5,((pSVar4.obj).klass).element_class), lVar6 == 0)) {
		LAB_028c8c48:
				uVar21 = func_0x0261549c();
				FUN_02615078(uVar21,0);
			}
			if ((int)pSVar4.Length == 0) {
		LAB_028c8c44:
				ThrowIndexOutOfRangeException();
			}
			pSVar4[0] = pSVar5;
			func_0x02614f88(pSVar4.m_Items,pSVar5);
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"VoiceSpeakerHudCanvas",pSVar4);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				pUVar7 =  UnityEngine_GameObject.AddComponent<__Canon>(target, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
				ppUVar19 = &this.canvas;
				*ppUVar19 = pUVar7;
				func_0x02614f88(ppUVar19,pUVar7);
				if (*ppUVar19 != null) {
					UnityEngine_Canvas.set_renderMode(*ppUVar19,2);
					if (*ppUVar19 != null) {
						UnityEngine_Canvas.set_sortingOrder(*ppUVar19,0x1a4);
						__this_00 =  UnityEngine_GameObject.get_transform(target);
						if (__this_00 != null) {
							if (__this_00.klass != UnityEngine_RectTransform_TypeInfo) {
								FUN_026156ac(__this_00);
							}
							UnityEngine_RectTransform.set_sizeDelta(__this_00,(UnityEngine_Vector2_o)0x4388000043dc0000);
							uVar21 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
							value_00.x = (float)uVar21 * 0.00058;
							value_00.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.00058;
							value_00.y = (float)((ulong)uVar21 >> 0x20) * 0.00058;
							UnityEngine_Transform.set_localScale(__this_00,value_00);
							pMVar16 = extraout_x1;
							if (*(int *)&SunsetCourt_VoiceSpeakerHud_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								pMVar16 = extraout_x1_00;
							}
							x = SunsetCourt_VoiceSpeakerHud.OverlayMat(0xfaa,pMVar16);
							x_00 = SunsetCourt_VoiceSpeakerHud.OverlayMat(0xfac,method_00);
							x_01 = SunsetCourt_VoiceSpeakerHud.OverlayMat(0xfaf,method_01);
							bVar1 = false;
							uStack_a4 = 0;
							while( true ) {
								pSVar8 = System_Int32.ToString((int)&uStack_a4);
								pSVar8 = System_String.Concat("SpeakerRow_",pSVar8);
								pSVar4 = func_0x02614ff8(System_Type___TypeInfo,1);
								pSVar5 = System_Type.GetTypeFromHandle(_DAT_06026e20);
								if (pSVar4 == null) break;
								if ((pSVar5 != null) && (lVar6 = func_0x0261508c(pSVar5,((pSVar4.obj).klass).element_class), lVar6 == 0)) goto LAB_028c8c48;
								if ((int)pSVar4.Length == 0) goto LAB_028c8c44;
								pSVar4[0] = pSVar5;
								func_0x02614f88(pSVar4.m_Items,pSVar5);
								__this_01 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(__this_01,pSVar8,pSVar4);
								if ((__this_01 == null) || (pUVar9 = UnityEngine_GameObject.get_transform(__this_01), pUVar9 == null)) break;
								UnityEngine_Transform.SetParent(pUVar9,__this_00,false);
								pUVar10 =  UnityEngine_GameObject.get_transform(__this_01);
								if (pUVar10 == null) break;
								if (pUVar10.klass != UnityEngine_RectTransform_TypeInfo) {
									FUN_026156ac(pUVar10);
								}
								UnityEngine_RectTransform.set_anchorMax(pUVar10,(UnityEngine_Vector2_o)0x3f80000000000000);
								UnityEngine_RectTransform.set_anchorMin(pUVar10,(UnityEngine_Vector2_o)0x3f80000000000000);
								UnityEngine_RectTransform.set_pivot(pUVar10,(UnityEngine_Vector2_o)0x3f80000000000000);
								UnityEngine_RectTransform.set_sizeDelta(pUVar10,(UnityEngine_Vector2_o)0x4260000043d20000);
								UnityEngine_RectTransform.set_anchoredPosition(pUVar10,(UnityEngine_Vector2_o) ((ulong)(uint)((float)(int)-uStack_a4 * 64.0) << 0x20));
								__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_01,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
								if (__this_02 == null) break;
								UnityEngine_CanvasGroup.set_alpha(__this_02,0.0);
								UnityEngine_CanvasGroup.set_interactable(__this_02,false);
								UnityEngine_CanvasGroup.set_blocksRaycasts(__this_02,false);
								UVar22 = * (SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets + 2);
								if (!bVar1) {
									if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar1 = true;
								}
								pUVar11 = SunsetCourt_UIKit.Box("Border",pUVar10,UVar22, 28.0,null);
								if (pUVar11 == null) break;
								pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(pUVar11);
								SunsetCourt_UIKit.Fill(pUVar12,-2.5);
								(*(code *)(pUVar11.klass.vtable)._24_get_raycastTarget.method) (pUVar11,0,(pUVar11.klass.vtable)._25_set_raycastTarget.methodPtr);
								bVar3 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar3) {
									(*(code *)(pUVar11.klass.vtable)._32_get_material.method) (pUVar11,x,(pUVar11.klass.vtable)._33_set_material.methodPtr);
								}
								__this_03 = SunsetCourt_UIKit.Box("Bg",pUVar10, * (SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets + 1), 26.0,null);
								if (__this_03 == null) break;
								pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(__this_03);
								SunsetCourt_UIKit.Fill(pUVar12,0.0);
								(*(code *)(__this_03.klass.vtable)._24_get_raycastTarget.method) (__this_03,0,(__this_03.klass.vtable)._25_set_raycastTarget.methodPtr);
								bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
								if (bVar3) {
									(*(code *)(__this_03.klass.vtable)._32_get_material.method) (__this_03,x_00,(__this_03.klass.vtable)._33_set_material.methodPtr);
								}
								UVar22 = * SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets;
								pUVar13 = SunsetCourt_UIKit.get_Circle();
								__this_04 = SunsetCourt_UIKit.Box("Dot",pUVar10,UVar22,0.0,pUVar13);
								if ((__this_04 == null) || (pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(__this_04), pUVar12 == null)) break;
								UnityEngine_RectTransform.set_anchorMax(pUVar12,(UnityEngine_Vector2_o)0x3f00000000000000);
								UnityEngine_RectTransform.set_anchorMin(pUVar12,(UnityEngine_Vector2_o)0x3f00000000000000);
								UnityEngine_RectTransform.set_pivot(pUVar12,(UnityEngine_Vector2_o)0x3f00000000000000);
								UnityEngine_RectTransform.set_sizeDelta(pUVar12,(UnityEngine_Vector2_o)0x4220000042200000);
								UnityEngine_RectTransform.set_anchoredPosition(pUVar12,(UnityEngine_Vector2_o)0x41200000);
								(*(code *)(__this_04.klass.vtable)._24_get_raycastTarget.method) (__this_04,0,(__this_04.klass.vtable)._25_set_raycastTarget.methodPtr);
								bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
								if (bVar3) {
									(*(code *)(__this_04.klass.vtable)._32_get_material.method) (__this_04,x_01,(__this_04.klass.vtable)._33_set_material.methodPtr);
								}
								auVar23 = func_0x02615454(SunsetCourt_VoiceSpeakerHud_RowUI_TypeInfo);
								__this_05 = auVar23._0_8_;
								SunsetCourt_VoiceSpeakerHud_RowUI.ctor(__this_05,auVar23._8_8_);
								if (__this_05 == null) break;
								__this_05.go = __this_01;
								func_0x02614f88(&__this_05.go,__this_01);
								__this_05.group = __this_02;
								func_0x02614f88(&__this_05.group,__this_02);
								__this_05.border = pUVar11;
								func_0x02614f88(&__this_05.border,pUVar11);
								__this_05.bg = __this_03;
								func_0x02614f88(&__this_05.bg,__this_03);
								__this_05.dot = __this_04;
								func_0x02614f88(&__this_05.dot,__this_04);
								pUVar17 = __this_05.bars;
								uStack_a8 = 0;
								while( true ) {
									if (pUVar17 == null) goto LAB_028c8c40;
									if ((int)pUVar17.Length <= (int)uStack_a8) break;
									pSVar8 = System_Int32.ToString((int)&uStack_a8);
									pSVar8 = System_String.Concat("B",pSVar8);
									pUVar9 = UnityEngine_Component.get_transform(__this_04);
									UVar22.b = 0.04;
									UVar22.a = 1.0;
									UVar22.r = 0.02;
									UVar22.g = 0.08;
									pUVar11 = SunsetCourt_UIKit.Box(pSVar8,pUVar9,UVar22,3.0,null);
									if ((pUVar11 == null) || (pUVar12 = UnityEngine_UI_Graphic.get_rectTransform(pUVar11), pUVar12 == null)) goto LAB_028c8c40;
									UnityEngine_RectTransform.set_anchorMax(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f000000);
									UnityEngine_RectTransform.set_anchorMin(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f000000);
									UnityEngine_RectTransform.set_pivot(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f000000);
									UnityEngine_RectTransform.set_sizeDelta(pUVar12,(UnityEngine_Vector2_o)0x4180000040c00000);
									value_01.x = (float)(int)(uStack_a8 - 1) * 9.5;
									value_01.y = 0.0;
									UnityEngine_RectTransform.set_anchoredPosition(pUVar12,value_01);
									(*(code *)(pUVar11.klass.vtable)._24_get_raycastTarget.method) (pUVar11,0,(pUVar11.klass.vtable)._25_set_raycastTarget.methodPtr);
									bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
									if (bVar3) {
										(*(code *)(pUVar11.klass.vtable)._32_get_material.method) (pUVar11,x_01,(pUVar11.klass.vtable)._33_set_material.methodPtr);
									}
									uVar2 = uStack_a8;
									pUVar17 = __this_05.bars;
									if (pUVar17 == null) goto LAB_028c8c40;
									lVar20 = (long)(int)uStack_a8;
									lVar6 = func_0x0261508c(pUVar11,((pUVar17.obj).klass).element_class);
									if (lVar6 == 0) goto LAB_028c8c48;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_028c8c44;
									pUVar17[lVar20] = pUVar11;
									func_0x02614f88(pUVar17.m_Items + lVar20,pUVar11);
									pUVar17 = __this_05.bars;
									uStack_a8 = uStack_a8 + 1;
								}
								color.b = 1.0;
								color.a = 1.0;
								color.r = 1.0;
								color.g = 1.0;
								pTVar14 = SunsetCourt_UIKit.Title("Name",pUVar10, "",28.0,color,0x1001,1.4,false);
								if (pTVar14 == null) break;
								(*(code *)(pTVar14.klass.vtable)._24_get_raycastTarget.method) (pTVar14,0,(pTVar14.klass.vtable)._25_set_raycastTarget.methodPtr);
								TMPro_TMP_Text.set_textWrappingMode(pTVar14,0);
								TMPro_TMP_Text.set_overflowMode(pTVar14,1);
								pUVar12 = TMPro_TMP_Text.get_rectTransform(pTVar14);
								if (pUVar12 == null) break;
								UnityEngine_RectTransform.set_anchorMin(pUVar12,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType);
								pUVar12 = TMPro_TMP_Text.get_rectTransform(pTVar14);
								if (pUVar12 == null) break;
								value.x = (float)UnityEngine_Vector2_TypeInfo.interfaceOffsets.offset;
								value.y = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.field_0xc;
								UnityEngine_RectTransform.set_anchorMax(pUVar12,value);
								pUVar12 = TMPro_TMP_Text.get_rectTransform(pTVar14);
								if (pUVar12 == null) break;
								UnityEngine_RectTransform.set_offsetMin(pUVar12,(UnityEngine_Vector2_o)0x42780000);
								pUVar12 = TMPro_TMP_Text.get_rectTransform(pTVar14);
								if (pUVar12 == null) break;
								UnityEngine_RectTransform.set_offsetMax(pUVar12,(UnityEngine_Vector2_o)0xc2f80000);
								bVar3 = UnityEngine_Object.op_Inequality(pTVar14.m_fontAsset, 0x0);
								if (bVar3) {
									pUVar15 = TMPro_TMP_Text.get_fontMaterial(pTVar14);
									bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
									if (bVar3) {
										if (pUVar15 == null) break;
										UnityEngine_Material.set_renderQueue(pUVar15,0xfb4);
										bVar3 = UnityEngine_Material.HasProperty(pUVar15,"unity_GUIZTestMode");
										if (bVar3) {
											UnityEngine_Material.SetInt(pUVar15,"unity_GUIZTestMode",8);
										}
									}
								}
								__this_05.nameText = pTVar14;
								func_0x02614f88(&__this_05.nameText,pTVar14);
								color_00.b = 0.8;
								color_00.a = 1.0;
								color_00.r = 0.72;
								color_00.g = 0.95;
								pTVar14 = SunsetCourt_UIKit.Title("Dist",pUVar10, "",24.0,color_00,0x1004,1.0,false);
								if (pTVar14 == null) break;
								(*(code *)(pTVar14.klass.vtable)._24_get_raycastTarget.method) (pTVar14,0,(pTVar14.klass.vtable)._25_set_raycastTarget.methodPtr);
								TMPro_TMP_Text.set_textWrappingMode(pTVar14,0);
								pUVar12 = TMPro_TMP_Text.get_rectTransform(pTVar14);
								if (pUVar12 == null) break;
								UnityEngine_RectTransform.set_anchorMax(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f800000);
								UnityEngine_RectTransform.set_anchorMin(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f800000);
								UnityEngine_RectTransform.set_pivot(pUVar12,(UnityEngine_Vector2_o)0x3f0000003f800000);
								UnityEngine_RectTransform.set_sizeDelta(pUVar12,(UnityEngine_Vector2_o)0x4220000042800000);
								UnityEngine_RectTransform.set_anchoredPosition(pUVar12,(UnityEngine_Vector2_o)0xc2680000);
								bVar3 = UnityEngine_Object.op_Inequality(pTVar14.m_fontAsset, 0x0);
								if (bVar3) {
									pUVar15 = TMPro_TMP_Text.get_fontMaterial(pTVar14);
									bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
									if (bVar3) {
										pUVar15 = TMPro_TMP_Text.get_fontMaterial(pTVar14);
										if (pUVar15 == null) break;
										UnityEngine_Material.set_renderQueue(pUVar15,0xfb4);
										pUVar15 = TMPro_TMP_Text.get_fontMaterial(pTVar14);
										if (pUVar15 == null) break;
										bVar3 = UnityEngine_Material.HasProperty(pUVar15,"unity_GUIZTestMode");
										if (bVar3) {
											pUVar15 = TMPro_TMP_Text.get_fontMaterial(pTVar14);
											if (pUVar15 == null) break;
											UnityEngine_Material.SetInt(pUVar15,"unity_GUIZTestMode",8);
										}
									}
								}
								__this_05.distText = pTVar14;
								pMVar16 = func_0x02614f88(&__this_05.distText,pTVar14);
								UVar22 = * SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets;
								pUVar13 = SunsetCourt_VoiceSpeakerHud.get_ArrowSprite(pMVar16);
								pUVar11 = SunsetCourt_UIKit.Box("Arrow",pUVar10,UVar22, 0.0,pUVar13);
								if ((pUVar11 == null) || (pUVar10 = UnityEngine_UI_Graphic.get_rectTransform(pUVar11), pUVar10 == null)) break;
								UnityEngine_RectTransform.set_anchorMax(pUVar10,(UnityEngine_Vector2_o)0x3f0000003f800000);
								UnityEngine_RectTransform.set_anchorMin(pUVar10,(UnityEngine_Vector2_o)0x3f0000003f800000);
								UnityEngine_RectTransform.set_pivot(pUVar10,(UnityEngine_Vector2_o)0x3f0000003f000000);
								UnityEngine_RectTransform.set_sizeDelta(pUVar10,(UnityEngine_Vector2_o)0x4208000042080000);
								UnityEngine_RectTransform.set_anchoredPosition(pUVar10,(UnityEngine_Vector2_o)0xc2000000);
								(*(code *)(pUVar11.klass.vtable)._24_get_raycastTarget.method) (pUVar11,0,(pUVar11.klass.vtable)._25_set_raycastTarget.methodPtr);
								bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
								if (bVar3) {
									(*(code *)(pUVar11.klass.vtable)._32_get_material.method) (pUVar11,x_01,(pUVar11.klass.vtable)._33_set_material.methodPtr);
								}
								__this_05.arrow = pUVar11;
								func_0x02614f88(&__this_05.arrow,pUVar11);
								UnityEngine_GameObject.SetActive(__this_01,false);
								pSVar18 = this.rows;
								if (pSVar18 == null) break;
								if ((uint)pSVar18.Length <= uStack_a4) goto LAB_028c8c44;
								pSVar18[(int)uStack_a4] = __this_05;
								func_0x02614f88(pSVar18.m_Items + (int)uStack_a4,__this_05);
								uStack_a4 = uStack_a4 + 1;
								if (3 < (int)uStack_a4) {
									UnityEngine_GameObject.SetActive(target,false);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_028c8c40:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		SunsetCourt_VoiceSpeakerHud_RowUI_array *pSVar1;
		System_Collections_Generic_Dictionary_string__VoiceSpeakerHud_SpeakerSlot__o *__this_00;
		System_Collections_Generic_List_VoiceSpeakerHud_SpeakerSlot__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;

		pSVar1 =  func_0x02614ff8(SunsetCourt_VoiceSpeakerHud_RowUI___TypeInfo,4);
		this.rows = pSVar1;
		func_0x02614f88();
		__this_00 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_VoiceSpeakerHud_SpeakerSlot>__ctor__);
		this.active = __this_00;
		func_0x02614f88(&this.active,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<VoiceSpeakerHud_SpeakerSlot>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_01,  Method_System_Collections_Generic_List<VoiceSpeakerHud_SpeakerSlot>__ctor__);
		this.sorted = __this_01;
		func_0x02614f88(&this.sorted,__this_01);
		__this_02 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_02, Method_System_Collections_Generic_List<string>__ctor__);
		this.expired = __this_02;
		func_0x02614f88(&this.expired,__this_02);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_VoiceSpeakerHud_c *pSVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		pIVar2 = SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2.offset = 0x3f8000003ef5c28f;
		pIVar2.interfaceType = 0x3f7851ec3e3851ec;
		pSVar1 = SunsetCourt_VoiceSpeakerHud_TypeInfo;
		pIVar2 = SunsetCourt_VoiceSpeakerHud_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2[1].offset = 0x3f6147ae3d75c28f;
		pIVar2[1].interfaceType = 0x3d8f5c293d23d70a;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[2].offset = 0x3f51eb853ef5c28f;
		pIVar2[2].interfaceType = 0x3f7851ec3e3851ec;
		return;
	}
}

