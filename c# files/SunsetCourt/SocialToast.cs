// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct SocialToast.Item // TypeDefIndex: 2621
{
	// Fields
	public Social.PopupKind kind; // 0x0
	public string title; // 0x8
	public string text; // 0x10
	public string hint; // 0x18
	public Nullable<Color> color; // 0x20
	public int glyph; // 0x34
}

// Namespace: SunsetCourt
public class SocialToast : MonoBehaviour // TypeDefIndex: 2622
{
	// Fields
	private static SocialToast inst; // 0x0
	private readonly Queue<SocialToast.Item> queue; // 0x20
	private const float W = 620;
	private const float H = 132;
	private const float Hold = 5;
	private Canvas canvas; // 0x28
	private RectTransform content; // 0x30
	private CanvasGroup group; // 0x38
	private Image icon; // 0x40
	private Image accent; // 0x48
	private TextMeshProUGUI title; // 0x50
	private TextMeshProUGUI body; // 0x58
	private TextMeshProUGUI hint; // 0x60
	private RectTransform[] glyphs; // 0x68
	private float shownAt; // 0x70
	private bool showing; // 0x74
	private Transform head; // 0x78

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		UnityEngine_Object_o *pUVar5;
		System_Type_o *pSVar6;
		long *plVar7;
		long lVar8;
		longlong *plVar9;
		long lVar10;
		System_RuntimeTypeHandle_o handle;
		long *plStack_28;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar5 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<SocialToast>__);
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar2) {
			return;
		}
		pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"SocialToast");
		UnityEngine_Object.DontDestroyOnLoad(pUVar5);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<SocialToast>__;
		plVar9 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<SocialToast>__ + 0x38);
		if (plVar9 == (longlong *)0x0) {
			func_0x02650e78(Method_UnityEngine_GameObject_AddComponent<SocialToast>__);
			plVar9 = *(longlong **)(pMVar1 + 0x38);
		}
		handle.value = *plVar9;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar6 = System_Type.GetTypeFromHandle(handle);
		plVar7 = (long *)thunk_FUN_0590d624(pUVar5,pSVar6,0);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if (plVar7 != (long *)0x0) {
			lVar10 = *plVar7;
			uVar4 = func_0x0266fc04(lVar8,lVar10);
			if ((((((uVar4 & 1) == 0) && ((*(ushort *)(lVar10 + 0x12d) >> 0xc & 1) != 0)) && ((*(byte *)(lVar8 + 0x110) >> 5 & 1) != 0)) && ((*(long *)(lVar8 + 0x70) != 0 && (lVar8 = *(long *)(*(long *)(lVar8 + 0x70) + 0x28), lVar8 != 0)))) && ((plStack_28 = (long *)func_0x0266a700(plVar7,lVar8), plStack_28 == (long *)0x0 && ((iVar3 = (*(code *)**(undefined8 **)plVar7[2])((undefined8 *)plVar7[2],lVar8,&plStack_28), -1 < iVar3 && (uVar4 = func_0x0266a790(plVar7,lVar8,plStack_28), (uVar4 & 1) == 0)))))) {
				(**(code **)(*plStack_28 + 0x10))();
				func_0x0266a700(plVar7,lVar8);
			}
		}
		return;
	}

	public static void Show(string title, string text, Color color, int glyph, string hint = "")
	{
		bool bVar1;
		Il2CppClass *pIVar2;
		System_Collections_Generic_Queue_SocialToast_Item__o *this;
		SunsetCourt_SocialToast_Item_o SStack_f0;
		System_Nullable_Color__o SStack_b8;
		SunsetCourt_SocialToast_Item_o SStack_a0;

		pIVar2 = SunsetCourt_SocialToast_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar2,null);
		if (bVar1) {
			pIVar2 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<SocialToast>__);
			SunsetCourt_SocialToast_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			func_0x02614f88(SunsetCourt_SocialToast_TypeInfo.interfaceOffsets,pIVar2);
		}
		bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_SocialToast_TypeInfo.interfaceOffsets.interfaceType, 0x0);
		if (bVar1) {
			return;
		}
		pIVar2 = SunsetCourt_SocialToast_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar2 != null) {
			this = (pIVar2.byval_arg).data;
			SStack_a0.color.value.a = 0.0;
			SStack_a0.glyph = 0;
			SStack_a0.kind = 0;
			SStack_a0._4_4_ = 0;
			SStack_a0.hint = 0x0;
			SStack_a0.text = 0x0;
			SStack_a0.color.value.g = 0.0;
			SStack_a0.color.value.b = 0.0;
			SStack_a0.color.hasValue = false;
			SStack_a0.color._1_3_ = 0;
			SStack_a0.color.value.r = 0.0;
			SStack_a0.title = title;
			func_0x02614f88((ulong)&SStack_a0 | 8,title);
			SStack_a0.text = text;
			func_0x02614f88(&SStack_a0.text,text);
			SStack_b8.hasValue = false;
			SStack_b8._1_3_ = 0;
			SStack_b8.value.r = 0.0;
			SStack_b8.value.g = 0.0;
			SStack_b8.value.b = 0.0;
			SStack_b8.value.a = 0.0;
			System_Nullable<Color>.ctor(&SStack_b8,color,null);
			if (2 < glyph) {
				glyph = 3;
			}
			SStack_a0.color.value.g = SStack_b8.value.g;
			SStack_a0.color.value.b = SStack_b8.value.b;
			SStack_a0.color.hasValue = SStack_b8.hasValue;
			SStack_a0.color._1_3_ = SStack_b8._1_3_;
			SStack_a0.color.value.r = SStack_b8.value.r;
			SStack_a0.glyph = glyph & (glyph >> 0x1f ^ 0xffffffffU);
			SStack_a0.color.value.a = SStack_b8.value.a;
			SStack_a0.hint = hint;
			func_0x02614f88(&SStack_a0.hint,hint);
			if (this != null) {
				SStack_f0.title = SStack_a0.title;
				SStack_f0.kind = SStack_a0.kind;
				SStack_f0._4_4_ = SStack_a0._4_4_;
				SStack_f0.hint = SStack_a0.hint;
				SStack_f0.text = SStack_a0.text;
				SStack_f0.color.value.g = SStack_a0.color.value.g;
				SStack_f0.color.value.b = SStack_a0.color.value.b;
				SStack_f0.color.hasValue = SStack_a0.color.hasValue;
				SStack_f0.color._1_3_ = SStack_a0.color._1_3_;
				SStack_f0.color.value.r = SStack_a0.color.value.r;
				SStack_f0.color.value.a = SStack_a0.color.value.a;
				SStack_f0.glyph = SStack_a0.glyph;
				System_Collections_Generic_Queue<SocialToast_Item>.Enqueue(this,&SStack_f0,  Method_System_Collections_Generic_Queue<SocialToast_Item>_Enqueue__);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		System_Action_Social_PopupKind__string__string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *b;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		b =  func_0x02615454(System_Action<Social_PopupKind,_string,_string>_TypeInfo,method);
		System_Action<__Il2CppInt32Enum,___Canon,___Canon>.ctor(b,this, (longlong)Method_SunsetCourt_SocialToast_OnPopup__,null);
		a = *(System_Delegate_o **)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Combine(a,b);
			pSVar1 = System_Action<Social_PopupKind,_string,_string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<Social_PopupKind,_string,_string>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_Social_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(a,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = a;
			if (pSVar5 != a) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != a;
			a = pSVar3;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		System_Action_Social_PopupKind__string__string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *value;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		value =  func_0x02615454(System_Action<Social_PopupKind,_string,_string>_TypeInfo,method);
		System_Action<__Il2CppInt32Enum,___Canon,___Canon>.ctor(value,this, (longlong)Method_SunsetCourt_SocialToast_OnPopup__,null);
		source = *(System_Delegate_o **)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Social_PopupKind,_string,_string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<Social_PopupKind,_string,_string>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_Social_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	private void OnPopup(Social.PopupKind k, string t, string x)
	{
		System_Collections_Generic_Queue_SocialToast_Item__o *pSVar1;
		SunsetCourt_SocialToast_Item_o SStack_f8;
		SunsetCourt_SocialToast_Item_o SStack_c0;
		ulong uStack_80;
		System_String_o *pSStack_78;
		System_String_o *pSStack_70;
		System_String_o *pSStack_68;
		undefined1 auStack_60 [20];
		int iStack_4c;

		pSVar1 = this.queue;
		stack0xffffffffffffffb0 = 0;
		pSStack_68 = 0x0;
		pSStack_70 = 0x0;
		auStack_60._8_4_ = 0.0;
		auStack_60._12_4_ = 0.0;
		auStack_60[0] = false;
		auStack_60._1_3_ = 0;
		auStack_60._4_4_ = 0.0;
		uStack_80 = (ulong)(uint)k;
		pSStack_78 = t;
		func_0x02614f88((ulong)&uStack_80 | 8,t);
		pSStack_70 = x;
		func_0x02614f88(&pSStack_70,x);
		iStack_4c = k;
		if (pSVar1 != null) {
			SStack_c0.title = pSStack_78;
			SStack_c0._0_8_ = uStack_80;
			SStack_c0.hint = pSStack_68;
			SStack_c0.text = pSStack_70;
			SStack_c0.color.value.g = (float)auStack_60._8_4_;
			SStack_c0.color.value.b = (float)auStack_60._12_4_;
			SStack_c0.color.hasValue = (bool)auStack_60[0];
			SStack_c0.color._1_3_ = auStack_60._1_3_;
			SStack_c0.color.value.r = (float)auStack_60._4_4_;
			SStack_c0.color.value.a = (float)auStack_60._16_4_;
			SStack_c0.glyph = k;
			System_Collections_Generic_Queue<SocialToast_Item>.Enqueue(pSVar1,&SStack_c0,  Method_System_Collections_Generic_Queue<SocialToast_Item>_Enqueue__);
			pSVar1 = this.queue;
			if (pSVar1 != null) {
				if (6 < pSVar1._size) {
					System_Collections_Generic_Queue<SocialToast_Item>.Dequeue(&SStack_f8,pSVar1,  Method_System_Collections_Generic_Queue<SocialToast_Item>_Dequeue__);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Build()
	{
		int icon;
		bool bVar1;
		System_RuntimeTypeHandle_o handle;
		uint uVar2;
		System_Type_array *components;
		System_Type_o *pSVar3;
		long lVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *parent;
		UnityEngine_Canvas_o *pUVar6;
		UnityEngine_CanvasGroup_o *pUVar7;
		UnityEngine_RectTransform_o *pUVar8;
		UnityEngine_Sprite_o *pUVar9;
		UnityEngine_UI_Image_o *pUVar10;
		long *plVar11;
		UnityEngine_RectTransform_array *pUVar12;
		System_String_o *pSVar13;
		TMPro_TextMeshProUGUI_o *pTVar14;
		UnityEngine_Canvas_o **ppUVar15;
		UnityEngine_RectTransform_o **ppUVar16;
		UnityEngine_UI_Image_o **ppUVar17;
		TMPro_TextMeshProUGUI_o **ppTVar18;
		UnityEngine_RectTransform_array **ppUVar19;
		UnityEngine_CanvasGroup_o **ppUVar20;
		undefined8 uVar21;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o color_02;
		uint uStack_64;

		uStack_64 = 0;
		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			if ((pSVar3 != null) && (lVar4 = func_0x0261508c(pSVar3,((components.obj).klass).element_class), lVar4 == 0)) {
				uVar21 = func_0x0261549c();
				goto LAB_0294b20c;
			}
			if ((int)components.Length == 0) {
		LAB_0294b1d4:
				ThrowIndexOutOfRangeException();
			}
			components[0] = pSVar3;
			func_0x02614f88(components.m_Items,pSVar3);
			__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"ToastCanvas",components);
			if (__this_00 != null) {
				UnityEngine_GameObject.set_layer(__this_00,5);
				pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
				parent = UnityEngine_Component.get_transform(this);
				if (pUVar5 != null) {
					UnityEngine_Transform.SetParent(pUVar5,parent,false);
					pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Canvas>__);
					ppUVar15 = &this.canvas;
					*ppUVar15 = pUVar6;
					func_0x02614f88(ppUVar15,pUVar6);
					if (*ppUVar15 != null) {
						UnityEngine_Canvas.set_renderMode(*ppUVar15,2);
						if (*ppUVar15 != null) {
							UnityEngine_Canvas.set_sortingOrder(*ppUVar15,0x1e);
							pUVar7 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
							ppUVar20 = &this.group;
							*ppUVar20 = pUVar7;
							func_0x02614f88(ppUVar20,pUVar7);
							pUVar8 =  UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar8 != null) {
								if (pUVar8.klass != UnityEngine_RectTransform_TypeInfo) {
									FUN_026156ac(pUVar8);
								}
								UnityEngine_RectTransform.set_sizeDelta(pUVar8,(UnityEngine_Vector2_o)0x43040000441b0000);
								uVar21 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
								value.x = (float)uVar21 * 0.0006;
								value.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.0006;
								value.y = (float)((ulong)uVar21 >> 0x20) * 0.0006;
								UnityEngine_Transform.set_localScale(pUVar8,value);
								if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								pUVar8 = SunsetCourt_UIKit.Rect("Content",pUVar8);
								ppUVar16 = &this.content;
								*ppUVar16 = pUVar8;
								func_0x02614f88(ppUVar16,pUVar8);
								SunsetCourt_UIKit.Fill(*ppUVar16,0.0);
								SunsetCourt_UIKit.Glow("Shadow",*ppUVar16, (UnityEngine_Color_o)(ZEXT816(0x3f00000000000000) << 0x40),24.0);
								pUVar8 = *ppUVar16;
								pUVar9 = SunsetCourt_UIKit.PanelSprite(620.0,132.0,11.0);
								color.b = 1.0;
								color.a = 1.0;
								color.r = 1.0;
								color.g = 1.0;
								pUVar10 = SunsetCourt_UIKit.Box("Card",pUVar8,color,0.0,pUVar9);
								if (pUVar10 != null) {
									pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(pUVar10);
									SunsetCourt_UIKit.Fill(pUVar8,0.0);
									color_00.b = 1.0;
									color_00.a = 1.0;
									color_00.r = 1.0;
									color_00.g = 1.0;
									pUVar10 = SunsetCourt_UIKit.Box("Accent", this.content,color_00,2.0, 0x0);
									ppUVar17 = &this.accent;
									*ppUVar17 = pUVar10;
									func_0x02614f88(ppUVar17,pUVar10);
									if (*ppUVar17 != null) {
										pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar17);
										SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000, (UnityEngine_Vector2_o)0x41200000, (UnityEngine_Vector2_o)0x42b0000040800000);
										pUVar8 = this.content;
										pUVar9 = SunsetCourt_UIKit.get_Circle();
										color_01.b = 1.0;
										color_01.a = 1.0;
										color_01.r = 1.0;
										color_01.g = 1.0;
										pUVar10 = SunsetCourt_UIKit.Box("Icon",pUVar8, color_01,0.0,pUVar9);
										ppUVar17 = &this.icon;
										*ppUVar17 = pUVar10;
										func_0x02614f88(ppUVar17,pUVar10);
										if (*ppUVar17 != null) {
											pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar17);
											SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f00000000000000, (UnityEngine_Vector2_o)0x41e00000, (UnityEngine_Vector2_o)0x42a8000042a80000);
											plVar11 = (long *)func_0x02614ff8(SunsetCourt_UIIcon___TypeInfo,4);
											if (plVar11 == (long *)0x0) {
												uVar21 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
											}
											else {
												if (plVar11[3] * (ulong)*(uint *)(*plVar11 + 0xfc) < 0x11) {
													func_0x05c33a00(plVar11 + 4,_DAT_06081c98);
													pUVar12 =  func_0x02614ff8(UnityEngine_RectTransform___TypeInfo,4);
													ppUVar19 = &this.glyphs;
													*ppUVar19 = pUVar12;
													func_0x02614f88(ppUVar19,pUVar12);
													bVar1 = false;
													uStack_64 = 0;
													do {
														uVar2 = uStack_64;
														pUVar12 = *ppUVar19;
														pSVar13 = System_Int32.ToString((int)&uStack_64);
														pSVar13 = System_String.Concat("Glyph",pSVar13);
														if (*ppUVar17 == null) goto LAB_0294b1d0;
														pUVar5 = UnityEngine_Component.get_transform(*ppUVar17);
														if (*(uint *)(plVar11 + 3) <= uStack_64) goto LAB_0294b1d4;
														icon = *(int *)((long)plVar11 + (long)(int)uStack_64 * 4 + 0x20);
														if (!bVar1) {
															if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
																func_0x02615088();
															}
															bVar1 = true;
														}
														pUVar10 = SunsetCourt_UIKit.Icon(pSVar13,pUVar5,icon,44.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 0xd),(UnityEngine_Vector2_o)0x0);
														if ((pUVar10 == null) || (pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(pUVar10), pUVar12 == null)) goto LAB_0294b1d0;
														if ((uint)pUVar12.Length <= uVar2) goto LAB_0294b1d4;
														pUVar12[(int)uVar2] = pUVar8;
														func_0x02614f88();
														uStack_64 = uStack_64 + 1;
													} while ((int)uStack_64 < 4);
													color_02.b = 1.0;
													color_02.a = 1.0;
													color_02.r = 1.0;
													color_02.g = 1.0;
													pTVar14 = SunsetCourt_UIKit.Title("Title", this.content, "FRIEND REQUEST",30.0,color_02,0x1001,1.2,false);
													ppTVar18 = &this.title;
													*ppTVar18 = pTVar14;
													func_0x02614f88(ppTVar18,pTVar14);
													if (*ppTVar18 != null) {
														pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar18);
														SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f80000000000000, (UnityEngine_Vector2_o)0xc160000043040000, (UnityEngine_Vector2_o)0x4228000043e80000);
														if (*ppTVar18 != null) {
															TMPro_TMP_Text.set_overflowMode(*ppTVar18,1);
															pTVar14 = *ppTVar18;
															if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
																func_0x02615088();
															}
															SunsetCourt_UIRetro.Heading(pTVar14);
															pTVar14 = SunsetCourt_UIKit.Label("Body", this.content, "",19.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 9),true,0x1001,1.0);
															ppTVar18 = &this.body;
															*ppTVar18 = pTVar14;
															func_0x02614f88(ppTVar18,pTVar14);
															if (*ppTVar18 != null) {
																pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar18);
																SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f80000000000000, (UnityEngine_Vector2_o)0xc260000043060000, (UnityEngine_Vector2_o)0x41f0000043e80000);
																if (*ppTVar18 != null) {
																	TMPro_TMP_Text.set_overflowMode(*ppTVar18,1);
																	pTVar14 = SunsetCourt_UIKit.Label("Hint", this.content, "",15.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 10),true,0x1001,1.2);
																	ppTVar18 = &this.hint;
																	*ppTVar18 = pTVar14;
																	func_0x02614f88(ppTVar18,pTVar14);
																	if (*ppTVar18 != null) {
																		pUVar8 = TMPro_TMP_Text.get_rectTransform(*ppTVar18);
																		SunsetCourt_UIKit.Place(pUVar8,(UnityEngine_Vector2_o)0x3f80000000000000, (UnityEngine_Vector2_o)0xc2b4000043060000, (UnityEngine_Vector2_o)0x41c0000043e80000);
																		if (*ppTVar18 != null) {
																			TMPro_TMP_Text.set_overflowMode(*ppTVar18,1);
																			if (*ppUVar20 != null) {
																				UnityEngine_CanvasGroup.set_alpha(*ppUVar20,0.0);
																				return;
																			}
																		}
																	}
																}
															}
														}
													}
													goto LAB_0294b1d0;
												}
												uVar21 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
											}
		LAB_0294b20c:
											FUN_02615078(uVar21,0);
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0294b1d0:
		ThrowNullReferenceException();
	}

	private void Show(SocialToast.Item it)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_UI_Image_o *pUVar4;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshProUGUI_o *pTVar5;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		System_String_o **ppSVar6;
		UnityEngine_RectTransform_array *pUVar7;
		UnityEngine_Transform_o **ppUVar8;
		UnityEngine_Canvas_o *x_00;
		System_String_o *pSVar9;
		uint uVar10;
		long lVar11;
		UnityEngine_Transform_o *pUVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o UVar20;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Vector3_o UStack_78;
		UnityEngine_Vector3_o UStack_6c;

		x_00 = this.canvas;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			SunsetCourt_SocialToast.Build(this,method_00);
		}
		iVar1 = it.kind;
		if (iVar1 < 2) {
			if (iVar1 == 0) {
				ppSVar6 = &"MENU  ·  PLAYERS  ·  ACCEPT OR DECLINE";
				fVar13 = 0.78431374;
				fVar16 = 0.34901962;
		LAB_0294b36c:
				fVar15 = 1.0;
				goto LAB_0294b394;
			}
			if (iVar1 == 1) {
				ppSVar6 = &"YOU CAN NOW SEE WHEN THEY'RE ONLINE AND JOIN THEM";
				fVar15 = 0.5411765;
				fVar16 = 0.23921569;
				fVar13 = 1.0;
				goto LAB_0294b394;
			}
		}
		else {
			if (iVar1 == 2) {
				ppSVar6 = &"MENU  ·  SOCIAL  ·  JOIN THE SQUAD WITHIN 60 S";
				fVar15 = 0.20392157;
				fVar13 = 0.5411765;
				fVar16 = 1.0;
				goto LAB_0294b394;
			}
			if (iVar1 == 4) {
				ppSVar6 = &"MENU  ·  SOCIAL  ·  ACCEPT TO JOIN WITHIN 2 MIN";
				fVar13 = 0.47058824;
				fVar16 = 0.65882355;
				goto LAB_0294b36c;
			}
		}
		fVar16 = 1.0;
		fVar15 = 0.3019608;
		ppSVar6 = &"YOU'RE ON YOUR OWN NOW  ·  START OR JOIN ANOTHER SQUAD";
		fVar13 = fVar15;
		LAB_0294b394:
		fVar14 = 1.0;
		if ((it.color).hasValue == false) {
			pSVar9 = *ppSVar6;
		}
		else {
			UVar20 = System_Nullable<Color>.get_Value(&it.color,null);
			fVar14 = UVar20.a;
			fVar15 = UVar20.b;
			fVar13 = UVar20.g;
			fVar16 = UVar20.r;
			pSVar9 = "";
			if (it.hint != null) {
				pSVar9 = it.hint;
			}
		}
		pUVar4 = this.icon;
		if (pUVar4 != null) {
			(*(code *)(pUVar4.klass.vtable)._22_get_color.method) (fVar16,fVar13,fVar15,fVar14,pUVar4,(pUVar4.klass.vtable)._23_set_color.methodPtr);
			pUVar4 = this.accent;
			if (pUVar4 != null) {
				(*(code *)(pUVar4.klass.vtable)._22_get_color.method) (fVar16,fVar13,fVar15,fVar14,pUVar4,(pUVar4.klass.vtable)._23_set_color.methodPtr);
				pUVar7 = this.glyphs;
				if (pUVar7 != null) {
					lVar11 = 0;
					while( true ) {
						uVar2 = (uint)pUVar7.Length;
						uVar10 = (uint)lVar11;
						if ((int)uVar2 <= (int)uVar10) break;
						if ((pUVar7[lVar11] == null) || (__this_00 = UnityEngine_Component.get_gameObject(pUVar7[lVar11]), __this_00 == null)) goto LAB_0294b480;
						UnityEngine_GameObject.SetActive(__this_00,uVar10 == it.glyph);
						pUVar7 = this.glyphs;
						lVar11 = lVar11 + 1;
						if (pUVar7 == null) goto LAB_0294b480;
					}
					pTVar5 = this.title;
					if (pTVar5 != null) {
						(*(code *)(pTVar5.klass.vtable)._63_get_text.method) (pTVar5,it.title,(pTVar5.klass.vtable)._64_set_text.methodPtr);
						pTVar5 = this.title;
						if (pTVar5 != null) {
							(*(code *)(pTVar5.klass.vtable)._22_get_color.method) (fVar16 + (1.0 - fVar16) * 0.25,fVar13 + (1.0 - fVar13) * 0.25, fVar15 + (1.0 - fVar15) * 0.25,fVar14 + (1.0 - fVar14) * 0.25,pTVar5, (pTVar5.klass.vtable)._23_set_color.methodPtr);
							pTVar5 = this.body;
							if (pTVar5 != null) {
								(*(code *)(pTVar5.klass.vtable)._63_get_text.method) (pTVar5,it.text,(pTVar5.klass.vtable)._64_set_text.methodPtr);
								pTVar5 = this.hint;
								if (pTVar5 != null) {
									(*(code *)(pTVar5.klass.vtable)._63_get_text.method) (pTVar5,pSVar9,(pTVar5.klass.vtable)._64_set_text.methodPtr);
									fVar13 = UnityEngine_Time.get_unscaledTime();
									this.shownAt = fVar13;
									this.showing = true;
									SunsetCourt_UIFeedback.Notify();
									ppUVar8 = &this.head;
									pUVar12 = *ppUVar8;
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
									if (bVar3) {
										x =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
										bVar3 = UnityEngine_Object.op_Inequality(x,null);
										pUVar12 = 0x0;
										if (bVar3) {
											if (x == null) goto LAB_0294b818;
											pUVar12 = x[10].m_CachedPtr;
										}
										*ppUVar8 = pUVar12;
										func_0x02614f88(ppUVar8);
									}
									bVar3 = UnityEngine_Object.op_Equality(*ppUVar8,null);
									if ((bVar3) || (bVar3 = UnityEngine_Object.op_Equality(this.canvas, 0x0), bVar3)) {
										return;
									}
									if (*ppUVar8 != null) {
										UVar17 = UnityEngine_Transform.get_position(*ppUVar8);
										if (*ppUVar8 != null) {
											UVar18 = UnityEngine_Transform.get_forward(*ppUVar8);
											if (*ppUVar8 != null) {
												UVar19 = UnityEngine_Transform.get_up(*ppUVar8);
												if (this.canvas != null) {
													pUVar12 = UnityEngine_Component.get_transform(this.canvas);
													if (pUVar12 != null) {
														value.y = UVar17.y + UVar18.y * 1.05 + UVar19.y * 0.24;
														value.x = UVar17.x + UVar18.x * 1.05 + UVar19.x * 0.24;
														value.z = UVar17.z + UVar18.z * 1.05 + UVar19.z * 0.24;
														UnityEngine_Transform.set_position(pUVar12,value);
														UVar17 = UnityEngine_Transform.get_position(pUVar12);
														if (*ppUVar8 != null) {
															UVar18 = UnityEngine_Transform.get_position(*ppUVar8);
															if (*ppUVar8 != null) {
																UVar19 = UnityEngine_Transform.get_up(*ppUVar8);
																UStack_78.z = UVar19.z;
																UStack_78.y = UVar19.y;
																UStack_78.x = UVar19.x;
																UStack_6c.x = UVar17.x - UVar18.x;
																UStack_6c.y = UVar17.y - UVar18.y;
																UStack_6c.z = UVar17.z - UVar18.z;
																value_00 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_6c,&UStack_78);
																UnityEngine_Transform.set_rotation(pUVar12,value_00);
																return;
															}
														}
													}
												}
											}
										}
									}
		LAB_0294b818:
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		LAB_0294b480:
		ThrowNullReferenceException();
	}

	private void Place(bool snap)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o **ppUVar2;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_78;
		UnityEngine_Vector3_o UStack_6c;

		ppUVar2 = &this.head;
		pUVar3 = *ppUVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			x =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pUVar3 = 0x0;
			if (bVar1) {
				if (x == null) goto LAB_0294b818;
				pUVar3 = x[10].m_CachedPtr;
			}
			*ppUVar2 = pUVar3;
			func_0x02614f88(ppUVar2);
		}
		bVar1 = UnityEngine_Object.op_Equality(*ppUVar2,null);
		if ((bVar1) || (bVar1 = UnityEngine_Object.op_Equality(this.canvas,null), bVar1)) {
			return;
		}
		if (*ppUVar2 != null) {
			UVar9 = UnityEngine_Transform.get_position(*ppUVar2);
			if (*ppUVar2 != null) {
				UVar10 = UnityEngine_Transform.get_forward(*ppUVar2);
				if (*ppUVar2 != null) {
					UVar11 = UnityEngine_Transform.get_up(*ppUVar2);
					if (this.canvas != null) {
						fVar7 = UVar9.y + UVar10.y * 1.05 + UVar11.y * 0.24;
						fVar6 = UVar9.z + UVar10.z * 1.05 + UVar11.z * 0.24;
						fVar8 = UVar9.x + UVar10.x * 1.05 + UVar11.x * 0.24;
						pUVar3 = UnityEngine_Component.get_transform(this.canvas);
						if (snap) {
							if (pUVar3 == null) goto LAB_0294b818;
						}
						else {
							if (pUVar3 == null) goto LAB_0294b818;
							UVar9 = UnityEngine_Transform.get_position(pUVar3);
							fVar4 = UnityEngine_Time.get_unscaledDeltaTime();
							fVar5 = (float)func_0x05c33a20(fVar4 * -8.0);
							fVar5 = 1.0 - fVar5;
							fVar4 = 0.0;
							if ((0.0 <= fVar5) && (fVar4 = fVar5, 1.0 < fVar5)) {
								fVar4 = 1.0;
							}
							fVar8 = UVar9.x + (fVar8 - UVar9.x) * fVar4;
							fVar7 = UVar9.y + (fVar7 - UVar9.y) * fVar4;
							fVar6 = UVar9.z + (fVar6 - UVar9.z) * fVar4;
						}
						UVar9.y = fVar7;
						UVar9.x = fVar8;
						UVar9.z = fVar6;
						UnityEngine_Transform.set_position(pUVar3,UVar9);
						UVar9 = UnityEngine_Transform.get_position(pUVar3);
						if (*ppUVar2 != null) {
							UVar10 = UnityEngine_Transform.get_position(*ppUVar2);
							if (*ppUVar2 != null) {
								UVar11 = UnityEngine_Transform.get_up(*ppUVar2);
								UStack_78.z = UVar11.z;
								UStack_78.y = UVar11.y;
								UStack_78.x = UVar11.x;
								UStack_6c.x = UVar9.x - UVar10.x;
								UStack_6c.y = UVar9.y - UVar10.y;
								UStack_6c.z = UVar9.z - UVar10.z;
								value = UnityEngine_Quaternion.Internal_LookRotation(&UStack_6c,&UStack_78);
								UnityEngine_Transform.set_rotation(pUVar3,value);
								return;
							}
						}
					}
				}
			}
		}
		LAB_0294b818:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_CanvasGroup_o *pUVar1;
		System_Collections_Generic_Queue_SocialToast_Item__o *__this_00;
		MethodInfo *in_x2;
		long lVar2;
		UnityEngine_RectTransform_o *__this_01;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		SunsetCourt_SocialToast_Item_o SStack_a0;
		SunsetCourt_SocialToast_Item_o SStack_68;

		if (this.showing == false) {
			__this_00 = this.queue;
			if (__this_00 != null) {
				if (0 < __this_00._size) {
					System_Collections_Generic_Queue<SocialToast_Item>.Dequeue(&SStack_68,__this_00,  Method_System_Collections_Generic_Queue<SocialToast_Item>_Dequeue__);
					SStack_a0.title = SStack_68.title;
					SStack_a0.kind = SStack_68.kind;
					SStack_a0._4_4_ = SStack_68._4_4_;
					SStack_a0.hint = SStack_68.hint;
					SStack_a0.text = SStack_68.text;
					SStack_a0.color.value.g = SStack_68.color.value.g;
					SStack_a0.color.value.b = SStack_68.color.value.b;
					SStack_a0.color.hasValue = SStack_68.color.hasValue;
					SStack_a0.color._1_3_ = SStack_68.color._1_3_;
					SStack_a0.color.value.r = SStack_68.color.value.r;
					SStack_a0.color.value.a = SStack_68.color.value.a;
					SStack_a0.glyph = SStack_68.glyph;
					SunsetCourt_SocialToast.Show(this,&SStack_a0,in_x2);
				}
				return;
			}
		}
		else {
			fVar3 = UnityEngine_Time.get_unscaledTime();
			fVar3 = fVar3 - this.shownAt;
			if (fVar3 <= 5.25) {
				SunsetCourt_SocialToast.Place(this,false,in_x2);
				if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar4 = SunsetCourt_UITheme.EaseOut(fVar3 * 4.0);
				fVar5 = (fVar3 + -5.0) * 4.0;
				fVar6 = 0.0;
				if ((0.0 <= fVar5) && (fVar6 = fVar5, 1.0 < fVar5)) {
					fVar6 = 1.0;
				}
				__this_01 = this.content;
				fVar4 = SunsetCourt_UITheme.Travel((1.0 - fVar4) * 40.0 + fVar6 * 30.0);
				if (__this_01 != null) {
					UnityEngine_RectTransform.set_anchoredPosition(__this_01,(UnityEngine_Vector2_o)((ulong)(uint)fVar4 << 0x20));
					pUVar1 = this.group;
					fVar3 = fVar3 / 0.15;
					fVar4 = 0.0;
					if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
						fVar4 = 1.0;
					}
					if (pUVar1 != null) {
						fVar4 = (1.0 - fVar6) * fVar4;
						goto LAB_0294b9e4;
					}
				}
			}
			else {
				pUVar1 = this.group;
				this.showing = false;
				if (pUVar1 != null) {
					fVar4 = 0.0;
		LAB_0294b9e4:
					if (pUVar1 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar2 = pUVar1.m_CachedPtr;
					if (lVar2 == 0) {
						FUN_05931ee8(pUVar1,0);
					}
					if (pcRam00000000063be560 == (code *)0x0) {
						pcRam00000000063be560 = (code *)func_0x02614fa0(&UNK_011a7ade /* constant table: int[] {1953066581, 1735279993, 778399337, 1986945347} */);
					}
					(*pcRam00000000063be560)(fVar4,lVar2);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Queue_SocialToast_Item__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_Queue<SocialToast_Item>_TypeInfo,method);
		System_Collections_Generic_Queue<SocialToast_Item>.ctor(__this_00, Method_System_Collections_Generic_Queue<SocialToast_Item>__ctor__);
		this.queue = __this_00;
		func_0x02614f88(&this.queue,__this_00);
		this.shownAt = -99.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

