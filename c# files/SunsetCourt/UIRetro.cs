// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class UIRetro.StarPair // TypeDefIndex: 2659
{
	// Fields
	public Image left; // 0x10
	public Image right; // 0x18

	// Methods

	public void Show(bool on)
	{
		bool bVar1;
		UnityEngine_UI_Image_o *pUVar2;
		long lVar3;

		if (this.left != null) {
			bVar1 = UnityEngine_Behaviour.get_enabled(this.left);
			if (bVar1 == on) {
				return;
			}
			if (this.left != null) {
				UnityEngine_Behaviour.set_enabled(this.left,on);
				pUVar2 = this.right;
				if (pUVar2 != null) {
					if (pUVar2 == null) {
						ThrowNullReferenceException(0,on,0);
					}
					lVar3 = pUVar2.m_CachedPtr;
					if (lVar3 == 0) {
						FUN_05931ee8(pUVar2,0);
					}
					if (pcRam00000000063b9b30 == (code *)0x0) {
						pcRam00000000063b9b30 = (code *)func_0x02614fa0(&UNK_01175591 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
					}
					(*pcRam00000000063b9b30)(lVar3,on);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public enum UIRetro.Style // TypeDefIndex: 2660
{
	// Fields
	public int value__; // 0x0
	public const UIRetro.Style Title = 0;
	public const UIRetro.Style Menu = 1;
	public const UIRetro.Style Numbers = 2;
}

// Namespace: SunsetCourt
public static class UIRetro // TypeDefIndex: 2661
{
	// Fields
	public static readonly Color Cream; // 0x0
	public static readonly Color Gold; // 0x10
	public static readonly Color Orange; // 0x20
	public static readonly Color Red; // 0x30
	public static readonly Color Frame; // 0x40
	public static readonly Color Rail; // 0x50
	public static readonly Color TrimBlue; // 0x60
	public static readonly Color HeadingColor; // 0x70
	private static readonly Color BlueDeep; // 0x80
	private static readonly Color BlueLit; // 0x90
	private static Sprite block; // 0xA0
	private const int BTex = 64;
	private const int BRad = 10;
	private const int BBorder = 16;
	private static Sprite bar; // 0xA8
	private static Sprite sunburst; // 0xB0
	private static Sprite slant; // 0xB8
	private static Sprite solidStar; // 0xC0
	private static TMP_FontAsset cap; // 0xC8
	private static TMP_FontAsset grad; // 0xD0
	private static TMP_FontAsset arc; // 0xD8
	private static Material capTitle; // 0xE0
	private static Material capMenu; // 0xE8
	private static Material gradNum; // 0xF0
	private static Material arcMenu; // 0xF8
	private static bool loaded; // 0x100
	public static readonly Color MainWord; // 0x104
	public static readonly Color MainWordOn; // 0x114

	// Properties
	public static Sprite Block { get; }
	public static Sprite Bar { get; }
	public static Sprite Sunburst { get; }
	public static Sprite Slant { get; }
	public static Sprite SolidStar { get; }
	public static TMP_FontAsset DisplayFont { get; }
	public static TMP_FontAsset NumberFont { get; }

	// Methods

	private static float Hash(int x, int y)
	{
		uint uVar1;

		uVar1 = x * 0x165667b1 + y * 0x27d4eb2f;
		uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
		return (float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777215.0;
	}

	private static float Noise(float x, float y)
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		int iVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		uint uVar9;
		float fVar10;
		undefined8 uVar11;
		uint uVar13;
		ulong uVar12;
		int iVar14;
		int iVar16;
		ulong uVar15;
		uint uVar17;
		uint uVar18;
		undefined8 uVar19;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			iVar4 = (int)(float)(int)x;
		}
		else {
			iVar4 = (int)(float)(int)x;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar5 = (int)(float)(int)y;
		fVar6 = x - (float)iVar4;
		fVar7 = y - (float)iVar5;
		fVar6 = fVar6 * fVar6 * (3.0 - (fVar6 + fVar6));
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar8 = fVar7 * fVar7 * (3.0 - (fVar7 + fVar7));
		fVar7 = 0.0;
		if ((0.0 <= fVar6) && (fVar7 = fVar6, 1.0 < fVar6)) {
			fVar7 = 1.0;
		}
		fVar6 = 0.0;
		if ((0.0 <= fVar8) && (fVar6 = fVar8, 1.0 < fVar8)) {
			fVar6 = 1.0;
		}
		uVar9 = iVar5 * 0x27d4eb2f;
		iVar4 = iVar4 * 0x165667b1;
		iVar14 = uVar9 + 0x27d4eb2f;
		uVar19 = NEON_ext(CONCAT44(iVar4 + 0x165667b1,iVar14),(ulong)uVar9,4,1);
		uVar11 = NEON_ext(CONCAT44(iVar4,iVar5 * 0x40a0847f),(ulong)uVar9,4,1);
		uVar17 = iVar14 + (int)uVar19;
		uVar18 = iVar4 + 0x165667b1 + (int)((ulong)uVar19 >> 0x20);
		uVar9 = iVar14 + (int)uVar11;
		uVar13 = iVar4 + (int)((ulong)uVar11 >> 0x20);
		bVar1 = (byte)(uVar9 >> 0x18);
		bVar2 = (byte)(uVar13 >> 0x18);
		bVar3 = (byte)(uVar17 >> 0x18);
		iVar5 = CONCAT13(bVar3,CONCAT12(bVar3 >> 5 ^ (byte)(uVar17 >> 0x10), CONCAT11((byte)((uVar17 >> 0xd) >> 8) ^ (byte)(uVar17 >> 8), (byte)(uVar17 >> 0xd) ^ (byte)uVar17)));
		bVar3 = (byte)(uVar18 >> 0x18);
		iVar4 = CONCAT13(bVar1,CONCAT12(bVar1 >> 5 ^ (byte)(uVar9 >> 0x10), CONCAT11((byte)((uVar9 >> 0xd) >> 8) ^ (byte)(uVar9 >> 8), (byte)(uVar9 >> 0xd) ^ (byte)uVar9)));
		iVar14 = iVar5 * 0x4bf19f61;
		iVar16 = (int)(CONCAT17(bVar3,CONCAT16(bVar3 >> 5 ^ (byte)(uVar18 >> 0x10), CONCAT15((byte)((uVar18 >> 0xd) >> 8) ^ (byte)(uVar18 >> 8),CONCAT14((byte)(uVar18 >> 0xd) ^ (byte)uVar18, iVar5)))) >> 0x20) * 0x4bf19f61;
		iVar5 = iVar4 * 0x4bf19f61;
		iVar4 = (int)(CONCAT17(bVar2,CONCAT16(bVar2 >> 5 ^ (byte)(uVar13 >> 0x10), CONCAT15((byte)((uVar13 >> 0xd) >> 8) ^ (byte)(uVar13 >> 8), CONCAT14((byte)(uVar13 >> 0xd) ^ (byte)uVar13,iVar4)))) >> 0x20) * 0x4bf19f61;
		uVar15 = CONCAT44(iVar16,iVar14) & 0xffffff00ffffff;
		uVar12 = CONCAT44(iVar4,iVar5) & 0xffffff00ffffff;
		uVar19 = NEON_ucvtf((ulong)CONCAT16((char)(uVar15 >> 0x30), CONCAT15((byte)(uVar15 >> 0x28) ^ (byte)((uint)iVar16 >> 0x18),CONCAT14((byte)(uVar15 >> 0x20) ^ (byte)((uint)iVar16 >> 0x10), (uint)CONCAT12((char)(uVar15 >> 0x10), CONCAT11((byte)(uVar15 >> 8) ^ (byte)((uint) iVar14 >> 0x18), (byte)uVar15 ^ (byte)((uint)iVar14 >> 0x10)))))),4);
		uVar11 = NEON_ucvtf((ulong)CONCAT16((char)(uVar12 >> 0x30), CONCAT15((byte)(uVar12 >> 0x28) ^ (byte)((uint)iVar4 >> 0x18), CONCAT14((byte)(uVar12 >> 0x20) ^ (byte)((uint)iVar4 >> 0x10), (uint)CONCAT12((char)(uVar12 >> 0x10), CONCAT11((byte)(uVar12 >> 8) ^ (byte)((uint)iVar5 >> 0x18), (byte)uVar12 ^ (byte)((uint)iVar5 >> 0x10)))))), 4);
		fVar10 = (float)uVar11 / 16777215.0;
		fVar8 = (float)((ulong)uVar11 >> 0x20) / 16777215.0;
		fVar8 = fVar8 + ((float)((ulong)uVar19 >> 0x20) / 16777215.0 - fVar8) * fVar7;
		return fVar8 + ((fVar10 + ((float)uVar19 / 16777215.0 - fVar10) * fVar7) - fVar8) * fVar6;
	}

	public static Color PanelColor(int x, int y, int tw, int th, float r)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		float fVar5;
		Il2CppClass *pIVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o UVar17;

		fVar15 = (float)x;
		fVar16 = (float)y;
		fVar5 = fVar15 + 0.5;
		fVar7 = fVar16 + 0.5;
		fVar8 = (r - (float)tw / 2.0) + ABS(fVar5 - (float)tw / 2.0);
		fVar9 = (r - (float)th / 2.0) + ABS(fVar7 - (float)th / 2.0);
		fVar10 = fVar8;
		if (fVar8 <= 0.0) {
			fVar10 = 0.0;
		}
		fVar11 = fVar9;
		if (fVar9 <= 0.0) {
			fVar11 = 0.0;
		}
		fVar11 = r - SQRT(fVar10 * fVar10 + fVar11 * fVar11);
		fVar12 = fVar11 + 0.5;
		fVar10 = 0.0;
		if ((0.0 <= fVar12) && (fVar10 = fVar12, 1.0 < fVar12)) {
			fVar10 = 1.0;
		}
		fVar13 = (float)(tw - x) + -0.5;
		fVar14 = (float)(th - y) + -0.5;
		fVar12 = fVar5;
		if (fVar13 <= fVar5) {
			fVar12 = fVar13;
		}
		fVar13 = fVar7;
		if (fVar14 <= fVar7) {
			fVar13 = fVar14;
		}
		if (fVar13 <= fVar12) {
			fVar12 = fVar13;
		}
		bVar1 = false;
		bVar2 = true;
		bVar3 = false;
		if (0.0 < fVar9) {
			bVar1 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar8)) {
				bVar1 = fVar8 < 0.0;
				bVar2 = fVar8 == 0.0;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar1 != bVar3) {
			fVar11 = fVar12;
		}
		if (6.0 <= fVar11) {
			if (fVar11 < 7.2) {
				if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar4 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
				fVar5 = SUB84(pIVar4[4].interfaceType,0);
				fVar7 = (float)((ulong)pIVar4[4].interfaceType >> 0x20);
				pIVar6 =  CONCAT44(fVar7 + ((float)((ulong)pIVar4.interfaceType >> 0x20) - fVar7) * 0.85, fVar5 + (SUB84(pIVar4.interfaceType,0) - fVar5) * 0.85);
				fVar5 = (float)pIVar4[4].offset + ((float)pIVar4.offset - (float)pIVar4[4].offset) * 0.85;
				goto LAB_0296e638;
			}
			if (8.4 <= fVar11) {
				fVar5 = fVar5 / (float)tw + -0.5;
				fVar7 = fVar7 / (float)th + -0.62;
				fVar7 = (fVar5 * fVar5 * 1.4 + fVar7 * fVar7) * -1.3 + 1.15;
				fVar5 = 0.0;
				if ((0.0 <= fVar7) && (fVar5 = fVar7, 1.0 < fVar7)) {
					fVar5 = 1.0;
				}
				fVar8 = (fVar16 * 0.55 + fVar15) / 46.0;
				fVar8 = fVar8 - (float)(int)fVar8;
				fVar7 = 0.0;
				if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
					fVar7 = 1.0;
				}
				fVar8 = 0.06;
				if (0.42 <= fVar7) {
					fVar8 = 0.0;
				}
				method_00 = SunsetCourt_UIRetro_TypeInfo;
				if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				fVar7 = SunsetCourt_UIRetro.Noise(fVar15 / 1.6,fVar16 / 1.6,method_00);
				fVar9 = SunsetCourt_UIRetro.Noise(fVar15 / 30.0,fVar16 / 30.0,method_01);
				pIVar4 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
				fVar5 = fVar5 * 0.85 + fVar8 + (fVar7 + -0.5) * 0.07 + (fVar9 + -0.5) * 0.12;
				if (0.0 <= fVar5) {
					fVar7 = 1.0;
					if (((fVar5 <= 1.0) && (fVar7 = 0.0, 0.0 <= fVar5)) && (fVar7 = fVar5, 1.0 < fVar5)) {
						fVar7 = 1.0;
					}
				}
				else {
					fVar7 = 0.0;
				}
				fVar8 = SUB84(pIVar4[8].interfaceType,0);
				fVar9 = (float)((ulong)pIVar4[8].interfaceType >> 0x20);
				fVar15 = (fVar11 + -6.0 + -2.4) / 9.0;
				if (0.0 <= fVar15) {
					fVar5 = 1.0;
					if (fVar15 <= 1.0) {
						fVar5 = fVar15 * 0.22000003 + 0.78;
					}
				}
				else {
					fVar5 = 0.78;
				}
				pIVar6 =  CONCAT44((fVar9 + ((float)((ulong)pIVar4[9].interfaceType >> 0x20) - fVar9) * fVar7) * fVar5,(fVar8 + (SUB84(pIVar4[9].interfaceType,0) - fVar8) * fVar7) * fVar5);
				fVar5 = ((float)pIVar4[8].offset + ((float)pIVar4[9].offset - (float)pIVar4[8].offset) * fVar7) * fVar5;
				goto LAB_0296e638;
			}
		}
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar6 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[4].interfaceType;
		fVar5 = (float)SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[4].offset;
		LAB_0296e638:
		UVar17.a = fVar10;
		UVar17.b = fVar5;
		UVar17._0_8_ = pIVar6;
		return UVar17;
	}

	public static Sprite get_Block()
	{
		SunsetCourt_UIRetro_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIRetro.MakeBlock((ulong)bVar2);
			pSVar1 = SunsetCourt_UIRetro_TypeInfo;
			SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 10,pIVar3);
		}
		return pIVar3;
	}

	private static Sprite MakeBlock()
	{
		UnityEngine_Vector4_o border;
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		long lVar2;
		ulong uVar3;
		float *pfVar4;
		long lVar5;
		float *pfVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x40,0x40,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x1000);
			lVar2 = 0;
			uVar3 = 0;
			pfVar4 = &colors[0].a;
			do {
				lVar5 = 0;
				fVar9 = ((float)(int)uVar3 / 64.0) * 0.06 + 0.9;
				if (uVar3 < 7) {
					fVar9 = 0.76;
				}
				fVar8 = 1.0;
				if (uVar3 < 0x3c) {
					fVar8 = 0.97;
				}
				fVar7 = ABS((float)(int)uVar3 + 0.5 + -32.0) + -22.0;
				if (uVar3 < 4) {
					fVar9 = 0.58;
				}
				if (fVar7 <= 0.0) {
					fVar7 = 0.0;
				}
				if (uVar3 < 0x39) {
					fVar8 = fVar9;
				}
				pfVar6 = pfVar4;
				do {
					fVar9 = ABS((float)(int)lVar5 + 0.5 + -32.0) + -22.0;
					if (fVar9 <= 0.0) {
						fVar9 = 0.0;
					}
					fVar10 = (10.0 - SQRT(fVar7 * fVar7 + fVar9 * fVar9)) + 0.5;
					fVar9 = 0.0;
					if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
						fVar9 = 1.0;
					}
					if (colors == null) goto LAB_02974980;
					lVar5 = lVar5 + 1;
					((pfVar6 + -3)).r = fVar8;
					pfVar6[-2] = fVar8;
					pfVar6[-1] = fVar8;
					*pfVar6 = fVar9;
					pfVar6 = pfVar6 + 4;
				} while (lVar5 != 0x40);
				uVar3 = uVar3 + 1;
				lVar2 = lVar2 + 0x40;
				pfVar4 = pfVar4 + 0x100;
				if (uVar3 == 0x40) {
					UnityEngine_Texture2D.SetPixels(this,colors);
					UnityEngine_Texture2D.Apply(this,true,true);
					border.z = 16.0;
					border.w = 16.0;
					border.x = 16.0;
					border.y = 16.0;
					pUVar1 = UnityEngine_Sprite.Create(this, (UnityEngine_Rect_o)(ZEXT816(0x4280000042800000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0,border);
					return pUVar1;
				}
			} while( true );
		}
		LAB_02974980:
		ThrowNullReferenceException();
	}

	public static void UseBlock(Image img, float radius)
	{
		SunsetCourt_UIRetro_c *method_00;
		UnityEngine_Sprite_o *value;
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;

		method_00 = SunsetCourt_UIRetro_TypeInfo;
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_UIRetro_TypeInfo,method);
		}
		value = SunsetCourt_UIRetro.get_Block(method_00);
		if (img != null) {
			UnityEngine_UI_Image.set_sprite(img,value);
			UnityEngine_UI_Image.set_type(img,1);
			fVar1 = 2.0;
			if (2.0 <= radius) {
				fVar1 = radius;
			}
			fVar2 = 0.01;
			if (0.01 <= 10.0 / fVar1) {
				fVar2 = 10.0 / fVar1;
			}
			img.m_PixelsPerUnitMultiplier = fVar2;
			(*(code *)(img.klass.vtable)._27_SetLayoutDirty.method) (img,(img.klass.vtable)._28_SetVerticesDirty.methodPtr);
			return;
		}
		ThrowNullReferenceException();
	}

	public static Sprite get_Bar()
	{
		SunsetCourt_UIRetro_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].offset;
		}
		else {
			pUVar3 = SunsetCourt_UIRetro.MakeBar((ulong)bVar2);
			pSVar1 = SunsetCourt_UIRetro_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[10].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[10].offset,pUVar3);
		}
		return pUVar3;
	}

	private static Sprite MakeBar()
	{
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		long lVar2;
		ulong uVar3;
		float *pfVar4;
		long lVar5;
		float *pfVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x100,0x20,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x2000);
			lVar2 = 0;
			uVar3 = 0;
			pfVar4 = &colors[0].a;
			do {
				lVar5 = 0;
				fVar7 = 1.0;
				if (uVar3 < 0x1d) {
					fVar7 = *(float *)(&UNK_011089a8 /* constant table: float[] {0.9, 0.7, -1, 0} or int[] {1063675494, 1060320051, -1082130432, 0} */ + (ulong)(uVar3 < 3) * 4);
				}
				pfVar6 = pfVar4;
				do {
					fVar10 = (float)(0x1f - (int)uVar3) * 0.45 + -12.0 + (float)(int)lVar5 + 0.5;
					fVar8 = 0.0;
					if ((0.0 <= fVar10) && (fVar8 = fVar10, 1.0 < fVar10)) {
						fVar8 = 1.0;
					}
					fVar9 = (float)(int)lVar5 * -0.00390625 + 1.15;
					fVar10 = 0.0;
					if ((0.0 <= fVar9) && (fVar10 = fVar9, 1.0 < fVar9)) {
						fVar10 = 1.0;
					}
					fVar9 = fVar10 * fVar10 + 0.08;
					fVar10 = 1.0;
					if (fVar9 <= 1.0) {
						fVar10 = fVar9;
					}
					if (colors == null) goto LAB_02974d0c;
					lVar5 = lVar5 + 1;
					((pfVar6 + -3)).r = fVar7;
					pfVar6[-2] = fVar7;
					pfVar6[-1] = fVar7;
					*pfVar6 = fVar8 * fVar10;
					pfVar6 = pfVar6 + 4;
				} while (lVar5 != 0x100);
				uVar3 = uVar3 + 1;
				lVar2 = lVar2 + 0x100;
				pfVar4 = pfVar4 + 0x400;
				if (uVar3 == 0x20) {
					UnityEngine_Texture2D.SetPixels(this,colors);
					UnityEngine_Texture2D.Apply(this,true,true);
					pUVar1 =  FUN_058c2dac(0,0,0x43800000,0x4200000042000000,0x3f000000,0x3f000000,0x42c80000, this,0,1,0,0);
					return pUVar1;
				}
			} while( true );
		}
		LAB_02974d0c:
		ThrowNullReferenceException();
	}

	public static RectTransform Highlight(string name, RectTransform row, float arrowSize = 0, float inset = 0)
	{
		UnityEngine_RectTransform_o *rt;
		UnityEngine_RectTransform_o *pUVar1;
		SunsetCourt_UIRetro_c *method_00;
		UnityEngine_Sprite_o *sprite;
		UnityEngine_UI_Image_o *pUVar2;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		undefined4 in_register_00005004;
		undefined4 in_register_00005024;
		UnityEngine_Color_o color;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		rt = SunsetCourt_UIKit.Rect(name,row,method);
		pUVar1 = SunsetCourt_UIKit.Fill(rt,0.0,method_01);
		if (pUVar1 != null) {
			UnityEngine_Transform.SetAsFirstSibling(rt);
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			sprite = SunsetCourt_UIRetro.get_Bar(method_00);
			color.b = 0.16;
			color.a = 0.78;
			color.r = 0.02;
			color.g = 0.05;
			pUVar2 = SunsetCourt_UIKit.Box("Bar",rt,color,0.0,sprite,in_x3);
			if (pUVar2 != null) {
				pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
				SunsetCourt_UIKit.Fill(pUVar1,0.0,method_02);
				pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
				if (pUVar1 != null) {
					UnityEngine_RectTransform.set_offsetMin(pUVar1,(UnityEngine_Vector2_o)0xc0000000c0800000);
					pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
					if (pUVar1 != null) {
						UnityEngine_RectTransform.set_offsetMax(pUVar1,(UnityEngine_Vector2_o)0x4000000041200000);
						pUVar2 = SunsetCourt_UIKit.Box("Edge",rt, * (SunsetCourt_UIRetro_TypeInfo.interfaceOffsets + 1),0.0, 0x0,in_x3);
						if ((pUVar2 != null) && (pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2), pUVar1 != null)) {
							UnityEngine_RectTransform.set_anchorMin(pUVar1,(UnityEngine_Vector2_o)0x0);
							pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
							if (pUVar1 != null) {
								UnityEngine_RectTransform.set_anchorMax(pUVar1,(UnityEngine_Vector2_o)0x3f80000000000000);
								pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
								if (pUVar1 != null) {
									UnityEngine_RectTransform.set_pivot(pUVar1,(UnityEngine_Vector2_o)0x3f00000000000000);
									pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
									if (pUVar1 != null) {
										UnityEngine_RectTransform.set_sizeDelta(pUVar1,(UnityEngine_Vector2_o)0xc0c0000040800000);
										pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(pUVar2);
										if (pUVar1 != null) {
											UnityEngine_RectTransform.set_anchoredPosition(pUVar1,(UnityEngine_Vector2_o)0x40000000);
											return rt;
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

	public static Sprite get_Sunburst()
	{
		SunsetCourt_UIRetro_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIRetro.MakeSunburst((ulong)bVar2);
			pSVar1 = SunsetCourt_UIRetro_TypeInfo;
			SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xb,pIVar3);
		}
		return pIVar3;
	}

	public static Sprite get_Slant()
	{
		SunsetCourt_UIRetro_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Sprite_o *pUVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Sprite_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].offset;
		}
		else {
			pUVar3 = SunsetCourt_UIRetro.MakeSlant((ulong)bVar2);
			pSVar1 = SunsetCourt_UIRetro_TypeInfo;
			*(UnityEngine_Sprite_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xb].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xb].offset,pUVar3);
		}
		return pUVar3;
	}

	private static Sprite MakeSlant()
	{
		UnityEngine_Vector4_o border;
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *colors;
		UnityEngine_Sprite_o *pUVar1;
		long lVar2;
		long lVar3;
		float *pfVar4;
		long lVar5;
		float *pfVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x80,0x40,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x2000);
			lVar2 = 0;
			lVar3 = 0;
			pfVar4 = &colors[0].a;
			do {
				lVar5 = 0;
				fVar7 = ((float)(int)lVar3 + 0.5) * 0.015625;
				fVar8 = 1.08;
				if (fVar7 <= 0.9) {
					fVar8 = 1.0;
				}
				fVar9 = 1.0;
				if (fVar7 <= 1.0) {
					fVar9 = fVar7;
				}
				fVar10 = 0.78;
				if (0.0 <= fVar7) {
					fVar10 = fVar9 * 0.22000003 + 0.78;
				}
				pfVar6 = pfVar4;
				fVar9 = 1.0;
				if (fVar8 * fVar10 <= 1.0) {
					fVar9 = fVar8 * fVar10;
				}
				do {
					fVar8 = (float)(int)lVar5 + 0.5;
					fVar10 = (fVar7 * 30.0 + 98.0) - fVar8;
					fVar8 = fVar8 - fVar7 * 30.0;
					if (fVar10 <= fVar8) {
						fVar8 = fVar10;
					}
					fVar8 = fVar8 + 0.5;
					fVar10 = 0.0;
					if ((0.0 <= fVar8) && (fVar10 = fVar8, 1.0 < fVar8)) {
						fVar10 = 1.0;
					}
					if (colors == null) goto LAB_02975908;
					lVar5 = lVar5 + 1;
					((pfVar6 + -3)).r = fVar9;
					pfVar6[-2] = fVar9;
					pfVar6[-1] = fVar9;
					*pfVar6 = fVar10;
					pfVar6 = pfVar6 + 4;
				} while (lVar5 != 0x80);
				lVar3 = lVar3 + 1;
				lVar2 = lVar2 + 0x80;
				pfVar4 = pfVar4 + 0x200;
				if (lVar3 == 0x40) {
					UnityEngine_Texture2D.SetPixels(this,colors);
					UnityEngine_Texture2D.Apply(this,true);
					border.z = 32.0;
					border.w = 0.0;
					border.x = 32.0;
					border.y = 0.0;
					pUVar1 = UnityEngine_Sprite.Create(this, (UnityEngine_Rect_o)(ZEXT816(0x4280000043000000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0,border);
					return pUVar1;
				}
			} while( true );
		}
		LAB_02975908:
		ThrowNullReferenceException();
	}

	public static Sprite get_SolidStar()
	{
		SunsetCourt_UIRetro_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_UIRetro.MakeSolidStar((ulong)bVar2);
			pSVar1 = SunsetCourt_UIRetro_TypeInfo;
			SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xc,pIVar3);
		}
		return pIVar3;
	}

	private static Sprite MakeSolidStar()
	{
		ulong uVar1;
		uint uVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *colors;
		long lVar3;
		UnityEngine_Sprite_o *pUVar4;
		float *pfVar5;
		ulong uVar6;
		long lVar7;
		long lVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		ulong uVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined1 auStack_48 [4];
		undefined1 auStack_44 [4];

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x40,0x40,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x1000);
			lVar3 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,10);
			if (lVar3 != 0) {
				uVar12 = 0;
				do {
					if (*(uint *)(lVar3 + 0x18) <= uVar12) {
		LAB_02975d10:
						ThrowIndexOutOfRangeException();
					}
					fVar14 = 30.0;
					if ((uVar12 & 1) != 0) {
						fVar14 = 12.5;
					}
					func_0x05c33a10(((float)(int)uVar12 * 36.0 + 90.0) * 0.017453292,auStack_44,auStack_48);
					*(ulong *)(lVar3 + 0x20 + uVar12 * 8) = CONCAT44((float)((ulong)_auStack_48 >> 0x20) * fVar14 + 30.5, (float)_auStack_48 * fVar14 + 32.0);
					uVar12 = uVar12 + 1;
				} while (uVar12 != 10);
				lVar7 = 0;
				uVar13 = NEON_fmov(0x3f800000,4);
				do {
					lVar8 = 0;
					do {
						iVar9 = 0;
						iVar10 = 0;
						do {
							iVar11 = 0;
							fVar14 = ((float)iVar10 + 0.5) * 0.25 + (float)(int)lVar7;
							do {
								uVar2 = 0;
								uVar6 = 9;
								uVar12 = 0;
								pfVar5 = (float *)(lVar3 + 0x24);
								do {
									if ((*(uint *)(lVar3 + 0x18) == uVar12) || (*(uint *)(lVar3 + 0x18) <= uVar6)) goto LAB_02975d10;
									fVar15 = *pfVar5;
									fVar16 = *(float *)(lVar3 + 0x20 + uVar6 * 8 + 4);
									if ((fVar14 < fVar15 == fVar16 <= fVar14) && (((float)iVar11 + 0.5) * 0.25 + (float)(int)lVar8 < pfVar5[-1] + ((fVar14 - fVar15) * (*(float *)(lVar3 + 0x20 + uVar6 * 8) - pfVar5[-1])) / (fVar16 - fVar15))) {
										uVar2 = uVar2 ^ 1;
									}
									uVar1 = uVar12 + 1;
									uVar6 = uVar12 & 0xffffffff;
									pfVar5 = pfVar5 + 2;
									uVar12 = uVar1;
								} while (uVar1 != 10);
								iVar11 = iVar11 + 1;
								iVar9 = iVar9 + uVar2;
							} while (iVar11 != 4);
							iVar10 = iVar10 + 1;
						} while (iVar10 != 4);
						if (colors == null) goto LAB_02975d14;
						uVar12 = lVar8 + lVar7 * 0x40;
						if ((uint)colors.Length <= uVar12) goto LAB_02975d10;
						lVar8 = lVar8 + 1;
						colors[uVar12].r = (float)(int)uVar13;
						colors[uVar12].g = (float)(int)((ulong)uVar13 >> 0x20);
						colors[uVar12].b = 1.0;
						colors[uVar12].a = (float)iVar9 / 16.0;
					} while (lVar8 != 0x40);
					lVar7 = lVar7 + 1;
					if (lVar7 == 0x40) {
						UnityEngine_Texture2D.SetPixels(this,colors);
						UnityEngine_Texture2D.Apply(this,true);
						pUVar4 =  FUN_058c2dac(0,0,0x42800000,0x42800000,0x3f000000,0x3f000000,0x42c80000,this,0, 1,0,0);
						return pUVar4;
					}
				} while( true );
			}
		}
		LAB_02975d14:
		ThrowNullReferenceException();
	}

	private static Sprite MakeSunburst()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		int x;
		int y;
		int iVar5;
		UnityEngine_Texture_o *this;
		UnityEngine_Color_array *px;
		System_Random_o *__this_00;
		UnityEngine_Sprite_o *pUVar6;
		MethodInfo *method_00;
		int iVar7;
		long lVar8;
		long lVar9;
		UnityEngine_Color_o *pUVar10;
		int iVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined1 auVar16 [16];
		undefined8 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fStack_104;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		method_00 = 0x0;
		UnityEngine_Texture2D.ctor(this,0x100,400,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			px = func_0x02614ff8(UnityEngine_Color___TypeInfo,0x19000);
			lVar8 = 0;
			lVar9 = 0;
			pUVar10 = px.m_Items;
			auVar16 = NEON_fmov(0x3f800000,4);
			fStack_104 = 0.8392157;
			do {
				lVar12 = 0;
				fVar21 = (float)(int)lVar9 + 0.5 + -144.0;
				do {
					fVar22 = (float)(int)lVar12 + 0.5 + -128.0;
					fVar13 = (float)func_0x05c33a40(fVar21,fVar22);
					fVar14 = fVar13 * 57.29578 + 90.0;
					fVar18 = fVar14 - (float)(int)(fVar14 / 15.0) * 15.0;
					fVar13 = 0.0;
					if ((0.0 <= fVar18) && (fVar13 = fVar18, 15.0 < fVar18)) {
						fVar13 = 15.0;
					}
					fVar13 = fVar13 / 15.0;
					if (1.0 - fVar13 <= fVar13) {
						fVar13 = 1.0 - fVar13;
					}
					fVar13 = fVar13 * 30.0;
					fVar18 = 0.0;
					if ((0.0 <= fVar13) && (fVar18 = fVar13, 1.0 < fVar13)) {
						fVar18 = 1.0;
					}
					fVar14 = fVar14 - (float)(int)(fVar14 / 30.0) * 30.0;
					if (fVar14 < 0.0) {
		LAB_0297529c:
						fVar13 = 0.0;
						if ((0.0 <= fVar18) && (fVar13 = fVar18, 1.0 < fVar18)) {
							fVar13 = 1.0;
						}
						fVar15 = fVar13 * 0.14901963 + 0.4392157;
						fVar14 = fVar13 * 0.14117646 + 0.5254902;
						fVar18 = fVar13 * 0.086274505 + 0.8392157;
						fVar13 = fVar13 * 0.0 + 1.0;
					}
					else {
						bVar4 = false;
						if ((fVar14 <= 30.0) && (bVar4 = false, !NAN(fVar14))) {
							bVar4 = fVar14 < 15.0;
						}
						if (bVar4) goto LAB_0297529c;
						fVar14 = 0.5254902;
						fVar15 = 0.4392157;
						fVar13 = 1.0;
						fVar18 = fStack_104;
					}
					fVar19 = SQRT((fVar21 * fVar21) / 67200.0 + (fVar22 * fVar22) / 23592.96);
					fVar20 = (fVar19 + -0.55) * 1.4;
					fVar22 = 0.0;
					if ((0.0 <= fVar20) && (fVar22 = 1.0, fVar20 <= 1.0)) {
						fVar22 = fVar20;
					}
					fVar20 = fVar19 * -0.9 + 0.35;
					fVar19 = 0.0;
					if ((0.0 <= fVar20) && (fVar19 = 1.0, fVar20 <= 1.0)) {
						fVar19 = fVar20;
					}
					if (px == null) goto LAB_02975610;
					fVar15 = fVar15 + (0.15686275 - fVar15) * fVar22;
					fVar14 = fVar14 + (0.24313726 - fVar14) * fVar22;
					fVar18 = fVar18 + (0.627451 - fVar18) * fVar22;
					fVar13 = fVar13 + (1.0 - fVar13) * fVar22;
					fVar15 = fVar15 + (auVar16._0_4_ - fVar15) * fVar19;
					fVar14 = fVar14 + (auVar16._4_4_ - fVar14) * fVar19;
					pUVar3 = pUVar10 + lVar12;
					uVar17 = SUB168(CONCAT412(fVar13 + (auVar16._12_4_ - fVar13) * fVar19, CONCAT48(fVar18 + (auVar16._8_4_ - fVar18) * fVar19, CONCAT44(fVar14,fVar15))),8);
					pUVar3.b = (float)(int)uVar17;
					pUVar3.a = (float)(int)((ulong)uVar17 >> 0x20);
					pUVar3.r = fVar15;
					pUVar3.g = fVar14;
					lVar12 = lVar12 + 1;
				} while (lVar12 != 0x100);
				lVar9 = lVar9 + 1;
				lVar8 = lVar8 + 0x100;
				pUVar10 = pUVar10 + 0x100;
			} while (lVar9 != 400);
			__this_00 = func_0x02615454(System_Random_TypeInfo);
			System_Random.ctor(__this_00,0xb);
			if (__this_00 != null) {
				iVar7 = 0;
				bVar4 = false;
				do {
					x = (*(code *)(__this_00.klass.vtable)._5_Next.method) (__this_00,0xe,0xf2,(__this_00.klass.vtable)._6_Next.methodPtr);
					y = (*(code *)(__this_00.klass.vtable)._5_Next.method) (__this_00,0x28,0x17c,(__this_00.klass.vtable)._6_Next.methodPtr);
					iVar5 = (*(code *)(__this_00.klass.vtable)._5_Next.method) (__this_00,3,7,(__this_00.klass.vtable)._6_Next.methodPtr);
					iVar11 = -iVar5;
					if (iVar11 <= iVar5) {
						iVar2 = iVar5;
						do {
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							iVar1 = -iVar11;
							if (-1 < iVar11) {
								iVar1 = iVar11;
							}
							if (!bVar4) {
								if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar4 = true;
							}
							fVar21 = 1.0 - (float)iVar1 / (float)(iVar5 + 1);
							SunsetCourt_UIRetro.Plot(px,0x100,400,x + iVar11,y,fVar21,method_00);
							SunsetCourt_UIRetro.Plot(px,0x100,400,x,y + iVar11,fVar21,method_00);
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (iVar1 <= iVar5 / 3) {
								SunsetCourt_UIRetro.Plot(px,0x100,400,x + iVar11,y + iVar11,fVar21 * 0.6,method_00);
								SunsetCourt_UIRetro.Plot(px,0x100,400,x + iVar11,y + iVar2,fVar21 * 0.6,method_00);
							}
							iVar11 = iVar11 + 1;
							iVar2 = iVar2 + -1;
						} while (iVar11 <= iVar5);
					}
					iVar7 = iVar7 + 1;
				} while (iVar7 != 0xe);
				UnityEngine_Texture2D.SetPixels(this,px);
				UnityEngine_Texture2D.Apply(this,true,true);
				pUVar6 =  FUN_058c2dac(ZEXT816(0),0,0x43800000,0x43c80000,0x3f000000,0x3f000000,0x42c80000, this,0,1,0,0);
				return pUVar6;
			}
		}
		LAB_02975610:
		ThrowNullReferenceException();
	}

	private static void Plot(Color[] px, int w, int h, int x, int y, float a)
	{
		uint uVar1;
		UnityEngine_Color_o *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		undefined1 auVar9 [16];

		if (((y < h) && (x < w)) && (-1 < (y | x))) {
			uVar1 = x + y * w;
			auVar9 = NEON_fmov(0x3f800000,4);
			fVar7 = a;
			if (1.0 < a) {
				fVar7 = 1.0;
			}
			pUVar2 = px.m_Items + (int)uVar1;
			uVar5 = px[(int)uVar1].b;
			uVar6 = px[(int)uVar1].a;
			uVar3 = pUVar2.r;
			uVar4 = pUVar2.g;
			fVar8 = 0.0;
			if (0.0 <= a) {
				fVar8 = fVar7;
			}
			px[(int)uVar1].b = (float)uVar5 + (auVar9._8_4_ - (float)uVar5) * fVar8;
			px[(int)uVar1].a = (float)uVar6 + (auVar9._12_4_ - (float)uVar6) * fVar8;
			pUVar2.r = (float)uVar3 + (auVar9._0_4_ - (float)uVar3) * fVar8;
			pUVar2.g = (float)uVar4 + (auVar9._4_4_ - (float)uVar4) * fVar8;
		}
		return;
	}

	public static UIRetro.StarPair Stars(TextMeshProUGUI label, float size = 15)
	{
		UnityEngine_Color_o color;
		SunsetCourt_UIRetro_StarPair_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_UI_Image_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;

		this =  func_0x02615454(SunsetCourt_UIRetro_StarPair_TypeInfo,method);
		SunsetCourt_UIRetro_StarPair.ctor(this);
		if (label != null) {
			pUVar1 = TMPro_TMP_Text.get_transform(label);
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_UIRetro_TypeInfo);
			}
			color = *(SunsetCourt_UIRetro_TypeInfo.interfaceOffsets + 1);
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pUVar2 = SunsetCourt_UIKit.Icon("StarL",pUVar1,4,size,color,(UnityEngine_Vector2_o)0x0,in_x3);
			if (this != null) {
				this.left = pUVar2;
				func_0x02614f88();
				pUVar1 = TMPro_TMP_Text.get_transform(label);
				method_00 = 0x4;
				pUVar2 = SunsetCourt_UIKit.Icon("StarR",pUVar1,4,size, * (SunsetCourt_UIRetro_TypeInfo.interfaceOffsets + 1), (UnityEngine_Vector2_o)0x0,in_x3);
				this.right = pUVar2;
				func_0x02614f88();
				SunsetCourt_UIRetro.PlaceStars(this,label,size,method_00);
				SunsetCourt_UIRetro_StarPair.Show(this,false);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	public static void PlaceStars(UIRetro.StarPair s, TextMeshProUGUI label, float size)
	{
		uint uVar1;
		int iVar2;
		System_String_o *text;
		UnityEngine_RectTransform_o *pUVar3;
		long *plVar4;
		long lVar5;
		undefined8 uVar6;
		UnityEngine_UI_Image_o *pUVar7;
		float fVar8;
		UnityEngine_Rect_o UVar9;
		UnityEngine_Vector2_o UVar10;

		if (label == null) goto LAB_029761c0;
		text =  (*(code *)(label.klass.vtable)._62_RecalculateMasking.method) (label,(label.klass.vtable)._63_get_text.methodPtr);
		UVar10 = TMPro_TMP_Text.GetPreferredValues(label,text);
		pUVar3 = TMPro_TMP_Text.get_rectTransform(label);
		if (pUVar3 == null) goto LAB_029761c0;
		UVar9 = UnityEngine_RectTransform.get_rect(pUVar3);
		if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UVar9.m_XMin,UVar9.m_YMin,UVar9.m_Width,UVar9.m_Height);
		}
		uVar1 = TMPro_TMP_Text.get_alignment(label);
		if (((uVar1 >> 1 & 1) == 0) && (iVar2 = TMPro_TMP_Text.get_alignment(label), iVar2 != 0x202)) {
			iVar2 = TMPro_TMP_Text.get_alignment(label);
			fVar8 = 0.0;
			if (iVar2 == 0x1002) goto LAB_02976044;
		}
		else {
		LAB_02976044:
			fVar8 = (UVar9.m_Width - UVar10.x) * 0.5;
		}
		plVar4 = (long *)func_0x02614ff8(UnityEngine_UI_Image___TypeInfo,2);
		if ((s == null) || (plVar4 == (long *)0x0)) {
		LAB_029761c0:
			ThrowNullReferenceException();
		}
		pUVar7 = s.left;
		if ((pUVar7 != null) && (lVar5 = func_0x0261508c(pUVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		LAB_029761c8:
			uVar6 = func_0x0261549c();
			FUN_02615078(uVar6,0);
		}
		if ((int)plVar4[3] != 0) {
			plVar4[4] = (long)pUVar7;
			func_0x02614f88(plVar4 + 4,pUVar7);
			pUVar7 = s.right;
			if ((pUVar7 != null) && (lVar5 = func_0x0261508c(pUVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) goto LAB_029761c8;
			if ((*(uint *)(plVar4 + 3) & 0xfffffffe) != 0) {
				plVar4[5] = (long)pUVar7;
				func_0x02614f88(plVar4 + 5,pUVar7);
				uVar1 = *(uint *)(plVar4 + 3);
				if (0 < (int)uVar1) {
					lVar5 = 0;
					do {
						if (uVar1 <= (uint)lVar5) goto LAB_029761c4;
						if ((plVar4[lVar5 + 4] == null) || (pUVar3 = UnityEngine_UI_Graphic.get_rectTransform(plVar4[lVar5 + 4]), pUVar3 == null)) goto LAB_029761c0;
						UnityEngine_RectTransform.set_anchorMax(pUVar3,(UnityEngine_Vector2_o)0x3f00000000000000);
						UnityEngine_RectTransform.set_anchorMin(pUVar3,(UnityEngine_Vector2_o)0x3f00000000000000);
						UnityEngine_RectTransform.set_pivot(pUVar3,(UnityEngine_Vector2_o)0x3f0000003f000000);
						uVar1 = *(uint *)(plVar4 + 3);
						lVar5 = lVar5 + 1;
					} while ((int)lVar5 < (int)uVar1);
				}
				if ((s.left != null) && (pUVar3 = UnityEngine_UI_Graphic.get_rectTransform(s.left), pUVar3 != null)) {
					UVar10.x = fVar8 - size * 0.85;
					UVar10.y = 1.0;
					UnityEngine_RectTransform.set_anchoredPosition(pUVar3,UVar10);
					if ((s.right != null) && (pUVar3 = UnityEngine_UI_Graphic.get_rectTransform(s.right), pUVar3 != null)) {
						if (pUVar3 == null) {
							ThrowNullReferenceException(0,0);
						}
						lVar5 = pUVar3.m_CachedPtr;
						if (lVar5 == 0) {
							FUN_05931ee8(pUVar3,0);
						}
						if (pcRam00000000063ba2b0 == (code *)0x0) {
							pcRam00000000063ba2b0 = (code *)func_0x02614fa0(&UNK_011661d4 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
						}
						(*pcRam00000000063ba2b0)(lVar5,&stack0xffffffffffffffe8);
						return;
					}
				}
				goto LAB_029761c0;
			}
		}
		LAB_029761c4:
		ThrowIndexOutOfRangeException();
	}

	private static void Load()
	{
		int *piVar1;
		SunsetCourt_UIRetro_c *pSVar2;
		System___Canon_o *pSVar3;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0x10].interfaceType != '\0') {
			return;
		}
		*(undefined1 *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0x10].interfaceType = 1;
		pSVar3 = UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Caprasimo SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
		pSVar2 = SunsetCourt_UIRetro_TypeInfo;
		*(System___Canon_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset = pSVar3;
		piVar1 = &pSVar2.interfaceOffsets[0xc].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public static TextMeshProUGUI MainMenuWord(TextMeshProUGUI t)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].offset, 0x0);
			if (bVar1) {
				SunsetCourt_UIRetro.MenuWord(t,method_01);
			}
			else {
				TMPro_TMP_Text.set_font(t, *(TMPro_TMP_FontAsset_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].offset);
				bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xf].offset, 0x0);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,*(undefined8 *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xf].offset, (t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				TMPro_TMP_Text.set_fontStyle(t,0);
				TMPro_TMP_Text.set_characterSpacing(t,1.0);
			}
		}
		return t;
	}

	public static TMP_FontAsset get_DisplayFont()
	{
		SunsetCourt_UIRetro_c *method_00;

		method_00 = SunsetCourt_UIRetro_TypeInfo;
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_UIRetro.Load(method_00);
		return *(TMPro_TMP_FontAsset_o **)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset;
	}

	public static TMP_FontAsset get_NumberFont()
	{
		SunsetCourt_UIRetro_c *method_00;

		method_00 = SunsetCourt_UIRetro_TypeInfo;
		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_UIRetro.Load(method_00);
		return SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].interfaceType;
	}

	public static TextMeshProUGUI Heading(TextMeshProUGUI t)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset, 0x0);
			if (!bVar1) {
				TMPro_TMP_Text.set_font(t, *(TMPro_TMP_FontAsset_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset);
				bVar1 = UnityEngine_Object.op_Inequality( SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].interfaceType, 0x0);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].interfaceType, (t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				TMPro_TMP_Text.set_fontStyle(t,0);
				TMPro_TMP_Text.set_characterSpacing(t,0.5);
				pIVar2 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
				(*(code *)(t.klass.vtable)._22_get_color.method) (*(undefined4 *)&pIVar2.interfaceType, *(undefined4 *)((long)&pIVar2.interfaceType + 4),pIVar2.offset, *(undefined4 *)&pIVar2.field_0xc,t,(t.klass.vtable)._23_set_color.methodPtr);
			}
		}
		return t;
	}

	public static TextMeshProUGUI MenuWord(TextMeshProUGUI t)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *extraout_x1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset, 0x0);
			if (!bVar1) {
				TMPro_TMP_Text.set_font(t, *(TMPro_TMP_FontAsset_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset);
				bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].offset, 0x0);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,*(undefined8 *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].offset, (t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				TMPro_TMP_Text.set_fontStyle(t,0);
				TMPro_TMP_Text.set_characterSpacing(t,0.3);
			}
		}
		return t;
	}

	public static TextMeshProUGUI Numbers(TextMeshProUGUI t)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *extraout_x1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].interfaceType, 0x0);
			if (!bVar1) {
				TMPro_TMP_Text.set_font(t,  SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xd].interfaceType);
				bVar1 = UnityEngine_Object.op_Inequality( SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xf].interfaceType, 0x0);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xf].interfaceType, (t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				TMPro_TMP_Text.set_fontStyle(t,0);
			}
		}
		return t;
	}

	public static void Retype(TMP_Text t, UIRetro.Style s)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		Il2CppClass *x;
		Il2CppClass *value;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			pIVar2 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
			if (s == 2) {
				value = pIVar2[0xd].interfaceType;
				pIVar2 = pIVar2 + 0xf;
			}
			else {
				value = *(Il2CppClass **)&pIVar2[0xc].offset;
				if (s == 0) {
					pIVar2 = pIVar2 + 0xe;
				}
				else {
					pIVar2 = (Il2CppRuntimeInterfaceOffsetPair *)&pIVar2[0xe].offset;
				}
			}
			x = pIVar2.interfaceType;
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				TMPro_TMP_Text.set_font(t,value);
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,x,(t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				if (*(int *)&t.m_enableAutoSizing == 0) {
					return;
				}
				*(undefined4 *)&t.m_enableAutoSizing = 0;
				*(undefined1 *)&t.m_marginLeft = 1;
				(*(code *)(t.klass.vtable)._27_SetLayoutDirty.method) (t,(t.klass.vtable)._28_SetVerticesDirty.methodPtr,0);
				(*(code *)(t.klass.vtable)._26_SetAllDirty.method) (t,(t.klass.vtable)._27_SetLayoutDirty.methodPtr);
				return;
			}
		}
		return;
	}

	public static TextMeshProUGUI Outlined(TextMeshProUGUI t)
	{
		bool bVar1;
		SunsetCourt_UIRetro_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIRetro_TypeInfo,method);
			method = extraout_x1_01;
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			method_00 = SunsetCourt_UIRetro_TypeInfo;
			if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			SunsetCourt_UIRetro.Load(method_00);
			bVar1 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset, 0x0);
			if (!bVar1) {
				TMPro_TMP_Text.set_font(t, *(TMPro_TMP_FontAsset_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xc].offset);
				bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].offset, 0x0);
				if (bVar1) {
					(*(code *)(t.klass.vtable)._65_get_fontSharedMaterial.method) (t,*(undefined8 *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0xe].offset, (t.klass.vtable)._66_set_fontSharedMaterial.methodPtr);
				}
				TMPro_TMP_Text.set_fontStyle(t,0);
				TMPro_TMP_Text.set_characterSpacing(t,0.3);
			}
		}
		return t;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int *piVar1;
		SunsetCourt_UIRetro_c *pSVar2;

		if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = SunsetCourt_UIRetro_TypeInfo;
		*(undefined1 *)&SunsetCourt_UIRetro_TypeInfo.interfaceOffsets[0x10].interfaceType = 0;
		*(undefined8 *)&pSVar2.interfaceOffsets[0xd].offset = 0;
		piVar1 = &pSVar2.interfaceOffsets[0xd].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private static void .cctor()
	{
		undefined4 uVar1;
		SunsetCourt_UIRetro_c *pSVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppClass *pIVar4;

		pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar3.offset = 0x3f8000003f54d4d5;
		pIVar3.interfaceType = 0x3f6eeeef3f77f7f8;
		pSVar2 = SunsetCourt_UIRetro_TypeInfo;
		pIVar3 = SunsetCourt_UIRetro_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar3[1].offset = 0x3f8000003e4ccccd;
		pIVar3[1].interfaceType = 0x3f4ccccd3f800000;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[2].offset = 0x3f8000003e109091;
		pIVar3[2].interfaceType = 0x3ec0c0c13f56d6d7;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[3].offset = 0x3f8000003e30b0b1;
		pIVar3[3].interfaceType = 0x3e48c8c93f30b0b1;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[4].offset = 0x3f8000003e189899;
		pIVar3[4].interfaceType = 0x3d60e0e13d008081;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[5].offset = 0x3f1eb8523e2e147b;
		pIVar3[5].interfaceType = 0x3d75c28f3cf5c28f;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[6].offset = 0x3f0ccccd3f800000;
		pIVar3[6].interfaceType = 0x3f1eb8523ee66666;
		pIVar3 = pSVar2.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar3.field_0xc;
		pIVar4 = pIVar3.interfaceType;
		pIVar3[7].offset = pIVar3.offset;
		*(undefined4 *)&pIVar3[7].field_0xc = uVar1;
		pIVar3[7].interfaceType = pIVar4;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[8].offset = 0x3f8000003f048485;
		pIVar3[8].interfaceType = 0x3e30b0b13da0a0a1;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[9].offset = 0x3f8000003f44c4c5;
		pIVar3[9].interfaceType = 0x3eb0b0b13e30b0b1;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[0x10].field_0xc = 0x3f8000003f72f2f3;
		*(undefined8 *)((long)&pIVar3[0x10].interfaceType + 4) = 0x3f52d2d33f44c4c5;
		pIVar3 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar3[0x11].field_0xc = 0x3f8000003e50d0d1;
		*(undefined8 *)((long)&pIVar3[0x11].interfaceType + 4) = 0x3f3ebebf3f70f0f1;
		return;
	}
}

