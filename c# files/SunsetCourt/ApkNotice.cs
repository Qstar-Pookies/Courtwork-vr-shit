// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class ApkNotice : MonoBehaviour // TypeDefIndex: 2289
{
	// Fields
	private static ApkNotice I; // 0x0
	private CanvasGroup group; // 0x20
	private Transform canvas; // 0x28
	private float fade; // 0x30
	private bool closing; // 0x34

	// Properties
	public static bool Up { get; }

	// Methods

	public static bool get_Up()
	{
		byte bVar1;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = FUN_05912384(pIVar2,0);
		return (bool)((bVar1 ^ 0xff) & 1);
	}

	public static void Show()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			pIVar2 = SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar2 != null) {
				*(undefined1 *)((long)&(pIVar2.this_arg).data + 4) = 0;
				return;
			}
		}
		else {
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"ApkNotice");
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				UnityEngine_Object.DontDestroyOnLoad(target);
			}
			if (target != null) {
				pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<ApkNotice>__);
				SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Stop()
	{
		bool bVar1;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			pIVar2 = SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType;
			*(undefined1 *)((long)&(pIVar2.this_arg).data + 4) = 1;
		}
		return;
	}

	private void Awake()
	{
		System_RuntimeTypeHandle_o handle;
		bool bVar1;
		int iVar2;
		System_Type_array *components;
		System_Type_o *pSVar3;
		long lVar4;
		UnityEngine_Object_o *target;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_CanvasGroup_o *pUVar6;
		UnityEngine_Material_o *pUVar7;
		UnityEngine_Material_o *x;
		UnityEngine_UI_Image_o *pUVar8;
		UnityEngine_RectTransform_o *pUVar9;
		TMPro_TextMeshProUGUI_o *pTVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar11;
		UnityEngine_Transform_o **ppUVar12;
		UnityEngine_RectTransform_o *pUVar13;
		UnityEngine_CanvasGroup_o **ppUVar14;
		undefined8 uVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o color_02;
		UnityEngine_Color_o color_03;

		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			components[0] = pSVar3;
			func_0x02614f88(components.m_Items,pSVar3);
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"ApkCanvas",components);
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UnityEngine_Object.DontDestroyOnLoad(target);
			}
			if (target != null) {
				pUVar5 = UnityEngine_GameObject.get_transform(target);
				ppUVar12 = &this.canvas;
				*ppUVar12 = pUVar5;
				func_0x02614f88(ppUVar12,pUVar5);
				__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<Canvas>__);
				if (__this_00 != null) {
					UnityEngine_Canvas.set_renderMode(__this_00,2);
					UnityEngine_Canvas.set_sortingOrder(__this_00,0x208);
					pUVar13 = *ppUVar12;
					if (pUVar13 != null) {
						if (pUVar13.klass != UnityEngine_RectTransform_TypeInfo) {
							FUN_026156ac(pUVar13);
						}
						UnityEngine_RectTransform.set_sizeDelta(pUVar13,(UnityEngine_Vector2_o)0x43be000044820000);
						uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
						value.x = (float)uVar15 * 0.00105;
						value.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.00105;
						value.y = (float)((ulong)uVar15 >> 0x20) * 0.00105;
						UnityEngine_Transform.set_localScale(pUVar13,value);
						pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
						ppUVar14 = &this.group;
						*ppUVar14 = pUVar6;
						func_0x02614f88(ppUVar14,pUVar6);
						if (*ppUVar14 != null) {
							UnityEngine_CanvasGroup.set_alpha(*ppUVar14,0.0);
							if (*ppUVar14 != null) {
								UnityEngine_CanvasGroup.set_interactable(*ppUVar14,false);
								if (*ppUVar14 != null) {
									UnityEngine_CanvasGroup.set_blocksRaycasts(*ppUVar14,false);
									pUVar7 = SunsetCourt_ApkNotice.OverlayMat(0xfe6,method_00);
									x = SunsetCourt_ApkNotice.OverlayMat(0xfeb,method_01);
									if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
										func_0x02615088(SunsetCourt_UIKit_TypeInfo);
									}
									color.b = 0.11764706;
									color.a = 0.9647059;
									color.r = 0.03529412;
									color.g = 0.05490196;
									pUVar8 = SunsetCourt_UIKit.Box("Card",pUVar13,color, 18.0,null);
									if (pUVar8 != null) {
										pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
										SunsetCourt_UIKit.Fill(pUVar9,0.0);
										(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
										if (!bVar1) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
										}
										bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
										if (bVar1) {
											(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,pUVar7,(pUVar8.klass.vtable)._33_set_material.methodPtr);
										}
										color_00.b = 0.18039216;
										color_00.a = 0.55;
										color_00.r = 1.0;
										color_00.g = 0.3019608;
										pUVar8 = SunsetCourt_UIKit.Ring("Border",pUVar13, color_00,18.0);
										if (pUVar8 != null) {
											pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
											SunsetCourt_UIKit.Fill(pUVar9,0.0);
											(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
											bVar1 = UnityEngine_Object.op_Inequality(x,null);
											if (bVar1) {
												(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
											}
											color_01.b = 0.18039216;
											color_01.a = 1.0;
											color_01.r = 1.0;
											color_01.g = 0.3019608;
											pUVar8 = SunsetCourt_UIKit.Box("Bar",pUVar13, color_01,0.0,null);
											if (pUVar8 != null) {
												(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
												bVar1 = UnityEngine_Object.op_Inequality(x,null);
												if (bVar1) {
													(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
												}
												pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
												if (pUVar9 != null) {
													UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f80000000000000);
													UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f800000);
													UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
													UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType);
													UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x4120000000000000);
													color_02.b = 0.18039216;
													color_02.a = 0.18;
													color_02.r = 1.0;
													color_02.g = 0.3019608;
													pUVar8 = SunsetCourt_UIKit.Box("Badge",pUVar13,color_02,10.0,null);
													if (pUVar8 != null) {
														(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget. methodPtr);
														bVar1 = UnityEngine_Object.op_Inequality(x,null);
														if (bVar1) {
															(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
														}
														pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
														if (pUVar9 != null) {
															UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o)0xc218000000000000);
															UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x4238000043e60000);
															color_03.b = 0.18039216;
															color_03.a = 1.0;
															color_03.r = 1.0;
															color_03.g = 0.3019608;
															pTVar10 = SunsetCourt_UIKit.Title("BadgeTxt", pUVar9, "INTEGRITY CHECK FAILED",26.0,color_03,0x202,2.5,false);
															if (pTVar10 != null) {
																pUVar9 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																SunsetCourt_UIKit.Fill(pUVar9,0.0);
																pMVar11 = (pTVar10.klass.vtable)._25_set_raycastTarget.methodPtr;
																(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0);
																SunsetCourt_ApkNotice.OverlayText(pTVar10,0xffa,pMVar11);
																if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																pTVar10 = SunsetCourt_UIKit.Title("Headline", pUVar13, "UNOFFICIAL APK BLOCKED",58.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 9),0x202,1.5,false);
																if (pTVar10 != null) {
																	pMVar11 = (pTVar10.klass.vtable)._25_set_raycastTarget.methodPtr;
																	(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0);
																	pUVar9 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																	if (pUVar9 != null) {
																		UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f80000000000000);
																		UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f800000);
																		UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
																		UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o)0xc2d0000000000000);
																		UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x42980000c2800000);
																		SunsetCourt_ApkNotice.OverlayText(pTVar10,0xffa,pMVar11);
																		pTVar10 = SunsetCourt_UIKit.Body("Body", pUVar13, "Official Meta Quest Store installation required. Sideloaded or modified APKs cannot connect.",28.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 10),0x202,true);
																		if (pTVar10 != null) {
																			(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0, (pTVar10.klass.vtable)._25_set_raycastTarget. methodPtr);
																			pUVar13 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																			if (pUVar13 != null) {
																				UnityEngine_RectTransform.set_anchorMin(pUVar13,(UnityEngine_Vector2_o)0x0);
																				UnityEngine_RectTransform.set_anchorMax(pUVar13,(UnityEngine_Vector2_o)0x3f800000);
																				UnityEngine_RectTransform.set_pivot(pUVar13,(UnityEngine_Vector2_o)0x3f000000);
																				UnityEngine_RectTransform.set_anchoredPosition(pUVar13,(UnityEngine_Vector2_o)0x4210000000000000);
																				UnityEngine_RectTransform.set_sizeDelta(pUVar13,(UnityEngine_Vector2_o)0x43020000c2c00000);
																				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
																					func_0x02615088();
																				}
																				bVar1 = UnityEngine_Object.op_Equality(pTVar10, 0x0);
																				if (!bVar1) {
																					if (pTVar10 == null) {
		LAB_02821e64:
																						ThrowNullReferenceException();
																					}
																					bVar1 = UnityEngine_Object.op_Equality( pTVar10.m_fontAsset, 0x0);
																					if (!bVar1) {
																						pUVar7 = TMPro_TMP_Text.get_fontMaterial(pTVar10);
																						bVar1 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
																						if (bVar1) {
																							if (pUVar7 == null) goto LAB_02821e64;
																							UnityEngine_Material.set_renderQueue(pUVar7,0xffa);
																							bVar1 = UnityEngine_Material.HasProperty(pUVar7,"unity_GUIZTestMode");
																							if (bVar1) {
																								iVar2 = UnityEngine_Shader.PropertyToID("unity_GUIZTestMode", "unity_GUIZTestMode");
																								if (pUVar7 != null) {
																									lVar4 = pUVar7.m_CachedPtr;
																									if (lVar4 == 0) {
																										FUN_05931ee8(pUVar7,0);
																									}
																									if (*(int *)&UnityEngine_Material_TypeInfo. field_0xdc == 0) {
																										func_0x02615088();
																									}
																									if (pcRam00000000063b8f90 == (code *)0x0) {
																										pcRam00000000063b8f90 = (code *)func_0x02614fa0(&UNK_011568bc /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
																									}
																									(*pcRam00000000063b8f90)(0x41000000,lVar4,iVar2);
																									return;
																								}
																								ThrowNullReferenceException();
																							}
																						}
																					}
																				}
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

	private static void OverlayText(TextMeshProUGUI tmp, int queue)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Material_o *this;
		long lVar3;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(tmp,null);
		if (!bVar1) {
			if (tmp == null) {
		LAB_02821e64:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Object.op_Equality(tmp.m_fontAsset,null);
			if (!bVar1) {
				this = TMPro_TMP_Text.get_fontMaterial(tmp);
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar1) {
					if (this == null) goto LAB_02821e64;
					UnityEngine_Material.set_renderQueue(this,queue);
					bVar1 = UnityEngine_Material.HasProperty(this,"unity_GUIZTestMode");
					if (bVar1) {
						iVar2 = UnityEngine_Shader.PropertyToID("unity_GUIZTestMode","unity_GUIZTestMode");
						if (this != null) {
							lVar3 = this.m_CachedPtr;
							if (lVar3 == 0) {
								FUN_05931ee8(this,0);
							}
							if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (pcRam00000000063b8f90 == (code *)0x0) {
								pcRam00000000063b8f90 = (code *)func_0x02614fa0(&UNK_011568bc /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
							}
							(*pcRam00000000063b8f90)(0x41000000,lVar3,iVar2);
							return;
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		return;
	}

	private void Build()
	{
		System_RuntimeTypeHandle_o handle;
		bool bVar1;
		int iVar2;
		System_Type_array *components;
		System_Type_o *pSVar3;
		long lVar4;
		UnityEngine_Object_o *target;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_CanvasGroup_o *pUVar6;
		UnityEngine_Material_o *pUVar7;
		UnityEngine_Material_o *x;
		UnityEngine_UI_Image_o *pUVar8;
		UnityEngine_RectTransform_o *pUVar9;
		TMPro_TextMeshProUGUI_o *pTVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar11;
		UnityEngine_Transform_o **ppUVar12;
		UnityEngine_RectTransform_o *pUVar13;
		UnityEngine_CanvasGroup_o **ppUVar14;
		undefined8 uVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o color_02;
		UnityEngine_Color_o color_03;

		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			components[0] = pSVar3;
			func_0x02614f88(components.m_Items,pSVar3);
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"ApkCanvas",components);
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UnityEngine_Object.DontDestroyOnLoad(target);
			}
			if (target != null) {
				pUVar5 = UnityEngine_GameObject.get_transform(target);
				ppUVar12 = &this.canvas;
				*ppUVar12 = pUVar5;
				func_0x02614f88(ppUVar12,pUVar5);
				__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<Canvas>__);
				if (__this_00 != null) {
					UnityEngine_Canvas.set_renderMode(__this_00,2);
					UnityEngine_Canvas.set_sortingOrder(__this_00,0x208);
					pUVar13 = *ppUVar12;
					if (pUVar13 != null) {
						if (pUVar13.klass != UnityEngine_RectTransform_TypeInfo) {
							FUN_026156ac(pUVar13);
						}
						UnityEngine_RectTransform.set_sizeDelta(pUVar13,(UnityEngine_Vector2_o)0x43be000044820000);
						uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
						value.x = (float)uVar15 * 0.00105;
						value.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.00105;
						value.y = (float)((ulong)uVar15 >> 0x20) * 0.00105;
						UnityEngine_Transform.set_localScale(pUVar13,value);
						pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
						ppUVar14 = &this.group;
						*ppUVar14 = pUVar6;
						func_0x02614f88(ppUVar14,pUVar6);
						if (*ppUVar14 != null) {
							UnityEngine_CanvasGroup.set_alpha(*ppUVar14,0.0);
							if (*ppUVar14 != null) {
								UnityEngine_CanvasGroup.set_interactable(*ppUVar14,false);
								if (*ppUVar14 != null) {
									UnityEngine_CanvasGroup.set_blocksRaycasts(*ppUVar14,false);
									pUVar7 = SunsetCourt_ApkNotice.OverlayMat(0xfe6,method_00);
									x = SunsetCourt_ApkNotice.OverlayMat(0xfeb,method_01);
									if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
										func_0x02615088(SunsetCourt_UIKit_TypeInfo);
									}
									color.b = 0.11764706;
									color.a = 0.9647059;
									color.r = 0.03529412;
									color.g = 0.05490196;
									pUVar8 = SunsetCourt_UIKit.Box("Card",pUVar13,color, 18.0,null);
									if (pUVar8 != null) {
										pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
										SunsetCourt_UIKit.Fill(pUVar9,0.0);
										(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
										if (!bVar1) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
										}
										bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
										if (bVar1) {
											(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,pUVar7,(pUVar8.klass.vtable)._33_set_material.methodPtr);
										}
										color_00.b = 0.18039216;
										color_00.a = 0.55;
										color_00.r = 1.0;
										color_00.g = 0.3019608;
										pUVar8 = SunsetCourt_UIKit.Ring("Border",pUVar13, color_00,18.0);
										if (pUVar8 != null) {
											pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
											SunsetCourt_UIKit.Fill(pUVar9,0.0);
											(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
											bVar1 = UnityEngine_Object.op_Inequality(x,null);
											if (bVar1) {
												(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
											}
											color_01.b = 0.18039216;
											color_01.a = 1.0;
											color_01.r = 1.0;
											color_01.g = 0.3019608;
											pUVar8 = SunsetCourt_UIKit.Box("Bar",pUVar13, color_01,0.0,null);
											if (pUVar8 != null) {
												(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget.methodPtr);
												bVar1 = UnityEngine_Object.op_Inequality(x,null);
												if (bVar1) {
													(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
												}
												pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
												if (pUVar9 != null) {
													UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f80000000000000);
													UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f800000);
													UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
													UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType);
													UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x4120000000000000);
													color_02.b = 0.18039216;
													color_02.a = 0.18;
													color_02.r = 1.0;
													color_02.g = 0.3019608;
													pUVar8 = SunsetCourt_UIKit.Box("Badge",pUVar13,color_02,10.0,null);
													if (pUVar8 != null) {
														(*(code *)(pUVar8.klass.vtable)._24_get_raycastTarget.method) (pUVar8,0,(pUVar8.klass.vtable)._25_set_raycastTarget. methodPtr);
														bVar1 = UnityEngine_Object.op_Inequality(x,null);
														if (bVar1) {
															(*(code *)(pUVar8.klass.vtable)._32_get_material.method) (pUVar8,x,(pUVar8.klass.vtable)._33_set_material.methodPtr);
														}
														pUVar9 = UnityEngine_UI_Graphic.get_rectTransform(pUVar8);
														if (pUVar9 != null) {
															UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
															UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o)0xc218000000000000);
															UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x4238000043e60000);
															color_03.b = 0.18039216;
															color_03.a = 1.0;
															color_03.r = 1.0;
															color_03.g = 0.3019608;
															pTVar10 = SunsetCourt_UIKit.Title("BadgeTxt", pUVar9, "INTEGRITY CHECK FAILED",26.0,color_03,0x202,2.5,false);
															if (pTVar10 != null) {
																pUVar9 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																SunsetCourt_UIKit.Fill(pUVar9,0.0);
																pMVar11 = (pTVar10.klass.vtable)._25_set_raycastTarget.methodPtr;
																(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0);
																SunsetCourt_ApkNotice.OverlayText(pTVar10,0xffa,pMVar11);
																if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																pTVar10 = SunsetCourt_UIKit.Title("Headline", pUVar13, "UNOFFICIAL APK BLOCKED",58.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 9),0x202,1.5,false);
																if (pTVar10 != null) {
																	pMVar11 = (pTVar10.klass.vtable)._25_set_raycastTarget.methodPtr;
																	(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0);
																	pUVar9 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																	if (pUVar9 != null) {
																		UnityEngine_RectTransform.set_anchorMin(pUVar9,(UnityEngine_Vector2_o)0x3f80000000000000);
																		UnityEngine_RectTransform.set_anchorMax(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f800000);
																		UnityEngine_RectTransform.set_pivot(pUVar9,(UnityEngine_Vector2_o)0x3f8000003f000000);
																		UnityEngine_RectTransform.set_anchoredPosition(pUVar9,(UnityEngine_Vector2_o)0xc2d0000000000000);
																		UnityEngine_RectTransform.set_sizeDelta(pUVar9,(UnityEngine_Vector2_o)0x42980000c2800000);
																		SunsetCourt_ApkNotice.OverlayText(pTVar10,0xffa,pMVar11);
																		pTVar10 = SunsetCourt_UIKit.Body("Body", pUVar13, "Official Meta Quest Store installation required. Sideloaded or modified APKs cannot connect.",28.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 10),0x202,true);
																		if (pTVar10 != null) {
																			(*(code *)(pTVar10.klass.vtable)._24_get_raycastTarget.method) (pTVar10,0, (pTVar10.klass.vtable)._25_set_raycastTarget. methodPtr);
																			pUVar13 = TMPro_TMP_Text.get_rectTransform(pTVar10);
																			if (pUVar13 != null) {
																				UnityEngine_RectTransform.set_anchorMin(pUVar13,(UnityEngine_Vector2_o)0x0);
																				UnityEngine_RectTransform.set_anchorMax(pUVar13,(UnityEngine_Vector2_o)0x3f800000);
																				UnityEngine_RectTransform.set_pivot(pUVar13,(UnityEngine_Vector2_o)0x3f000000);
																				UnityEngine_RectTransform.set_anchoredPosition(pUVar13,(UnityEngine_Vector2_o)0x4210000000000000);
																				UnityEngine_RectTransform.set_sizeDelta(pUVar13,(UnityEngine_Vector2_o)0x43020000c2c00000);
																				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
																					func_0x02615088();
																				}
																				bVar1 = UnityEngine_Object.op_Equality(pTVar10, 0x0);
																				if (!bVar1) {
																					if (pTVar10 == null) {
		LAB_02821e64:
																						ThrowNullReferenceException();
																					}
																					bVar1 = UnityEngine_Object.op_Equality( pTVar10.m_fontAsset, 0x0);
																					if (!bVar1) {
																						pUVar7 = TMPro_TMP_Text.get_fontMaterial(pTVar10);
																						bVar1 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
																						if (bVar1) {
																							if (pUVar7 == null) goto LAB_02821e64;
																							UnityEngine_Material.set_renderQueue(pUVar7,0xffa);
																							bVar1 = UnityEngine_Material.HasProperty(pUVar7,"unity_GUIZTestMode");
																							if (bVar1) {
																								iVar2 = UnityEngine_Shader.PropertyToID("unity_GUIZTestMode", "unity_GUIZTestMode");
																								if (pUVar7 != null) {
																									lVar4 = pUVar7.m_CachedPtr;
																									if (lVar4 == 0) {
																										FUN_05931ee8(pUVar7,0);
																									}
																									if (*(int *)&UnityEngine_Material_TypeInfo. field_0xdc == 0) {
																										func_0x02615088();
																									}
																									if (pcRam00000000063b8f90 == (code *)0x0) {
																										pcRam00000000063b8f90 = (code *)func_0x02614fa0(&UNK_011568bc /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
																									}
																									(*pcRam00000000063b8f90)(0x41000000,lVar4,iVar2);
																									return;
																								}
																								ThrowNullReferenceException();
																							}
																						}
																					}
																				}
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
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar5;
		long lVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		pUVar7 = this.canvas;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar1) {
			return;
		}
		fVar11 = this.fade;
		bVar1 = this.closing;
		fVar8 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar8 = fVar8 / 0.35;
		fVar10 = 1.0;
		if (bVar1 != false) {
			fVar10 = 0.0;
		}
		fVar9 = -fVar8;
		if (0.0 <= fVar10 - fVar11) {
			fVar9 = fVar8;
		}
		fVar9 = fVar11 + fVar9;
		if (ABS(fVar10 - fVar11) <= fVar8) {
			fVar9 = fVar10;
		}
		this.fade = fVar9;
		fVar10 = 0.0;
		if ((0.0 <= fVar9) && (fVar10 = fVar9, 1.0 < fVar9)) {
			fVar10 = 1.0;
		}
		if (this.group != null) {
			UnityEngine_CanvasGroup.set_alpha(this.group,fVar10 * fVar10 * (3.0 - (fVar10 + fVar10)));
			if ((this.closing != false) && (this.fade <= 0.0)) {
				bVar1 = UnityEngine_Object.op_Inequality(this.canvas,null);
				if (bVar1) {
					if (this.canvas == null) goto LAB_028220c4;
					obj =  UnityEngine_Component.get_gameObject(this.canvas);
					UnityEngine_Object.Destroy(obj);
				}
				SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets.interfaceType = 0x0;
				func_0x02614f88(SunsetCourt_ApkNotice_TypeInfo.interfaceOffsets,0);
				pUVar3 = UnityEngine_Component.get_gameObject(this);
				uVar4 = 0;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					uVar4 = extraout_x1_01;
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
			x = SunsetCourt_HeadCam.Get();
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if ((this.canvas != null) && (pUVar7 = UnityEngine_Transform.get_parent(this.canvas), x != null)) {
				pUVar2 = UnityEngine_Component.get_transform(x);
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,pUVar2);
				if (!bVar1) {
					return;
				}
				pUVar2 = this.canvas;
				pUVar7 = UnityEngine_Component.get_transform(x);
				if (pUVar2 != null) {
					UnityEngine_Transform.SetParent(pUVar2,pUVar7,false);
					if (this.canvas != null) {
						UnityEngine_Transform.set_localPosition(this.canvas,(UnityEngine_Vector3_o)(ZEXT412(0x3faccccd) << 0x40));
						pUVar7 = this.canvas;
						if (pUVar7 != null) {
							if (pUVar7 == null) {
								ThrowNullReferenceException(0,0);
							}
							lVar6 = pUVar7.m_CachedPtr;
							if (lVar6 != 0) {
								if (pcRam00000000063ba328 == (code *)0x0) {
									pcRam00000000063ba328 = (code *)func_0x02614fa0(&UNK_0117f045 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
								}
								(*pcRam00000000063ba328)(lVar6,&stack0xffffffffffffffd0);
								return;
							}
							FUN_05931ee8(pUVar7,0);
						}
					}
				}
			}
		}
		LAB_028220c4:
		ThrowNullReferenceException();
	}

	private static Camera Head()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		ulong uVar3;
		long *plVar4;
		UnityEngine_Camera_o *pUVar5;
		Il2CppClass *pIVar6;
		undefined8 uVar7;
		long lVar8;
		float fVar9;

		pIVar6 = SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
		if ((bVar2) && (fVar9 = UnityEngine_Time.get_unscaledTime(), (float)SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.offset <= fVar9)) {
			fVar9 = UnityEngine_Time.get_unscaledTime();
			pMVar1 = Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__;
			SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.offset = (int)(fVar9 + 0.5);
			x =  UnityEngine_Object.FindAnyObjectByType<__Canon>(pMVar1);
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_02ac0bd0;
				bVar2 = UnityEngine_Object.op_Inequality(x[10].m_CachedPtr,null);
				if (bVar2) {
					if (x[10].m_CachedPtr == null) goto LAB_02ac0bd0;
					pIVar6 =  UnityEngine_Component.GetComponent<__Canon>(x[10].m_CachedPtr,  Method_UnityEngine_Component_GetComponent<Camera>__);
					SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType = pIVar6;
					func_0x02614f88(SunsetCourt_HeadCam_TypeInfo.interfaceOffsets,pIVar6);
				}
			}
		}
		bVar2 = UnityEngine_Object.op_Inequality( SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType, 0x0);
		if (bVar2) {
			pIVar6 = SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar6 == null) {
		LAB_02ac0bd0:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar6);
			if (bVar2) {
				return SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
			}
		}
		if (pcRam00000000063b8550 == (code *)0x0) {
			pcRam00000000063b8550 = (code *)func_0x02614fa0(&UNK_011363e0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
		}
		uVar3 = (*pcRam00000000063b8550)();
		pMVar1 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__;
		if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__ + 0x38) == 0) {
			func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__);
		}
		if (uVar3 != 0) {
			if ((uVar3 & 1) == 0) {
				plVar4 = (long *)FUN_048f03d4();
				lVar8 = *plVar4;
			}
			else {
				lVar8 = FUN_047be584(uVar3,0);
			}
			if (lVar8 != 0) {
				uVar7 = **(undefined8 **)(pMVar1 + 0x38);
				pUVar5 = func_0x0261508c(lVar8,uVar7);
				if (pUVar5 != null) {
					return pUVar5;
				}
				FUN_026156ac(lVar8,uVar7);
			}
		}
		return 0x0;
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

