// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BoardArt.<>c // TypeDefIndex: 2560
{
	// Fields
	public static readonly BoardArt.<>c <>9; // 0x0
	public static Func<float, float, Color> <>9__29_0; // 0x8
	public static Func<float, float, Color> <>9__31_0; // 0x10
	public static Func<float, float, Color> <>9__33_0; // 0x18
	public static Func<float, float, Color> <>9__35_0; // 0x20

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_BoardArt_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal Color <get_Glow>b__29_0(float x, float y)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Color_o UVar3;

		fVar2 = 1.0 - SQRT(x * x + y * y);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		UVar3.a = fVar1 * fVar1;
		UVar3.g = 1.0;
		UVar3.r = 1.0;
		UVar3.b = 1.0;
		return UVar3;
	}

	internal Color <get_Rays>b__31_0(float x, float y)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		fVar4 = SQRT(x * x + y * y);
		fVar1 = (float)func_0x05c33a40(y,x);
		fVar2 = (float)func_0x05c33a80(fVar1 * 16.0);
		fVar1 = 2.0;
		if (2.0 <= fVar4 * 40.0) {
			fVar1 = fVar4 * 40.0;
		}
		fVar2 = fVar1 * fVar2 * 0.5 + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		fVar3 = 1.0 - fVar4;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar4 = fVar4 * 3.5;
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
			fVar3 = 1.0;
		}
		UVar5.a = fVar1 * fVar2 * fVar3;
		UVar5.g = 1.0;
		UVar5.r = 1.0;
		UVar5.b = 1.0;
		return UVar5;
	}

	internal Color <get_Ring>b__33_0(float x, float y)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Color_o UVar3;

		fVar1 = (0.018 - ABS(SQRT(x * x + y * y) + -0.95)) * 96.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
			fVar2 = 1.0;
		}
		UVar3.g = 1.0;
		UVar3.r = 1.0;
		UVar3.a = fVar2;
		UVar3.b = 1.0;
		return UVar3;
	}

	internal Color <get_Ball>b__35_0(float x, float y)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		fVar2 = SQRT(x * x + y * y);
		fVar3 = (0.96 - fVar2) * 48.0;
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar4 = ABS(x);
		fVar3 = fVar4;
		if (ABS(y) <= fVar4) {
			fVar3 = ABS(y);
		}
		fVar4 = ABS(SQRT(y * y + (fVar4 + -1.15) * (fVar4 + -1.15)) + -0.72);
		if (fVar4 <= fVar3) {
			fVar3 = fVar4;
		}
		fVar4 = (0.075 - fVar3) * 48.0;
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = 1.0, fVar4 <= 1.0)) {
			fVar3 = fVar4;
		}
		fVar4 = (fVar2 + (x * 0.3 - y * 0.3)) * 0.7;
		fVar2 = 0.0;
		if ((0.0 <= fVar4) && (fVar2 = 0.32, fVar4 <= 1.0)) {
			fVar2 = fVar4 * 0.32;
		}
		fVar2 = 1.12 - fVar2;
		UVar5.r = (fVar3 * -0.88 + 1.0) * fVar2;
		UVar5.b = (fVar3 * -0.13 + 0.16) * fVar2;
		UVar5.g = (fVar3 * -0.49 + 0.55) * fVar2;
		UVar5.a = fVar1;
		return UVar5;
	}
}

// Namespace: SunsetCourt
internal static class BoardArt // TypeDefIndex: 2561
{
	// Fields
	public static readonly Color Face; // 0x0
	public static readonly Color Panel; // 0x10
	public static readonly Color PanelDeep; // 0x20
	public static readonly Color Line; // 0x30
	public static readonly Color Cream; // 0x40
	public static readonly Color Dim; // 0x50
	public static readonly Color Gold; // 0x60
	public static readonly Color Red; // 0x70
	public static readonly Color Green; // 0x80
	private static Sprite glow; // 0x90
	private static Sprite rays; // 0x98
	private static Sprite ring; // 0xA0
	private static Sprite ball; // 0xA8
	private static Texture2D stripes; // 0xB0

	// Properties
	public static TMP_FontAsset Big { get; }
	public static TMP_FontAsset Small { get; }
	public static Sprite Glow { get; }
	public static Sprite Rays { get; }
	public static Sprite Ring { get; }
	public static Sprite Ball { get; }
	public static Texture2D Stripes { get; }

	// Methods

	public static TMP_FontAsset get_Big()
	{
		bool bVar1;
		System___Canon_o *pSVar2;
		TMPro_TMP_FontAsset_o *pTVar3;
		SunsetCourt_UIKit_c *pSVar4;
		UnityEngine_Object_o *x;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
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

	public static TMP_FontAsset get_Small()
	{
		bool bVar1;
		TMPro_TMP_FontAsset_o *pTVar2;
		System___Canon_o *pSVar3;
		SunsetCourt_UIRetro_c *method_00;
		SunsetCourt_UIKit_c *pSVar4;
		UnityEngine_Object_o *x;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pTVar2 = SunsetCourt_UIRetro.get_NumberFont();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar2,null);
		if (!bVar1) {
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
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
				pSVar3 = UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Anton SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
				pSVar4 = SunsetCourt_UIKit_TypeInfo;
				*(System___Canon_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pSVar3;
				func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pSVar3);
				bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset, 0x0);
				pSVar4 = SunsetCourt_UIKit_TypeInfo;
				if (bVar1) {
					*(undefined4 *)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x11].field_0xc = 0x3f7ae148;
				}
			}
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **)&pSVar4.interfaceOffsets[0x10].offset, 0x0);
			if (bVar1) {
				pSVar3 = UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Roboto-Black SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
				pSVar4 = SunsetCourt_UIKit_TypeInfo;
				*(System___Canon_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pSVar3;
				func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pSVar3);
			}
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset, 0x0);
			if (bVar1) {
				pTVar2 = SunsetCourt_UIKit.get_Font(0x1);
				pSVar4 = SunsetCourt_UIKit_TypeInfo;
				*(TMPro_TMP_FontAsset_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset = pTVar2;
				func_0x02614f88(&pSVar4.interfaceOffsets[0x10].offset,pTVar2);
			}
			return *(TMPro_TMP_FontAsset_o **)&SunsetCourt_UIKit_TypeInfo.interfaceOffsets[0x10].offset;
		}
		method_00 = SunsetCourt_UIRetro_TypeInfo;
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_UIRetro.Load(method_00);
		return SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].interfaceType;
	}

	public static RectTransform TL(RectTransform rt, float x, float y, float w, float h)
	{
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;

		if (rt != null) {
			UnityEngine_RectTransform.set_anchorMax(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_pivot(rt,(UnityEngine_Vector2_o)0x3f0000003f000000);
			value.x = w * 0.5 + x;
			value.y = -(h * 0.5 + y);
			UnityEngine_RectTransform.set_anchoredPosition(rt,value);
			value_00.y = h;
			value_00.x = w;
			UnityEngine_RectTransform.set_sizeDelta(rt,value_00);
			return rt;
		}
		ThrowNullReferenceException();
	}

	public static RectTransform Group(string name, Transform p, float x, float y, float w, float h)
	{
		UnityEngine_RectTransform_o *this;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Rect(name,p);
		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BoardArt_TypeInfo);
		}
		if (this != null) {
			UnityEngine_RectTransform.set_anchorMax(this,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(this,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_pivot(this,(UnityEngine_Vector2_o)0x3f0000003f000000);
			value.x = w * 0.5 + x;
			value.y = -(h * 0.5 + y);
			UnityEngine_RectTransform.set_anchoredPosition(this,value);
			value_00.y = h;
			value_00.x = w;
			UnityEngine_RectTransform.set_sizeDelta(this,value_00);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static Image Box(Transform p, string name, Color c, float x, float y, float w, float h, float radius = 0, Sprite sprite)
	{
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *rt;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Box(name,p,c,radius,sprite);
		if (this != null) {
			rt = UnityEngine_UI_Graphic.get_rectTransform(this);
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BoardArt_TypeInfo);
				method_00 = extraout_x1_00;
			}
			SunsetCourt_BoardArt.TL(rt,x,y,w,h,method_00);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static TextMeshProUGUI Txt(Transform p, string name, TMP_FontAsset font, float size, Color c, float x, float y, float w, float h, TextAlignmentOptions al = 514, float spacing = 0)
	{
		bool bVar1;
		UnityEngine_RectTransform_o *rt;
		UnityEngine_GameObject_o *this;
		TMPro_TextMeshProUGUI_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		rt = SunsetCourt_UIKit.Rect(name,p);
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BoardArt_TypeInfo);
			method_00 = extraout_x1_00;
		}
		SunsetCourt_BoardArt.TL(rt,x,y,w,h,method_00);
		if ((rt != null) && (this = UnityEngine_Component.get_gameObject(rt), this != null)) {
			__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(font,null);
			if (bVar1) {
				if (__this_00 == null) goto LAB_0291e700;
				TMPro_TMP_Text.set_font(__this_00,font);
			}
			else if (__this_00 == null) goto LAB_0291e700;
			(*(code *)(__this_00.klass.vtable)._24_get_raycastTarget.method) (__this_00,0,(__this_00.klass.vtable)._25_set_raycastTarget.methodPtr);
			(*(code *)(__this_00.klass.vtable)._22_get_color.method) (c.r,c.g,c.b,c.a,__this_00,(__this_00.klass.vtable)._23_set_color.methodPtr);
			TMPro_TMP_Text.set_alignment(__this_00,al);
			TMPro_TMP_Text.set_characterSpacing(__this_00,spacing);
			TMPro_TMP_Text.set_textWrappingMode(__this_00,0);
			TMPro_TMP_Text.set_overflowMode(__this_00,0);
			TMPro_TMP_Text.set_enableAutoSizing(__this_00,true);
			TMPro_TMP_Text.set_fontSizeMax(__this_00,size);
			TMPro_TMP_Text.set_fontSizeMin(__this_00,size * 0.4);
			TMPro_TMP_Text.set_fontSize(__this_00,size);
			(*(code *)(__this_00.klass.vtable)._63_get_text.method) (__this_00,"",(__this_00.klass.vtable)._64_set_text.methodPtr);
			return __this_00;
		}
		LAB_0291e700:
		ThrowNullReferenceException();
	}

	public static float Clamp(float t, float start, float length)
	{
		float fVar1;
		float fVar2;

		fVar2 = (t - start) / length;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1;
	}

	public static float OutCubic(float u)
	{
		float fVar1;

		fVar1 = 1.0 - u;
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	public static float InCubic(float u)
	{
		return u * u * u;
	}

	public static float InOut(float u)
	{
		return u * u * (3.0 - (u + u));
	}

	public static float OutBack(float u)
	{
		float fVar1;

		fVar1 = u + -1.0;
		return fVar1 * fVar1 * (fVar1 * 2.9 + 1.9) + 1.0;
	}

	private static Sprite Make(string name, int w, int h, Func<float, float, Color> pixel)
	{
		long lVar1;
		undefined1 auVar2 [16];
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Object_o *__this_00;
		uint uVar3;
		ulong uVar4;
		long lVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 in_s2;
		undefined4 in_s3;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,w,h,4,true);
		if (this != null) {
			UnityEngine_Object.set_name(this,name);
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x3d);
			colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,h * w);
			if (0 < h) {
				uVar3 = 0;
				uVar4 = 0;
				do {
					if (0 < w) {
						if (pixel == null) goto LAB_0291e9ec;
						lVar5 = (ulong)uVar3 << 0x20;
						uVar6 = 0;
						fVar7 = ((float)(int)uVar4 + 0.5) / (float)h;
						do {
							fVar8 = ((float)(int)uVar6 + 0.5) / (float)w;
							fVar10 = fVar7 + fVar7 + -1.0;
							uVar9 = (*(code *)pixel.invoke_impl) (fVar8 + fVar8 + -1.0,pixel.method_code,pixel.method);
							if (colors == null) goto LAB_0291e9ec;
							lVar1 = lVar5 >> 0x1c;
							uVar6 = uVar6 + 1;
							lVar5 = lVar5 + 0x100000000;
							*(undefined4 *)((long)&colors[0].r + lVar1) = uVar9;
							*(float *)((long)&colors[0].g + lVar1) = fVar10;
							*(undefined4 *)((long)&colors[0].b + lVar1) = in_s2;
							*(undefined4 *)((long)&colors[0].a + lVar1) = in_s3;
						} while ((uint)w != uVar6);
					}
					uVar4 = uVar4 + 1;
					uVar3 = uVar3 + w;
				} while (uVar4 != (uint)h);
			}
			UnityEngine_Texture2D.SetPixels(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			auVar2._4_4_ = (float)h;
			auVar2._0_4_ = (float)w;
			auVar2._8_8_ = 0;
			__this_00 =  UnityEngine_Sprite.Create(this,(UnityEngine_Rect_o)(auVar2 << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0);
			if (__this_00 != null) {
				UnityEngine_Object.set_hideFlags(__this_00,0x3d);
				return __this_00;
			}
		}
		LAB_0291e9ec:
		ThrowNullReferenceException();
	}

	public static Sprite get_Glow()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		SunsetCourt_BoardArt___c_c *pSVar2;
		System_String_o *name;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		System_Func_float__float__Color__o *this;

		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_BoardArt_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			name = "Board glow";
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.offset;
			if (this == null) {
				pIVar4 = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				System_Func<float,_float,_Color>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_BoardArt_<>c_<get_Glow>b__29_0__, 0x0);
				pSVar2 = SunsetCourt_BoardArt_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets.offset,this);
			}
			pIVar4 = SunsetCourt_BoardArt.Make(name,0x80,0x80,this,in_x4);
			pSVar1 = SunsetCourt_BoardArt_TypeInfo;
			SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 9,pIVar4);
		}
		return pIVar4;
	}

	public static Sprite get_Rays()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		SunsetCourt_BoardArt___c_c *pSVar2;
		System_String_o *name;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Sprite_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].offset;
		}
		else {
			if (*(int *)&SunsetCourt_BoardArt_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			name = "Board rays";
			this = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
			if (this == null) {
				object = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_BoardArt_<>c_<get_Rays>b__31_0__, 0x0);
				pSVar2 = SunsetCourt_BoardArt_<>c_TypeInfo;
				SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[1].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 1,this);
			}
			pUVar4 = SunsetCourt_BoardArt.Make(name,0x180,0x180,this,in_x4);
			pSVar1 = SunsetCourt_BoardArt_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[9].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[9].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Sprite get_Ring()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		SunsetCourt_BoardArt___c_c *pSVar2;
		System_String_o *name;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		System_Func_float__float__Color__o *this;

		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_BoardArt_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			name = "Board ring";
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[1].offset;
			if (this == null) {
				pIVar4 = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				System_Func<float,_float,_Color>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_BoardArt_<>c_<get_Ring>b__33_0__, 0x0);
				pSVar2 = SunsetCourt_BoardArt_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[1].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,this);
			}
			pIVar4 = SunsetCourt_BoardArt.Make(name,0x100,0x100,this,in_x4);
			pSVar1 = SunsetCourt_BoardArt_TypeInfo;
			SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 10,pIVar4);
		}
		return pIVar4;
	}

	public static Sprite get_Ball()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		SunsetCourt_BoardArt___c_c *pSVar2;
		System_String_o *name;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Sprite_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].offset;
		}
		else {
			if (*(int *)&SunsetCourt_BoardArt_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			name = "Board ball";
			this = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[2].interfaceType;
			if (this == null) {
				object = SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_BoardArt_<>c_<get_Ball>b__35_0__, 0x0);
				pSVar2 = SunsetCourt_BoardArt_<>c_TypeInfo;
				SunsetCourt_BoardArt_<>c_TypeInfo.interfaceOffsets[2].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 2,this);
			}
			pUVar4 = SunsetCourt_BoardArt.Make(name,0x60,0x60,this,in_x4);
			pSVar1 = SunsetCourt_BoardArt_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[10].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[10].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Stripes()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		bool bVar2;
		UnityEngine_Color32_array *colors;
		long lVar3;
		long lVar4;
		UnityEngine_Color32_o *pUVar5;
		long lVar6;
		Il2CppClass *pIVar7;
		float fVar8;
		float fVar9;

		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar7 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[0xb].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar7,null);
		if (!bVar2) {
			pIVar7 = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(pIVar7,0x40,0x40,4,true);
			if (pIVar7 != null) {
				UnityEngine_Object.set_name(pIVar7,"Board stripes");
				UnityEngine_Texture.set_wrapMode(pIVar7,0);
				UnityEngine_Texture.set_filterMode(pIVar7,2);
				UnityEngine_Object.set_hideFlags(pIVar7,0x3d);
				pSVar1 = SunsetCourt_BoardArt_TypeInfo;
				SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[0xb].interfaceType = pIVar7;
				func_0x02614f88(pSVar1.interfaceOffsets + 0xb,pIVar7);
				colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x1000);
				lVar3 = 0;
				lVar4 = 0;
				pUVar5 = colors.m_Items;
				do {
					lVar6 = 0;
					do {
						fVar8 = (float)((int)lVar4 + (int)lVar6) / 64.0;
						fVar8 = fVar8 - (float)(int)fVar8;
						fVar9 = 0.0;
						if ((0.0 <= fVar8) && (fVar9 = fVar8, 1.0 < fVar8)) {
							fVar9 = 1.0;
						}
						fVar8 = (0.25 - ABS(fVar9 + -0.5)) * 64.0 * 0.6 + 0.5;
						fVar9 = 0.0;
						if ((0.0 <= fVar8) && (fVar9 = fVar8, 1.0 < fVar8)) {
							fVar9 = 1.0;
						}
						if (colors == null) goto LAB_0291f2cc;
						(&pUVar5.rgba)[lVar6] = (int)(fVar9 * 255.0) << 0x18 | 0xffffff;
						lVar6 = lVar6 + 1;
					} while (lVar6 != 0x40);
					lVar4 = lVar4 + 1;
					lVar3 = lVar3 + 0x40;
					pUVar5 = pUVar5 + 0x20;
				} while (lVar4 != 0x40);
				pIVar7 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[0xb].interfaceType;
				if (pIVar7 != null) {
					UnityEngine_Texture2D.SetPixels32(pIVar7,colors);
					pIVar7 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[0xb].interfaceType;
					if (pIVar7 != null) {
						UnityEngine_Texture2D.Apply(pIVar7,true,true);
						goto LAB_0291f2b4;
					}
				}
			}
		LAB_0291f2cc:
			ThrowNullReferenceException();
		}
		LAB_0291f2b4:
		return  SunsetCourt_BoardArt_TypeInfo.interfaceOffsets[0xb].interfaceType;
	}

	private static void .cctor()
	{
		SunsetCourt_BoardArt_c *pSVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		pIVar2 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2.offset = 0x3f8000003de0e0e1;
		pIVar2.interfaceType = 0x3d30b0b13ce0e0e1;
		pSVar1 = SunsetCourt_BoardArt_TypeInfo;
		pIVar2 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2[1].offset = 0x3f8000003e58d8d9;
		pIVar2[1].interfaceType = 0x3db8b8b93d70f0f1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[2].offset = 0x3f8000003e1c9c9d;
		pIVar2[2].interfaceType = 0x3d8080813d20a0a1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[3].offset = 0x3f8000003f008081;
		pIVar2[3].interfaceType = 0x3e9494953e68e8e9;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[4].offset = 0x3f8000003f66e6e7;
		pIVar2[4].interfaceType = 0x3f73f3f43f77f7f8;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[5].offset = 0x3f8000003f54d4d5;
		pIVar2[5].interfaceType = 0x3f24a4a53f149495;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[6].offset = 0x3f8000003e4ccccd;
		pIVar2[6].interfaceType = 0x3f4ccccd3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[7].offset = 0x3f8000003e38b8b9;
		pIVar2[7].interfaceType = 0x3e68e8e93f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[8].offset = 0x3f8000003f048485;
		pIVar2[8].interfaceType = 0x3f68e8e93e989899;
		return;
	}
}

