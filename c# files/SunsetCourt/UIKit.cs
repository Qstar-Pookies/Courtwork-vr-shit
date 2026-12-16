// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class UIKit.NameTagView // TypeDefIndex: 2653
{
	// Fields
	private const float Height = 96;
	private const float CornerRadius = 26;
	private const float TalkHold = 0.85;
	private static readonly Color TalkGreen; // 0x0
	private static readonly Color PillIdle; // 0x10
	private static readonly Color PillTalking; // 0x20
	private static readonly Color EdgeIdle; // 0x30
	public RectTransform root; // 0x10
	private readonly Image pill; // 0x18
	private readonly Image dot; // 0x20
	private readonly Image halo; // 0x28
	private readonly Image badge; // 0x30
	private readonly Image edge; // 0x38
	private readonly Image voice; // 0x40
	private readonly Image[] bars; // 0x48
	private readonly TextMeshProUGUI label; // 0x50
	private bool nameFlows; // 0x58
	private Color flowA; // 0x5C
	private Color flowB; // 0x6C
	private readonly List<RoleTag> tagFlow; // 0x80
	private string shown; // 0x88
	private bool hot; // 0x90
	private Edition.Role role; // 0x91
	private int looksVersion; // 0x94
	private Image teamChip; // 0x98
	private TextMeshProUGUI teamText; // 0xA0
	private int team; // 0xA8
	private const float TagLineH = 54;
	private const float TagFont = 46;
	private readonly List<TextMeshProUGUI> tagLines; // 0xB0
	private string tagsShown; // 0xB8
	private static readonly RoleTag[] OneTag; // 0x40
	private RoleTag[] lastTags; // 0xC0
	private float talk; // 0xC8
	private float talkShown; // 0xCC
	private float speakShown; // 0xD0
	private float lastTalkAt; // 0xD4
	private Image idChip; // 0xD8
	private TextMeshProUGUI idText; // 0xE0
	private string idShown; // 0xE8
	private bool dotSettled; // 0xF0
	private bool tagTalkSettled; // 0xF1
	private float nextFlow; // 0xF4

	// Properties
	public bool ShowsTalking { get; }

	// Methods

	public void .ctor(Transform parent)
	{
		UnityEngine_Vector2_o value;
		undefined8 uVar1;
		undefined4 uVar2;
		undefined8 uVar3;
		undefined4 uVar4;
		System_Collections_Generic_List_TextMeshProUGUI__c *pSVar5;
		uint uVar6;
		UnityEngine_UI_Image_array *pUVar7;
		System_Collections_Generic_List_RoleTag__o *__this_00;
		System_Collections_Generic_List_TextMeshProUGUI__o *__this_01;
		UnityEngine_RectTransform_o *pUVar8;
		UnityEngine_UI_Image_o *pUVar9;
		UnityEngine_Sprite_o *pUVar10;
		System_String_o *pSVar11;
		UnityEngine_Transform_o *parent_00;
		long lVar12;
		UnityEngine_GameObject_o *pUVar13;
		MethodInfo *method_00;
		MethodInfo *method_01;
		TMPro_TextMeshProUGUI_o *pTVar14;
		MethodInfo *method_02;
		TMPro_TMP_FontAsset_o *value_00;
		undefined8 uVar15;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *in_x3;
		MethodInfo *method_08;
		MethodInfo *in_x5;
		UnityEngine_UI_Image_array **ppUVar16;
		TMPro_TextMeshProUGUI_o **ppTVar17;
		UnityEngine_RectTransform_o **ppUVar18;
		UnityEngine_UI_Image_o **ppUVar19;
		UnityEngine_RectTransform_o *parent_01;
		UnityEngine_Color_o UVar20;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Vector2_o value_01;
		UnityEngine_Color_o color_02;
		uint uStack_84;

		uStack_84 = 0;
		pUVar7 = func_0x02614ff8(UnityEngine_UI_Image___TypeInfo,4);
		ppUVar16 = &this.bars;
		*ppUVar16 = pUVar7;
		func_0x02614f88(ppUVar16,pUVar7);
		__this_00 =  func_0x02615454(System_Collections_Generic_List<RoleTag>_TypeInfo);
		System_Collections_Generic_List<RoleTag>.ctor(__this_00,Method_System_Collections_Generic_List<RoleTag>__ctor__);
		this.tagFlow = __this_00;
		func_0x02614f88(&this.tagFlow,__this_00);
		pSVar5 = System_Collections_Generic_List<TextMeshProUGUI>_TypeInfo;
		this.looksVersion = -1;
		this.team = -1;
		__this_01 = func_0x02615454(pSVar5);
		System_Collections_Generic_List<__Canon>.ctor(__this_01, Method_System_Collections_Generic_List<TextMeshProUGUI>__ctor__);
		this.tagLines = __this_01;
		func_0x02614f88(&this.tagLines,__this_01);
		this.tagsShown = "";
		func_0x02614f88();
		pSVar11 = "";
		this.lastTalkAt = -10.0;
		this.idShown = pSVar11;
		func_0x02614f88();
		System_Object.ctor(this);
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar8 = SunsetCourt_UIKit.Rect("NameTag",parent,method);
		ppUVar18 = &this.root;
		*ppUVar18 = pUVar8;
		func_0x02614f88(ppUVar18,pUVar8);
		if (*ppUVar18 != null) {
			UnityEngine_RectTransform.set_sizeDelta(*ppUVar18,(UnityEngine_Vector2_o)0x42c0000043a00000);
			pUVar8 = *ppUVar18;
			if (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pUVar9 = SunsetCourt_UIKit.Box("Edge",pUVar8, * (SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets + 3),28.5, 0x0,in_x3);
			ppUVar19 = &this.edge;
			*ppUVar19 = pUVar9;
			func_0x02614f88(ppUVar19,pUVar9);
			if (*ppUVar19 != null) {
				pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19);
				SunsetCourt_UIKit.Fill(pUVar8,-2.5,method_03);
				pUVar9 = SunsetCourt_UIKit.Box("Pill",this.root, * (SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets + 1),26.0, 0x0,in_x3);
				ppUVar19 = &this.pill;
				*ppUVar19 = pUVar9;
				func_0x02614f88(ppUVar19,pUVar9);
				if (*ppUVar19 != null) {
					pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19);
					pUVar8 = SunsetCourt_UIKit.Fill(pUVar8,0.0,method_04);
					parent_01 = this.root;
					uVar1 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets.interfaceType;
					uVar2 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets.offset;
					UVar20.b = (float)uVar2;
					UVar20._0_8_ = uVar1;
					pUVar10 = SunsetCourt_UIKit.get_Circle(pUVar8);
					UVar20.a = 0.0;
					pUVar9 = SunsetCourt_UIKit.Box("Voice",parent_01,UVar20,0.0, pUVar10,in_x3);
					ppUVar19 = &this.voice;
					*ppUVar19 = pUVar9;
					func_0x02614f88(ppUVar19,pUVar9);
					if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
						UnityEngine_RectTransform.set_anchorMax(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000);
						UnityEngine_RectTransform.set_anchorMin(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000);
						UnityEngine_RectTransform.set_pivot(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f800000);
						UnityEngine_RectTransform.set_sizeDelta(pUVar8,(UnityEngine_Vector2_o)0x4288000042880000);
						UnityEngine_RectTransform.set_anchoredPosition(pUVar8,(UnityEngine_Vector2_o)0xc1400000);
						pUVar7 = *ppUVar16;
						uStack_84 = 0;
						if (pUVar7 != null) {
							while (uVar6 = uStack_84, (int)uStack_84 < (int)pUVar7.Length) {
								pSVar11 = System_Int32.ToString((int)&uStack_84);
								pSVar11 = System_String.Concat("Bar",pSVar11);
								if (*ppUVar19 == null) goto LAB_02970644;
								parent_00 = UnityEngine_Component.get_transform(*ppUVar19);
								color.b = 0.04;
								color.r = 0.02;
								color.g = 0.08;
								color.a = 0.0;
								pUVar9 = SunsetCourt_UIKit.Box(pSVar11,parent_00,color,4.0,0x0,in_x3);
								if ((uint)pUVar7.Length <= uVar6) {
		LAB_02970a64:
									ThrowIndexOutOfRangeException();
								}
								pUVar7[(int)uVar6] = pUVar9;
								func_0x02614f88(pUVar7.m_Items + (int)uVar6,pUVar9);
								pUVar7 = *ppUVar16;
								if (pUVar7 == null) goto LAB_02970644;
								if ((uint)pUVar7.Length <= uStack_84) goto LAB_02970a64;
								if ((pUVar7[(int)uStack_84] == null) || (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(pUVar7[(int)uStack_84]), pUVar8 == null)) goto LAB_02970644;
								UnityEngine_RectTransform.set_anchorMax(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f000000);
								UnityEngine_RectTransform.set_anchorMin(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f000000);
								UnityEngine_RectTransform.set_pivot(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f000000);
								UnityEngine_RectTransform.set_sizeDelta(pUVar8,(UnityEngine_Vector2_o)0x4160000041000000);
								value_01.x = ((float)(int)uStack_84 + -1.5) * 12.0;
								value_01.y = 0.0;
								UnityEngine_RectTransform.set_anchoredPosition(pUVar8,value_01);
								pUVar7 = *ppUVar16;
								uStack_84 = uStack_84 + 1;
								if (pUVar7 == null) goto LAB_02970644;
							}
							if ((*ppUVar19 != null) && (pUVar13 = UnityEngine_Component.get_gameObject(*ppUVar19), pUVar13 != null)) {
								UnityEngine_GameObject.SetActive(pUVar13,false);
								pUVar8 = this.root;
								uVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xb].interfaceType;
								uVar4 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xb].offset;
								color_00.b = (float)uVar4;
								color_00._0_8_ = uVar3;
								pUVar10 = SunsetCourt_UIKit.get_Circle(method_00);
								color_00.a = 0.0;
								pUVar9 = SunsetCourt_UIKit.Box("Halo",pUVar8,color_00, 0.0,pUVar10,in_x3);
								ppUVar19 = &this.halo;
								*ppUVar19 = pUVar9;
								func_0x02614f88(ppUVar19,pUVar9);
								if (*ppUVar19 != null) {
									pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19);
									SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000, (UnityEngine_Vector2_o)0x42000000, (UnityEngine_Vector2_o)0x4208000042080000,method_05);
									if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
										UnityEngine_RectTransform.set_pivot(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f000000);
										if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
											UnityEngine_RectTransform.set_anchoredPosition(pUVar8,(UnityEngine_Vector2_o)0x42000000);
											pUVar8 = this.root;
											UVar20 = * (SunsetCourt_UIKit_TypeInfo.interfaceOffsets + 0xb);
											pUVar10 = SunsetCourt_UIKit.get_Circle(method_01);
											pUVar9 = SunsetCourt_UIKit.Box("Dot",pUVar8, UVar20,0.0,pUVar10,in_x3);
											ppUVar19 = &this.dot;
											*ppUVar19 = pUVar9;
											func_0x02614f88(ppUVar19,pUVar9);
											if (*ppUVar19 != null) {
												pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19);
												SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000, (UnityEngine_Vector2_o)0x42000000, (UnityEngine_Vector2_o)0x4180000041800000,method_06);
												if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
													UnityEngine_RectTransform.set_pivot(pUVar8,(UnityEngine_Vector2_o)0x3f0000003f000000);
													if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
														UnityEngine_RectTransform.set_anchoredPosition(pUVar8,(UnityEngine_Vector2_o)0x42000000);
														method_08 = 0x1;
														color_02.b = 1.0;
														color_02.a = 1.0;
														color_02.r = 1.0;
														color_02.g = 1.0;
														pTVar14 = SunsetCourt_UIKit.Label("Name", this.root, "PLAYER",54.0,color_02,true,0x1001,1.2, in_x5);
														ppTVar17 = &this.label;
														*ppTVar17 = pTVar14;
														method_02 = func_0x02614f88(ppTVar17,pTVar14);
														pTVar14 = *ppTVar17;
														value_00 = SunsetCourt_UIKit.get_BodyFont(method_02);
														if (pTVar14 != null) {
															TMPro_TMP_Text.set_font(pTVar14,value_00);
															if (*ppTVar17 != null) {
																TMPro_TMP_Text.set_fontSize(*ppTVar17,54.0);
																if (*ppTVar17 != null) {
																	TMPro_TMP_Text.set_fontStyle(*ppTVar17,0);
																	if ((*ppTVar17 != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar17), pUVar8 != null)) {
																		UnityEngine_RectTransform.set_anchorMin(pUVar8,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType);
																		if ((*ppTVar17 != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar17), pUVar8 != null)) {
																			value.x = (float)UnityEngine_Vector2_TypeInfo.interfaceOffsets .offset;
																			value.y = *(float *)&UnityEngine_Vector2_TypeInfo. interfaceOffsets.field_0xc;
																			UnityEngine_RectTransform.set_anchorMax(pUVar8,value);
																			if ((*ppTVar17 != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar17), pUVar8 != null)) {
																				UnityEngine_RectTransform.set_offsetMin(pUVar8,(UnityEngine_Vector2_o)0x42700000);
																				if ((*ppTVar17 != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar17), pUVar8 != null)) {
																					UnityEngine_RectTransform.set_offsetMax(pUVar8,(UnityEngine_Vector2_o)0xc1e00000);
																					if (*ppTVar17 != null) {
																						TMPro_TMP_Text.set_richText(*ppTVar17,true);
																						color_01.b = 1.0;
																						color_01.a = 1.0;
																						color_01.r = 1.0;
																						color_01.g = 1.0;
																						pUVar9 = SunsetCourt_UIKit.Box("Badge",  this.root,color_01,0.0, 0x0,method_08);
																						ppUVar19 = &this.badge;
																						*ppUVar19 = pUVar9;
																						func_0x02614f88(ppUVar19,pUVar9);
																						if (*ppUVar19 != null) {
																							UnityEngine_UI_Image.set_preserveAspect(*ppUVar19,true);
																							if (*ppUVar19 != null) {
																								pUVar8 = UnityEngine_UI_Graphic.get_rectTransform( *ppUVar19);
																								SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o) 0x3f00000000000000, (UnityEngine_Vector2_o)0x42680000, (UnityEngine_Vector2_o)0x4268000042680000, method_07);
																								if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform( *ppUVar19), pUVar8 != null)) {
																									UnityEngine_RectTransform.set_pivot(pUVar8,(UnityEngine_Vector2_o) 0x3f00000000000000);
																									if ((*ppUVar19 != null) && (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar19), pUVar8 != null)) {
																										UnityEngine_RectTransform.set_anchoredPosition(pUVar8,(UnityEngine_Vector2_o) 0x42680000);
																										if ((*ppUVar19 != null) && (pUVar13 = UnityEngine_Component.get_gameObject(*ppUVar19), pUVar13 != null)) {
																											UnityEngine_GameObject.SetActive(pUVar13,false);
																											return;
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02970644:
		ThrowNullReferenceException();
	}

	public void SetTeam(int t)
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		System_String_o *a;
		byte r;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshProUGUI_o *pTVar6;
		UnityEngine_GameObject_o *pUVar7;
		System_String_o **ppSVar8;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		long lVar10;
		System_String_o *pSVar11;
		UnityEngine_UI_Image_o **ppUVar12;
		UnityEngine_UI_Image_o *pUVar13;
		UnityEngine_RectTransform_o *pUVar14;
		TMPro_TextMeshProUGUI_o **ppTVar15;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;

		if (this.team == t) {
			return;
		}
		ppUVar12 = &this.teamChip;
		pUVar13 = *ppUVar12;
		this.team = t;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar4) {
			pUVar14 = this.root;
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			color.b = 1.0;
			color.a = 1.0;
			color.r = 1.0;
			color.g = 1.0;
			pUVar13 = SunsetCourt_UIKit.Box("Team",pUVar14,color,14.0, 0x0,in_x3);
			*ppUVar12 = pUVar13;
			func_0x02614f88(ppUVar12,pUVar13);
			if (*ppUVar12 == null) goto LAB_02970e0c;
			pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
			if (((*ppUVar12 == null) || (__this_00 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), __this_00 == null)) || (UnityEngine_RectTransform.set_anchorMax(__this_00,(UnityEngine_Vector2_o)0x3f0000003f800000), pUVar14 == null)) goto LAB_02970e0c;
			UnityEngine_RectTransform.set_anchorMin(pUVar14,(UnityEngine_Vector2_o)0x3f0000003f800000);
			if ((*ppUVar12 == null) || (pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), pUVar14 == null)) goto LAB_02970e0c;
			UnityEngine_RectTransform.set_pivot(pUVar14,(UnityEngine_Vector2_o)0x3f0000003f800000);
			if ((*ppUVar12 == null) || (pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), pUVar14 == null)) goto LAB_02970e0c;
			UnityEngine_RectTransform.set_sizeDelta(pUVar14,(UnityEngine_Vector2_o)0x4250000042f40000);
			if ((*ppUVar12 == null) || (pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), pUVar14 == null)) goto LAB_02970e0c;
			UnityEngine_RectTransform.set_anchoredPosition(pUVar14,(UnityEngine_Vector2_o)0xc1800000);
			if (*ppUVar12 == null) goto LAB_02970e0c;
			parent = UnityEngine_Component.get_transform(*ppUVar12);
			color_00.b = 0.07058824;
			color_00.a = 1.0;
			color_00.r = 0.039215688;
			color_00.g = 0.047058824;
			pTVar6 = SunsetCourt_UIKit.Label("T",parent,"HOME",28.0,color_00,true,0x202, 1.5,in_x5);
			ppTVar15 = &this.teamText;
			*ppTVar15 = pTVar6;
			func_0x02614f88(ppTVar15,pTVar6);
			if (*ppTVar15 == null) goto LAB_02970e0c;
			pUVar14 = TMPro_TMP_Text.get_rectTransform(*ppTVar15);
			SunsetCourt_UIKit.Fill(pUVar14,0.0,method_00);
		}
		if ((*ppUVar12 == null) || (pUVar7 = UnityEngine_Component.get_gameObject(*ppUVar12), pUVar7 == null)) goto LAB_02970e0c;
		UnityEngine_GameObject.SetActive(pUVar7,(bool)((byte)~(byte)((uint)t >> 0x18) >> 7));
		method_01 = extraout_x1;
		if (-1 < t) {
			pUVar13 = *ppUVar12;
			if (t == 0) {
				if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar9 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
				pIVar1 = pIVar9 + 8;
				pIVar2 = pIVar9 + 8;
				pIVar3 = pIVar9 + 8;
				pIVar9 = pIVar9 + 8;
			}
			else {
				if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar9 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
				pIVar1 = pIVar9 + 9;
				pIVar2 = pIVar9 + 9;
				pIVar3 = pIVar9 + 9;
				pIVar9 = pIVar9 + 9;
			}
			if (pUVar13 == null) {
		LAB_02970e0c:
				ThrowNullReferenceException();
			}
			(*(code *)(pUVar13.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar1.interfaceType, *(undefined4 *)((long)&pIVar2.interfaceType + 4),pIVar3.offset, *(undefined4 *)&pIVar9.field_0xc,pUVar13, (pUVar13.klass.vtable)._23_set_color.methodPtr);
			pTVar6 = this.teamText;
			if (pTVar6 == null) goto LAB_02970e0c;
			ppSVar8 = &"HOME";
			if (t != 0) {
				ppSVar8 = &"AWAY";
			}
			(*(code *)(pTVar6.klass.vtable)._63_get_text.method) (pTVar6,*ppSVar8,(pTVar6.klass.vtable)._64_set_text.methodPtr);
			method_01 = extraout_x1_00;
		}
		SunsetCourt_UIKit_NameTagView.LayoutRight(this,method_01);
		ppSVar8 = &this.shown;
		pSVar11 = *ppSVar8;
		*ppSVar8 = 0x0;
		func_0x02614f88(ppSVar8,0);
		if (pSVar11 == null) {
			return;
		}
		bVar4 = System_String.IsNullOrEmpty(pSVar11);
		if (!bVar4) {
			if (pSVar11 == null) goto LAB_02971130;
			iVar5 = System_String.IndexOf(pSVar11,0x3c);
			if ((-1 < iVar5) || (iVar5 = System_String.IndexOf(pSVar11,0x3e), -1 < iVar5)) {
				pSVar11 = System_String.Replace(pSVar11,"<","");
				if (pSVar11 == null) goto LAB_02971130;
				pSVar11 = System_String.Replace(pSVar11,">","");
			}
		}
		bVar4 = System_String.IsNullOrEmpty(pSVar11);
		a = "PLAYER";
		if (!bVar4) {
			a = pSVar11;
		}
		bVar4 = System_String.op_Equality(a,this.shown);
		if (bVar4) {
			return;
		}
		this.shown = a;
		func_0x02614f88(&this.shown,a);
		r = this.role;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = SunsetCourt_Edition.Gradient(r,&this.flowA,&this.flowB);
		pTVar6 = this.label;
		this.nameFlows = bVar4;
		pSVar11 = a;
		if (bVar4) {
			if ((a == null) || (pSVar11 = System_String.Replace(a,"<",""), pSVar11 == null)) goto LAB_02971130;
			pSVar11 = System_String.Replace(pSVar11,">","");
		}
		if (pTVar6 != null) {
			(*(code *)(pTVar6.klass.vtable)._63_get_text.method) (pTVar6,pSVar11,(pTVar6.klass.vtable)._64_set_text.methodPtr);
			if (this.nameFlows != false) {
				pTVar6 = this.label;
				if (pTVar6 == null) goto LAB_02971130;
				(*(code *)(pTVar6.klass.vtable)._22_get_color.method) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pTVar6, (pTVar6.klass.vtable)._23_set_color.methodPtr);
			}
			if ((this.badge != null) && (pUVar7 = UnityEngine_Component.get_gameObject(this.badge), pUVar7 != null)) {
				UnityEngine_GameObject.get_activeSelf(pUVar7);
				if (this.label != null) {
					TMPro_TMP_Text.GetPreferredValues(this.label,a);
					pUVar14 = this.root;
					if (pUVar14 != null) {
						if (pUVar14 == null) {
							ThrowNullReferenceException(0,0);
						}
						lVar10 = pUVar14.m_CachedPtr;
						if (lVar10 != 0) {
							if (pcRam00000000063ba2c0 == (code *)0x0) {
								pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
							}
							(*pcRam00000000063ba2c0)(lVar10,&stack0xffffffffffffffe8);
							return;
						}
						FUN_05931ee8(pUVar14,0);
					}
				}
			}
		}
		LAB_02971130:
		ThrowNullReferenceException();
	}

	public void SetRole(Edition.Role r)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		System_String_o **ppSVar3;
		MethodInfo *method_00;
		byte r_00;
		System_String_o *name;
		uint uVar4;
		UnityEngine_Vector2_o value;
		UnityEngine_Color_o UStack_50;
		UnityEngine_Color_o UStack_40;

		UStack_40.b = 0.0;
		UStack_40.a = 0.0;
		UStack_50.b = 0.0;
		UStack_50.a = 0.0;
		UStack_40.r = 0.0;
		UStack_40.g = 0.0;
		UStack_50.r = 0.0;
		UStack_50.g = 0.0;
		if (r == 0) {
			r_00 = 0;
		}
		else {
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = SunsetCourt_Edition.Gradient(r,&UStack_40,&UStack_50);
			r_00 = r;
			if (!bVar2) {
				r_00 = 0;
			}
		}
		if ((this.role == r_00) && (this.shown != null)) {
			iVar1 = this.looksVersion;
			if ((r == 0) && (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (iVar1 == SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset) {
				return;
			}
			this.role = r_00;
		}
		else {
			this.role = r_00;
			if ((r == 0) && (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
		}
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this.looksVersion = SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset;
		x = SunsetCourt_Edition.Badge(r_00);
		if (this.badge != null) {
			UnityEngine_UI_Image.set_sprite(this.badge,x);
			if (this.badge != null) {
				__this_00 = UnityEngine_Component.get_gameObject(this.badge);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (__this_00 != null) {
					UnityEngine_GameObject.SetActive(__this_00,bVar2);
					if (this.label != null) {
						__this_01 = TMPro_TMP_Text.get_rectTransform(this.label);
						method_00 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (__this_01 != null) {
							uVar4 = 0x42f80000;
							if (!bVar2) {
								uVar4 = 0x42700000;
							}
							value.y = 0.0;
							value.x = (float)uVar4;
							UnityEngine_RectTransform.set_offsetMin(__this_01,value);
							ppSVar3 = &this.shown;
							name = *ppSVar3;
							*ppSVar3 = 0x0;
							func_0x02614f88(ppSVar3,0);
							if (name != null) {
								SunsetCourt_UIKit_NameTagView.SetName(this,name,method_00);
							}
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SetName(string name)
	{
		byte r;
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RectTransform_o *pUVar5;
		long lVar6;
		TMPro_TextMeshProUGUI_o *pTVar7;

		bVar1 = System_String.IsNullOrEmpty(name);
		if (!bVar1) {
			if (name == null) goto LAB_02971130;
			iVar2 = System_String.IndexOf(name,0x3c);
			if ((-1 < iVar2) || (iVar2 = System_String.IndexOf(name,0x3e), -1 < iVar2)) {
				pSVar3 = System_String.Replace(name,"<","");
				if (pSVar3 == null) goto LAB_02971130;
				name = System_String.Replace(pSVar3,">","");
			}
		}
		bVar1 = System_String.IsNullOrEmpty(name);
		pSVar3 = "PLAYER";
		if (!bVar1) {
			pSVar3 = name;
		}
		bVar1 = System_String.op_Equality(pSVar3,this.shown);
		if (bVar1) {
			return;
		}
		this.shown = pSVar3;
		func_0x02614f88(&this.shown,pSVar3);
		r = this.role;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.Gradient(r,&this.flowA,&this.flowB);
		pTVar7 = this.label;
		this.nameFlows = bVar1;
		pSVar4 = pSVar3;
		if (bVar1) {
			if ((pSVar3 == null) || (pSVar4 = System_String.Replace(pSVar3,"<",""), pSVar4 == null)) goto LAB_02971130;
			pSVar4 = System_String.Replace(pSVar4,">","");
		}
		if (pTVar7 != null) {
			(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,pSVar4,(pTVar7.klass.vtable)._64_set_text.methodPtr);
			if (this.nameFlows != false) {
				pTVar7 = this.label;
				if (pTVar7 == null) goto LAB_02971130;
				(*(code *)(pTVar7.klass.vtable)._22_get_color.method) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pTVar7, (pTVar7.klass.vtable)._23_set_color.methodPtr);
			}
			if ((this.badge != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.badge), __this_00 != null)) {
				UnityEngine_GameObject.get_activeSelf(__this_00);
				if (this.label != null) {
					TMPro_TMP_Text.GetPreferredValues(this.label,pSVar3);
					pUVar5 = this.root;
					if (pUVar5 != null) {
						if (pUVar5 == null) {
							ThrowNullReferenceException(0,0);
						}
						lVar6 = pUVar5.m_CachedPtr;
						if (lVar6 == 0) {
							FUN_05931ee8(pUVar5,0);
						}
						if (pcRam00000000063ba2c0 == (code *)0x0) {
							pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
						}
						(*pcRam00000000063ba2c0)(lVar6,&stack0xffffffffffffffe8);
						return;
					}
				}
			}
		}
		LAB_02971130:
		ThrowNullReferenceException();
	}

	public void SetTag(string text, Color color)
	{
		int length;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_String_o *pSVar4;
		TMPro_TextMeshProUGUI_o *t;
		UnityEngine_Component_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x5;
		System_Collections_Generic_List_TextMeshProUGUI__o *pSVar6;
		TMPro_TextMeshProUGUI_array *pTVar7;
		System_Collections_Generic_List_RoleTag__o *pSVar8;
		System_String_o **ppSVar9;
		UnityEngine_RectTransform_o *pUVar10;
		long lVar11;
		SunsetCourt_RoleTag_array *pSVar12;
		SunsetCourt_RoleTag_array *pSVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Color_o color_00;
		System_String_o *pSStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		bVar3 = System_String.IsNullOrEmpty(text);
		if (bVar3) {
			if (this.lastTags == null) {
				if (this.tagsShown == null) goto LAB_02971aec;
				if (this.tagsShown._stringLength == 0) {
					return;
				}
			}
			this.lastTags = 0x0;
			func_0x02614f88(&this.lastTags,0);
			pSVar4 = SunsetCourt_RoleTag.Key(null);
			ppSVar9 = &this.tagsShown;
			bVar3 = System_String.op_Equality(pSVar4,*ppSVar9);
			if (bVar3) {
				return;
			}
			*ppSVar9 = pSVar4;
			func_0x02614f88(ppSVar9,pSVar4);
			pSVar6 = this.tagLines;
			if (pSVar6 != null) {
				bVar3 = false;
				bVar2 = false;
				do {
					if (-1 < pSVar6._size) {
						pSVar8 = this.tagFlow;
						if (pSVar8 != null) {
							length = pSVar8._size;
							pSVar8._size = 0;
							pSVar8._version = pSVar8._version + 1;
							if (0 < length) {
								System_Array.Clear(pSVar8._items,0,length);
							}
							pSVar6 = this.tagLines;
							if (pSVar6 != null) {
								lVar11 = 0;
								goto LAB_029718f8;
							}
						}
						break;
					}
					pSVar4 = System_Int32.ToString((int)&stack0x00000000 + -0x9c);
					pSVar4 = System_String.Concat("RoleTag",pSVar4);
					pUVar10 = this.root;
					if (!bVar3) {
						if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					color_00.b = 1.0;
					color_00.a = 1.0;
					color_00.r = 1.0;
					color_00.g = 1.0;
					t = SunsetCourt_UIKit.Title(pSVar4,pUVar10,"",46.0,color_00,0x202,1.5,false,in_x5);
					pMVar5 = extraout_x1;
					if (!bVar2) {
						if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar5 = extraout_x1_00;
						}
						bVar2 = true;
					}
					SunsetCourt_UIRetro.MainMenuWord(t,pMVar5);
					if (t == null) break;
					TMPro_TMP_Text.set_richText(t,true);
					TMPro_TMP_Text.set_textWrappingMode(t,0);
					pUVar10 = TMPro_TMP_Text.get_rectTransform(t);
					if (pUVar10 == null) break;
					UnityEngine_RectTransform.set_anchorMax(pUVar10,(UnityEngine_Vector2_o)0x3f8000003f000000);
					UnityEngine_RectTransform.set_anchorMin(pUVar10,(UnityEngine_Vector2_o)0x3f8000003f000000);
					UnityEngine_RectTransform.set_pivot(pUVar10,(UnityEngine_Vector2_o)0x3f000000);
					pMVar5 = Method_System_Collections_Generic_List<TextMeshProUGUI>_Add__;
					pSVar6 = this.tagLines;
					if (pSVar6 == null) break;
					pTVar7 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					if (pTVar7 == null) break;
					uVar1 = pSVar6._size;
					if (uVar1 < (uint)pTVar7.Length) {
						pSVar6._size = uVar1 + 1;
						pTVar7[(int)uVar1] = t;
						func_0x02614f88(pTVar7.m_Items + (int)uVar1,t);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(pSVar6,t, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
					}
					pSVar6 = this.tagLines;
				} while (pSVar6 != null);
			}
			goto LAB_02971aec;
		}
		pSVar13 = this.lastTags;
		if (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar12 =  SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets[4].interfaceType;
		if (pSVar13 == pSVar12) {
			if (pSVar13 == null) goto LAB_02971578;
			if (*(int *)&pSVar13.Length == 0) goto LAB_0297157c;
			method = 0x0;
			bVar3 = System_String.op_Equality(pSVar13[0].text,text);
			pSVar12 =  SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets[4].interfaceType;
			if (bVar3) {
				if (pSVar12 == null) goto LAB_02971578;
				if (*(int *)&pSVar12.Length == 0) goto LAB_0297157c;
				fVar15 = pSVar12[0].from.g - color.g;
				fVar14 = pSVar12[0].from.r - color.r;
				fVar16 = pSVar12[0].from.b - color.b;
				fVar17 = pSVar12[0].from.a - color.a;
				if (fVar17 * fVar17 + fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15 < 9.9999994e-11) {
					return;
				}
			}
		}
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		pSStack_88 = text;
		func_0x02614f88(&pSStack_88,text);
		uStack_80 = color._0_8_;
		uStack_78 = color._8_8_;
		uStack_70 = uStack_80;
		uStack_68 = uStack_78;
		if (pSVar12 != null) {
			if (*(int *)&pSVar12.Length != 0) {
				pSVar12[0].from.r = (float)(undefined4)uStack_80;
				pSVar12[0].from.g = (float)uStack_80._4_4_;
				pSVar12[0].text = pSStack_88;
				pSVar12[0].to.r = (float)(undefined4)uStack_80;
				pSVar12[0].to.g = (float)uStack_80._4_4_;
				pSVar12[0].from.b = (float)(undefined4)uStack_78;
				pSVar12[0].from.a = (float)uStack_78._4_4_;
				pSVar12[0].to.b = (float)(undefined4)uStack_78;
				pSVar12[0].to.a = (float)uStack_78._4_4_;
				func_0x02614f88(pSVar12.m_Items,0);
				this.lastTags = 0x0;
				func_0x02614f88(&this.lastTags,0);
				SunsetCourt_UIKit_NameTagView.SetTags(this, SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets[4].interfaceType, method);
				return;
			}
		LAB_0297157c:
			ThrowIndexOutOfRangeException();
		}
		LAB_02971578:
		ThrowNullReferenceException();
		while( true ) {
			pSVar6 = this.tagLines;
			lVar11 = lVar11 + 1;
			if (pSVar6 == null) break;
		LAB_029718f8:
			if (pSVar6._size <= lVar11) {
				return;
			}
			__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(pSVar6,(int)lVar11, 0x0);
			if (((__this_00 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_00), __this_01 == null)) || (UnityEngine_GameObject.SetActive(__this_01,lVar11 < 0), lVar11 < 0)) break;
		}
		LAB_02971aec:
		ThrowNullReferenceException();
	}

	public void SetTags(RoleTag[] tags)
	{
		int length;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_String_o *pSVar4;
		TMPro_TextMeshProUGUI_o *t;
		TMPro_TMP_Text_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x5;
		System_Collections_Generic_List_TextMeshProUGUI__o *pSVar6;
		TMPro_TextMeshProUGUI_array *pTVar7;
		System_Collections_Generic_List_RoleTag__o *pSVar8;
		SunsetCourt_RoleTag_array *pSVar9;
		SunsetCourt_RoleTag_array *tags_00;
		System_String_o **ppSVar10;
		UnityEngine_RectTransform_o *pUVar11;
		ulong uVar12;
		System_String_o *__this_02;
		UnityEngine_Color_o *pUVar13;
		long lVar14;
		int iVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		UnityEngine_Vector2_o UVar20;
		UnityEngine_Color_o color;
		int iStack_9c;
		SunsetCourt_RoleTag_o SStack_98;

		iStack_9c = 0;
		if (tags == null) {
			if (this.lastTags == null) goto LAB_0297165c;
		LAB_0297166c:
			tags_00 = 0x0;
		}
		else {
			tags_00 = 0x0;
			if (tags.Length != 0) {
				tags_00 = tags;
			}
			if (tags_00 == this.lastTags) {
				if (tags.Length != 0) {
					return;
				}
		LAB_0297165c:
				if (this.tagsShown == null) goto LAB_02971aec;
				if (this.tagsShown._stringLength == 0) {
					return;
				}
				goto LAB_0297166c;
			}
		}
		this.lastTags = tags_00;
		func_0x02614f88(&this.lastTags,tags_00);
		pSVar4 = SunsetCourt_RoleTag.Key(tags_00);
		ppSVar10 = &this.tagsShown;
		bVar3 = System_String.op_Equality(pSVar4,*ppSVar10);
		if (bVar3) {
			return;
		}
		*ppSVar10 = pSVar4;
		func_0x02614f88(ppSVar10,pSVar4);
		if (tags_00 == null) {
			iVar15 = 0;
		}
		else {
			iVar15 = (int)tags_00.Length;
		}
		pSVar6 = this.tagLines;
		if (pSVar6 != null) {
			bVar3 = false;
			bVar2 = false;
			do {
				if (iVar15 <= pSVar6._size) {
					pSVar8 = this.tagFlow;
					if (pSVar8 != null) {
						length = pSVar8._size;
						pSVar8._size = 0;
						pSVar8._version = pSVar8._version + 1;
						if (0 < length) {
							System_Array.Clear(pSVar8._items,0,length);
						}
						pSVar6 = this.tagLines;
						if (pSVar6 != null) {
							uVar12 = 0;
							lVar14 = (long)iVar15;
							pSVar9 = tags_00;
							goto LAB_029718f8;
						}
					}
					break;
				}
				iStack_9c = pSVar6._size;
				pSVar4 = System_Int32.ToString((int)&iStack_9c);
				pSVar4 = System_String.Concat("RoleTag",pSVar4);
				pUVar11 = this.root;
				if (!bVar3) {
					if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				color.b = 1.0;
				color.a = 1.0;
				color.r = 1.0;
				color.g = 1.0;
				t = SunsetCourt_UIKit.Title(pSVar4,pUVar11,"",46.0,color, 0x202,1.5,false,in_x5);
				pMVar5 = extraout_x1;
				if (!bVar2) {
					if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						pMVar5 = extraout_x1_00;
					}
					bVar2 = true;
				}
				SunsetCourt_UIRetro.MainMenuWord(t,pMVar5);
				if (t == null) break;
				TMPro_TMP_Text.set_richText(t,true);
				TMPro_TMP_Text.set_textWrappingMode(t,0);
				pUVar11 = TMPro_TMP_Text.get_rectTransform(t);
				if (pUVar11 == null) break;
				UnityEngine_RectTransform.set_anchorMax(pUVar11,(UnityEngine_Vector2_o)0x3f8000003f000000);
				UnityEngine_RectTransform.set_anchorMin(pUVar11,(UnityEngine_Vector2_o)0x3f8000003f000000);
				UnityEngine_RectTransform.set_pivot(pUVar11,(UnityEngine_Vector2_o)0x3f000000);
				pMVar5 = Method_System_Collections_Generic_List<TextMeshProUGUI>_Add__;
				pSVar6 = this.tagLines;
				if (pSVar6 == null) break;
				pTVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pTVar7 == null) break;
				uVar1 = pSVar6._size;
				if (uVar1 < (uint)pTVar7.Length) {
					pSVar6._size = uVar1 + 1;
					if ((uint)pTVar7.Length <= uVar1) goto LAB_02971af0;
					pTVar7[(int)uVar1] = t;
					func_0x02614f88(pTVar7.m_Items + (int)uVar1,t);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(pSVar6,t, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
				pSVar6 = this.tagLines;
			} while (pSVar6 != null);
		}
		LAB_02971aec:
		ThrowNullReferenceException();
		while( true ) {
			pSVar6 = this.tagLines;
			uVar12 = uVar12 + 1;
			pSVar9 = pUVar13;
			if (pSVar6 == null) break;
		LAB_029718f8:
			iVar15 = iVar15 + -1;
			pUVar13 = &pSVar9[0].from;
			if ((long)pSVar6._size <= (long)uVar12) {
				return;
			}
			__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(pSVar6,(int)uVar12, 0x0);
			if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_00), __this_01 == null)) break;
			UnityEngine_GameObject.SetActive(__this_01,(long)uVar12 < lVar14);
			if ((long)uVar12 < lVar14) {
				if (tags_00 == null) break;
				if ((uint)tags_00.Length <= uVar12) {
		LAB_02971af0:
					ThrowIndexOutOfRangeException();
				}
				uVar19._0_4_ = pSVar9[0].from.b;
				uVar19._4_4_ = pSVar9[0].from.a;
				uVar18._0_4_ = pUVar13.r;
				uVar18._4_4_ = pUVar13.g;
				uVar17._0_4_ = pSVar9[0].to.b;
				uVar17._4_4_ = pSVar9[0].to.a;
				uVar16._0_4_ = pSVar9[0].to.r;
				uVar16._4_4_ = pSVar9[0].to.g;
				__this_02 = pSVar9[0].text;
				pSVar4 = "";
				if (__this_02 != null) {
					pSVar4 = System_String.Replace(__this_02,"<","");
					if (pSVar4 == null) break;
					pSVar4 = System_String.Replace(pSVar4,">","");
				}
				(*(code *)(__this_00.klass.vtable)._63_get_text.method) (__this_00,pSVar4,(__this_00.klass.vtable)._64_set_text.methodPtr);
				(*(code *)(__this_00.klass.vtable)._22_get_color.method) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,__this_00, (__this_00.klass.vtable)._23_set_color.methodPtr);
				pMVar5 = Method_System_Collections_Generic_List<RoleTag>_Add__;
				pSVar8 = this.tagFlow;
				if (pSVar8 == null) break;
				pSVar9 = pSVar8._items;
				pSVar8._version = pSVar8._version + 1;
				if (pSVar9 == null) break;
				uVar1 = pSVar8._size;
				if (uVar1 < (uint)pSVar9.Length) {
					pSVar8._size = uVar1 + 1;
					if ((uint)pSVar9.Length <= uVar1) goto LAB_02971af0;
					pSVar9[(int)uVar1].text = __this_02;
					pSVar9[(int)uVar1].from.b = (float)uVar19;
					pSVar9[(int)uVar1].from.a = uVar19._4_4_;
					pSVar9[(int)uVar1].from.r = (float)uVar18;
					pSVar9[(int)uVar1].from.g = uVar18._4_4_;
					pSVar9[(int)uVar1].to.b = (float)uVar17;
					pSVar9[(int)uVar1].to.a = uVar17._4_4_;
					pSVar9[(int)uVar1].to.r = (float)uVar16;
					pSVar9[(int)uVar1].to.g = uVar16._4_4_;
					func_0x02614f88(pSVar9.m_Items + (int)uVar1,0);
				}
				else {
					SStack_98.text = __this_02;
					SStack_98.from._0_8_ = uVar18;
					SStack_98.from._8_8_ = uVar19;
					SStack_98.to._0_8_ = uVar16;
					SStack_98.to._8_8_ = uVar17;
					System_Collections_Generic_List<RoleTag>.AddWithResize(pSVar8,&SStack_98,*(MethodInfo_3576B88 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
				pUVar11 = TMPro_TMP_Text.get_rectTransform(__this_00);
				UVar20 = TMPro_TMP_Text.GetPreferredValues(__this_00,pSVar4);
				if (pUVar11 == null) break;
				UVar20.x = UVar20.x + 16.0;
				UVar20.y = 54.0;
				UnityEngine_RectTransform.set_sizeDelta(pUVar11,UVar20);
				pUVar11 = TMPro_TMP_Text.get_rectTransform(__this_00);
				if (pUVar11 == null) break;
				UnityEngine_RectTransform.set_anchoredPosition(pUVar11,(UnityEngine_Vector2_o)((ulong)(uint)((float)iVar15 * 54.0 + 6.0) << 0x20));
			}
		}
		goto LAB_02971aec;
	}

	private static float Lum(Color c)
	{
		return c.b * 0.0722 + c.r * 0.2126 + c.g * 0.7152;
	}

	public static string Gradient(string text, Color a, Color b)
	{
		int iVar1;
		bool bVar2;
		ushort value;
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o *pSVar3;
		System_String_o *pSVar4;
		int index;
		float fVar5;
		float fVar6;
		UnityEngine_Color_o UStack_a0;

		bVar2 = System_String.IsNullOrEmpty(text);
		if (bVar2) {
			return "";
		}
		if (text != null) {
			iVar1 = text._stringLength;
			this = func_0x02615454(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this,iVar1 * 0x18);
			iVar1 = text._stringLength;
			if (0 < iVar1) {
				index = 0;
				do {
					value = System_String.get_Chars(text,index);
					if ((value != 0x3e) && (value != 0x3c)) {
						if (value == 0x20) {
							if (this == null) goto LAB_02971ed8;
							System_Text_StringBuilder.Append(this,0x20);
						}
						else {
							fVar5 = 0.0;
							if (((iVar1 != 1) && (fVar6 = (float)index / ((float)iVar1 + -1.0), 0.0 <= fVar6)) && (fVar5 = fVar6, 1.0 < fVar6)) {
								fVar5 = 1.0;
							}
							if (this == null) goto LAB_02971ed8;
							pSVar3 = System_Text_StringBuilder.Append(this,"<color=#");
							UStack_a0.r = a.r + (b.r - a.r) * fVar5;
							UStack_a0.g = a.g + (b.g - a.g) * fVar5;
							UStack_a0.b = a.b + (b.b - a.b) * fVar5;
							UStack_a0.a = a.a + (b.a - a.a) * fVar5;
							pSVar4 = UnityEngine_ColorUtility.ToHtmlStringRGB(&UStack_a0);
							if (((pSVar3 == null) || (pSVar3 = System_Text_StringBuilder.Append(pSVar3,pSVar4), pSVar3 == null)) || ((pSVar3 = System_Text_StringBuilder.Append(pSVar3,0x3e), pSVar3 == 0x0 || (pSVar3 = System_Text_StringBuilder.Append(pSVar3,value), pSVar3 == null)))) goto LAB_02971ed8;
							System_Text_StringBuilder.Append(pSVar3,"</color>");
						}
					}
					index = index + 1;
				} while (iVar1 != index);
			}
			if (this != null) {
				pSVar4 =  (*(code *)(this.klass.vtable)._2_GetHashCode.method) (this,(this.klass.vtable)._3_ToString.methodPtr);
				return pSVar4;
			}
		}
		LAB_02971ed8:
		ThrowNullReferenceException();
	}

	public void SetHot(bool on)
	{
		this.hot = on;
		return;
	}

	public void SetTalk(float level)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= level) && (fVar1 = level, 1.0 < level)) {
			fVar1 = 1.0;
		}
		this.talk = fVar1;
		return;
	}

	public bool get_ShowsTalking()
	{
		return 0.5 < this.speakShown;
	}

	public void SetGameId(string id)
	{
		bool bVar1;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshProUGUI_o *pTVar2;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		long lVar4;
		UnityEngine_UI_Image_o **ppUVar5;
		UnityEngine_UI_Image_o *pUVar6;
		UnityEngine_RectTransform_o *pUVar7;
		TMPro_TextMeshProUGUI_o **ppTVar8;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;

		pSVar3 = "";
		if (id != null) {
			pSVar3 = id;
		}
		bVar1 = System_String.op_Equality(pSVar3,this.idShown);
		if (bVar1) {
			return;
		}
		this.idShown = pSVar3;
		func_0x02614f88(&this.idShown,pSVar3);
		ppUVar5 = &this.idChip;
		pUVar6 = *ppUVar5;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar1) {
			if (pSVar3 == null) goto LAB_0297225c;
			if (pSVar3._stringLength == 0) {
				return;
			}
			pUVar7 = this.root;
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			color.b = 0.1254902;
			color.a = 0.9254902;
			color.r = 0.02745098;
			color.g = 0.047058824;
			pUVar6 = SunsetCourt_UIKit.Box("GameId",pUVar7,color,12.0, 0x0,in_x3);
			*ppUVar5 = pUVar6;
			func_0x02614f88(ppUVar5,pUVar6);
			if ((*ppUVar5 == null) || (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar5), pUVar7 == null)) goto LAB_0297225c;
			UnityEngine_RectTransform.set_anchorMax(pUVar7,(UnityEngine_Vector2_o)0x3f000000);
			UnityEngine_RectTransform.set_anchorMin(pUVar7,(UnityEngine_Vector2_o)0x3f000000);
			UnityEngine_RectTransform.set_pivot(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
			UnityEngine_RectTransform.set_anchoredPosition(pUVar7,(UnityEngine_Vector2_o)0xc100000000000000);
			if (*ppUVar5 == null) goto LAB_0297225c;
			parent = UnityEngine_Component.get_transform(*ppUVar5);
			color_00.b = 0.96;
			color_00.a = 1.0;
			color_00.r = 0.84;
			color_00.g = 0.88;
			pTVar2 = SunsetCourt_UIKit.Label("Id",parent,"",25.0,color_00,true,0x202, 1.5,in_x5);
			ppTVar8 = &this.idText;
			*ppTVar8 = pTVar2;
			func_0x02614f88(ppTVar8,pTVar2);
			if (*ppTVar8 == null) goto LAB_0297225c;
			TMPro_TMP_Text.set_richText(*ppTVar8,true);
			if (*ppTVar8 == null) goto LAB_0297225c;
			pUVar7 = TMPro_TMP_Text.get_rectTransform(*ppTVar8);
			SunsetCourt_UIKit.Fill(pUVar7,0.0,method_00);
		}
		if (((*ppUVar5 != null) && (__this_00 = UnityEngine_Component.get_gameObject(*ppUVar5), pSVar3 != null)) && (__this_00 != null)) {
			UnityEngine_GameObject.SetActive(__this_00,0 < pSVar3._stringLength);
			if (pSVar3._stringLength == 0) {
				return;
			}
			pTVar2 = this.idText;
			pSVar3 = System_String.Concat("<color=#6BE09B>ID</color> #",pSVar3);
			if (pTVar2 != null) {
				(*(code *)(pTVar2.klass.vtable)._63_get_text.method) (pTVar2,pSVar3,(pTVar2.klass.vtable)._64_set_text.methodPtr);
				if (*ppUVar5 != null) {
					pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar5);
					pTVar2 = this.idText;
					if (pTVar2 != null) {
						pSVar3 =  (*(code *)(pTVar2.klass.vtable)._62_RecalculateMasking.method) (pTVar2,(pTVar2.klass.vtable)._63_get_text.methodPtr);
						TMPro_TMP_Text.GetPreferredValues(pTVar2,pSVar3);
						if (pUVar7 != null) {
							if (pUVar7 == null) {
								ThrowNullReferenceException(0,0);
							}
							lVar4 = pUVar7.m_CachedPtr;
							if (lVar4 != 0) {
								if (pcRam00000000063ba2c0 == (code *)0x0) {
									pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
								}
								(*pcRam00000000063ba2c0)(lVar4,&stack0xffffffffffffffe8);
								return;
							}
							FUN_05931ee8(pUVar7,0);
						}
					}
				}
			}
		}
		LAB_0297225c:
		ThrowNullReferenceException();
	}

	public void Tick(float dt)
	{
		uint uVar1;
		UnityEngine_Color_o UVar2;
		UnityEngine_Color_o UVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		UnityEngine_RectTransform_o *pUVar7;
		UnityEngine_GameObject_o *pUVar8;
		System_Collections_Generic_List_TextMeshProUGUI__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar9;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		System_Collections_Generic_List_RoleTag__o *pSVar11;
		int index;
		UnityEngine_UI_Image_o *pUVar12;
		long lVar13;
		TMPro_TextMeshProUGUI_o *pTVar14;
		UnityEngine_UI_Image_array *pUVar15;
		uint uVar16;
		float time;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		ulong uVar23;
		float fVar24;
		ulong uVar25;
		Il2CppClass *pIVar26;
		undefined8 uVar27;
		Il2CppClass *pIVar28;
		undefined8 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector2_o value_02;
		SunsetCourt_RoleTag_o SStack_b8;

		time = UnityEngine_Time.get_unscaledTime();
		fVar17 = (float)func_0x05c33a20(dt * -8.0);
		value_00.x = this.talk;
		fVar31 = this.talkShown;
		fVar22 = 18.0;
		if (value_00.x <= fVar31) {
			fVar22 = 5.0;
		}
		fVar18 = (float)func_0x05c33a20(-(fVar22 * dt));
		fVar18 = 1.0 - fVar18;
		fVar22 = 0.0;
		if ((0.0 <= fVar18) && (fVar22 = fVar18, 1.0 < fVar18)) {
			fVar22 = 1.0;
		}
		this.talkShown = fVar31 + (value_00.x - fVar31) * fVar22;
		if (value_00.x <= 0.05) {
			fVar22 = this.lastTalkAt;
		}
		else {
			this.lastTalkAt = time;
			fVar22 = time;
		}
		fVar18 = 10.0;
		fVar31 = 1.0;
		value_00.x = this.speakShown;
		if (0.85 <= time - fVar22) {
			fVar31 = 0.0;
		}
		if (fVar31 <= value_00.x) {
			fVar18 = 3.5;
		}
		fVar24 = ABS(fVar31 - value_00.x);
		fVar22 = -(fVar18 * dt);
		if (0.0 <= fVar31 - value_00.x) {
			fVar22 = fVar18 * dt;
		}
		value_00.x = value_00.x + fVar22;
		fVar30 = value_00.x;
		if (fVar24 <= fVar18 * dt) {
			fVar30 = fVar31;
		}
		this.speakShown = fVar30;
		bVar6 = 0.003 < fVar30;
		if ((this.hot != false || 0.003 < fVar30) || (this.dotSettled == false)) {
			if (fVar30 <= 0.003) {
				if (this.hot == false) {
					if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar4 = false;
					bVar5 = true;
					pIVar10 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets + 0xb;
					goto LAB_02972488;
				}
				fVar32 = 0.42;
				fVar18 = 0.1;
				bVar5 = false;
				bVar4 = false;
				fVar31 = 1.0;
				bVar6 = true;
			}
			else {
				if (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar10 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
				bVar5 = false;
				bVar4 = true;
		LAB_02972488:
				fVar32 = *(float *)((long)&pIVar10.interfaceType + 4);
				fVar18 = (float)pIVar10.offset;
				fVar31 = *(float *)&pIVar10.interfaceType;
			}
			pUVar12 = this.dot;
			if (pUVar12 == null) goto LAB_02972f68;
			fVar19 = (float)(*(code *)(pUVar12.klass.vtable)._21_unknown.method) (pUVar12,(pUVar12.klass.vtable)._22_get_color.methodPtr);
			fVar33 = (1.0 - fVar17) * 2.2;
			fVar20 = 0.0;
			if ((0.0 <= fVar33) && (fVar20 = fVar33, 1.0 < fVar33)) {
				fVar20 = 1.0;
			}
			value_00.x = value_00.x + (fVar32 - value_00.x) * fVar20;
			fVar22 = fVar22 + (fVar18 - fVar22) * fVar20;
			fVar24 = fVar24 + (1.0 - fVar24) * fVar20;
			(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (fVar19 + (fVar31 - fVar19) * fVar20,value_00.x,fVar22,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
			if (fVar30 <= 0.003) {
				if (this.hot != false) {
					fVar20 = (float)func_0x05c33a30(time * 7.0);
					fVar19 = 0.18;
					goto LAB_02972568;
				}
				fVar20 = 0.0;
			}
			else {
				fVar20 = (float)func_0x05c33a30(time * 6.0);
				fVar19 = 0.14;
		LAB_02972568:
				value_00.x = 0.28;
				fVar20 = fVar20 * fVar19 + 0.28;
			}
			pUVar12 = this.halo;
			if (pUVar12 == null) goto LAB_02972f68;
			fVar21 = (float)(*(code *)(pUVar12.klass.vtable)._21_unknown.method) (pUVar12,(pUVar12.klass.vtable)._22_get_color.methodPtr);
			fVar19 = 0.0;
			if ((0.0 <= fVar33) && (fVar19 = fVar33, 1.0 < fVar33)) {
				fVar19 = 1.0;
			}
			fVar24 = fVar24 + (fVar20 - fVar24) * fVar19;
			(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (fVar21 + (fVar31 - fVar21) * fVar19,value_00.x + (fVar32 - value_00.x) * fVar19, fVar22 + (fVar18 - fVar22) * fVar19,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
			if (fVar30 <= 0.003) {
				if (this.hot != false) {
					value_00.x = (float)func_0x05c33a30(time * 7.0);
					value_00.x = value_00.x * 0.15;
					fVar22 = 1.0;
					goto LAB_02972650;
				}
				value_00.x = 1.0;
			}
			else {
				value_00.x = (float)func_0x05c33a30(time * 6.0);
				value_00.x = value_00.x * 0.1;
				fVar22 = 1.15;
		LAB_02972650:
				value_00.x = value_00.x + fVar22;
			}
			if ((this.dot == null) || (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(this.dot), pUVar7 == null)) goto LAB_02972f68;
			value.y = value_00.x;
			value.x = value_00.x;
			value.z = 1.0;
			fVar22 = 1.0;
			UnityEngine_Transform.set_localScale(pUVar7,value);
			if ((fVar30 <= 0.003) && (this.hot == false)) {
				pUVar12 = this.halo;
				if (pUVar12 == null) goto LAB_02972f68;
				(*(code *)(pUVar12.klass.vtable)._21_unknown.method) (pUVar12,(pUVar12.klass.vtable)._22_get_color.methodPtr);
				if (fVar24 < 0.004) {
					pUVar12 = this.dot;
					if (pUVar12 == null) goto LAB_02972f68;
					fVar31 = (float)(*(code *)(pUVar12.klass.vtable)._21_unknown.method) (pUVar12,(pUVar12.klass.vtable)._22_get_color.methodPtr);
					if ((bVar6) && (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					pIVar10 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
					fVar22 = fVar22 - (float)pIVar10[0xb].offset;
					fVar31 = fVar31 - *(float *)&pIVar10[0xb].interfaceType;
					value_00.x = value_00.x - *(float *)((long)&pIVar10[0xb].interfaceType + 4);
					if (fVar31 <= value_00.x) {
						fVar31 = value_00.x;
					}
					if (fVar31 <= fVar22) {
						fVar31 = fVar22;
					}
					this.dotSettled = fVar31 < 0.004;
					if (fVar31 < 0.004) {
						pUVar12 = this.dot;
						if (pUVar12 == null) goto LAB_02972f68;
						pIVar10 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
						(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar10[0xb].interfaceType, *(undefined4 *)((long)&pIVar10[0xb].interfaceType + 4),pIVar10[0xb].offset, 0x3f800000,pUVar12,(pUVar12.klass.vtable)._23_set_color.methodPtr);
						pUVar12 = this.halo;
						if (pUVar12 == null) goto LAB_02972f68;
						fVar24 = 0.0;
						(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (0x3f800000,0x3ed70a3d,0x3dcccccd,0,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
						if ((this.dot == null) || (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(this.dot), pUVar7 == null)) goto LAB_02972f68;
						pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						value_00.x = *(float *)&pIVar10[1].interfaceType;
						fVar22 = *(float *)((long)&pIVar10[1].interfaceType + 4);
						UnityEngine_Transform.set_localScale(pUVar7,*&pIVar10.field_0xc);
					}
					bVar5 = true;
					goto LAB_029727c4;
				}
			}
			this.dotSettled = false;
		}
		else {
			bVar5 = false;
			bVar4 = false;
		}
		LAB_029727c4:
		if ((0.003 < fVar30) || (this.tagTalkSettled == false)) {
			if ((!bVar4) && (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			fVar22 = 0.0;
			if ((0.0 <= fVar30) && (fVar22 = fVar30, 1.0 < fVar30)) {
				fVar22 = 1.0;
			}
			fVar31 = 0.0;
			if ((0.0 <= fVar30) && (fVar31 = fVar30, 1.0 < fVar30)) {
				fVar31 = 1.0;
			}
			pUVar12 = this.edge;
			if (pUVar12 == null) goto LAB_02972f68;
			pIVar10 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
			uVar29 = *(undefined8 *)&pIVar10[1].offset;
			pIVar28 = pIVar10[1].interfaceType;
			uVar27 = *(undefined8 *)&pIVar10[2].offset;
			pIVar26 = pIVar10[2].interfaceType;
			fVar18 = SUB84(pIVar10[3].interfaceType,0);
			value_00.x = (float)((ulong)pIVar10[3].interfaceType >> 0x20);
			fVar24 = (float)*(undefined8 *)&pIVar10[3].offset;
			fVar32 = (float)((ulong)*(undefined8 *)&pIVar10[3].offset >> 0x20);
			value_00.x = value_00.x + ((float)((ulong)pIVar10.interfaceType >> 0x20) - value_00.x) * fVar22;
			(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (CONCAT44(value_00.x,fVar18 + (SUB84(pIVar10.interfaceType,0) - fVar18) * fVar22), value_00.x,fVar24 + ((float)pIVar10.offset - fVar24) * fVar22, fVar32 + (0.92 - fVar32) * fVar22,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
			pUVar12 = this.pill;
			if (pUVar12 == null) goto LAB_02972f68;
			value_00.x = SUB84(pIVar28,0);
			fVar22 = (float)((ulong)pIVar28 >> 0x20);
			fVar18 = (float)uVar29;
			fVar24 = (float)((ulong)uVar29 >> 0x20);
			fVar22 = fVar22 + ((float)((ulong)pIVar26 >> 0x20) - fVar22) * fVar31;
			fVar24 = fVar24 + ((float)((ulong)uVar27 >> 0x20) - fVar24) * fVar31;
			(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (CONCAT44(fVar22,value_00.x + (SUB84(pIVar26,0) - value_00.x) * fVar31),fVar22, fVar18 + ((float)uVar27 - fVar18) * fVar31,fVar24,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
			fVar22 = 0.0;
			if ((0.0 <= fVar30) && (fVar22 = fVar30, 1.0 < fVar30)) {
				fVar22 = 1.0;
			}
			if (this.edge == null) goto LAB_02972f68;
			pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(this.edge);
			pMVar9 = extraout_x1;
			if ((!bVar5) && (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
				pMVar9 = extraout_x1_00;
			}
			SunsetCourt_UIKit.Fill(pUVar7,-2.5 - (fVar22 + fVar22),pMVar9);
			if (this.root == null) goto LAB_02972f68;
			value_00.x = fVar30 * 0.03 + 1.0;
			value_00.y = value_00.x;
			value_00.z = 1.0;
			fVar22 = 1.0;
			UnityEngine_Transform.set_localScale(this.root,value_00);
			this.tagTalkSettled = fVar30 <= 0.003;
			if (fVar30 <= 0.003) {
				pUVar12 = this.edge;
				if (pUVar12 == null) goto LAB_02972f68;
				pIVar10 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
				(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar10[3].interfaceType, *(undefined4 *)((long)&pIVar10[3].interfaceType + 4),pIVar10[3].offset, *(undefined4 *)&pIVar10[3].field_0xc,pUVar12, (pUVar12.klass.vtable)._23_set_color.methodPtr);
				pUVar12 = this.pill;
				if (pUVar12 == null) goto LAB_02972f68;
				pIVar10 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
				fVar24 = *(float *)&pIVar10[1].field_0xc;
				(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar10[1].interfaceType, *(undefined4 *)((long)&pIVar10[1].interfaceType + 4),pIVar10[1].offset,fVar24, pUVar12,(pUVar12.klass.vtable)._23_set_color.methodPtr);
				if (this.edge == null) goto LAB_02972f68;
				pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(this.edge);
				SunsetCourt_UIKit.Fill(pUVar7,-2.5,method_00);
				if (this.root == null) goto LAB_02972f68;
				pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				value_00.x = *(float *)&pIVar10[1].interfaceType;
				fVar22 = *(float *)((long)&pIVar10[1].interfaceType + 4);
				UnityEngine_Transform.set_localScale(this.root, *&pIVar10.field_0xc);
			}
			bVar5 = true;
			bVar4 = true;
		}
		if ((this.voice == null) || (pUVar8 = UnityEngine_Component.get_gameObject(this.voice), pUVar8 == null)) goto LAB_02972f68;
		bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar8);
		pMVar9 = extraout_x1_01;
		if (0.003 < fVar30 != bVar6) {
			if ((this.voice == null) || (pUVar8 = UnityEngine_Component.get_gameObject(this.voice), pUVar8 == null)) goto LAB_02972f68;
			UnityEngine_GameObject.SetActive(pUVar8,0.003 < fVar30);
			pMVar9 = extraout_x1_02;
		}
		if (0.003 < fVar30) {
			fVar22 = 1.0;
			if (fVar30 < 1.0) {
				fVar22 = 0.0;
				if ((0.0 <= fVar30) && (fVar22 = fVar30, 1.0 < fVar30)) {
					fVar22 = 1.0;
				}
				fVar22 = fVar22 * fVar22 * 3.0 - fVar22 * fVar22 * (fVar22 + fVar22);
				fVar22 = fVar22 + (1.0 - fVar22) * 0.65;
			}
			value_00.x = this.talkShown * 1.6;
			fVar31 = 0.0;
			if ((0.0 <= value_00.x) && (fVar31 = value_00.x, 1.0 < value_00.x)) {
				fVar31 = 1.0;
			}
			if ((this.voice != null) && (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(this.voice), pUVar7 != null)) {
				value_01.x = fVar22 * (fVar31 * 0.05 + 1.0);
				value_01.y = value_01.x;
				value_01.z = 1.0;
				UnityEngine_Transform.set_localScale(pUVar7,value_01);
				pUVar12 = this.voice;
				if ((!bVar4) && (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				if (pUVar12 != null) {
					uVar25 = (ulong)(uint)fVar30;
					pIVar10 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
					(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar10.interfaceType, *(undefined4 *)((long)&pIVar10.interfaceType + 4),pIVar10.offset,uVar25,pUVar12,(pUVar12.klass.vtable)._23_set_color.methodPtr);
					pUVar15 = this.bars;
					if (pUVar15 != null) {
						uVar27 = 0x41f00000;
						uVar23 = (ulong)(uint)time;
						lVar13 = 4;
						pMVar9 = extraout_x1_03;
						do {
							fVar24 = (float)uVar25;
							fVar22 = (float)uVar23;
							value_00.x = (float)uVar27;
							uVar1 = (uint)pUVar15.Length;
							uVar16 = (int)lVar13 - 4;
							if ((int)uVar1 <= (int)uVar16) {
								bVar4 = true;
								if (this.nameFlows != false) goto LAB_02972df4;
								fVar31 = 1.0;
								fVar18 = 1.0;
								goto LAB_02972ce8;
							}
							fVar22 = 1.0;
							if (1 < (int)lVar13 - 5U) {
								fVar22 = 0.7;
							}
							value_00.x = (float)func_0x05c33a30(time * 11.0 + (float)(int)uVar16 * 1.6);
							if (uVar1 <= uVar16) {
		LAB_02972fd0:
								ThrowIndexOutOfRangeException();
							}
							if ((pUVar15[lVar13 + -4] == null) || (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(pUVar15[lVar13 + -4]), pUVar7 == null)) break;
							value_02.y = fVar31 * 30.0 * fVar22 * (value_00.x * 0.22 + 0.78) + 14.0;
							value_02.x = 8.0;
							UnityEngine_RectTransform.set_sizeDelta(pUVar7,value_02);
							pUVar15 = this.bars;
							if (pUVar15 == null) break;
							if ((uint)pUVar15.Length <= uVar16) goto LAB_02972fd0;
							pUVar12 = pUVar15[lVar13 + -4];
							if (pUVar12 == null) break;
							uVar25 = (ulong)(uint)fVar30;
							uVar27 = 0x3da3d70a;
							uVar23 = 0x3d23d70a;
							(*(code *)(pUVar12.klass.vtable)._22_get_color.method) (0x3ca3d70a,pUVar12,(pUVar12.klass.vtable)._23_set_color.methodPtr);
							pUVar15 = this.bars;
							lVar13 = lVar13 + 1;
							pMVar9 = extraout_x1_04;
						} while (pUVar15 != null);
					}
				}
			}
			goto LAB_02972f68;
		}
		if (this.nameFlows == false) {
			if (this.hot == false) {
				if ((!bVar5) && (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pIVar10 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
				fVar32 = *(float *)&pIVar10[6].interfaceType;
				fVar18 = *(float *)((long)&pIVar10[6].interfaceType + 4);
				fVar31 = (float)pIVar10[6].offset;
				fVar30 = *(float *)&pIVar10[6].field_0xc;
			}
			else {
				fVar18 = 0.86;
				fVar31 = 0.7;
		LAB_02972ce8:
				fVar30 = 1.0;
				fVar32 = 1.0;
			}
			pTVar14 = this.label;
			if (pTVar14 == null) goto LAB_02972f68;
			fVar19 = (float)(*(code *)(pTVar14.klass.vtable)._21_unknown.method) (pTVar14,(pTVar14.klass.vtable)._22_get_color.methodPtr);
			value_00.x = value_00.x - fVar18;
			fVar22 = fVar22 - fVar31;
			fVar20 = fVar19 - fVar32;
			if (fVar19 - fVar32 <= value_00.x) {
				fVar20 = value_00.x;
			}
			if (fVar20 <= fVar22) {
				fVar20 = fVar22;
			}
			if (fVar20 <= 0.003) {
				pTVar14 = this.label;
				if (pTVar14 == null) goto LAB_02972f68;
				fVar19 = (float)(*(code *)(pTVar14.klass.vtable)._21_unknown.method) (pTVar14,(pTVar14.klass.vtable)._22_get_color.methodPtr);
				value_00.x = fVar18 - value_00.x;
				fVar22 = fVar31 - fVar22;
				fVar20 = fVar32 - fVar19;
				if (fVar32 - fVar19 <= value_00.x) {
					fVar20 = value_00.x;
				}
				if (fVar20 <= fVar22) {
					fVar20 = fVar22;
				}
				pMVar9 = extraout_x1_05;
				if (fVar20 <= 0.003) goto LAB_02972df4;
			}
			pTVar14 = this.label;
			if (pTVar14 == null) goto LAB_02972f68;
			fVar20 = (float)(*(code *)(pTVar14.klass.vtable)._21_unknown.method) (pTVar14,(pTVar14.klass.vtable)._22_get_color.methodPtr);
			fVar19 = (1.0 - fVar17) * 1.6;
			fVar17 = 0.0;
			if ((0.0 <= fVar19) && (fVar17 = fVar19, 1.0 < fVar19)) {
				fVar17 = 1.0;
			}
			(*(code *)(pTVar14.klass.vtable)._22_get_color.method) (fVar20 + (fVar32 - fVar20) * fVar17,value_00.x + (fVar18 - value_00.x) * fVar17, fVar22 + (fVar31 - fVar22) * fVar17,fVar24 + (fVar30 - fVar24) * fVar17,pTVar14, (pTVar14.klass.vtable)._23_set_color.methodPtr);
			pMVar9 = extraout_x1_06;
		}
		LAB_02972df4:
		if (time < this.nextFlow) {
			return;
		}
		this.nextFlow = time + 0.041666668;
		if (this.nameFlows != false) {
			pTVar14 = this.label;
			UVar2 = this.flowA;
			UVar3 = this.flowB;
			if ((!bVar4) && (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
				pMVar9 = extraout_x1_07;
			}
			SunsetCourt_UIKit_NameTagView.Flow(pTVar14,UVar2,UVar3,time,0.0,pMVar9);
			bVar4 = true;
		}
		pSVar11 = this.tagFlow;
		if (pSVar11 != null) {
			index = 0;
			do {
				if (pSVar11._size <= index) {
					return;
				}
				__this_00 = this.tagLines;
				if (__this_00 == null) break;
				if (__this_00._size <= index) {
					return;
				}
				pTVar14 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
				if (this.tagFlow == null) break;
				System_Collections_Generic_List<RoleTag>.get_Item(&SStack_b8,this.tagFlow,index,null);
				UVar2 = SStack_b8.from;
				if (this.tagFlow == null) break;
				System_Collections_Generic_List<RoleTag>.get_Item(&SStack_b8,this.tagFlow,index,null);
				UVar3 = SStack_b8.to;
				pMVar9 = extraout_x1_08;
				if (!bVar4) {
					if (*(int *)&SunsetCourt_UIKit_NameTagView_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						pMVar9 = extraout_x1_09;
					}
					bVar4 = true;
				}
				index = index + 1;
				SunsetCourt_UIKit_NameTagView.Flow(pTVar14,UVar2,UVar3,time,(float)index * 0.37,pMVar9);
				pSVar11 = this.tagFlow;
			} while (pSVar11 != null);
		}
		LAB_02972f68:
		ThrowNullReferenceException();
	}

	private static void Flow(TextMeshProUGUI tx, Color a, Color b, float time, float offset)
	{
		byte *pbVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		TMPro_TMP_TextInfo_o *pTVar8;
		MethodInfo *extraout_x1;
		TMPro_TMP_CharacterInfo_array *pTVar9;
		TMPro_TMP_MeshInfo_array *pTVar10;
		UnityEngine_Color32_array *pUVar11;
		uint uVar12;
		ulong uVar13;
		long lVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		undefined1 auVar25 [16];
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;

		fVar20 = b.b;
		fVar19 = b.g;
		fVar16 = b.r;
		fVar33 = a.a;
		fVar32 = a.b;
		fVar22 = a.g;
		fVar15 = a.r;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(tx,null);
		if (!bVar6) {
			if (tx == null) {
		LAB_02973414:
				ThrowNullReferenceException();
			}
			bVar6 = UnityEngine_Behaviour.get_isActiveAndEnabled(tx);
			if (bVar6) {
				pTVar8 = TMPro_TMP_Text.get_textInfo(tx);
				if ((pTVar8 == null) || (uVar12 = pTVar8.characterCount, uVar12 == 0))
				{
					(*(code *)(tx.klass.vtable)._105_GetTextContainerLocalCorners.method) (tx,0,0,(tx.klass.vtable)._106_ForceMeshUpdate.methodPtr);
					pTVar8 = TMPro_TMP_Text.get_textInfo(tx);
					if (pTVar8 == null) {
						return;
					}
					uVar12 = pTVar8.characterCount;
					if (uVar12 == 0) {
						return;
					}
				}
				fVar21 = fVar15 - fVar16;
				if (fVar15 - fVar16 <= fVar22 - fVar19) {
					fVar21 = fVar22 - fVar19;
				}
				if (fVar21 <= fVar32 - fVar20) {
					fVar21 = fVar32 - fVar20;
				}
				if (0.02 <= fVar21) {
					bVar6 = true;
				}
				else {
					fVar21 = fVar16 - fVar15;
					if (fVar16 - fVar15 <= fVar19 - fVar22) {
						fVar21 = fVar19 - fVar22;
					}
					if (fVar21 <= fVar20 - fVar32) {
						fVar21 = fVar20 - fVar32;
					}
					bVar6 = 0.02 <= fVar21;
				}
				if (0 < (int)uVar12) {
					uVar13 = 0;
					bVar5 = false;
					auVar25 = NEON_fmov(0x3f800000,4);
					fVar23 = (fVar15 + (auVar25._0_4_ - fVar15) * 0.55) - fVar15;
					fVar26 = (fVar22 + (auVar25._4_4_ - fVar22) * 0.55) - fVar22;
					fVar28 = (fVar32 + (auVar25._8_4_ - fVar32) * 0.55) - fVar32;
					fVar30 = (fVar33 + (auVar25._12_4_ - fVar33) * 0.55) - fVar33;
					fVar16 = fVar16 - fVar15;
					fVar19 = fVar19 - fVar22;
					fVar20 = fVar20 - fVar32;
					fVar21 = b.a - fVar33;
		LAB_029731e0:
					lVar14 = uVar13 * 0x178 + 400;
					uVar13 = uVar13 + 1;
					do {
						pTVar9 = pTVar8.characterInfo;
						if (pTVar9 == null) goto LAB_02973414;
						if ((ulong)(uint)pTVar9.Length <= uVar13 - 1) goto LAB_02973418;
						pbVar1 = (byte *)((long)pTVar9.m_Items + lVar14 + -0x20);
						if ((*pbVar1 & 1) != 0) {
							fVar17 = 0.0;
							if (uVar12 != 1) {
								fVar17 = (float)((int)uVar13 + -1) / (float)(int)(uVar12 - 1);
							}
							uVar3 = *(uint *)(pbVar1 + -0x140);
							uVar4 = *(uint *)(pbVar1 + -300);
							fVar17 = ((fVar17 * 1.4 - time * 0.55) + offset) * 3.1415927;
							fVar17 = (float)func_0x05c33a30(fVar17 + fVar17);
							fVar17 = fVar17 * 0.5 + 0.5;
							if (bVar6) {
								fVar18 = 0.0;
								fVar24 = fVar16;
								fVar27 = fVar19;
								fVar29 = fVar20;
								fVar31 = fVar21;
								if ((0.0 <= fVar17) && (fVar18 = fVar17, 1.0 < fVar17)) {
									fVar18 = 1.0;
								}
							}
							else {
								fVar17 = fVar17 * fVar17 * fVar17;
								fVar18 = 0.0;
								fVar24 = fVar23;
								fVar27 = fVar26;
								fVar29 = fVar28;
								fVar31 = fVar30;
								if ((0.0 <= fVar17) && (fVar18 = fVar17, 1.0 < fVar17)) {
									fVar18 = 1.0;
								}
							}
							iVar7 = func_0x02793148(fVar15 + fVar24 * fVar18,fVar22 + fVar27 * fVar18, fVar32 + fVar29 * fVar18,fVar33 + fVar31 * fVar18, fVar27 * fVar18,0);
							pTVar10 = pTVar8.meshInfo;
							if (pTVar10 == null) goto LAB_02973414;
							if ((uint)pTVar10.Length <= uVar3) goto LAB_02973418;
							pUVar11 = pTVar10[(int)uVar3].colors32;
							if (pUVar11 != null) {
								uVar2 = (uint)pUVar11.Length;
								uVar3 = uVar4 + 3;
								if ((int)uVar3 < (int)uVar2) goto LAB_02973334;
							}
						}
						uVar13 = uVar13 + 1;
						lVar14 = lVar14 + 0x178;
						if (uVar13 - uVar12 == 1) {
							if (!bVar5) {
								return;
							}
							goto LAB_029733a0;
						}
					} while( true );
				}
			}
		}
		return;
		LAB_02973334:
		if (uVar3 < uVar2) {
			(&pUVar11[0].rgba)[(int)uVar3] = iVar7;
			if (uVar4 + 2 < (uint)pUVar11.Length) {
				(&pUVar11[0].rgba)[(int)(uVar4 + 2)] = iVar7;
				if ((uVar4 + 1 < (uint)pUVar11.Length) && ((&pUVar11[0].rgba)[(int)(uVar4 + 1)] = iVar7, uVar4 < (uint)pUVar11.Length))
				{
					bVar5 = true;
					(&pUVar11[0].rgba)[(int)uVar4] = iVar7;
					if (uVar13 == uVar12) {
		LAB_029733a0:
						(*(code *)(tx.klass.vtable)._107_UpdateGeometry.method) (tx,0x10,(tx.klass.vtable)._108_UpdateVertexData.methodPtr);
						return;
					}
					goto LAB_029731e0;
				}
			}
		}
		LAB_02973418:
		ThrowIndexOutOfRangeException();
	}

	private void LayoutRight()
	{
		int iVar1;
		UnityEngine_RectTransform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		long lVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector2_o UVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Vector2_o UVar10;
		UnityEngine_Vector2_o value;

		if (this.label != null) {
			iVar1 = this.team;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.label);
			if (__this_00 != null) {
				fVar3 = 156.0;
				if (iVar1 < 0) {
					fVar3 = 28.0;
				}
				UVar8 = UnityEngine_RectTransform.get_anchoredPosition(__this_00);
				UVar9 = UnityEngine_RectTransform.get_sizeDelta(__this_00,method_00);
				fVar6 = (float)UnityEngine_Vector2_TypeInfo.interfaceOffsets.offset;
				fVar7 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.field_0xc;
				fVar5 = UVar9.y;
				fVar4 = (float)FUN_0591f9e8(__this_00);
				UVar10 = UnityEngine_RectTransform.get_sizeDelta(__this_00,method_01);
				value.x = UVar10.x + (-fVar3 - (UVar8.x + UVar9.x * (fVar6 - fVar4)));
				value.y = UVar10.y + (0.0 - (UVar8.y + UVar9.y * (fVar7 - fVar5)));
				UnityEngine_RectTransform.set_sizeDelta(__this_00,value,method_02);
				UnityEngine_RectTransform.get_anchoredPosition(__this_00,method_03);
				FUN_0591f9e8(__this_00);
				if (__this_00 != null) {
					lVar2 = __this_00.m_CachedPtr;
					if (lVar2 == 0) {
						FUN_05931ee8(__this_00,0);
					}
					if (pcRam00000000063ba2b0 == (code *)0x0) {
						pcRam00000000063ba2b0 = (code *)func_0x02614fa0(&UNK_011661d4 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
					}
					(*pcRam00000000063ba2b0)(lVar2,&stack0xffffffffffffffe8);
					return;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		SunsetCourt_UIKit_NameTagView_c *pSVar1;
		Il2CppClass *pIVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		pIVar3 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar3.offset = 0x3f8000003f008081;
		pIVar3.interfaceType = 0x3f60e0e13e40c0c1;
		pSVar1 = SunsetCourt_UIKit_NameTagView_TypeInfo;
		pIVar2 = SunsetCourt_RoleTag___TypeInfo;
		pIVar3 = SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar3[1].offset = 0x3f75f5f63e008081;
		pIVar3[1].interfaceType = 0x3d40c0c13ce0e0e1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[2].offset = 0x3f78f8f93de0e0e1;
		pIVar3[2].interfaceType = 0x3e28a8a93d20a0a1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[3].offset = 0x3e75c28f3f4ccccd;
		pIVar3[3].interfaceType = 0x3f70a3d73f800000;
		pIVar2 = func_0x02614ff8(pIVar2,1);
		pSVar1 = SunsetCourt_UIKit_NameTagView_TypeInfo;
		SunsetCourt_UIKit_NameTagView_TypeInfo.interfaceOffsets[4].interfaceType = pIVar2;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 4) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 4) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

// Namespace: 
public abstract class UIKit.Widget // TypeDefIndex: 2654
{
	// Fields
	public RectTransform rt; // 0x10
	public bool Hover; // 0x18
	public bool Pressed; // 0x19
	public RectTransform clip; // 0x20
	public int page; // 0x28

	// Properties
	public virtual bool Interactable { get; }

	// Methods

	public virtual bool get_Interactable()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		long lVar4;
		UnityEngine_RectTransform_o *x;

		x = this.rt;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (pUVar3 == null) {
			ThrowNullReferenceException(0,0);
		}
		lVar4 = pUVar3.m_CachedPtr;
		if (lVar4 == 0) {
			FUN_05931ee8(pUVar3,0);
		}
		if (pcRam00000000063b9c18 == (code *)0x0) {
			pcRam00000000063b9c18 = (code *)func_0x02614fa0(&UNK_0118d21b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
		}
		uVar2 = (*pcRam00000000063b9c18)(lVar4);
		return (bool)uVar2;
	}

	public virtual void OnPress(Vector2 local)
	{
		return;
	}

	public virtual void OnDrag(Vector2 local)
	{
		return;
	}

	public virtual void OnRelease(bool inside)
	{
		return;
	}

	public abstract void Refresh(float dt);

	public bool Contains(Vector3 world, out Vector2 local)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *x;
		float fVar2;
		float fVar3;
		UnityEngine_Rect_o UVar4;
		UnityEngine_Vector3_o UVar5;

		if (this.rt == null) goto LAB_0296ff00;
		UVar5 = UnityEngine_Transform.InverseTransformPoint(this.rt,world);
		local.x = UVar5.x;
		local.y = UVar5.y;
		x = this.clip;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UVar5.x,UVar5.y,UVar5.z);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.clip == null) goto LAB_0296ff00;
			UVar4 = UnityEngine_RectTransform.get_rect(this.clip);
			if (this.clip == null) goto LAB_0296ff00;
			UVar5 = UnityEngine_Transform.InverseTransformPoint(this.clip,world);
			fVar3 = UVar5.y;
			fVar2 = UVar5.x;
			if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
				func_0x02615088(fVar2,fVar3,UVar5.z);
			}
			if (fVar2 < UVar4.m_XMin) {
				return false;
			}
			if (UVar4.m_XMin + UVar4.m_Width <= fVar2) {
				return false;
			}
			if (fVar3 < UVar4.m_YMin) {
				return false;
			}
			if (UVar4.m_YMin + UVar4.m_Height <= fVar3) {
				return false;
			}
		}
		if (this.rt != null) {
			UVar4 = UnityEngine_RectTransform.get_rect(this.rt);
			fVar3 = local.x;
			fVar2 = local.y;
			if ((!bVar1) && (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar1 = false;
			if (((UVar4.m_XMin <= fVar3) && (fVar3 < UVar4.m_XMin + UVar4.m_Width)) && (UVar4.m_YMin <= fVar2)) {
				bVar1 = fVar2 < UVar4.m_YMin + UVar4.m_Height;
			}
			return bVar1;
		}
		LAB_0296ff00:
		ThrowNullReferenceException();
	}

	protected void .ctor()
	{
		this.page = -2;
		return;
	}
}

// Namespace: 
public class UIKit.Button : UIKit.Widget // TypeDefIndex: 2655
{
	// Fields
	public Action onClick; // 0x30
	public Image bg; // 0x38
	public Color normal; // 0x40
	public Color hover; // 0x50
	public Color press; // 0x60
	public bool repeat; // 0x70
	public Sound sound; // 0x74
	private float heldFor; // 0x78
	private float nextRepeat; // 0x7C
	private float scale; // 0x80
	public bool disabled; // 0x84
	public bool clickSound; // 0x85

	// Methods

	public void .ctor(RectTransform rt, Image bg)
	{
		undefined4 uVar1;
		int iVar2;
		SunsetCourt_UIKit_c *pSVar3;
		UnityEngine_RectTransform_o **ppUVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		Il2CppClass *pIVar6;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar3 = SunsetCourt_UIKit_TypeInfo;
		pIVar5 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar5[1].field_0xc;
		pIVar6 = pIVar5[1].interfaceType;
		(this.normal).b = (float)pIVar5[1].offset;
		(this.normal).a = (float)uVar1;
		*(Il2CppClass **)&this.normal = pIVar6;
		pIVar5 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar5[2].field_0xc;
		pIVar6 = pIVar5[2].interfaceType;
		(this.hover).b = (float)pIVar5[2].offset;
		(this.hover).a = (float)uVar1;
		*(Il2CppClass **)&this.hover = pIVar6;
		pIVar5 = pSVar3.interfaceOffsets;
		iVar2 = pIVar5[3].offset;
		uVar1 = *(undefined4 *)&pIVar5[3].field_0xc;
		pIVar6 = pIVar5[3].interfaceType;
		this.sound = 9;
		this.scale = 1.0;
		this.clickSound = true;
		(this.press).b = (float)iVar2;
		(this.press).a = (float)uVar1;
		*(Il2CppClass **)&this.press = pIVar6;
		this.page = -2;
		System_Object.ctor(this);
		ppUVar4 = &this.rt;
		*ppUVar4 = rt;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar4 >> 0xc & 0x3f), ((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public override void OnPress(Vector2 local)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		System_Action_o *pSVar2;
		Il2CppClass *pIVar3;

		this.heldFor = 0.0;
		this.nextRepeat = 0.42;
		SunsetCourt_UIFeedback.Press();
		if (this.repeat == false) {
			return;
		}
		if (this.disabled != false) {
			SunsetCourt_UIFeedback.Play(0xc,0.3,1.0,method_01);
			pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (bVar1) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar1) {
					pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 != null) {
						if ((*(char *)&pIVar3.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.55,0.06);
						}
						return;
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		if (this.clickSound != false) {
			SunsetCourt_UIFeedback.Click(this.sound,0.45);
		}
		pSVar2 = this.onClick;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return;
		}
		return;
	}

	public override void OnRelease(bool inside)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		System_Action_o *pSVar2;
		Il2CppClass *pIVar3;

		if ((!inside) || (this.repeat != false)) {
			return;
		}
		if (this.disabled != false) {
			SunsetCourt_UIFeedback.Play(0xc,0.3,1.0,(ulong)inside);
			pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (bVar1) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar1) {
					pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 != null) {
						if ((*(char *)&pIVar3.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.55,0.06);
						}
						return;
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		if (this.clickSound != false) {
			SunsetCourt_UIFeedback.Click(this.sound,0.45);
		}
		pSVar2 = this.onClick;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return;
		}
		return;
	}

	private void Fire()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		System_Action_o *pSVar2;
		Il2CppClass *pIVar3;

		if (this.disabled != false) {
			SunsetCourt_UIFeedback.Play(0xc,0.3,1.0,method);
			pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (bVar1) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar1) {
					pIVar3 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 != null) {
						if ((*(char *)&pIVar3.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.55,0.06);
						}
						return;
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		if (this.clickSound != false) {
			SunsetCourt_UIFeedback.Click(this.sound,0.45);
		}
		pSVar2 = this.onClick;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return;
		}
		return;
	}

	public override void Refresh(float dt)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Color_o *pUVar3;
		float *pfVar4;
		float *pfVar5;
		float *pfVar6;
		long lVar7;
		UnityEngine_UI_Image_o *pUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float in_s1;
		float in_s2;
		float in_s3;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;

		if (((this.repeat != false) && (this.Pressed != false)) && (this.Hover != false)) {
			in_s1 = this.heldFor + dt;
			this.heldFor = in_s1;
			if (this.nextRepeat <= in_s1) {
				in_s1 = 0.09;
				this.nextRepeat = this.nextRepeat + 0.09;
				SunsetCourt_UIKit_Button.Fire(this,method);
			}
		}
		pUVar8 = this.bg;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			pUVar8 = this.bg;
			if (pUVar8 == null) goto LAB_02973a20;
			fVar9 = (float)(*(code *)(pUVar8.klass.vtable)._21_unknown.method) (pUVar8,(pUVar8.klass.vtable)._22_get_color.methodPtr);
			if (this.Pressed == false) {
				if (this.Hover == false) goto LAB_0297383c;
				pUVar3 = &this.hover;
				pfVar4 = &(this.hover).g;
				pfVar5 = &(this.hover).b;
				pfVar6 = &(this.hover).a;
			}
			else if (this.Hover == false) {
		LAB_0297383c:
				pUVar3 = &this.normal;
				pfVar4 = &(this.normal).g;
				pfVar5 = &(this.normal).b;
				pfVar6 = &(this.normal).a;
			}
			else {
				pUVar3 = &this.press;
				pfVar4 = &(this.press).g;
				pfVar5 = &(this.press).b;
				pfVar6 = &(this.press).a;
			}
			fVar12 = pUVar3.r;
			fVar15 = *pfVar4;
			fVar14 = *pfVar5;
			fVar13 = *pfVar6;
			if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar10 = SunsetCourt_UITheme.Rate(0.12);
			fVar11 = (float)func_0x05c33a20(-(fVar10 * dt));
			fVar11 = 1.0 - fVar11;
			fVar10 = 0.0;
			if ((0.0 <= fVar11) && (fVar10 = fVar11, 1.0 < fVar11)) {
				fVar10 = 1.0;
			}
			(*(code *)(pUVar8.klass.vtable)._22_get_color.method) (fVar9 + (fVar12 - fVar9) * fVar10,in_s1 + (fVar15 - in_s1) * fVar10, in_s2 + (fVar14 - in_s2) * fVar10,in_s3 + (fVar13 - in_s3) * fVar10,pUVar8, (pUVar8.klass.vtable)._23_set_color.methodPtr);
		}
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_GameSettings.get_ReduceMotion();
		fVar9 = 1.0;
		if (!bVar1) {
			if (this.Pressed == false) {
				fVar12 = 1.015;
			}
			else {
				fVar12 = 0.97;
			}
			fVar9 = 1.0;
			if (this.Hover != false) {
				fVar9 = fVar12;
			}
		}
		fVar12 = this.scale;
		if (ABS(fVar12 - fVar9) <= 0.0005) {
			if (this.rt == null) goto LAB_02973a20;
			UVar16 = UnityEngine_Transform.get_localScale(this.rt);
			fVar12 = this.scale;
			if (UVar16.x == fVar12) {
				return;
			}
		}
		fVar13 = 30.0;
		if (fVar12 <= fVar9) {
			fVar13 = 18.0;
		}
		fVar14 = (float)func_0x05c33a20(-(fVar13 * dt));
		fVar14 = 1.0 - fVar14;
		fVar13 = 0.0;
		if ((0.0 <= fVar14) && (fVar13 = fVar14, 1.0 < fVar14)) {
			fVar13 = 1.0;
		}
		pUVar2 = this.rt;
		this.scale = fVar12 + (fVar9 - fVar12) * fVar13;
		if (pUVar2 != null) {
			if (pUVar2 == null) {
				ThrowNullReferenceException(0,0);
			}
			lVar7 = pUVar2.m_CachedPtr;
			if (lVar7 == 0) {
				FUN_05931ee8(pUVar2,0);
			}
			if (pcRam00000000063ba338 == (code *)0x0) {
				pcRam00000000063ba338 = (code *)func_0x02614fa0(&UNK_011b1209 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			(*pcRam00000000063ba338)(lVar7,&stack0xffffffffffffffd4);
			return;
		}
		LAB_02973a20:
		ThrowNullReferenceException();
	}
}

// Namespace: 
public class UIKit.Slider : UIKit.Widget // TypeDefIndex: 2656
{
	// Fields
	public float min; // 0x2C
	public float max; // 0x30
	public float value; // 0x34
	public Action<float> onChange; // 0x38
	public RectTransform track; // 0x40
	public RectTransform fill; // 0x48
	public RectTransform knob; // 0x50
	private Image knobRing; // 0x58
	private float knobScale; // 0x60

	// Methods

	public void .ctor(RectTransform area, RectTransform track, RectTransform fill, RectTransform knob, Image knobRing)
	{
		UnityEngine_RectTransform_o **ppUVar1;

		this.knobScale = 1.0;
		this.page = -2;
		System_Object.ctor(this);
		ppUVar1 = &this.rt;
		*ppUVar1 = area;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar1 >> 0xc & 0x3f), ((ulong)ppUVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private float ValueAt(Vector2 areaLocal)
	{
		UnityEngine_RectTransform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Rect_o UVar7;

		if (this.rt != null) {
			__this_00 = this.track;
			UVar6.z = 0.0;
			UVar6._0_8_ = areaLocal;
			uVar5 = 0;
			uVar4 = 0;
			UVar6 = UnityEngine_Transform.TransformPoint(this.rt,UVar6);
			if (__this_00 != null) {
				UVar6 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar6);
				if (this.track != null) {
					UVar7 = UnityEngine_RectTransform.get_rect(this.track);
					fVar2 = UVar7.m_XMin;
					if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
						func_0x02615088(fVar2,CONCAT44(uVar4,UVar7.m_YMin),CONCAT44(uVar5,UVar7.m_Width), UVar7.m_Height);
					}
					if (this.track != null) {
						UVar7 = UnityEngine_RectTransform.get_rect(this.track);
						fVar1 = UVar7.m_XMin + UVar7.m_Width;
						fVar3 = 0.0;
						if (((fVar2 != fVar1) && (fVar2 = (UVar6.x - fVar2) / (fVar1 - fVar2), 0.0 <= fVar2)) && (fVar3 = 1.0, fVar2 <= 1.0)) {
							fVar3 = fVar2;
						}
						return this.min + (this.max - this.min) * fVar3;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public override void OnPress(Vector2 local)
	{
		long lVar1;
		ulonglong *puVar2;
		float fVar3;
		bool bVar4;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Action_float__o *pSVar5;
		Il2CppClass *pIVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_XR_InputDevice_o UStack_30;

		SunsetCourt_UIFeedback.Press();
		SunsetCourt_UIKit_Slider.ValueAt(this,local,method_01);
		fVar10 = this.value;
		pSVar5 = this.onChange;
		fVar8 = fVar10;
		if (pSVar5 != null) {
			(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
			fVar8 = this.value;
		}
		fVar7 = ABS(fVar10);
		if (ABS(fVar10) <= ABS(fVar8)) {
			fVar7 = ABS(fVar8);
		}
		fVar9 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar3 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar9) {
			fVar3 = fVar9;
		}
		if (fVar3 <= ABS(fVar8 - fVar10)) {
			fVar8 = UnityEngine_Time.get_unscaledTime();
			if (fVar8 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc < 0.05) {
				return;
			}
			fVar8 = UnityEngine_Time.get_unscaledTime();
			*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc = fVar8;
			SunsetCourt_UIFeedback.Play(0x21,0.14,1.25,method_02);
			pIVar6 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pIVar6,null);
			if (bVar4) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar4 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar4) {
					pIVar6 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if (*(char *)&pIVar6.vtable[7].methodPtr != '\0') {
						lVar1 = 0x278;
						if ((SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.offset & 1) == 0) {
							lVar1 = 0x288;
						}
						puVar2 = (ulonglong *)((long)&pIVar6.image + lVar1);
						UStack_30._8_8_ = puVar2[1];
						UStack_30.m_DeviceId = *puVar2;
						bVar4 = UnityEngine_XR_InputDevice.get_isValid(&UStack_30);
						if (bVar4) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(&UStack_30,0,0.06,0.008);
						}
					}
					return;
				}
			}
			return;
		}
		return;
	}

	public override void OnDrag(Vector2 local)
	{
		float fVar1;
		bool bVar2;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		System_Action_float__o *pSVar3;
		Il2CppClass *pIVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		SunsetCourt_UIKit_Slider.ValueAt(this,local,method);
		fVar8 = this.value;
		pSVar3 = this.onChange;
		fVar6 = fVar8;
		if (pSVar3 != null) {
			(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			fVar6 = this.value;
		}
		fVar5 = ABS(fVar8);
		if (ABS(fVar8) <= ABS(fVar6)) {
			fVar5 = ABS(fVar6);
		}
		fVar7 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar1 = fVar5 * 1e-06;
		if (fVar5 * 1e-06 <= fVar7) {
			fVar1 = fVar7;
		}
		if (ABS(fVar6 - fVar8) < fVar1) {
			return;
		}
		fVar6 = UnityEngine_Time.get_unscaledTime();
		if (fVar6 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc < 0.05) {
			return;
		}
		fVar6 = UnityEngine_Time.get_unscaledTime();
		*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc = fVar6;
		SunsetCourt_UIFeedback.Play(0x21,0.14,1.25,method_01);
		pIVar4 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar2) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar2 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar2) {
				pIVar4 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if ((*(char *)&pIVar4.vtable[7].methodPtr != '\0') && (bVar2 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar2)) {
					UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.06,0.008);
				}
				return;
			}
		}
		return;
	}

	public override void OnRelease(bool inside)
	{
		bool bVar1;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *method_02;
		long lVar2;
		float fVar3;
		float fVar4;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (fVar3 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets[1].interfaceType < 0.03)
		{
			return;
		}
		fVar3 = UnityEngine_Time.get_unscaledTime();
		*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets[1].interfaceType = fVar3;
		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 = func_0x02615088();
		}
		fVar3 = SunsetCourt_GameSettings.get_UiVolume(method_01);
		fVar3 = fVar3 * 0.3;
		if (fVar3 <= 0.002) {
			return;
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		SunsetCourt_Sfx.Fire(x,9,fVar3,1.0,method_02);
		fVar4 = 0.0;
		if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (x != null) {
			lVar2 = x.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(x,0);
			}
			if (pcRam00000000063b7a68 == (code *)0x0) {
				pcRam00000000063b7a68 = (code *)func_0x02614fa0(&UNK_01156375 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam00000000063b7a68)(fVar4,lVar2);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private void Set(float v)
	{
		float fVar1;
		bool bVar2;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Action_float__o *pSVar3;
		Il2CppClass *pIVar4;
		float fVar5;
		undefined4 in_register_00005004;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar8 = this.value;
		pSVar3 = this.onChange;
		fVar6 = fVar8;
		if (pSVar3 != null) {
			(*(code *)pSVar3.invoke_impl) (CONCAT44(in_register_00005004,v),pSVar3.method_code,pSVar3.method);
			fVar6 = this.value;
			method = extraout_x1;
		}
		fVar5 = ABS(fVar8);
		if (ABS(fVar8) <= ABS(fVar6)) {
			fVar5 = ABS(fVar6);
		}
		fVar7 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar1 = fVar5 * 1e-06;
		if (fVar5 * 1e-06 <= fVar7) {
			fVar1 = fVar7;
		}
		if (ABS(fVar6 - fVar8) < fVar1) {
			return;
		}
		fVar6 = UnityEngine_Time.get_unscaledTime();
		if (fVar6 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc < 0.05) {
			return;
		}
		fVar6 = UnityEngine_Time.get_unscaledTime();
		*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc = fVar6;
		SunsetCourt_UIFeedback.Play(0x21,0.14,1.25,method_01);
		pIVar4 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar2) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar2 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar2) {
				pIVar4 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if ((*(char *)&pIVar4.vtable[7].methodPtr != '\0') && (bVar2 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar2)) {
					UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.06,0.008);
				}
				return;
			}
		}
		return;
	}

	public void Show(float v)
	{
		long lVar1;
		UnityEngine_RectTransform_o *pUVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Rect_o UVar6;
		UnityEngine_Rect_o UVar7;

		fVar3 = this.min;
		this.value = v;
		fVar4 = 0.0;
		if (((fVar3 != this.max) && (fVar3 = (v - fVar3) / (this.max - fVar3), 0.0 <= fVar3)) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (this.track != null) {
			UVar6 = UnityEngine_RectTransform.get_rect(this.track);
			if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UVar6.m_XMin,UVar6.m_YMin,UVar6.m_Width,UVar6.m_Height);
			}
			if (this.track != null) {
				pUVar2 = this.fill;
				UVar7 = UnityEngine_RectTransform.get_rect(this.track);
				fVar4 = fVar4 * UVar6.m_Width;
				fVar3 = UVar7.m_Height;
				if (UVar7.m_Height <= fVar4) {
					fVar3 = fVar4;
				}
				if (this.fill != null) {
					UVar5 = UnityEngine_RectTransform.get_sizeDelta(this.fill);
					if (pUVar2 != null) {
						UVar5.x = fVar3;
						UnityEngine_RectTransform.set_sizeDelta(pUVar2,UVar5);
						if (this.track != null) {
							pUVar2 = this.knob;
							UnityEngine_RectTransform.get_anchoredPosition(this.track);
							if ((this.knob != null) && (UnityEngine_RectTransform.get_anchoredPosition(this.knob), pUVar2 != null)) {
								if (pUVar2 == null) {
									ThrowNullReferenceException(0,0);
								}
								lVar1 = pUVar2.m_CachedPtr;
								if (lVar1 == 0) {
									FUN_05931ee8(pUVar2,0);
								}
								if (pcRam00000000063ba2b0 == (code *)0x0) {
									pcRam00000000063ba2b0 = (code *)func_0x02614fa0(&UNK_011661d4 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
								}
								(*pcRam00000000063ba2b0)(lVar1,&stack0xffffffffffffffe8);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public override void Refresh(float dt)
	{
		bool bVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		UnityEngine_UI_Image_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float in_s3;
		float fVar8;
		UnityEngine_Vector3_o value;
		undefined1 auVar9 [16];
		float fVar7;

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		if (this.Pressed == false) {
			value.x = 1.0;
			if (this.Hover != false) {
				value.x = 1.08;
			}
		}
		else {
			value.x = 1.18;
		}
		fVar8 = this.knobScale;
		fVar4 = (float)func_0x05c33a20(dt * -20.0,auVar9._0_8_,auVar9._8_8_);
		fVar4 = 1.0 - fVar4;
		fVar7 = 0.0;
		if ((0.0 <= fVar4) && (fVar7 = fVar4, 1.0 < fVar4)) {
			fVar7 = 1.0;
		}
		value.x = fVar8 + (value.x - fVar8) * fVar7;
		this.knobScale = value.x;
		if (this.knob != null) {
			value.y = value.x;
			value.z = 1.0;
			fVar7 = 1.0;
			UnityEngine_Transform.set_localScale(this.knob,value);
			pUVar3 = this.knobRing;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
				return;
			}
			pUVar3 = this.knobRing;
			if (pUVar3 != null) {
				fVar8 = (float)(*(code *)(pUVar3.klass.vtable)._21_unknown.method) (pUVar3,(pUVar3.klass.vtable)._22_get_color.methodPtr);
				if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar2 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
				if (this.Pressed == false) {
					fVar5 = 0.0;
					if (this.Hover != false) {
						fVar5 = 0.28;
					}
				}
				else {
					fVar5 = 0.28;
				}
				fVar6 = 0.0;
				if ((0.0 <= fVar4) && (fVar6 = fVar4, 1.0 < fVar4)) {
					fVar6 = 1.0;
				}
				(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (fVar8 + (*(float *)&pIVar2[0xb].interfaceType - fVar8) * fVar6, value.x + (*(float *)((long)&pIVar2[0xb].interfaceType + 4) - value.x) * fVar6, fVar7 + ((float)pIVar2[0xb].offset - fVar7) * fVar6,in_s3 + (fVar5 - in_s3) * fVar6,pUVar3,(pUVar3.klass.vtable)._23_set_color.methodPtr);
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
public class UIKit.Toggle : UIKit.Widget // TypeDefIndex: 2657
{
	// Fields
	public bool value; // 0x2C
	public Action<bool> onChange; // 0x30
	public Image track; // 0x38
	public Image knob; // 0x40
	public Color onColor; // 0x48
	public Color offColor; // 0x58
	private float pos; // 0x68

	// Methods

	public void .ctor(RectTransform rt, Image track, Image knob)
	{
		int iVar1;
		undefined4 uVar2;
		UnityEngine_RectTransform_o **ppUVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		Il2CppClass *pIVar5;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
		iVar1 = pIVar4[0xb].offset;
		uVar2 = *(undefined4 *)&pIVar4[0xb].field_0xc;
		pIVar5 = pIVar4[0xb].interfaceType;
		(this.offColor).b = 1.0;
		(this.offColor).a = 0.16;
		(this.offColor).r = 1.0;
		(this.offColor).g = 1.0;
		(this.onColor).b = (float)iVar1;
		(this.onColor).a = (float)uVar2;
		*(Il2CppClass **)&this.onColor = pIVar5;
		this.page = -2;
		System_Object.ctor(this);
		ppUVar3 = &this.rt;
		*ppUVar3 = rt;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar3 >> 0xc & 0x3f), ((ulong)ppUVar3 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public override void OnRelease(bool inside)
	{
		System_Action_bool__o *pSVar1;

		if (inside) {
			SunsetCourt_UIFeedback.Toggle(this.value == false);
			pSVar1 = this.onChange;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,this.value == false,pSVar1.method);
				return;
			}
		}
		return;
	}

	public override void Refresh(float dt)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *pUVar2;
		UnityEngine_UI_Image_o *pUVar3;
		UnityEngine_RectTransform_o *__this_00;
		MethodInfo *extraout_x1;
		long lVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined8 in_d2;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Rect_o UVar20;
		UnityEngine_Rect_o UVar21;
		UnityEngine_Vector2_o value;

		uVar17 = (undefined4)((ulong)in_d2 >> 0x20);
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		bVar1 = SunsetCourt_GameSettings.get_ReduceMotion();
		if (bVar1) {
			fVar10 = 0.0;
			if (this.value != false) {
				fVar10 = 1.0;
			}
		}
		else {
			fVar19 = dt / 0.2;
			fVar5 = 0.0;
			if (this.value != false) {
				fVar5 = 1.0;
			}
			fVar16 = this.pos;
			fVar10 = -fVar19;
			if (0.0 <= fVar5 - fVar16) {
				fVar10 = fVar19;
			}
			uVar17 = 0;
			fVar10 = fVar16 + fVar10;
			if (ABS(fVar5 - fVar16) <= fVar19) {
				fVar10 = fVar5;
			}
		}
		uVar12 = 0;
		this.pos = fVar10;
		if (this.rt != null) {
			UVar20 = UnityEngine_RectTransform.get_rect(this.rt);
			if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UVar20.m_XMin,CONCAT44(uVar12,UVar20.m_YMin),CONCAT44(uVar17,UVar20.m_Width), UVar20.m_Height);
			}
			if (this.rt != null) {
				UVar21 = UnityEngine_RectTransform.get_rect(this.rt);
				if (this.knob != null) {
					fVar19 = fVar10 * fVar10 * (3.0 - (fVar10 + fVar10));
					pUVar2 = UnityEngine_UI_Graphic.get_rectTransform(this.knob);
					fVar5 = 0.0;
					if ((0.0 <= fVar19) && (fVar5 = fVar19, 1.0 < fVar19)) {
						fVar5 = 1.0;
					}
					if (pUVar2 != null) {
						fVar16 = UVar20.m_Width * 0.5;
						fVar10 = UVar21.m_Height * 0.5;
						fVar18 = fVar10 - fVar16;
						value.x = fVar18 + ((fVar16 - fVar10) - fVar18) * fVar5;
						value.y = 0.0;
						UnityEngine_RectTransform.set_anchoredPosition(pUVar2,value);
						pUVar3 = this.track;
						fVar5 = 0.0;
						if ((0.0 <= fVar19) && (fVar5 = fVar19, 1.0 < fVar19)) {
							fVar5 = 1.0;
						}
						if (pUVar3 != null) {
							uVar8 = (this.offColor).b;
							uVar9 = (this.offColor).a;
							uVar6 = (this.offColor).r;
							uVar7 = (this.offColor).g;
							uVar14 = (this.onColor).b;
							uVar15 = (this.onColor).a;
							uVar11 = (this.onColor).r;
							uVar13 = (this.onColor).g;
							fVar19 = (float)uVar7 + ((float)uVar13 - (float)uVar7) * fVar5;
							(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (CONCAT44(fVar19,(float)uVar6 + ((float)uVar11 - (float)uVar6) * fVar5),fVar19,(float)uVar8 + ((float)uVar14 - (float)uVar8) * fVar5, (float)uVar9 + ((float)uVar15 - (float)uVar9) * fVar5,pUVar3, (pUVar3.klass.vtable)._23_set_color.methodPtr);
							if (this.knob != null) {
								pUVar2 = UnityEngine_UI_Graphic.get_rectTransform(this.knob);
								if ((this.knob != null) && (__this_00 = UnityEngine_UI_Graphic.get_rectTransform(this.knob), __this_00 != null)) {
									UnityEngine_Transform.get_localScale(__this_00);
									func_0x05c33a20(dt * -20.0);
									if (pUVar2 != null) {
										if (pUVar2 == null) {
											ThrowNullReferenceException(0,0);
										}
										lVar4 = pUVar2.m_CachedPtr;
										if (lVar4 == 0) {
											FUN_05931ee8(pUVar2,0);
										}
										if (pcRam00000000063ba338 == (code *)0x0) {
											pcRam00000000063ba338 = (code *)func_0x02614fa0(&UNK_011b1209 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
										}
										(*pcRam00000000063ba338)(lVar4,&stack0xffffffffffffffd4);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: SunsetCourt
[Extension]
public static class UIKit // TypeDefIndex: 2658
{
	// Fields
	public static readonly Color Panel; // 0x0
	public static readonly Color Surface; // 0x10
	public static readonly Color SurfaceHover; // 0x20
	public static readonly Color SurfacePress; // 0x30
	public static readonly Color Field; // 0x40
	public static readonly Color Stroke; // 0x50
	public static readonly Color Text; // 0x60
	public static readonly Color TextDim; // 0x70
	public static readonly Color TextFaint; // 0x80
	public static readonly Color AccentA; // 0x90
	public static readonly Color AccentB; // 0xA0
	public static readonly Color Accent; // 0xB0
	private static Sprite rounded; // 0xC0
	private static Sprite circle; // 0xC8
	private static Sprite shadow; // 0xD0
	private static Sprite gradient; // 0xD8
	private static Sprite gradientCircle; // 0xE0
	private static Sprite outline; // 0xE8
	private static Sprite gloss; // 0xF0
	private static Sprite flame; // 0xF8
	private static TMP_FontAsset font; // 0x100
	private static TMP_FontAsset heavy; // 0x108
	private static TMP_FontAsset body; // 0x110
	private static float labelScale; // 0x118
	private static float titleScale; // 0x11C
	private const int RTex = 128;
	private const int RRad = 60;
	private const int RBorder = 62;
	private static readonly Dictionary<int, Sprite> panelSprites; // 0x120
	private static Shader pictureShader; // 0x128

	// Properties
	public static TMP_FontAsset BodyFont { get; }
	public static TMP_FontAsset Font { get; }
	public static TMP_FontAsset Heavy { get; }
	public static Sprite Rounded { get; }
	public static Sprite Gradient { get; }
	public static Sprite Circle { get; }
	public static Sprite GradientCircle { get; }
	public static Sprite Shadow { get; }
	public static Sprite Outline { get; }
	public static Sprite Gloss { get; }
	public static Sprite Flame { get; }

	// Methods

	public static TMP_FontAsset get_BodyFont()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar2) {
			pIVar3 =  UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Roboto-Bold SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0x11,pIVar3);
		}
		bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].interfaceType, 0x0);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIKit.get_Font(0x1);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0x11,pIVar3);
		}
		return SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].interfaceType;
	}

	public static TMP_FontAsset get_Font()
	{
		bool bVar1;
		SunsetCourt_UIKit_c *pSVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
		pSVar2 = SunsetCourt_UIKit_TypeInfo;
		if (bVar1) {
			pIVar3 =  UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Oswald-Bold SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar2 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType = pIVar3;
			func_0x02614f88(pSVar2.interfaceOffsets + 0x10,pIVar3);
			bVar1 = UnityEngine_Object.op_Inequality( SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType, 0x0);
			pSVar2 = SunsetCourt_UIKit_TypeInfo;
			if (bVar1) {
				SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].offset = 0x3f6147ae;
			}
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar2.interfaceOffsets[0x10].interfaceType, 0x0);
		if (bVar1) {
			pIVar3 =  UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Roboto-Bold SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar2 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType = pIVar3;
			func_0x02614f88(pSVar2.interfaceOffsets + 0x10,pIVar3);
		}
		bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType, 0x0);
		if (bVar1) {
			pIVar3 = TMPro_TMP_Settings.get_defaultFontAsset();
			pSVar2 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType = pIVar3;
			func_0x02614f88(pSVar2.interfaceOffsets + 0x10,pIVar3);
		}
		bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType, 0x0);
		if (bVar1) {
			pIVar3 =  UnityEngine_Resources.Load<__Canon>("Fonts & Materials/LiberationSans SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar2 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType = pIVar3;
			func_0x02614f88(pSVar2.interfaceOffsets + 0x10,pIVar3);
		}
		return SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].interfaceType;
	}

	public static TMP_FontAsset get_Heavy()
	{
		bool bVar1;
		System___Canon_o *pSVar2;
		TMPro_TMP_FontAsset_o *pTVar3;
		SunsetCourt_UIKit_c *pSVar4;
		UnityEngine_Object_o *x;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		pSVar4 = SunsetCourt_UIKit_TypeInfo;
		if (bVar1) {
			pSVar2 = UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Anton SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar4 = SunsetCourt_UIKit_TypeInfo;
			*(System___Canon_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pSVar2;
			func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pSVar2);
			bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset, 0x0);
			pSVar4 = SunsetCourt_UIKit_TypeInfo;
			if (bVar1) {
				*(undefined4 *)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].field_0xc = 0x3f7ae148;
			}
		}
		bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **)&pSVar4.interfaceOffsets[0x10].offset, 0x0);
		if (bVar1) {
			pSVar2 = UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Roboto-Black SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			pSVar4 = SunsetCourt_UIKit_TypeInfo;
			*(System___Canon_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pSVar2;
			func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pSVar2);
		}
		bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset, 0x0);
		if (bVar1) {
			pTVar3 = SunsetCourt_UIKit.get_Font(0x1);
			pSVar4 = SunsetCourt_UIKit_TypeInfo;
			*(TMPro_TMP_FontAsset_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pTVar3;
			func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pTVar3);
		}
		return *(TMPro_TMP_FontAsset_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset;
	}

	public static Sprite get_Rounded()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *in_x3;
		Il2CppClass *pIVar3;
		UnityEngine_Color_o c;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].interfaceType;
		}
		else {
			c.b = 1.0;
			c.a = 1.0;
			c.r = 1.0;
			c.g = 1.0;
			pIVar3 =  SunsetCourt_UIKit.MakeRounded(0x80,0x3c,c,(System_Nullable_bool__o)0x0,in_x3);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xc,pIVar3);
		}
		return pIVar3;
	}

	public static Sprite get_Gradient()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;
		UnityEngine_Color_o c;
		System_Nullable_bool__o aSStack_14 [2];

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].offset;
		}
		else {
			aSStack_14[0].hasValue = false;
			aSStack_14[0].value = false;
			System_Nullable<bool>.ctor(aSStack_14,true,null);
			c.b = 1.0;
			c.a = 1.0;
			c.r = 1.0;
			c.g = 1.0;
			pUVar3 = SunsetCourt_UIKit.MakeRounded(0x80,0x3c,c,aSStack_14[0],in_x3);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xd].offset,pUVar3);
		}
		return pUVar3;
	}

	public static Sprite get_Circle()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].offset;
		}
		else {
			pUVar3 = SunsetCourt_UIKit.MakeCircle(false,method_00);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xc].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xc].offset,pUVar3);
		}
		return pUVar3;
	}

	public static Sprite get_GradientCircle()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIKit.MakeCircle(true,method_00);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xe,pIVar3);
		}
		return pIVar3;
	}

	public static Sprite get_Shadow()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIKit.MakeShadow((ulong)bVar2);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xd].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xd,pIVar3);
		}
		return pIVar3;
	}

	public static Sprite get_Outline()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].offset;
		}
		else {
			pUVar3 = SunsetCourt_UIKit.MakeShape(0,method_00);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xe].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xe].offset,pUVar3);
		}
		return pUVar3;
	}

	public static Sprite get_Gloss()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIKit.MakeShape(1,method_00);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xf,pIVar3);
		}
		return pIVar3;
	}

	public static Sprite get_Flame()
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].offset;
		}
		else {
			pUVar3 = SunsetCourt_UIKit.MakeShape(2,method_00);
			pSVar1 = SunsetCourt_UIKit_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0xf].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xf].offset,pUVar3);
		}
		return pUVar3;
	}

	private static Sprite MakeShape(int kind)
	{
		UnityEngine_Vector4_o border;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		bool bVar2;
		long lVar3;
		long lVar4;
		float *pfVar5;
		long lVar6;
		float *pfVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		Il2CppClass *pIVar13;
		Il2CppClass *pIVar14;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIKit_TypeInfo,method);
		}
		this = SunsetCourt_UIKit.NewTex(0x80,0x80,in_x2);
		colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x4000);
		lVar3 = 0;
		lVar4 = 0;
		bVar2 = false;
		pIVar14 = NEON_fmov(0x3f800000,4);
		pfVar5 = &colors[0].a;
		do {
			lVar6 = 0;
			fVar8 = ((float)(int)lVar4 + -64.0) * 0.015625;
			fVar9 = 1.0;
			if (fVar8 <= 1.0) {
				fVar9 = fVar8;
			}
			fVar10 = ABS((float)(int)lVar4 + 0.5 + -64.0) + -4.0;
			if (fVar10 <= 0.0) {
				fVar10 = 0.0;
			}
			fVar11 = 0.0;
			if (0.0 <= fVar8) {
				fVar11 = fVar9;
			}
			pfVar7 = pfVar5;
			do {
				fVar9 = ABS((float)(int)lVar6 + 0.5 + -64.0) + -4.0;
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				fVar8 = SQRT(fVar10 * fVar10 + fVar9 * fVar9);
				fVar12 = (60.0 - fVar8) + 0.5;
				fVar9 = 0.0;
				if ((0.0 <= fVar12) && (fVar9 = fVar12, 1.0 < fVar12)) {
					fVar9 = 1.0;
				}
				fVar12 = fVar11 * fVar11;
				if (kind == 1) {
		LAB_0296da70:
					fVar9 = fVar9 * fVar12;
					fVar8 = 1.0;
					pIVar13 = pIVar14;
				}
				else {
					if (kind == 0) {
						fVar8 = fVar8 + -56.4 + 0.5;
						fVar12 = 0.0;
						if ((0.0 <= fVar8) && (fVar12 = fVar8, 1.0 < fVar8)) {
							fVar12 = 1.0;
						}
						goto LAB_0296da70;
					}
					if (!bVar2) {
						if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					pIVar13 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets[0xe].interfaceType;
					fVar8 = (float)SunsetCourt_UITheme_TypeInfo.interfaceOffsets[0xe].offset;
				}
				if (colors == null) goto LAB_0296db84;
				lVar6 = lVar6 + 1;
				*(Il2CppClass **)(pfVar7 + -3) = pIVar13;
				pfVar7[-1] = fVar8;
				*pfVar7 = fVar9;
				pfVar7 = pfVar7 + 4;
			} while (lVar6 != 0x80);
			lVar4 = lVar4 + 1;
			lVar3 = lVar3 + 0x80;
			pfVar5 = pfVar5 + 0x200;
		} while (lVar4 != 0x80);
		if (this != null) {
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			border.z = 62.0;
			border.w = 62.0;
			border.x = 62.0;
			border.y = 62.0;
			pUVar1 = UnityEngine_Sprite.Create(this,(UnityEngine_Rect_o)(ZEXT816(0x4300000043000000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0,border);
			return pUVar1;
		}
		LAB_0296db84:
		ThrowNullReferenceException();
	}

	public static Sprite PanelSprite(float w, float h, float radius)
	{
		int key;
		UnityEngine_Object_o *x;
		bool bVar1;
		Il2CppClass *pIVar2;
		UnityEngine_Sprite_o *value;
		MethodInfo *method_00;
		double dVar3;
		double dVar4;
		double dVar5;
		UnityEngine_Object_o *pUStack_60;
		double dStack_58;

		method_00 = &pUStack_60;
		pUStack_60 = 0x0;
		dVar5 = (double)(w * 0.5);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar3 = (double)func_0x05c33aa0(dVar5,&dStack_58);
		if (0.0 <= w * 0.5) {
			if (dVar3 == 0.5) {
				dVar5 = 1.0;
				goto LAB_0296ded8;
			}
			dVar3 = (double)(long)(dVar5 + 0.5);
		}
		else if (dVar3 == -0.5) {
			dVar5 = -1.0;
		LAB_0296ded8:
			dVar3 = dStack_58;
			if (((long)dStack_58 & 1U) != 0) {
				dVar3 = dStack_58 + dVar5;
			}
		}
		else {
			dVar3 = (double)(long)(dVar5 + -0.5);
		}
		dVar5 = (double)(h * 0.5);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar4 = (double)func_0x05c33aa0(dVar5,&dStack_58);
		if (0.0 <= h * 0.5) {
			if (dVar4 != 0.5) {
				dVar4 = (double)(long)(dVar5 + 0.5);
				goto LAB_0296dfa8;
			}
			dVar5 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dVar4 = (double)(long)(dVar5 + -0.5);
				goto LAB_0296dfa8;
			}
			dVar5 = -1.0;
		}
		dVar4 = dStack_58;
		if (((long)dStack_58 & 1U) != 0) {
			dVar4 = dStack_58 + dVar5;
		}
		LAB_0296dfa8:
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar2 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].interfaceType;
		if (pIVar2 != null) {
			key = (int)dVar4 + (int)dVar3 * 10000;
			bVar1 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(pIVar2,key, (System___Canon_o **)&pUStack_60,  Method_System_Collections_Generic_Dictionary<int,_Sprite>_TryGetValue__);
			x = pUStack_60;
			if (bVar1) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					return pUStack_60;
				}
			}
			value = SunsetCourt_UIKit.MakePanelSprite((int)dVar3,(int)dVar4,radius,method_00);
			pIVar2 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].interfaceType;
			if (pIVar2 != null) {
				System_Collections_Generic_Dictionary<int,___Canon>.set_Item(pIVar2,key, value,  Method_System_Collections_Generic_Dictionary<int,_Sprite>_set_Item__);
				return value;
			}
		}
		ThrowNullReferenceException();
	}

	private static Sprite MakePanelSprite(int tw, int th, float radius)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar3;
		MethodInfo *in_x4;
		uint uVar4;
		ulong uVar5;
		ulong uVar6;
		long lVar7;
		UnityEngine_Color_o UVar8;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.NewTex(tw,th,method);
		colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,th * tw);
		if (0 < th) {
			uVar4 = 0;
			uVar5 = 0;
			bVar2 = false;
			do {
				if (0 < tw) {
					lVar7 = (ulong)uVar4 << 0x20;
					uVar6 = 0;
					do {
						if (!bVar2) {
							if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						UVar8 = SunsetCourt_UIRetro.PanelColor((int)uVar6,(int)uVar5,tw,th,radius * 0.5,in_x4);
						if (colors == null) goto LAB_0296e26c;
						lVar1 = lVar7 >> 0x1c;
						uVar6 = uVar6 + 1;
						lVar7 = lVar7 + 0x100000000;
						*(float *)((long)&colors[0].r + lVar1) = UVar8.r;
						*(float *)((long)&colors[0].g + lVar1) = UVar8.g;
						*(float *)((long)&colors[0].b + lVar1) = UVar8.b;
						*(float *)((long)&colors[0].a + lVar1) = UVar8.a;
					} while ((uint)tw != uVar6);
				}
				uVar5 = uVar5 + 1;
				uVar4 = uVar4 + tw;
			} while (uVar5 != (uint)th);
		}
		if (this != null) {
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			pUVar3 =  FUN_058c2dac(0,0,(float)tw,(float)th,0x3f000000,0x3f000000,0x42c80000,this,0,1,0,0);
			return pUVar3;
		}
		LAB_0296e26c:
		ThrowNullReferenceException();
	}

	private static Texture2D NewTex(int w, int h)
	{
		UnityEngine_Texture_o *this;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,w,h,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Texture.set_anisoLevel(this,4);
			UnityEngine_Object.set_hideFlags(this,0x34);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static Color Grad(float u)
	{
		if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
			func_0x02615088(u);
		}
		return *(SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 0xe);
	}

	private static Sprite MakeRounded(int size, int radius, Color c, Nullable<bool> grad)
	{
		long lVar1;
		undefined1 auVar2 [16];
		UnityEngine_Vector4_o border;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar3;
		MethodInfo *method_00;
		uint uVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		long lVar6;
		ulong uVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;

		method_00 = (ulong)(ushort)grad;
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.NewTex(size,size,method_00);
		colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,size * size);
		if (0 < size) {
			uVar4 = 0;
			uVar7 = 0;
			fVar14 = (float)size / 2.0;
			fVar15 = fVar14 - (float)radius;
			do {
				uVar8 = 0;
				lVar6 = (ulong)uVar4 << 0x20;
				fVar9 = ABS(((float)(int)uVar7 + 0.5) - fVar14) - fVar15;
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				do {
					fVar10 = ABS(((float)(int)uVar8 + 0.5) - fVar14) - fVar15;
					if (fVar10 <= 0.0) {
						fVar10 = 0.0;
					}
					fVar11 = ((float)radius - SQRT(fVar9 * fVar9 + fVar10 * fVar10)) + 0.5;
					fVar10 = 0.0;
					if ((0.0 <= fVar11) && (fVar10 = fVar11, 1.0 < fVar11)) {
						fVar10 = 1.0;
					}
					fVar11 = c.r;
					fVar12 = c.b;
					fVar13 = c.g;
					if (((ushort)grad & 0xff00) != 0) {
						if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar5 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
						fVar11 = *(float *)&pIVar5[0xe].interfaceType;
						fVar13 = *(float *)((long)&pIVar5[0xe].interfaceType + 4);
						fVar12 = (float)pIVar5[0xe].offset;
					}
					if (colors == null) goto LAB_0296d010;
					lVar1 = lVar6 >> 0x1c;
					uVar8 = uVar8 + 1;
					lVar6 = lVar6 + 0x100000000;
					*(float *)((long)&colors[0].r + lVar1) = fVar11;
					*(float *)((long)&colors[0].g + lVar1) = fVar13;
					*(float *)((long)&colors[0].b + lVar1) = fVar12;
					*(float *)((long)&colors[0].a + lVar1) = fVar10;
				} while ((uint)size != uVar8);
				uVar7 = uVar7 + 1;
				uVar4 = uVar4 + size;
			} while (uVar7 != (uint)size);
		}
		if (this != null) {
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			border.z = 62.0;
			border.w = 62.0;
			border.x = 62.0;
			border.y = 62.0;
			auVar2._4_4_ = (float)size;
			auVar2._0_4_ = (float)size;
			auVar2._8_8_ = 0;
			pUVar3 = UnityEngine_Sprite.Create(this,(UnityEngine_Rect_o)(auVar2 << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0,border);
			return pUVar3;
		}
		LAB_0296d010:
		ThrowNullReferenceException();
	}

	private static Sprite MakeCircle(bool grad)
	{
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		float *pfVar6;
		float *pfVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIKit_TypeInfo,method);
		}
		this = SunsetCourt_UIKit.NewTex(0x80,0x80,in_x2);
		colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x4000);
		lVar4 = 0;
		lVar5 = 0;
		pfVar6 = &colors[0].a;
		do {
			lVar3 = 0;
			fVar8 = (float)(int)lVar5 + 0.5 + -64.0;
			pfVar7 = pfVar6;
			do {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					if (!grad) goto LAB_0296d33c;
		LAB_0296d2fc:
					if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar2 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
					fVar9 = *(float *)&pIVar2[0xe].interfaceType;
					fVar11 = *(float *)((long)&pIVar2[0xe].interfaceType + 4);
					fVar10 = (float)pIVar2[0xe].offset;
				}
				else {
					if (grad) goto LAB_0296d2fc;
		LAB_0296d33c:
					fVar9 = 1.0;
					fVar11 = 1.0;
					fVar10 = 1.0;
				}
				fVar12 = (float)(int)lVar3 + 0.5 + -64.0;
				fVar13 = (63.0 - SQRT(fVar8 * fVar8 + fVar12 * fVar12)) + 0.5;
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
					fVar12 = 1.0;
				}
				if (colors == null) goto LAB_0296d448;
				lVar3 = lVar3 + 1;
				((pfVar7 + -3)).r = fVar9;
				pfVar7[-2] = fVar11;
				pfVar7[-1] = fVar10;
				*pfVar7 = fVar12;
				pfVar7 = pfVar7 + 4;
			} while (lVar3 != 0x80);
			lVar5 = lVar5 + 1;
			lVar4 = lVar4 + 0x80;
			pfVar6 = pfVar6 + 0x200;
		} while (lVar5 != 0x80);
		if (this != null) {
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			pUVar1 =  FUN_058c2dac(0,0,0x4300000043000000,0x4300000043000000,0x3f000000,0x3f000000,0x42c80000,this,0,1,0,0);
			return pUVar1;
		}
		LAB_0296d448:
		ThrowNullReferenceException();
	}

	private static Sprite MakeShadow()
	{
		UnityEngine_Vector4_o border;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		MethodInfo *in_x2;
		long lVar2;
		long lVar3;
		float *pfVar4;
		long lVar5;
		float *pfVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.NewTex(0x80,0x80,in_x2);
		colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x4000);
		lVar2 = 0;
		lVar3 = 0;
		uVar7 = NEON_fmov(0x3f800000,4);
		pfVar4 = &colors[0].a;
		do {
			lVar5 = 0;
			fVar8 = ABS((float)(int)lVar3 + 0.5 + -64.0) + -20.0 + 8.0;
			if (fVar8 <= 0.0) {
				fVar8 = 0.0;
			}
			pfVar6 = pfVar4;
			do {
				fVar9 = ABS((float)(int)lVar5 + 0.5 + -64.0) + -20.0 + 8.0;
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				fVar10 = SQRT(fVar8 * fVar8 + fVar9 * fVar9) / -52.0 + 1.0;
				fVar9 = 0.0;
				if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
					fVar9 = 1.0;
				}
				if (colors == null) goto LAB_0296d7dc;
				lVar5 = lVar5 + 1;
				((pfVar6 + -3)).r = (float)(int)uVar7;
				((pfVar6 + -3)).g = (float)(int)((ulong)uVar7 >> 0x20);
				pfVar6[-1] = 1.0;
				*pfVar6 = fVar9 * fVar9 * (3.0 - (fVar9 + fVar9));
				pfVar6 = pfVar6 + 4;
			} while (lVar5 != 0x80);
			lVar3 = lVar3 + 1;
			lVar2 = lVar2 + 0x80;
			pfVar4 = pfVar4 + 0x200;
		} while (lVar3 != 0x80);
		if (this != null) {
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			border.z = 62.0;
			border.w = 62.0;
			border.x = 62.0;
			border.y = 62.0;
			pUVar1 = UnityEngine_Sprite.Create(this,(UnityEngine_Rect_o)(ZEXT816(0x4300000043000000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0,border);
			return pUVar1;
		}
		LAB_0296d7dc:
		ThrowNullReferenceException();
	}

	public static RectTransform Rect(string name, Transform parent)
	{
		System_RuntimeTypeHandle_o handle;
		bool bVar1;
		int value;
		System_Type_array *components;
		System_Type_o *pSVar2;
		long lVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		undefined8 uVar4;

		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar2 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			components[0] = pSVar2;
			func_0x02614f88(components.m_Items,pSVar2);
			this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,name,components);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(parent,null);
			if (bVar1) {
				if ((parent == null) || (__this_00 = UnityEngine_Component.get_gameObject(parent), __this_00 == null)) goto LAB_0296e878;
				value = UnityEngine_GameObject.get_layer(__this_00);
			}
			else {
				value = 5;
			}
			if (this != null) {
				UnityEngine_GameObject.set_layer(this,value);
				__this_01 =  UnityEngine_GameObject.get_transform(this);
				if (__this_01 != null) {
					if (__this_01.klass == UnityEngine_RectTransform_TypeInfo) {
						UnityEngine_Transform.SetParent(__this_01,parent,false);
						return __this_01;
					}
					FUN_026156ac(__this_01);
				}
			}
		}
		LAB_0296e878:
		ThrowNullReferenceException();
	}

	[Extension]
	public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		if (rt != null) {
			UnityEngine_RectTransform.set_pivot(rt,anchor);
			UnityEngine_RectTransform.set_anchorMax(rt,anchor);
			UnityEngine_RectTransform.set_anchorMin(rt,anchor);
			UnityEngine_RectTransform.set_anchoredPosition(rt,pos);
			UnityEngine_RectTransform.set_sizeDelta(rt,size);
			return rt;
		}
		ThrowNullReferenceException();
	}

	[Extension]
	public static RectTransform Fill(RectTransform rt, float inset = 0)
	{
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;
		UnityEngine_Vector2_o value_01;

		if (rt != null) {
			UnityEngine_RectTransform.set_anchorMin(rt,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType);
			value.x = (float)UnityEngine_Vector2_TypeInfo.interfaceOffsets.offset;
			value.y = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.field_0xc;
			UnityEngine_RectTransform.set_anchorMax(rt,value);
			UnityEngine_RectTransform.set_pivot(rt,(UnityEngine_Vector2_o)0x3f0000003f000000);
			value_00.y = inset;
			value_00.x = inset;
			UnityEngine_RectTransform.set_offsetMin(rt,value_00);
			value_01.x = -inset;
			value_01.y = value_01.x;
			UnityEngine_RectTransform.set_offsetMax(rt,value_01);
			return rt;
		}
		ThrowNullReferenceException();
	}

	public static Image Box(string name, Transform parent, Color color, float radius, Sprite sprite)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *this;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_UI_Image_o *__this_01;
		UnityEngine_Sprite_o *method_00;

		method_00 = sprite;
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Rect(name,parent,method_00);
		if (((this != null) && (__this_00 = UnityEngine_Component.get_gameObject(this), __this_00 != null)) && (__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Image>__), __this_01 != null)) {
			(*(code *)(__this_01.klass.vtable)._24_get_raycastTarget.method) (__this_01,0,(__this_01.klass.vtable)._25_set_raycastTarget.methodPtr);
			(*(code *)(__this_01.klass.vtable)._22_get_color.method) (color.r,color.g,color.b,color.a,__this_01, (__this_01.klass.vtable)._23_set_color.methodPtr);
			if (radius <= 0.0) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(sprite,null);
				if (bVar1) {
					UnityEngine_UI_Image.set_sprite(__this_01,sprite);
				}
			}
			else {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(sprite,null);
				if (!bVar1) {
					sprite = SunsetCourt_UIKit.get_Rounded();
				}
				UnityEngine_UI_Image.set_sprite(__this_01,sprite);
				UnityEngine_UI_Image.set_type(__this_01,1);
				UnityEngine_UI_Image.set_pixelsPerUnitMultiplier(__this_01,60.0 / radius);
			}
			return __this_01;
		}
		ThrowNullReferenceException();
	}

	public static Image Ring(string name, Transform parent, Color color, float radius)
	{
		SunsetCourt_UIKit_c *method_00;
		UnityEngine_Sprite_o *sprite;
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *rt;
		MethodInfo *method_01;
		MethodInfo *in_x3;

		method_00 = SunsetCourt_UIKit_TypeInfo;
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		sprite = SunsetCourt_UIKit.get_Outline(method_00);
		this = SunsetCourt_UIKit.Box(name,parent,color,radius,sprite,in_x3);
		if (this != null) {
			rt = UnityEngine_UI_Graphic.get_rectTransform(this);
			SunsetCourt_UIKit.Fill(rt,0.0,method_01);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static RawImage Picture(string name, Transform parent, float w, float h, float radius, Vector3 shade)
	{
		SunsetCourt_UIKit_c *pSVar1;
		bool bVar2;
		UnityEngine_RectTransform_o *this;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_UI_RawImage_o *img;
		System___Canon_o *pSVar3;
		UnityEngine_Material_o *__this_01;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Shader_o *shader;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Rect(name,parent,method);
		if (((this != null) && (__this_00 = UnityEngine_Component.get_gameObject(this), __this_00 != null)) && (img =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00, Method_UnityEngine_GameObject_AddComponent<RawImage>__), img != null)) {
			(*(code *)(img.klass.vtable)._24_get_raycastTarget.method) (img,0,(img.klass.vtable)._25_set_raycastTarget.methodPtr);
			x = *(UnityEngine_Object_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].offset;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				pSVar3 = UnityEngine_Resources.Load<__Canon>("Shaders/UIRoundImage", Method_UnityEngine_Resources_Load<Shader>__);
				pSVar1 = SunsetCourt_UIKit_TypeInfo;
				*(System___Canon_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].offset = pSVar3;
				func_0x02614f88(&pSVar1.interfaceOffsets[0x12].offset,pSVar3);
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].offset, 0x0);
			if (bVar2) {
				shader = *(UnityEngine_Shader_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].offset;
				__this_01 = func_0x02615454(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(__this_01,shader);
				if (__this_01 == null) goto LAB_0296eed0;
				UnityEngine_Object.set_hideFlags(__this_01,0x14);
				value.y = h;
				value.x = w;
				value.z = radius;
				value.w = 0.0;
				UnityEngine_Material.SetVector(__this_01,"_Rect",value);
				value_00.w = 0.0;
				value_00._0_12_ = shade;
				UnityEngine_Material.SetVector(__this_01,"_Shade",value_00);
				method_00 = (img.klass.vtable)._33_set_material.methodPtr;
				(*(code *)(img.klass.vtable)._32_get_material.method)(img,__this_01);
			}
			SunsetCourt_UIKit.SetPicture(img,0x0,method_00);
			return img;
		}
		LAB_0296eed0:
		ThrowNullReferenceException();
	}

	public static void SetPicture(RawImage img, Texture tex)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *this;
		long lVar3;
		long lVar4;
		undefined4 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(tex,null);
		if (bVar1) {
			if (img == null) goto LAB_0296f0a8;
			bVar1 = UnityEngine_Object.op_Equality(img.m_Texture,tex);
			if (bVar1) {
				return;
			}
		}
		else if (img == null) goto LAB_0296f0a8;
		UnityEngine_UI_RawImage.set_texture(img,tex);
		bVar1 = UnityEngine_Object.op_Inequality(tex,null);
		uVar8 = 0x3f800000;
		if (!bVar1) {
			uVar8 = 0x3deb851f;
		}
		uVar7 = 0x3f800000;
		if (!bVar1) {
			uVar7 = 0x3db851ec;
		}
		uVar5 = 0x3f800000;
		if (!bVar1) {
			uVar5 = 0x3dae147b;
		}
		(*(code *)(img.klass.vtable)._22_get_color.method) (uVar5,uVar7,uVar8,0x3f800000,img,(img.klass.vtable)._23_set_color.methodPtr);
		bVar1 = UnityEngine_Object.op_Inequality(tex,null);
		if (bVar1) {
			x =  (*(code *)(img.klass.vtable)._31_get_defaultMaterial.method) (img,(img.klass.vtable)._32_get_material.methodPtr);
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				this =  (*(code *)(img.klass.vtable)._31_get_defaultMaterial.method) (img,(img.klass.vtable)._32_get_material.methodPtr);
				if (this != null) {
					bVar1 = UnityEngine_Material.HasProperty(this,"_TexAspect");
					if (!bVar1) {
						return;
					}
					lVar3 = (*(code *)(img.klass.vtable)._31_get_defaultMaterial.method) (img,(img.klass.vtable)._32_get_material.methodPtr);
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_GameMaps_TypeInfo);
					}
					fVar6 = SunsetCourt_GameMaps.PictureAspect(tex);
					if (lVar3 != 0) {
						iVar2 = UnityEngine_Shader.PropertyToID("_TexAspect","_TexAspect");
						if (lVar3 != 0) {
							lVar4 = *(long *)(lVar3 + 0x10);
							if (lVar4 == 0) {
								FUN_05931ee8(lVar3,0);
							}
							if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (pcRam00000000063b8f90 == (code *)0x0) {
								pcRam00000000063b8f90 = (code *)func_0x02614fa0(&UNK_011568bc /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
							}
							(*pcRam00000000063b8f90)(fVar6,lVar4,iVar2);
							return;
						}
						ThrowNullReferenceException();
					}
				}
		LAB_0296f0a8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static Image Glow(string name, Transform parent, Color color, float spread)
	{
		SunsetCourt_UIKit_c *method_00;
		UnityEngine_Sprite_o *sprite;
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *rt;
		MethodInfo *method_01;
		MethodInfo *in_x3;

		method_00 = SunsetCourt_UIKit_TypeInfo;
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		sprite = SunsetCourt_UIKit.get_Shadow(method_00);
		this = SunsetCourt_UIKit.Box(name,parent,color,0.0,sprite,in_x3);
		UnityEngine_UI_Image.set_type(this,1);
		UnityEngine_UI_Image.set_pixelsPerUnitMultiplier(this,62.0 / spread);
		rt = UnityEngine_UI_Graphic.get_rectTransform(this);
		SunsetCourt_UIKit.Fill(rt,-spread,method_01);
		return this;
	}

	public static TextMeshProUGUI Label(string name, Transform parent, string text, float size, Color color, bool bold = False, TextAlignmentOptions align = 4097, float spacing = 0)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *this;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshProUGUI_o *__this_01;
		TMPro_TMP_FontAsset_o *pTVar2;
		TMPro_TMP_FontAsset_o *y;
		System_String_o *method_00;

		method_00 = text;
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Rect(name,parent,method_00);
		if ((this != null) && (__this_00 = UnityEngine_Component.get_gameObject(this), __this_00 != null)) {
			__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
			pTVar2 = SunsetCourt_UIKit.get_Font(__this_01);
			y = TMPro_TMP_Settings.get_defaultFontAsset();
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar2,y);
			pTVar2 = SunsetCourt_UIKit.get_Font((ulong)bVar1);
			if (__this_01 != null) {
				TMPro_TMP_Text.set_font(__this_01,pTVar2);
				(*(code *)(__this_01.klass.vtable)._63_get_text.method) (__this_01,text,(__this_01.klass.vtable)._64_set_text.methodPtr);
				TMPro_TMP_Text.set_fontSize(__this_01, (float)SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].offset * size);
				(*(code *)(__this_01.klass.vtable)._22_get_color.method) (color.r,color.g,color.b,color.a,__this_01, (__this_01.klass.vtable)._23_set_color.methodPtr);
				TMPro_TMP_Text.set_fontStyle(__this_01,(uint)bold & (bVar1 ^ 0xffffffff));
				TMPro_TMP_Text.set_alignment(__this_01,align);
				TMPro_TMP_Text.set_characterSpacing(__this_01,spacing);
				TMPro_TMP_Text.set_textWrappingMode(__this_01,0);
				TMPro_TMP_Text.set_overflowMode(__this_01,0);
				(*(code *)(__this_01.klass.vtable)._24_get_raycastTarget.method) (__this_01,0,(__this_01.klass.vtable)._25_set_raycastTarget.methodPtr);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	public static TextMeshProUGUI Title(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align = 4097, float spacing = 0, bool italic = False)
	{
		TMPro_TextMeshProUGUI_o *this;
		TMPro_TMP_FontAsset_o *value;
		int value_00;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Label(name,parent,text,size,color,false,align,spacing,method);
		value = SunsetCourt_UIKit.get_Heavy(this);
		if (this != null) {
			TMPro_TMP_Text.set_font(this,value);
			TMPro_TMP_Text.set_fontSize(this, *(float *)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].field_0xc * size);
			value_00 = 2;
			if (!italic) {
				value_00 = 0;
			}
			TMPro_TMP_Text.set_fontStyle(this,value_00);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static TextMeshProUGUI Body(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align = 257, bool wrap = True)
	{
		TMPro_TextMeshProUGUI_o *this;
		TMPro_TMP_FontAsset_o *value;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Label(name,parent,text,size,color,false,align,0.2,method);
		value = SunsetCourt_UIKit.get_BodyFont(this);
		if (this != null) {
			TMPro_TMP_Text.set_font(this,value);
			TMPro_TMP_Text.set_fontSize(this,size);
			TMPro_TMP_Text.set_textWrappingMode(this,(uint)wrap);
			TMPro_TMP_Text.set_overflowMode(this,1);
			TMPro_TMP_Text.set_lineSpacing(this,4.0);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static Image Icon(string name, Transform parent, UIIcon icon, float size, Color color, Vector2 pos)
	{
		UnityEngine_Sprite_o *sprite;
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *rt;
		UnityEngine_Transform_o *extraout_x1;
		UnityEngine_Transform_o *extraout_x1_00;
		UnityEngine_Transform_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector2_o size_00;

		method_00 = parent;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		sprite = SunsetCourt_UIIcons.Get(icon,method_00);
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIKit_TypeInfo);
		}
		this = SunsetCourt_UIKit.Box(name,parent,color,0.0,sprite,method);
		if (this != null) {
			UnityEngine_UI_Image.set_preserveAspect(this,true);
			rt = UnityEngine_UI_Graphic.get_rectTransform(this);
			size_00.y = size;
			size_00.x = size;
			SunsetCourt_UIKit.Place(rt,(UnityEngine_Vector2_o)0x3f0000003f000000,pos,size_00,method_01);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static void SetIcon(Image img, UIIcon icon)
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Texture2D_o *pUVar5;
		UnityEngine_Sprite_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Texture2D_o *y;
		UnityEngine_Sprite_o **ppUVar6;
		UnityEngine_Object_o *x;
		float in_s2;
		float fVar7;
		float in_s3;
		float fVar8;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(img,null);
		if (!bVar1) {
			return;
		}
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		pUVar4 = SunsetCourt_UIIcons.Get(icon,method_00);
		ppUVar6 = &img.m_Sprite;
		x = *ppUVar6;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = UnityEngine_Object.op_Inequality(*ppUVar6,pUVar4);
			if (bVar1) {
				if (*ppUVar6 != null) {
					FUN_058c2578(*ppUVar6,0);
					fVar7 = in_s2;
					fVar8 = in_s3;
					if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Object.op_Implicit(pUVar4);
					if (bVar1) {
						if (pUVar4 == null) goto LAB_05a226e4;
						FUN_058c2578(pUVar4,0);
					}
					else {
						fVar7 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
						fVar8 = *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType + 4);
					}
					bVar1 = false;
					if ((in_s3 == fVar8) && (bVar1 = false, !NAN(in_s2) && !NAN(fVar7))) {
						bVar1 = in_s2 == fVar7;
					}
					img.m_SkipLayoutUpdate = bVar1;
					if (img.m_Sprite != null) {
						pUVar5 = UnityEngine_Sprite.get_texture(img.m_Sprite);
						bVar1 = UnityEngine_Object.op_Implicit(pUVar4);
						y = 0x0;
						if (bVar1) {
							if (pUVar4 == null) goto LAB_05a226e4;
							y = UnityEngine_Sprite.get_texture(pUVar4);
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar5,y);
						if (bVar1) {
							bVar2 = FUN_05a2e4a4(img,pUVar4);
							bVar2 = bVar2 ^ 1;
						}
						else {
							bVar2 = 0;
						}
						img.m_SkipMaterialUpdate = (bool)(bVar2 & 1);
						img.m_Sprite = pUVar4;
						func_0x02614f88(ppUVar6,pUVar4);
						FUN_05a2e530(img);
						(*(code *)(img.klass.vtable)._25_set_raycastTarget.method) (img,(img.klass.vtable)._26_SetAllDirty.methodPtr);
						if (img.m_Tracked != false) {
							if (*(int *)&UnityEngine_UI_Image_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							FUN_05a2e5c0(img);
						}
						goto LAB_05a226cc;
					}
				}
		LAB_05a226e4:
				ThrowNullReferenceException();
			}
		}
		else {
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				if (pUVar4 == null) goto LAB_05a226e4;
				FUN_058c2578(pUVar4,0);
				if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				in_s3 = in_s3 - *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType + 4);
				in_s2 = in_s2 - *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
				img.m_SkipLayoutUpdate = in_s2 * in_s2 + in_s3 * in_s3 < 9.9999994e-11;
				pUVar5 = UnityEngine_Sprite.get_texture(pUVar4);
				bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
				if (bVar1) {
					iVar3 = FUN_058c2808(pUVar4,0);
					bVar1 = iVar3 == 0;
				}
				else {
					bVar1 = false;
				}
				img.m_SkipMaterialUpdate = bVar1;
				img.m_Sprite = pUVar4;
				func_0x02614f88(ppUVar6,pUVar4);
				FUN_05a2e530(img);
				(*(code *)(img.klass.vtable)._25_set_raycastTarget.method) (img,(img.klass.vtable)._26_SetAllDirty.methodPtr);
		LAB_05a226cc:
				pUVar4 = FUN_05a2e71c(img);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar1) {
					this = FUN_05a2e71c(img);
					pUVar5 = UnityEngine_Sprite.get_texture(this);
					bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (bVar1) {
						if (*(int *)&UnityEngine_UI_Image_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						FUN_05a31d44(img);
						img.m_Tracked = true;
					}
				}
				return;
			}
		}
		return;
	}

	public static Image Bar(Transform parent, Vector2 pos, float length, float thickness, float angle, Color c)
	{
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector3_o UStack_70;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIKit_TypeInfo,method);
		}
		this = SunsetCourt_UIKit.Box("bar",parent,c,thickness * 0.5,0x0, in_x3);
		if (this != null) {
			pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(this);
			size.y = thickness;
			size.x = length;
			SunsetCourt_UIKit.Place(pUVar1,(UnityEngine_Vector2_o)0x3f0000003f000000,pos,size,method_00);
			pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(this);
			UStack_70.x = 0.0;
			UStack_70.y = 0.0;
			UStack_70.z = angle * 0.017453292;
			value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localRotation(pUVar1,value);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	public static void SetLayerRecursive(GameObject go, int layer)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo **ppMVar3;
		UnityEngine_Component_o *__this_00;
		UnityEngine_GameObject_o *go_00;
		long *plVar4;
		undefined8 *puVar5;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		if (go != null) {
			method_00 = 0x0;
			UnityEngine_GameObject.set_layer(go,layer);
			this = UnityEngine_GameObject.get_transform(go);
			if (this != null) {
				pSVar2 = UnityEngine_Transform.GetEnumerator(this);
				bVar1 = false;
				do {
					pSVar6 = pSVar2.klass;
					uVar8 = (ulong)*(ushort *)&pSVar6.field_0x126;
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)&pSVar6.field_0x90 + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
								ppMVar3 = &pSVar6.vtable[(long)*piVar9 + -1].method;
								goto LAB_0296fa78;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					method_00 = 0x0;
					ppMVar3 = (MethodInfo **)func_0x0265150c(pSVar2);
		LAB_0296fa78:
					uVar8 = (*(code *)*ppMVar3)(pSVar2,ppMVar3[1]);
					if ((uVar8 & 1) == 0) {
						plVar4 = (long *)func_0x0261508c(pSVar2,System_IDisposable_TypeInfo);
						if (plVar4 == (long *)0x0) {
							return;
						}
						lVar7 = *plVar4;
						uVar8 = (ulong)*(ushort *)(lVar7 + 0x126);
						if (uVar8 == 0) goto LAB_0296fc0c;
						piVar9 = (int *)(*(long *)(lVar7 + 0x90) + 8);
						goto LAB_0296fbf4;
					}
					pSVar6 = pSVar2.klass;
					uVar8 = (ulong)*(ushort *)&pSVar6.field_0x126;
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)&pSVar6.field_0x90 + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
								ppMVar3 = &pSVar6.vtable[(long)(*piVar9 + 1) + -1].method;
								goto LAB_0296fae0;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					method_00 = 0x1;
					ppMVar3 = (MethodInfo **)func_0x0265150c(pSVar2);
		LAB_0296fae0:
					__this_00 = (*(code *)*ppMVar3)(pSVar2,ppMVar3[1]);
					if (((byte)__this_00.klass.field_0x128 < (byte)UnityEngine_Transform_TypeInfo.field_0x128) || (*(UnityEngine_Transform_c **) ((long)__this_00.klass.rgctx_data + (ulong)(byte)UnityEngine_Transform_TypeInfo.field_0x128 * 8 + -8) != UnityEngine_Transform_TypeInfo)) {
						FUN_026156ac();
					}
					go_00 = UnityEngine_Component.get_gameObject(__this_00);
					if (!bVar1) {
						if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					SunsetCourt_UIKit.SetLayerRecursive(go_00,layer,method_00);
				} while( true );
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
		LAB_0296fbf4:
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x130);
				goto LAB_0296fc28;
			}
		}
		LAB_0296fc0c:
		puVar5 = (undefined8 *)func_0x0265150c(plVar4,System_IDisposable_TypeInfo,0);
		LAB_0296fc28:
		(*(code *)*puVar5)(plVar4,puVar5[1]);
		return;
	}

	public static UIKit.Widget Pick(List<UIKit.Widget> widgets, Vector3 world, out Vector2 local)
	{
		bool bVar1;
		SunsetCourt_UIKit_Widget_o *this;
		ulong uVar2;
		MethodInfo *method_00;
		int index;

		if (widgets != null) {
			index = widgets._size;
			if (-1 < index + -1) {
				do {
					index = index + -1;
					method_00 = 0x0;
					this =  System_Collections_Generic_List<__Canon>.get_Item(widgets,index, 0x0);
					if (this == null) goto LAB_0296fd40;
					uVar2 = (*(code *)(this.klass.vtable)._3_ToString.method) (this,(this.klass.vtable)._4_get_Interactable.methodPtr);
					if (((uVar2 & 1) != 0) && (bVar1 = SunsetCourt_UIKit_Widget.Contains(this,world,local,method_00), bVar1)) {
						return this;
					}
				} while (0 < index);
			}
			*local = (UnityEngine_Vector2_o)UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
			return 0x0;
		}
		LAB_0296fd40:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		undefined4 uVar1;
		System_Collections_Generic_Dictionary_int__Sprite__c *pSVar2;
		SunsetCourt_UIKit_c *pSVar3;
		SunsetCourt_UITheme_c *pSVar4;
		Il2CppClass *pIVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar6 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		pIVar7 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6.field_0xc;
		pIVar5 = pIVar6.interfaceType;
		pIVar7.offset = pIVar6.offset;
		*(undefined4 *)&pIVar7.field_0xc = uVar1;
		pIVar7.interfaceType = pIVar5;
		pSVar4 = SunsetCourt_UITheme_TypeInfo;
		pSVar3 = SunsetCourt_UIKit_TypeInfo;
		pSVar2 = System_Collections_Generic_Dictionary<int,_Sprite>_TypeInfo;
		pIVar6 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		pIVar7 = SunsetCourt_UIKit_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[4].field_0xc;
		pIVar5 = pIVar6[4].interfaceType;
		pIVar7[1].offset = pIVar6[4].offset;
		*(undefined4 *)&pIVar7[1].field_0xc = uVar1;
		pIVar7[1].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[5].field_0xc;
		pIVar5 = pIVar6[5].interfaceType;
		pIVar7[2].offset = pIVar6[5].offset;
		*(undefined4 *)&pIVar7[2].field_0xc = uVar1;
		pIVar7[2].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[6].field_0xc;
		pIVar5 = pIVar6[6].interfaceType;
		pIVar7[3].offset = pIVar6[6].offset;
		*(undefined4 *)&pIVar7[3].field_0xc = uVar1;
		pIVar7[3].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[7].field_0xc;
		pIVar5 = pIVar6[7].interfaceType;
		pIVar7[4].offset = pIVar6[7].offset;
		*(undefined4 *)&pIVar7[4].field_0xc = uVar1;
		pIVar7[4].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[8].field_0xc;
		pIVar5 = pIVar6[8].interfaceType;
		pIVar7[5].offset = pIVar6[8].offset;
		*(undefined4 *)&pIVar7[5].field_0xc = uVar1;
		pIVar7[5].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[9].field_0xc;
		pIVar5 = pIVar6[9].interfaceType;
		pIVar7[6].offset = pIVar6[9].offset;
		*(undefined4 *)&pIVar7[6].field_0xc = uVar1;
		pIVar7[6].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[10].field_0xc;
		pIVar5 = pIVar6[10].interfaceType;
		pIVar7[7].offset = pIVar6[10].offset;
		*(undefined4 *)&pIVar7[7].field_0xc = uVar1;
		pIVar7[7].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[0xb].field_0xc;
		pIVar5 = pIVar6[0xb].interfaceType;
		pIVar7[8].offset = pIVar6[0xb].offset;
		*(undefined4 *)&pIVar7[8].field_0xc = uVar1;
		pIVar7[8].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[0xe].field_0xc;
		pIVar5 = pIVar6[0xe].interfaceType;
		pIVar7[9].offset = pIVar6[0xe].offset;
		*(undefined4 *)&pIVar7[9].field_0xc = uVar1;
		pIVar7[9].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[0xe].field_0xc;
		pIVar5 = pIVar6[0xe].interfaceType;
		pIVar7[10].offset = pIVar6[0xe].offset;
		*(undefined4 *)&pIVar7[10].field_0xc = uVar1;
		pIVar7[10].interfaceType = pIVar5;
		pIVar6 = pSVar4.interfaceOffsets;
		pIVar7 = pSVar3.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar6[0xe].field_0xc;
		pIVar5 = pIVar6[0xe].interfaceType;
		pIVar7[0xb].offset = pIVar6[0xe].offset;
		*(undefined4 *)&pIVar7[0xb].field_0xc = uVar1;
		pIVar7[0xb].interfaceType = pIVar5;
		pSVar3.interfaceOffsets[0x11].offset = 0x3f800000;
		*(undefined4 *)&pSVar3.interfaceOffsets[0x11].field_0xc = 0x3f800000;
		pIVar5 = func_0x02615454(pSVar2);
		System_Collections_Generic_Dictionary<int,___Canon>.ctor(pIVar5, Method_System_Collections_Generic_Dictionary<int,_Sprite>__ctor__);
		pSVar3 = SunsetCourt_UIKit_TypeInfo;
		SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x12].interfaceType = pIVar5;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar3.interfaceOffsets + 0x12) >> 0xc & 0x3f), ((ulong)(pSVar3.interfaceOffsets + 0x12) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

