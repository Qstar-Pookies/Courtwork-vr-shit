// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct ShotFeedbackHUD.Report // TypeDefIndex: 2616
{
	// Fields
	public string result; // 0x0
	public string note; // 0x8
	public string release; // 0x10
	public string aim; // 0x18
	public string coverage; // 0x20
	public string grade; // 0x28
	public string streak; // 0x30
	public Color color; // 0x38
	public Color releaseColor; // 0x48
	public Color gradeColor; // 0x58
	public bool made; // 0x68
	public bool dunk; // 0x69
	public bool three; // 0x6A
	public bool crossed; // 0x6B
	public int points; // 0x6C
	public float feet; // 0x70
	public float arc; // 0x74
	public float meter; // 0x78
	public Vector2 offset; // 0x7C
}

// Namespace: SunsetCourt
public class ShotFeedbackHUD : MonoBehaviour // TypeDefIndex: 2617
{
	// Fields
	public VRPlayerRig rig; // 0x20
	[Tooltip("Distance in front of the eyes (m).")]
	public float distance; // 0x28
	[Tooltip("Offset to the right and up of the line of sight (m, at that distance).")]
	public Vector2 offset; // 0x2C
	public float holdTime; // 0x34
	private const float W = 440;
	private const float H = 132;
	private const float Box = 104;
	private Canvas canvas; // 0x38
	private RectTransform root; // 0x40
	private RectTransform content; // 0x48
	private CanvasGroup group; // 0x50
	private Image pointsBox; // 0x58
	private Image accent; // 0x60
	private TextMeshProUGUI pointsText; // 0x68
	private TextMeshProUGUI pointsLabel; // 0x70
	private TextMeshProUGUI title; // 0x78
	private TextMeshProUGUI how; // 0x80
	private TextMeshProUGUI dist; // 0x88
	private float shownAt; // 0x90
	private bool placed; // 0x94
	private static readonly Color Panel; // 0x0
	private static readonly Color Dim; // 0x10
	private static readonly Color MadeGreen; // 0x20
	private static readonly Color ThreeGold; // 0x30

	// Methods

	private void Start()
	{
		bool bVar1;
		UnityEngine_CanvasGroup_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		long lVar3;
		SunsetCourt_VRPlayerRig_o *pSVar4;

		pSVar4 = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar4,null);
		method_00 = extraout_x1_00;
		if (bVar1) {
			pSVar4 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
			this.rig = pSVar4;
			func_0x02614f88(&this.rig,pSVar4);
			method_00 = extraout_x1_01;
		}
		SunsetCourt_ShotFeedbackHUD.Build(this,method_00);
		pUVar2 = this.group;
		if (pUVar2 == null) {
			ThrowNullReferenceException(0,0);
		}
		lVar3 = pUVar2.m_CachedPtr;
		if (lVar3 == 0) {
			FUN_05931ee8(pUVar2,0);
		}
		if (pcRam00000000063be560 == (code *)0x0) {
			pcRam00000000063be560 = (code *)func_0x02614fa0(&UNK_011a7ade /* constant table: int[] {1953066581, 1735279993, 778399337, 1986945347} */);
		}
		(*pcRam00000000063be560)(0,lVar3);
		return;
	}

	private static RectTransform TL(RectTransform rt, float x, float y, float w, float h)
	{
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;

		if (rt != null) {
			UnityEngine_RectTransform.set_pivot(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMax(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			value.y = -y;
			value.x = x;
			UnityEngine_RectTransform.set_anchoredPosition(rt,value);
			value_00.y = h;
			value_00.x = w;
			UnityEngine_RectTransform.set_sizeDelta(rt,value_00);
			return rt;
		}
		ThrowNullReferenceException();
	}

	private void Build()
	{
		System_RuntimeTypeHandle_o handle;
		UnityEngine_RectTransform_c *pUVar1;
		System_Type_array *components;
		System_Type_o *pSVar2;
		long lVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Canvas_o *pUVar4;
		UnityEngine_CanvasGroup_o *pUVar5;
		UnityEngine_RectTransform_o *pUVar6;
		UnityEngine_Sprite_o *sprite;
		UnityEngine_UI_Image_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		TMPro_TextMeshProUGUI_o *pTVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		UnityEngine_RectTransform_o **ppUVar10;
		UnityEngine_Canvas_o **ppUVar11;
		UnityEngine_UI_Image_o **ppUVar12;
		TMPro_TextMeshProUGUI_o **ppTVar13;
		undefined8 uVar14;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;

		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar2 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			components[0] = pSVar2;
			func_0x02614f88(components.m_Items,pSVar2);
			__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"ShotFeedbackHUD",components);
			if (__this_00 != null) {
				UnityEngine_GameObject.set_layer(__this_00,5);
				pUVar4 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
				ppUVar11 = &this.canvas;
				*ppUVar11 = pUVar4;
				func_0x02614f88(ppUVar11,pUVar4);
				if (*ppUVar11 != null) {
					UnityEngine_Canvas.set_renderMode(*ppUVar11,2);
					if (*ppUVar11 != null) {
						UnityEngine_Canvas.set_sortingOrder(*ppUVar11,10);
						pUVar5 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
						this.group = pUVar5;
						func_0x02614f88();
						pUVar6 =  UnityEngine_GameObject.get_transform(__this_00);
						pUVar1 = UnityEngine_RectTransform_TypeInfo;
						if (pUVar6 == null) {
							this.root = 0x0;
						}
						else if ((pUVar6.klass != UnityEngine_RectTransform_TypeInfo) || (this.root = pUVar6, pUVar6.klass != pUVar1)) {
							FUN_026156ac(pUVar6);
						}
						ppUVar10 = &this.root;
						func_0x02614f88(ppUVar10,pUVar6);
						if (*ppUVar10 != null) {
							UnityEngine_RectTransform.set_sizeDelta(*ppUVar10,(UnityEngine_Vector2_o)0x4304000043dc0000);
							if (*ppUVar10 != null) {
								uVar14 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
								value.x = (float)uVar14 * 0.00062;
								value.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.00062;
								value.y = (float)((ulong)uVar14 >> 0x20) * 0.00062;
								UnityEngine_Transform.set_localScale(*ppUVar10,value);
								pUVar6 = *ppUVar10;
								if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								pUVar6 = SunsetCourt_UIKit.Rect("Content",pUVar6);
								ppUVar10 = &this.content;
								*ppUVar10 = pUVar6;
								func_0x02614f88(ppUVar10,pUVar6);
								SunsetCourt_UIKit.Fill(*ppUVar10,0.0);
								SunsetCourt_UIKit.Glow("Shadow",*ppUVar10, (UnityEngine_Color_o)(ZEXT816(0x3f00000000000000) << 0x40),24.0);
								pUVar6 = *ppUVar10;
								sprite = SunsetCourt_UIKit.PanelSprite(440.0,132.0,11.0);
								color.b = 1.0;
								color.a = 1.0;
								color.r = 1.0;
								color.g = 1.0;
								pUVar7 = SunsetCourt_UIKit.Box("Card",pUVar6,color,0.0, sprite);
								if (pUVar7 != null) {
									pUVar6 = UnityEngine_UI_Graphic.get_rectTransform(pUVar7);
									SunsetCourt_UIKit.Fill(pUVar6,0.0);
									pUVar6 = *ppUVar10;
									if (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									pUVar7 = SunsetCourt_UIKit.Box("PointsBox",pUVar6, * (SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets + 2), 7.0,null);
									ppUVar12 = &this.pointsBox;
									*ppUVar12 = pUVar7;
									func_0x02614f88(ppUVar12,pUVar7);
									if (*ppUVar12 != null) {
										pUVar6 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
										SunsetCourt_ShotFeedbackHUD.TL(pUVar6,14.0,14.0,104.0,104.0,method_00);
										if (*ppUVar12 != null) {
											pUVar8 = UnityEngine_Component.get_transform(*ppUVar12);
											if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
												func_0x02615088(SunsetCourt_UITheme_TypeInfo);
											}
											pTVar9 = SunsetCourt_UIKit.Title("P",pUVar8,"+3",48.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 0xd), 0x202,0.0,false);
											ppTVar13 = &this.pointsText;
											*ppTVar13 = pTVar9;
											func_0x02614f88(ppTVar13,pTVar9);
											if (*ppTVar13 != null) {
												pUVar6 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
												SunsetCourt_ShotFeedbackHUD.TL(pUVar6,0.0,12.0,104.0,60.0,method_01);
												pTVar9 = *ppTVar13;
												if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												SunsetCourt_UIRetro.Numbers(pTVar9);
												if (*ppUVar12 != null) {
													pUVar8 = UnityEngine_Component.get_transform(*ppUVar12);
													pTVar9 = SunsetCourt_UIKit.Label("PL",pUVar8,"POINTS",14.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 0xd), true,0x202,1.5);
													ppTVar13 = &this.pointsLabel;
													*ppTVar13 = pTVar9;
													func_0x02614f88(ppTVar13,pTVar9);
													if (*ppTVar13 != null) {
														pUVar6 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
														SunsetCourt_ShotFeedbackHUD.TL(pUVar6,0.0,72.0,104.0,22.0,method_02);
														color_00.b = 1.0;
														color_00.a = 1.0;
														color_00.r = 1.0;
														color_00.g = 1.0;
														pUVar7 = SunsetCourt_UIKit.Box("Accent", this.content,color_00, 2.0,null);
														ppUVar12 = &this.accent;
														*ppUVar12 = pUVar7;
														func_0x02614f88(ppUVar12,pUVar7);
														if (*ppUVar12 != null) {
															pUVar6 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
															SunsetCourt_ShotFeedbackHUD.TL(pUVar6,138.0,22.0,4.0,52.0,method_03);
															color_01.b = 1.0;
															color_01.a = 1.0;
															color_01.r = 1.0;
															color_01.g = 1.0;
															pTVar9 = SunsetCourt_UIKit.Title("Result", this.content, "SWISH",40.0,color_01,0x1001,1.5,true);
															ppTVar13 = &this.title;
															*ppTVar13 = pTVar9;
															func_0x02614f88(ppTVar13,pTVar9);
															if (*ppTVar13 != null) {
																pUVar6 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																SunsetCourt_ShotFeedbackHUD.TL(pUVar6,152.0,14.0,268.0,46.0,method_04);
																if (*ppTVar13 != null) {
																	TMPro_TMP_Text.set_enableAutoSizing(*ppTVar13,true);
																	if (*ppTVar13 != null) {
																		TMPro_TMP_Text.set_fontSizeMin(*ppTVar13,22.0);
																		if (*ppTVar13 != null) {
																			TMPro_TMP_Text.set_fontSizeMax(*ppTVar13,40.0);
																			SunsetCourt_UIRetro.MenuWord(this.title);
																			pTVar9 = SunsetCourt_UIKit.Label("How", this.content, "NOTHING BUT NET",16.0, * (SunsetCourt_ShotFeedbackHUD_TypeInfo. interfaceOffsets + 1),true,0x1001,1.5);
																			ppTVar13 = &this.how;
																			*ppTVar13 = pTVar9;
																			func_0x02614f88(ppTVar13,pTVar9);
																			if (*ppTVar13 != null) {
																				pUVar6 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																				SunsetCourt_ShotFeedbackHUD.TL(pUVar6,153.0,58.0,267.0,24.0,method_05);
																				if (*ppTVar13 != null) {
																					TMPro_TMP_Text.set_enableAutoSizing(*ppTVar13,true);
																					if (*ppTVar13 != null) {
																						TMPro_TMP_Text.set_fontSizeMin(*ppTVar13,12.0);
																						pTVar9 = *ppTVar13;
																						if (pTVar9 != null) {
																							TMPro_TMP_Text.set_fontSizeMax(pTVar9, *(float *)&(pTVar9.m_faceColor).r);
																							pUVar7 = SunsetCourt_UIKit.Box("Line", *ppUVar10,* (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 4),0.0, 0x0);
																							if (pUVar7 != null) {
																								pUVar6 = UnityEngine_UI_Graphic.get_rectTransform(pUVar7);
																								SunsetCourt_ShotFeedbackHUD.TL(pUVar6,138.0,88.0,282.0,1.5,method_06);
																								pTVar9 = SunsetCourt_UIKit.Label("Distance",  this.content, "22 FT",18.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 9),true, 0x1001,1.5);
																								ppTVar13 = &this.dist;
																								*ppTVar13 = pTVar9;
																								func_0x02614f88(ppTVar13,pTVar9);
																								if (*ppTVar13 != null) {
																									pUVar6 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																									if (pUVar6 != null) {
																										UnityEngine_RectTransform.set_pivot(pUVar6,(UnityEngine_Vector2_o) 0x3f80000000000000);
																										UnityEngine_RectTransform.set_anchorMax(pUVar6,(UnityEngine_Vector2_o) 0x3f80000000000000);
																										UnityEngine_RectTransform.set_anchorMin(pUVar6,(UnityEngine_Vector2_o) 0x3f80000000000000);
																										UnityEngine_RectTransform.set_anchoredPosition(pUVar6,(UnityEngine_Vector2_o) 0xc2ba0000430a0000);
																										UnityEngine_RectTransform.set_sizeDelta(pUVar6,(UnityEngine_Vector2_o) 0x41e00000438d0000);
																										return;
																									}
																									ThrowNullReferenceException();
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
		ThrowNullReferenceException();
	}

	public void Show(string result, string info, Color color, string streakBadge)
	{
		uint uVar1;
		MethodInfo *method_00;
		SunsetCourt_ShotFeedbackHUD_Report_o SStack_160;
		System_String_o *pSStack_d8;
		System_String_o *pSStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;

		uStack_58 = 0;
		uStack_60 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_c8 = 0;
		pSStack_d0 = 0x0;
		pSStack_d8 = result;
		func_0x02614f88(&pSStack_d8);
		pSStack_d0 = info;
		func_0x02614f88(&pSStack_d0,info);
		method_00 = 0x88;
		uStack_a0 = color._0_8_;
		uStack_98 = color._8_8_;
		uVar1 = (uint)uStack_70;
		uStack_60 = CONCAT44(uStack_60._4_4_,0xbf800000);
		uStack_70 = CONCAT44(0xffffffff,uVar1 & 0xffffff00);
		func_0x05c33a00(&SStack_160,&pSStack_d8);
		SunsetCourt_ShotFeedbackHUD.Show(this,&SStack_160,method_00);
		return;
	}

	public void Show(ShotFeedbackHUD.Report r)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		bool bVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		bool bVar6;
		TMPro_TextMeshProUGUI_o *pTVar7;
		UnityEngine_UI_Image_o *pUVar8;
		UnityEngine_GameObject_o *pUVar9;
		System_String_o *pSVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		System_String_o **ppSVar12;
		undefined4 *puVar13;
		int *piVar14;
		Il2CppRuntimeInterfaceOffsetPair *pIVar15;
		undefined4 *puVar16;
		Il2CppRuntimeInterfaceOffsetPair *pIVar17;
		UnityEngine_Canvas_o *x;
		int *piVar18;
		double dVar19;
		double dVar20;
		float fVar21;
		int iStack_6c;
		double dStack_68;

		x = this.canvas;
		iStack_6c = 0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Equality(x,null);
		if (bVar6) {
			return;
		}
		pTVar7 = this.title;
		if (pTVar7 == null) goto LAB_02946508;
		piVar18 = &r.points;
		iVar1 = *piVar18;
		pSVar10 = "";
		if (r.result != null) {
			pSVar10 = r.result;
		}
		(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,pSVar10,(pTVar7.klass.vtable)._64_set_text.methodPtr);
		pTVar7 = this.title;
		if (pTVar7 == null) goto LAB_02946508;
		(*(code *)(pTVar7.klass.vtable)._22_get_color.method) ((r.color).r,(r.color).g,(r.color).b,(r.color).a,pTVar7, (pTVar7.klass.vtable)._23_set_color.methodPtr);
		pUVar8 = this.accent;
		if (pUVar8 == null) goto LAB_02946508;
		(*(code *)(pUVar8.klass.vtable)._22_get_color.method) ((r.color).r,(r.color).g,(r.color).b,(r.color).a,pUVar8, (pUVar8.klass.vtable)._23_set_color.methodPtr);
		pTVar7 = this.how;
		bVar6 = System_String.IsNullOrEmpty(r.note);
		if (bVar6) {
			ppSVar12 = &"";
			if ((r.made & 1U) != 0) {
				ppSVar12 = &"GOOD SHOT";
			}
		}
		else {
			ppSVar12 = &r.note;
		}
		if (pTVar7 == null) goto LAB_02946508;
		(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,*ppSVar12,(pTVar7.klass.vtable)._64_set_text.methodPtr);
		if ((this.pointsBox == null) || (pUVar9 = UnityEngine_Component.get_gameObject(this.pointsBox), pUVar9 == null)) goto LAB_02946508;
		bVar2 = (byte)((uint)iVar1 >> 0x18);
		UnityEngine_GameObject.SetActive(pUVar9,(bool)((byte)~bVar2 >> 7));
		if (-1 < iVar1) {
			pTVar7 = this.pointsText;
			pSVar10 = "0";
			if ((r.made & 1U) != 0) {
				pSVar10 = System_Int32.ToString((int)piVar18);
				pSVar10 = System_String.Concat("+",pSVar10);
			}
			if (pTVar7 == null) goto LAB_02946508;
			(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,pSVar10,(pTVar7.klass.vtable)._64_set_text.methodPtr);
			bVar6 = r.made;
			pUVar8 = this.pointsBox;
			if ((bVar6 & 1U) == 0) {
				if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar15 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
				bVar3 = false;
				bVar4 = true;
				pIVar11 = pIVar15 + 4;
				puVar13 = (undefined4 *)((long)&pIVar15[4].interfaceType + 4);
				piVar14 = &pIVar15[4].offset;
				puVar16 = (undefined4 *)&pIVar15[4].field_0xc;
			}
			else if ((r.three & 1U) == 0) {
				if (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar15 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
				bVar4 = false;
				bVar3 = true;
				pIVar11 = pIVar15 + 2;
				puVar13 = (undefined4 *)((long)&pIVar15[2].interfaceType + 4);
				piVar14 = &pIVar15[2].offset;
				puVar16 = (undefined4 *)&pIVar15[2].field_0xc;
			}
			else {
				if (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar15 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
				bVar4 = false;
				bVar3 = true;
				pIVar11 = pIVar15 + 3;
				puVar13 = (undefined4 *)((long)&pIVar15[3].interfaceType + 4);
				piVar14 = &pIVar15[3].offset;
				puVar16 = (undefined4 *)&pIVar15[3].field_0xc;
			}
			if (pUVar8 == null) goto LAB_02946508;
			(*(code *)(pUVar8.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar11.interfaceType,*puVar13,*piVar14,*puVar16,pUVar8, (pUVar8.klass.vtable)._23_set_color.methodPtr);
			pTVar7 = this.pointsText;
			if ((r.made & 1U) == 0) {
				if (((bVar6 & 1U) == 0) && (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pIVar17 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
				bVar3 = true;
				pIVar11 = pIVar17 + 1;
				pIVar15 = pIVar17 + 1;
				pIVar5 = pIVar17 + 1;
				pIVar17 = pIVar17 + 1;
			}
			else {
				if (((bVar6 & 1U) != 0) && (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pIVar17 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
				bVar4 = true;
				pIVar11 = pIVar17 + 0xd;
				pIVar15 = pIVar17 + 0xd;
				pIVar5 = pIVar17 + 0xd;
				pIVar17 = pIVar17 + 0xd;
			}
			if (pTVar7 == null) goto LAB_02946508;
			(*(code *)(pTVar7.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar11.interfaceType, *(undefined4 *)((long)&pIVar15.interfaceType + 4),pIVar5.offset, *(undefined4 *)&pIVar17.field_0xc,pTVar7, (pTVar7.klass.vtable)._23_set_color.methodPtr);
			pTVar7 = this.pointsLabel;
			if ((r.made & 1U) == 0) {
				if ((!bVar3) && (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pIVar17 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
				pIVar11 = pIVar17 + 1;
				pIVar15 = pIVar17 + 1;
				pIVar5 = pIVar17 + 1;
				pIVar17 = pIVar17 + 1;
			}
			else {
				if ((!bVar4) && (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pIVar17 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
				pIVar11 = pIVar17 + 0xd;
				pIVar15 = pIVar17 + 0xd;
				pIVar5 = pIVar17 + 0xd;
				pIVar17 = pIVar17 + 0xd;
			}
			if (pTVar7 == null) goto LAB_02946508;
			(*(code *)(pTVar7.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar11.interfaceType, *(undefined4 *)((long)&pIVar15.interfaceType + 4),pIVar5.offset, *(undefined4 *)&pIVar17.field_0xc,pTVar7, (pTVar7.klass.vtable)._23_set_color.methodPtr);
			pTVar7 = this.pointsLabel;
			ppSVar12 = &"POINTS";
			if (((r.made & 1U) != 0) && (ppSVar12 = &"POINT", *piVar18 != 1)) {
				ppSVar12 = &"POINTS";
			}
			if (pTVar7 == null) goto LAB_02946508;
			(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,*ppSVar12,(pTVar7.klass.vtable)._64_set_text.methodPtr);
		}
		pTVar7 = this.dist;
		pSVar10 = "AT THE RIM";
		if (((r.dunk & 1U) == 0) && (fVar21 = r.feet, pSVar10 = "", 0.0 < fVar21)) {
			dVar20 = (double)fVar21;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			dVar19 = (double)func_0x05c33aa0(dVar20,&dStack_68);
			if (0.0 <= fVar21) {
				if (dVar19 == 0.5) {
					dVar20 = 1.0;
					goto LAB_02946430;
				}
				dStack_68 = (double)(long)(dVar20 + 0.5);
			}
			else if (dVar19 == -0.5) {
				dVar20 = -1.0;
		LAB_02946430:
				if (((long)dStack_68 & 1U) != 0) {
					dStack_68 = dStack_68 + dVar20;
				}
			}
			else {
				dStack_68 = (double)(long)(dVar20 + -0.5);
			}
			iStack_6c = (int)dStack_68;
			pSVar10 = System_Int32.ToString((int)&iStack_6c);
			ppSVar12 = &"";
			if ((r.three & 1U) != 0) {
				ppSVar12 = &"  ·  3PT RANGE";
			}
			pSVar10 = System_String.Concat(pSVar10," FT",*ppSVar12);
		}
		if (pTVar7 != null) {
			(*(code *)(pTVar7.klass.vtable)._63_get_text.method) (pTVar7,pSVar10,(pTVar7.klass.vtable)._64_set_text.methodPtr);
			if ((this.dist != null) && (pUVar9 = UnityEngine_Component.get_gameObject(this.dist), pUVar9 != null)) {
				UnityEngine_GameObject.SetActive(pUVar9,(bool)((byte)~bVar2 >> 7));
				fVar21 = UnityEngine_Time.get_time();
				this.placed = false;
				this.shownAt = fVar21;
				return;
			}
		}
		LAB_02946508:
		ThrowNullReferenceException();
	}

	private static float EaseOutBack(float t)
	{
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if ((0.0 <= t) && (fVar2 = t, 1.0 < t)) {
			fVar2 = 1.0;
		}
		fVar2 = fVar2 + -1.0;
		fVar1 = (float)func_0x05c33a90(fVar2,0x40400000);
		return fVar2 * fVar2 * 1.70158 + fVar1 * 2.70158 + 1.0;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_CanvasGroup_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		long lVar4;
		UnityEngine_Canvas_o *x;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_RectTransform_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_88;
		UnityEngine_Vector3_o UStack_7c;

		x = this.canvas;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((bVar1) || (bVar1 = UnityEngine_Object.op_Equality(this.rig,null), bVar1)) {
			return;
		}
		if (this.rig != null) {
			bVar1 = UnityEngine_Object.op_Equality(this.rig.head,null);
			if (bVar1) {
				return;
			}
			fVar6 = UnityEngine_Time.get_time();
			fVar6 = fVar6 - this.shownAt;
			if (fVar6 <= this.holdTime + 0.35) {
				if ((this.rig != null) && (__this_01 = this.rig.head, __this_01 != null)) {
					UVar12 = UnityEngine_Transform.get_position(__this_01);
					UVar13 = UnityEngine_Transform.get_forward(__this_01);
					fVar7 = this.distance;
					UVar14 = UnityEngine_Transform.get_right(__this_01);
					fVar9 = (this.offset).x;
					UVar15 = UnityEngine_Transform.get_up(__this_01);
					if (this.canvas != null) {
						fVar11 = (this.offset).y;
						fVar10 = UVar12.x + UVar13.x * fVar7 + UVar14.x * fVar9 + UVar15.x * fVar11;
						fVar8 = UVar12.y + UVar13.y * fVar7 + UVar14.y * fVar9 + UVar15.y * fVar11;
						fVar7 = UVar12.z + UVar13.z * fVar7 + UVar14.z * fVar9 + UVar15.z * fVar11;
						__this_00 = UnityEngine_Component.get_transform(this.canvas);
						if (this.placed == false) {
							if (__this_00 == null) goto LAB_02946b00;
							UVar12.y = fVar8;
							UVar12.x = fVar10;
							UVar12.z = fVar7;
							UnityEngine_Transform.set_position(__this_00,UVar12);
							this.placed = true;
						}
						else {
							if (__this_00 == null) goto LAB_02946b00;
							UVar12 = UnityEngine_Transform.get_position(__this_00);
							fVar9 = UnityEngine_Time.get_deltaTime();
							fVar11 = (float)func_0x05c33a20(fVar9 * -12.0);
							fVar11 = 1.0 - fVar11;
							fVar9 = 0.0;
							if ((0.0 <= fVar11) && (fVar9 = fVar11, 1.0 < fVar11)) {
								fVar9 = 1.0;
							}
							UVar13.x = UVar12.x + (fVar10 - UVar12.x) * fVar9;
							UVar13.y = UVar12.y + (fVar8 - UVar12.y) * fVar9;
							UVar13.z = UVar12.z + (fVar7 - UVar12.z) * fVar9;
							UnityEngine_Transform.set_position(__this_00,UVar13);
						}
						UVar12 = UnityEngine_Transform.get_position(__this_00);
						UVar13 = UnityEngine_Transform.get_position(__this_01);
						UVar14 = UnityEngine_Transform.get_up(__this_01);
						UStack_88.z = UVar14.z;
						UStack_88.y = UVar14.y;
						UStack_88.x = UVar14.x;
						UStack_7c.x = UVar12.x - UVar13.x;
						UStack_7c.y = UVar12.y - UVar13.y;
						UStack_7c.z = UVar12.z - UVar13.z;
						value = UnityEngine_Quaternion.Internal_LookRotation(&UStack_7c,&UStack_88);
						UnityEngine_Transform.set_rotation(__this_00,value);
						if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = SunsetCourt_GameSettings.get_ReduceMotion();
						fVar7 = 1.0;
						pUVar5 = this.content;
						pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar9 = *(float *)&pIVar3.field_0xc;
						fVar8 = *(float *)&pIVar3[1].interfaceType;
						fVar10 = *(float *)((long)&pIVar3[1].interfaceType + 4);
						if (!bVar1) {
							if (*(int *)&SunsetCourt_ShotFeedbackHUD_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar11 = fVar6 / 0.22;
							fVar7 = 0.0;
							if ((0.0 <= fVar11) && (fVar7 = fVar11, 1.0 < fVar11)) {
								fVar7 = 1.0;
							}
							fVar7 = fVar7 + -1.0;
							fVar11 = (float)func_0x05c33a90(fVar7,0x40400000);
							fVar11 = fVar7 * fVar7 * 1.70158 + fVar11 * 2.70158 + 1.0;
							fVar7 = 0.0;
							if ((0.0 <= fVar11) && (fVar7 = fVar11, 1.0 < fVar11)) {
								fVar7 = 1.0;
							}
							fVar7 = fVar7 * 0.120000005 + 0.88;
						}
						if (pUVar5 != null) {
							UVar14.z = fVar10 * fVar7;
							UVar14.y = fVar8 * fVar7;
							UVar14.x = fVar9 * fVar7;
							UnityEngine_Transform.set_localScale(pUVar5,UVar14);
							if (0.12 <= fVar6) {
								fVar7 = 1.0;
								if (this.holdTime < fVar6) {
									fVar7 = (fVar6 - this.holdTime) / -0.35 + 1.0;
								}
							}
							else {
								fVar7 = fVar6 / 0.12;
							}
							if (this.group != null) {
								UnityEngine_CanvasGroup.set_alpha(this.group,fVar7);
								if (this.pointsBox != null) {
									pUVar5 = UnityEngine_UI_Graphic.get_rectTransform(this.pointsBox);
									fVar7 = 1.0;
									pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
									fVar9 = *(float *)&pIVar3.field_0xc;
									fVar8 = *(float *)&pIVar3[1].interfaceType;
									fVar10 = *(float *)((long)&pIVar3[1].interfaceType + 4);
									if (!bVar1) {
										fVar7 = (fVar6 + -0.08) * 4.0;
										fVar6 = 0.0;
										if ((((0.0 <= fVar7) && (fVar6 = 1.0, fVar7 <= 1.0)) && (fVar6 = 0.0, 0.0 <= fVar7)) && (fVar6 = fVar7, 1.0 < fVar7)) {
											fVar6 = 1.0;
										}
										fVar6 = fVar6 + -1.0;
										fVar7 = (float)func_0x05c33a90(fVar6,0x40400000);
										fVar7 = fVar6 * fVar6 * 1.70158 + fVar7 * 2.70158 + 1.0;
									}
									if (pUVar5 != null) {
										UVar15.z = fVar10 * fVar7;
										UVar15.y = fVar8 * fVar7;
										UVar15.x = fVar9 * fVar7;
										UnityEngine_Transform.set_localScale(pUVar5,UVar15);
										return;
									}
								}
							}
						}
					}
				}
			}
			else if (this.group != null) {
				fVar6 = UnityEngine_CanvasGroup.get_alpha(this.group);
				if (fVar6 == 0.0) {
					return;
				}
				pUVar2 = this.group;
				if (pUVar2 != null) {
					if (pUVar2 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar4 = pUVar2.m_CachedPtr;
					if (lVar4 != 0) {
						if (pcRam00000000063be560 == (code *)0x0) {
							pcRam00000000063be560 = (code *)func_0x02614fa0(&UNK_011a7ade /* constant table: int[] {1953066581, 1735279993, 778399337, 1986945347} */);
						}
						(*pcRam00000000063be560)(0,lVar4);
						return;
					}
					FUN_05931ee8(pUVar2,0);
				}
			}
		}
		LAB_02946b00:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		UnityEngine_Canvas_o *x;

		x = this.canvas;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.canvas != null) {
				pUVar2 = UnityEngine_Component.get_gameObject(this.canvas);
				uVar3 = 0;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					uVar3 = extraout_x1_01;
				}
				lVar4 = 0;
				if (pUVar2 != null) {
					lVar4 = pUVar2.m_CachedPtr;
				}
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pcRam00000000063b9db8 == (code *)0x0) {
					pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam00000000063b9db8)(0,lVar4);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void .ctor()
	{
		this.distance = 1.15;
		this.holdTime = 3.0;
		(this.offset).x = 0.33;
		(this.offset).y = -0.17;
		this.shownAt = -10.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		undefined4 uVar1;
		SunsetCourt_ShotFeedbackHUD_c *pSVar2;
		SunsetCourt_UITheme_c *pSVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		Il2CppClass *pIVar6;

		if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		pIVar5 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar4.field_0xc;
		pIVar6 = pIVar4.interfaceType;
		pIVar5.offset = pIVar4.offset;
		*(undefined4 *)&pIVar5.field_0xc = uVar1;
		pIVar5.interfaceType = pIVar6;
		pSVar3 = SunsetCourt_UITheme_TypeInfo;
		pSVar2 = SunsetCourt_ShotFeedbackHUD_TypeInfo;
		pIVar4 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		pIVar5 = SunsetCourt_ShotFeedbackHUD_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar4[10].field_0xc;
		pIVar6 = pIVar4[10].interfaceType;
		pIVar5[1].offset = pIVar4[10].offset;
		*(undefined4 *)&pIVar5[1].field_0xc = uVar1;
		pIVar5[1].interfaceType = pIVar6;
		pIVar4 = pSVar3.interfaceOffsets;
		pIVar5 = pSVar2.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar4[0x12].field_0xc;
		pIVar6 = pIVar4[0x12].interfaceType;
		pIVar5[2].offset = pIVar4[0x12].offset;
		*(undefined4 *)&pIVar5[2].field_0xc = uVar1;
		pIVar5[2].interfaceType = pIVar6;
		pIVar4 = pSVar3.interfaceOffsets;
		pIVar5 = pSVar2.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar4[0x16].field_0xc;
		pIVar6 = pIVar4[0x16].interfaceType;
		pIVar5[3].offset = pIVar4[0x16].offset;
		*(undefined4 *)&pIVar5[3].field_0xc = uVar1;
		pIVar5[3].interfaceType = pIVar6;
		return;
	}
}

