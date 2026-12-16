// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum FxSet.Motif // TypeDefIndex: 2010
{
	// Fields
	public int value__; // 0x0
	public const FxSet.Motif Link = 0;
	public const FxSet.Motif Note = 1;
	public const FxSet.Motif Swirl = 2;
	public const FxSet.Motif Ufo = 3;
	public const FxSet.Motif Flame = 4;
	public const FxSet.Motif Flake = 5;
	public const FxSet.Motif Drop = 6;
	public const FxSet.Motif Eye = 7;
	public const FxSet.Motif Bill = 8;
	public const FxSet.Motif Feather = 9;
	public const FxSet.Motif Petal = 10;
	public const FxSet.Motif Bolt = 11;
	public const FxSet.Motif Comet = 12;
	public const FxSet.Motif Bulb = 13;
	public const FxSet.Motif Bell = 14;
	public const FxSet.Motif Gift = 15;
	public const FxSet.Motif Crown = 16;
	public const FxSet.Motif Cane = 17;
	public const FxSet.Motif Shard = 18;
	public const FxSet.Motif Splat = 19;
	public const FxSet.Motif Speaker = 20;
}

// Namespace: 
public struct FxSet.Set // TypeDefIndex: 2011
{
	// Fields
	public int fx; // 0x0
	public string key; // 0x8
	public string name; // 0x10
	public string blurb; // 0x18
	public Color hi; // 0x20
	public Color main; // 0x30
	public Color deep; // 0x40
	public FxSet.Motif motif; // 0x50
	public bool christmas; // 0x54
}

// Namespace: SunsetCourt
public static class FxSet // TypeDefIndex: 2012
{
	// Fields
	public const int TrailFirst = 32;
	public const int BallFirst = 39;
	public static readonly FxSet.Set[] All; // 0x0
	public const string TrailPrefix = "trail.";
	public const string BallPrefix = "ball.";
	private static string[] trailItems; // 0x8
	private static string[] ballItems; // 0x10

	// Properties
	public static int Count { get; }

	// Methods

	private static Color H(string hex)
	{
		UnityEngine_Color_o UVar1;
		System_String_o *htmlString;
		UnityEngine_Color_o UStack_30;

		UStack_30.r = 0.0;
		UStack_30.g = 0.0;
		UStack_30.b = 0.0;
		UStack_30.a = 0.0;
		htmlString = System_String.Concat("#",hex);
		UnityEngine_ColorUtility.TryParseHtmlString(htmlString,&UStack_30);
		UVar1.b = UStack_30.b;
		UVar1.a = UStack_30.a;
		UVar1.r = UStack_30.r;
		UVar1.g = UStack_30.g;
		return UVar1;
	}

	public static int get_Count()
	{
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar1 != null) {
			return *(int *)&pIVar1.namespaze;
		}
		ThrowNullReferenceException();
	}

	public static bool IsTrail(int trail)
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_FxSet_c *method_00;
		MethodInfo *extraout_x1;

		if (trail < 0x20) {
			bVar1 = false;
		}
		else {
			method_00 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
			}
			iVar2 = SunsetCourt_FxSet.get_Count(method_00);
			bVar1 = trail < iVar2 + 0x20;
		}
		return bVar1;
	}

	public static int TrailOf(int set)
	{
		return set + 0x20;
	}

	public static int SetOfTrail(int trail)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		bVar2 = SunsetCourt_FxSet.IsTrail(trail,method);
		iVar1 = trail + -0x20;
		if (!bVar2) {
			iVar1 = -1;
		}
		return iVar1;
	}

	public static bool IsBall(int skin)
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_FxSet_c *method_00;
		MethodInfo *extraout_x1;

		if (skin < 0x27) {
			bVar1 = false;
		}
		else {
			method_00 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
			}
			iVar2 = SunsetCourt_FxSet.get_Count(method_00);
			bVar1 = skin < iVar2 + 0x27;
		}
		return bVar1;
	}

	public static int BallOf(int set)
	{
		return set + 0x27;
	}

	public static int SetOfBall(int skin)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		bVar2 = SunsetCourt_FxSet.IsBall(skin,method);
		iVar1 = skin + -0x27;
		if (!bVar2) {
			iVar1 = -1;
		}
		return iVar1;
	}

	public static int SetOfFx(int fx)
	{
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;
		uint uVar2;
		long lVar3;

		lVar3 = 0x20;
		uVar2 = 0;
		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
		}
		while( true ) {
			pIVar1 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
			if ((int)*(uint *)&pIVar1.namespaze <= (int)uVar2) {
				return -1;
			}
			if (*(int *)((long)&pIVar1.image + lVar3) == fx) break;
			uVar2 = uVar2 + 1;
			lVar3 = lVar3 + 0x58;
		}
		return uVar2;
	}

	public static string TrailItem(int set)
	{
		SunsetCourt_FxSet_c *pSVar1;
		undefined8 uVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		long lVar6;
		ulong uVar7;
		long lVar8;
		long lVar9;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
		}
		lVar9 = *(long *)&SunsetCourt_FxSet_TypeInfo.interfaceOffsets.offset;
		if (lVar9 != 0) {
		LAB_02a03d10:
			if ((uint)set < *(uint *)(lVar9 + 0x18)) {
				return *(System_String_o **)(lVar9 + (long)set * 8 + 0x20);
			}
		LAB_02a03d3c:
			ThrowIndexOutOfRangeException();
		}
		pIVar4 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 != null) {
			uVar2 = func_0x02614ff8(string___TypeInfo,*(undefined4 *)&pIVar4.namespaze);
			pSVar1 = SunsetCourt_FxSet_TypeInfo;
			*(undefined8 *)&SunsetCourt_FxSet_TypeInfo.interfaceOffsets.offset = uVar2;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,uVar2);
			pIVar5 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets;
			pIVar4 = pIVar5.interfaceType;
			if (pIVar4 != null) {
				lVar6 = 0;
				uVar7 = 0;
				lVar8 = 0x20;
				do {
					lVar9 = *(long *)&pIVar5.offset;
					if ((long)(int)*(uint *)&pIVar4.namespaze <= (long)uVar7) {
						if (lVar9 != 0) goto LAB_02a03d10;
						break;
					}
					if (*(uint *)&pIVar4.namespaze <= uVar7) goto LAB_02a03d3c;
					pSVar3 = "trail.christmaspack";
					if ((&pIVar4.field_0x74)[lVar6] == '\0') {
						pSVar3 = System_String.Concat("trail.", *(System_String_o **)((long)&(pIVar4.byval_arg).bits + lVar6));
					}
					if (lVar9 == 0) break;
					if (*(uint *)(lVar9 + 0x18) <= uVar7) goto LAB_02a03d3c;
					*(System_String_o **)(lVar9 + uVar7 * 8 + 0x20) = pSVar3;
					func_0x02614f88(lVar9 + lVar8);
					uVar7 = uVar7 + 1;
					lVar6 = lVar6 + 0x58;
					lVar8 = lVar8 + 8;
					pIVar5 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets;
					pIVar4 = pIVar5.interfaceType;
				} while (pIVar4 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static string BallItem(int set)
	{
		SunsetCourt_FxSet_c *pSVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		long lVar5;
		ulong uVar6;
		long lVar7;
		Il2CppClass *pIVar8;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
		}
		pIVar8 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar8 != null) {
		LAB_02a03eb0:
			if ((uint)set < *(uint *)&pIVar8.namespaze) {
				return (&(pIVar8.byval_arg).data)[set];
			}
		LAB_02a03edc:
			ThrowIndexOutOfRangeException();
		}
		pIVar8 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar8 != null) {
			pIVar8 = func_0x02614ff8(string___TypeInfo,*(undefined4 *)&pIVar8.namespaze);
			pSVar1 = SunsetCourt_FxSet_TypeInfo;
			SunsetCourt_FxSet_TypeInfo.interfaceOffsets[1].interfaceType = pIVar8;
			func_0x02614f88(pSVar1.interfaceOffsets + 1,pIVar8);
			pIVar4 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets;
			pIVar3 = pIVar4.interfaceType;
			if (pIVar3 != null) {
				lVar5 = 0;
				uVar6 = 0;
				lVar7 = 0x20;
				do {
					pIVar8 = pIVar4[1].interfaceType;
					if ((long)(int)*(uint *)&pIVar3.namespaze <= (long)uVar6) {
						if (pIVar8 != null) goto LAB_02a03eb0;
						break;
					}
					if (*(uint *)&pIVar3.namespaze <= uVar6) goto LAB_02a03edc;
					pSVar2 = "ball.christmaspack";
					if ((&pIVar3.field_0x74)[lVar5] == '\0') {
						pSVar2 = System_String.Concat("ball.", *(System_String_o **)((long)&(pIVar3.byval_arg).bits + lVar5));
					}
					if (pIVar8 == null) break;
					if (*(uint *)&pIVar8.namespaze <= uVar6) goto LAB_02a03edc;
					(&(pIVar8.byval_arg).data)[uVar6] = pSVar2;
					func_0x02614f88((long)&pIVar8.image + lVar7);
					uVar6 = uVar6 + 1;
					lVar5 = lVar5 + 0x58;
					lVar7 = lVar7 + 8;
					pIVar4 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets;
					pIVar3 = pIVar4.interfaceType;
				} while (pIVar3 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static int SetOfItem(string item, out bool trail)
	{
		bool bVar1;
		bool bVar2;
		System_String_o *pSVar3;
		SunsetCourt_FxSet_c *pSVar4;
		Il2CppClass *pIVar5;
		ulong uVar6;
		long lVar7;

		*trail = false;
		bVar1 = System_String.IsNullOrEmpty(item);
		if (bVar1) {
		LAB_02a03f84:
			uVar6 = 0xffffffff;
		LAB_02a03f88:
			return (int)uVar6;
		}
		if (item != null) {
			bVar1 = System_String.StartsWith(item,"trail.");
			bVar2 = System_String.StartsWith(item,"ball.");
			if ((!bVar1) && (!bVar2)) goto LAB_02a03f84;
			pSVar3 = "ball.";
			if (bVar1) {
				pSVar3 = "trail.";
			}
			if (pSVar3 != null) {
				pSVar3 = System_String.Substring(item,pSVar3._stringLength);
				lVar7 = 0;
				uVar6 = 0;
				pSVar4 = SunsetCourt_FxSet_TypeInfo;
				if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pSVar4 = SunsetCourt_FxSet_TypeInfo;
				}
				while (pIVar5 = pSVar4.interfaceOffsets.interfaceType, pIVar5 != null) {
					if ((long)(int)*(uint *)&pIVar5.namespaze <= (long)uVar6) goto LAB_02a03f84;
					if (((&pIVar5.field_0x74)[lVar7] == '\0') && (bVar2 = System_String.op_Equality(*(System_String_o **)((long)&(pIVar5.byval_arg).bits + lVar7),pSVar3), pSVar4 = SunsetCourt_FxSet_TypeInfo, bVar2)) {
						*trail = bVar1;
						goto LAB_02a03f88;
					}
					uVar6 = uVar6 + 1;
					lVar7 = lVar7 + 0x58;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static int Price(int set)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		int iVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
			method = extraout_x1_02;
		}
		pIVar3 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
		if ((&pIVar3.field_0x74)[(long)set * 0x58] != '\0') {
			return 0;
		}
		iVar2 = *(int *)((long)&pIVar3.byval_arg + (long)set * 0x58);
		if (*(int *)&SunsetCourt_ShopItems_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ShopItems_TypeInfo,method);
		}
		method_00 = 0x0;
		if (*(int *)&SunsetCourt_ShopItems_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		iVar1 = SunsetCourt_ShopItems.MakePrice(iVar2,method_00);
		iVar2 = 500;
		if (iVar1 < 1) {
			iVar2 = 0;
		}
		return iVar2;
	}

	public static int MotifAt(FxSet.Motif m, Vector2 p)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		SunsetCourt_FxSet_c *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		char cVar6;
		uint uVar7;
		uint uVar8;
		uint uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fStack_88;
		float fStack_84;
		float fStack_80;
		float fStack_7c;
		undefined8 uStack_78;
		UnityEngine_Vector2_o UStack_38;

		fVar14 = p.y;
		fVar10 = p.x;
		UStack_38 = p;
		uStack_78 = 0;
		switch(m) {
		case 0:
			fVar11 = (fVar10 + 0.34) / 0.62;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				bVar3 = cRam000000000639d59b == '\0';
				method = extraout_x1_09;
			}
			else {
				bVar3 = false;
			}
			if (bVar3) {
				func_0x02614fd4(&System_Math_TypeInfo,method);
				cRam000000000639d59b = '\x01';
			}
			fVar12 = (fVar10 + -0.38) / 0.36;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar10 = ABS(SQRT(fVar11 * fVar11 + (fVar14 / 0.4) * (fVar14 / 0.4)) + -1.0) * 0.4;
			fVar14 = ABS(SQRT(fVar12 * fVar12 + (fVar14 / 0.6) * (fVar14 / 0.6)) + -1.0) * 0.36;
			if (fVar14 <= fVar10) {
				fVar10 = fVar14;
			}
			fVar14 = 0.1;
			goto code_r0x02a055a4;
		case 1:
			fVar11 = (fVar10 + 0.42) / 0.26;
			fVar12 = (fVar14 + 0.55) / 0.18;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				bVar3 = cRam000000000639d59b == '\0';
				method = extraout_x1_10;
			}
			else {
				bVar3 = false;
			}
			if (bVar3) {
				func_0x02614fd4(&System_Math_TypeInfo,method);
				cRam000000000639d59b = '\x01';
			}
			fVar13 = (fVar10 + -0.38) / 0.26;
			fVar15 = (fVar14 + 0.4) / 0.18;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (((0.07 <= ABS(fVar10 + 0.2)) || (fVar14 <= -0.55)) || (0.6 <= fVar14)) {
				uVar7 = 0;
				if ((-0.4 < fVar14) && (ABS(fVar10 + -0.6) < 0.07)) {
					uVar7 = (uint)(fVar14 < 0.75);
				}
			}
			else {
				uVar7 = 1;
			}
			uVar9 = 0;
			if ((-0.25 < fVar10) && (fVar10 < 0.66)) {
				uVar9 = (uint)(ABS(fVar14 - ((fVar10 + 0.2) * 0.18 + 0.6)) < 0.11);
			}
			fVar10 = (float)NEON_fminnm(SQRT(fVar13 * fVar13 + fVar15 * fVar15) + -1.0, SQRT(fVar11 * fVar11 + fVar12 * fVar12) + -1.0);
			if (fVar10 < 0.0) {
				uVar7 = 1;
			}
			uVar7 = uVar7 | uVar9;
			break;
		case 2:
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = SQRT(fVar10 * fVar10 + fVar14 * fVar14);
			fVar10 = (float)func_0x05c33a40(fVar14,(ulong)p & 0xffffffff);
			if (fVar11 <= 0.95) {
				if (0.16 <= fVar11) {
					fVar10 = (float)func_0x05c33a30(fVar10 + fVar10 + fVar11 * -11.0);
					return (uint)(0.15 < fVar10);
				}
				goto code_r0x02a05cc8;
			}
		default:
		LAB_02a05a58:
			uVar7 = 0;
			break;
		case 3:
			if (fVar14 <= 0.02) {
				bVar3 = true;
				cVar6 = cRam000000000639d59b;
			}
			else {
				fVar11 = fVar10 / 0.38;
				fVar12 = (fVar14 + -0.02) / 0.42;
				uStack_78 = CONCAT44(fVar12,fVar11);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method = extraout_x1_11;
					cVar6 = cRam000000000639d59b;
				}
				else {
					cVar6 = '\x01';
				}
				bVar3 = 1.0 <= SQRT(fVar11 * fVar11 + fVar12 * fVar12);
			}
			if (cVar6 == '\0') {
				func_0x02614fd4(&System_Math_TypeInfo,method);
				cRam000000000639d59b = '\x01';
				method = extraout_x1_12;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_13;
			}
			bVar1 = true;
			if ((fVar14 < -0.2) && (-0.95 < fVar14)) {
				bVar1 = (-0.2 - fVar14) * 0.45 + 0.22 <= ABS(fVar10);
			}
			bVar2 = bVar3;
			if (fVar14 <= 0.18) {
				bVar2 = true;
			}
			if (!bVar2) {
				fVar11 = (fVar10 + 0.12) / 0.1;
				fVar12 = (fVar14 + -0.25) / 0.08;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (SQRT(fVar11 * fVar11 + fVar12 * fVar12) < 1.0) goto code_r0x02a05ee0;
			}
			fVar11 = fVar10 / 0.95;
			fVar12 = (fVar14 + 0.02) / 0.22;
			if (SQRT(fVar11 * fVar11 + fVar12 * fVar12) < 1.0) {
				uStack_78 = CONCAT44(fVar12,fVar11);
				fVar14 = (float)func_0x028bef04(&uStack_78,0);
				if (0.12 <= ABS(fVar14 + -0.55)) goto code_r0x02a05ee0;
				fVar10 = fVar10 * 4.0;
				goto code_r0x02a05ea0;
			}
			iVar4 = 0;
			if (!bVar3) {
				iVar4 = 2;
			}
			if (bVar1 || !bVar3) {
				return iVar4;
			}
			fVar14 = fVar14 * 5.0 - (float)(int)(fVar14 * 5.0);
			fVar10 = 0.0;
			if ((0.0 <= fVar14) && (fVar10 = fVar14, 1.0 < fVar14)) {
				fVar10 = 1.0;
			}
			fVar14 = 0.6;
			goto code_r0x02a055a4;
		case 4:
			fVar13 = 0.0;
			fVar12 = fVar14 + 0.35;
			fVar11 = fVar12 / 1.3;
			if (0.0 <= fVar11) {
				if (fVar11 <= 1.0) {
					fVar13 = fVar11 * 0.55;
				}
				else {
					fVar13 = 0.55;
				}
			}
			fVar11 = (float)func_0x05c33a30(fVar14 * 9.0);
			if (-0.35 <= fVar14) {
				if ((fVar14 < 0.95) && (fVar12 = (float)func_0x05c33a30(fVar14 * -3.0), ABS(fVar10 + fVar12 * 0.12) < fVar11 * 0.06 + (0.55 - fVar13))) goto code_r0x02a059e0;
			}
			else {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (SQRT((fVar10 / 0.55) * (fVar10 / 0.55) + (fVar12 + fVar12) * (fVar12 + fVar12)) < 1.0) {
		code_r0x02a059e0:
					fVar12 = (fVar14 + 0.3) / 0.75;
					fVar11 = 0.0;
					if ((0.0 <= fVar12) && (fVar11 = 0.25, fVar12 <= 1.0)) {
						fVar11 = fVar12 * 0.25;
					}
					if (-0.3 <= fVar14) {
						if (0.45 <= fVar14) {
							return 1;
						}
						if (0.25 - fVar11 <= ABS(fVar10)) {
							return 1;
						}
					}
					else {
						uStack_78 = CONCAT44((fVar14 + 0.3) / 0.32,fVar10 * 4.0);
						fVar10 = (float)func_0x028bef04(&uStack_78,0);
						if (1.0 <= fVar10) goto code_r0x02a05ee0;
					}
					goto code_r0x02a05cc8;
				}
			}
			goto LAB_02a05a58;
		case 5:
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar10 = SQRT(fVar10 * fVar10 + fVar14 * fVar14);
			if (0.95 < fVar10) goto LAB_02a05a58;
			fVar11 = (float)func_0x05c33a40(fVar14,(ulong)p & 0xffffffff);
			fVar11 = fVar11 - (float)(int)(fVar11 / 1.0471976) * 1.0471976;
			fVar14 = 0.0;
			if ((0.0 <= fVar11) && (fVar14 = fVar11, 1.0471976 < fVar11)) {
				fVar14 = 1.0471976;
			}
			func_0x05c33a10(fVar14 + -0.5235988,&fStack_84,&fStack_88);
			if (fVar10 < 0.22) {
				return 1;
			}
			if (fVar10 * ABS(fStack_84) < 0.09) {
				return 1;
			}
			fStack_88 = fVar10 * fStack_88;
			if (fStack_88 <= 0.45) {
				return 0;
			}
			if (0.78 <= fStack_88) {
				return 0;
			}
			fVar14 = 0.07;
			fVar10 = ABS(fVar10 * ABS(fStack_84) + (fStack_88 + -0.45) * -0.9);
			goto code_r0x02a055a4;
		case 6:
			fVar11 = fVar14 + 0.25;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_08;
			}
			if ((fVar14 <= -0.25) || (0.95 <= fVar14)) {
		code_r0x02a05454:
				if (0.55 <= SQRT(fVar10 * fVar10 + fVar11 * fVar11)) goto LAB_02a05a58;
			}
			else {
				fVar13 = fVar11 / 1.2;
				fVar15 = 1.0 - fVar13 * fVar13;
				fVar12 = 0.0;
				if (0.0 <= fVar15) {
					fVar12 = fVar15;
				}
				if ((1.0 - fVar13) * 0.55 * SQRT(fVar12 + 0.2) <= ABS(fVar10)) goto code_r0x02a05454;
			}
			fVar11 = (fVar10 + 0.2) / 0.1;
			fVar14 = (fVar14 + 0.15) / 0.2;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar10 = 1.0;
			fVar14 = SQRT(fVar11 * fVar11 + fVar14 * fVar14);
			goto code_r0x02a05ed0;
		case 7:
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_05;
			}
			if (SQRT(fVar10 * fVar10 + (fVar14 + 0.55) * (fVar14 + 0.55)) < 0.95) {
				fVar14 = fVar14 + -0.55;
				uStack_78 = CONCAT44(fVar14,fVar10);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (SQRT(fVar10 * fVar10 + fVar14 * fVar14) < 0.95) {
					fVar14 = (float)func_0x028bef04(&UStack_38,0);
					if (fVar14 < 0.14) goto code_r0x02a05ee0;
					fVar10 = 0.3;
					goto code_r0x02a05ed0;
				}
			}
			goto LAB_02a05a58;
		case 8:
			fVar11 = ABS(fVar10) + -0.82;
			if (0.0 < fVar11) {
				return 0;
			}
			fVar12 = ABS(fVar14) + -0.48;
			if (0.0 < fVar12) {
				return 0;
			}
			fVar13 = (float)func_0x028bef04(&UStack_38,0);
			if (fVar11 <= fVar12) {
				fVar11 = fVar12;
			}
			if (0.2 <= fVar13) {
		code_r0x02a05fa0:
				uVar9 = 0;
			}
			else if (0.04 <= ABS(fVar10)) {
				fVar10 = (float)func_0x05c33a40(fVar14,(ulong)p & 0xffffffff);
				fVar10 = (float)func_0x05c33a30(fVar14 * 6.0 + fVar10);
				if (0.3 <= ABS(fVar10)) goto code_r0x02a05fa0;
				uVar9 = (uint)(0.08 < fVar13);
			}
			else {
				uVar9 = 1;
			}
			uVar7 = (uint)(-0.09 < fVar11);
			if (ABS(fVar13 + -0.28) < 0.06) {
				uVar7 = 1;
			}
			uVar9 = uVar9 | uVar7;
		code_r0x02a05fbc:
			uVar7 = 1;
			if (uVar9 != 0) {
				uVar7 = 2;
			}
			break;
		case 9:
			fVar11 = fVar10 * 0.87 - fVar14 * 0.5;
			fVar10 = fVar10 * 0.5 + fVar14 * 0.87;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if ((1.0 <= SQRT((fVar11 / 0.34) * (fVar11 / 0.34) + (fVar10 / 0.95) * (fVar10 / 0.95))) || ((0.1 < fVar11 && (ABS(fVar10 + -0.15) < 0.05)))) {
				uVar7 = 0;
			}
			else if (-0.1 <= fVar11) {
				uVar7 = 1;
			}
			else {
				uVar7 = (uint)(0.05 <= ABS(fVar10 + 0.3));
			}
			bVar3 = false;
			if ((-1.0 < fVar10) && (bVar3 = false, !NAN(fVar10))) {
				bVar3 = fVar10 < 0.85;
			}
			bVar1 = false;
			if ((bVar3) && (bVar1 = false, !NAN(ABS(fVar11)))) {
				bVar1 = ABS(fVar11) < 0.045;
			}
			if (bVar1) {
				uVar7 = 2;
			}
			break;
		case 10:
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = SQRT(fVar10 * fVar10 + fVar14 * fVar14);
			fVar10 = (float)func_0x05c33a40(fVar14,(ulong)p & 0xffffffff);
			func_0x05c33a10(fVar10 * 2.5,&fStack_7c,&fStack_80);
			bVar3 = false;
			bVar1 = true;
			bVar2 = false;
			if (ABS(fStack_7c) < 0.12) {
				bVar3 = false;
				bVar1 = false;
				bVar2 = true;
				if (!NAN(fVar11)) {
					bVar3 = fVar11 < 0.7;
					bVar1 = fVar11 == 0.7;
					bVar2 = false;
				}
			}
			if (!bVar1 && bVar3 == bVar2) {
				return 0;
			}
			if (ABS(fStack_80) * 0.5 + 0.42 < fVar11) {
				return 0;
			}
			bVar3 = fVar11 < 0.16;
			goto code_r0x02a05ed4;
		case 0xb:
			pSVar5 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				pSVar5 = func_0x02615088();
			}
			bVar3 = SunsetCourt_FxSet.InQuad(p,(UnityEngine_Vector2_o)0x3f7333333ca3d70a, (UnityEngine_Vector2_o)0x3f7333333f051eb8, (UnityEngine_Vector2_o)0x3d4ccccd3df5c28f, (UnityEngine_Vector2_o)0x3d4ccccdbec28f5c,pSVar5);
			bVar1 = SunsetCourt_FxSet.InTri(p,(UnityEngine_Vector2_o)0x3e23d70abe4ccccd, (UnityEngine_Vector2_o)0x3e23d70a3eeb851f, (UnityEngine_Vector2_o)0xbf7ae148bed70a3d,(ulong)bVar3);
			uVar7 = (uint)(bVar3 || bVar1);
			break;
		case 0xc:
			fVar10 = fVar10 + -0.38;
			fVar14 = fVar14 + -0.38;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = (float)func_0x05c33a40(fVar10,fVar14);
			fVar12 = fVar11 / 1.2566371 - (float)(int)(fVar11 / 1.2566371);
			fVar11 = 0.0;
			if ((0.0 <= fVar12) && (fVar11 = fVar12, 1.0 < fVar12)) {
				fVar11 = 1.0;
			}
			fVar12 = ABS(fVar11 + -0.5) + ABS(fVar11 + -0.5);
			fVar11 = 0.0;
			if ((0.0 <= fVar12) && (fVar11 = fVar12, 1.0 < fVar12)) {
				fVar11 = 1.0;
			}
			if (fVar11 * 0.26 + 0.18 <= SQRT(fVar10 * fVar10 + fVar14 * fVar14)) {
				fVar11 = fVar14 * -0.7071 - fVar10 * 0.7071;
				if (fVar11 <= 0.2) {
					return 0;
				}
				if (1.5 <= fVar11) {
					return 0;
				}
				uVar9 = 0xffffffff;
				do {
					if (ABS(fVar10 * 0.7071 + fVar14 * -0.7071 + (float)(int)uVar9 * -0.16) < ((fVar11 + -0.2) / -1.4 + 1.0) * 0.06 + 0.012) {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						uVar7 = -uVar9;
						if (-1 < (int)uVar9) {
							uVar7 = uVar9;
						}
						if (fVar11 < (float)(int)uVar7 * -0.35 + 1.5) goto code_r0x02a05fbc;
					}
					uVar9 = uVar9 + 1;
					if (uVar9 == 2) {
						return 0;
					}
				} while( true );
			}
			goto code_r0x02a05ee0;
		case 0xd:
			if (((fVar14 < 0.8) && (ABS(fVar10) < 0.2)) && (0.42 < fVar14)) goto code_r0x02a05cc8;
			fVar11 = (fVar14 + 0.12) / 0.62;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar14 = 1.0;
			fVar10 = SQRT((fVar10 / 0.44) * (fVar10 / 0.44) + fVar11 * fVar11);
		code_r0x02a055a4:
			uVar7 = (uint)(fVar10 < fVar14);
			break;
		case 0xe:
			pSVar5 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				pSVar5 = func_0x02615088();
			}
			bVar3 = SunsetCourt_FxSet.InQuad(p,(UnityEngine_Vector2_o)0xbf000000bf19999a, (UnityEngine_Vector2_o)0xbf0000003f19999a, (UnityEngine_Vector2_o)0x3ee666663ea3d70a, (UnityEngine_Vector2_o)0x3ee66666bea3d70a,pSVar5);
			if (bVar3) {
				uVar7 = 1;
				cVar6 = cRam000000000639d59b;
			}
			else {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					cVar6 = cRam000000000639d59b;
				}
				else {
					cVar6 = '\x01';
				}
				uVar7 = (uint)(SQRT(fVar10 * fVar10 + (fVar14 + -0.42) * (fVar14 + -0.42)) < 0.34);
			}
			if (cVar6 == '\0') {
				func_0x02614fd4(&System_Math_TypeInfo);
				cRam000000000639d59b = '\x01';
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				bVar3 = cRam000000000639d59b == '\0';
			}
			else {
				bVar3 = false;
			}
			if (bVar3) {
				func_0x02614fd4(&System_Math_TypeInfo);
				cRam000000000639d59b = '\x01';
			}
			fVar11 = (fVar14 + 0.5) / 0.13;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				bVar3 = cRam000000000639d59b == '\0';
			}
			else {
				bVar3 = false;
			}
			if (bVar3) {
				func_0x02614fd4(&System_Math_TypeInfo);
				cRam000000000639d59b = '\x01';
			}
			fVar13 = (fVar10 + 0.22) / 0.2;
			fVar12 = (fVar14 + -0.85) / 0.1;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar12 = fVar12 * fVar12;
			if (1.0 <= SQRT(fVar13 * fVar13 + fVar12)) {
				fVar13 = (fVar10 + -0.22) / 0.2;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = SQRT(fVar13 * fVar13 + fVar12) < 1.0;
			}
			else {
				bVar3 = true;
			}
			if (bVar3 || (SQRT(fVar10 * fVar10 + (fVar14 + 0.72) * (fVar14 + 0.72)) < 0.14 || SQRT((fVar10 / 0.7) * (fVar10 / 0.7) + fVar11 * fVar11) < 1.0)) {
				uVar7 = 2;
			}
			break;
		case 0xf:
			fVar11 = ABS(fVar10);
			bVar3 = false;
			if ((0.38 > fVar14) && (bVar3 = false, !NAN(fVar11))) {
				bVar3 = fVar11 < 0.68;
			}
			fVar13 = (fVar10 + 0.24) / 0.24;
			fVar12 = (fVar14 + -0.72) / 0.17;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_02;
			}
			fVar12 = fVar12 * fVar12;
			bVar1 = true;
			if (1.0 <= SQRT(fVar13 * fVar13 + fVar12)) {
				fVar10 = (fVar10 + -0.24) / 0.24;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (1.0 <= SQRT(fVar10 * fVar10 + fVar12)) {
					bVar1 = false;
					if (!(bool)(bVar3 & -0.78 < fVar14 | (0.38 <= fVar14 && (fVar14 < 0.56 && fVar11 < 0.78))))
					{
						return 0;
					}
				}
				else {
					bVar1 = true;
				}
			}
			if (fVar11 < 0.11) {
				bVar1 = true;
			}
			uVar7 = 1;
			if (bVar1) {
				uVar7 = 2;
			}
			break;
		case 0x10:
			fVar11 = ABS(fVar10);
			bVar3 = false;
			if ((fVar14 < -0.2) && (bVar3 = false, !NAN(fVar11))) {
				bVar3 = fVar11 < 0.78;
			}
			uVar7 = (uint)(byte)(bVar3 & -0.62 < fVar14);
			pSVar5 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				pSVar5 = func_0x02615088();
			}
			bVar3 = SunsetCourt_FxSet.InTri(p,(UnityEngine_Vector2_o)0xbe6147aebf47ae14, (UnityEngine_Vector2_o)0xbe6147aebe99999a, (UnityEngine_Vector2_o)0x3f2e147bbf333333,pSVar5);
			if ((bVar3) || (bVar3 = SunsetCourt_FxSet.InTri(p,(UnityEngine_Vector2_o)0xbe6147aebeae147b, (UnityEngine_Vector2_o)0xbe6147ae3eae147b, (UnityEngine_Vector2_o)0x3f59999a00000000), bVar3)) {
				uVar9 = 1;
			}
			else {
				bVar3 = SunsetCourt_FxSet.InTri(p,(UnityEngine_Vector2_o)0xbe6147ae3e99999a, (UnityEngine_Vector2_o)0xbe6147ae3f47ae14, (UnityEngine_Vector2_o)0x3f2e147b3f333333);
				uVar9 = (uint)bVar3;
			}
			if (uVar7 == 0) {
				bVar3 = true;
			}
			else {
				fVar12 = fVar14 + 0.41;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (0.12 <= SQRT(fVar10 * fVar10 + fVar12 * fVar12)) {
					uStack_78 = CONCAT44(fVar12,fVar11 + -0.48);
					fVar12 = (float)func_0x028bef04(&uStack_78,0);
					bVar3 = 0.09 <= fVar12;
				}
				else {
					bVar3 = false;
				}
			}
			uStack_78._4_4_ = fVar14 + -0.88;
			uStack_78._0_4_ = fVar10;
			fVar12 = uStack_78._4_4_;
			fVar10 = (float)uStack_78;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (0.09 <= SQRT(fVar10 * fVar10 + fVar12 * fVar12)) {
				uStack_78._0_4_ = fVar11 + -0.7;
				uStack_78._4_4_ = fVar14 + -0.7;
				fVar14 = uStack_78._4_4_;
				fVar10 = (float)uStack_78;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				uVar8 = (uint)(SQRT(fVar10 * fVar10 + fVar14 * fVar14) < 0.08);
			}
			else {
				uVar8 = 1;
			}
			if (bVar3) {
				return uVar9 | uVar7 | uVar8;
			}
		code_r0x02a05cc8:
			uVar7 = 2;
			break;
		case 0x11:
			bVar3 = false;
			if ((fVar14 < 0.38) && (bVar3 = false, !NAN(ABS(fVar10 + -0.18)))) {
				bVar3 = ABS(fVar10 + -0.18) < 0.15;
			}
			if (fVar14 < 0.38) {
		code_r0x02a04b8c:
				bVar1 = false;
				if ((fVar14 < 0.38) && (bVar1 = false, !NAN(ABS(fVar10 + 0.42)))) {
					bVar1 = ABS(fVar10 + 0.42) < 0.15;
				}
				if (!(bool)(bVar3 & -0.92 < fVar14 | bVar1 & 0.16 < fVar14)) {
					return 0;
				}
			}
			else {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (0.15 <= ABS(SQRT((fVar10 + 0.12) * (fVar10 + 0.12) + (fVar14 + -0.38) * (fVar14 + -0.38)) + -0.3)) goto code_r0x02a04b8c;
			}
			fVar10 = (fVar10 + fVar14) * 3.2;
		code_r0x02a05ea0:
			fVar10 = fVar10 - (float)(int)fVar10;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = fVar10, 1.0 < fVar10)) {
				fVar14 = 1.0;
			}
			fVar10 = 0.45;
		code_r0x02a05ed0:
			bVar3 = false;
			if (!NAN(fVar14) && !NAN(fVar10)) {
				bVar3 = fVar14 < fVar10;
			}
		code_r0x02a05ed4:
			uVar7 = 2;
			if (!bVar3) {
				uVar7 = 1;
			}
			break;
		case 0x12:
			pSVar5 = SunsetCourt_FxSet_TypeInfo;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				pSVar5 = func_0x02615088();
			}
			iVar4 = SunsetCourt_FxSet.Spike(p,(UnityEngine_Vector2_o)0xbf6147ae00000000, (UnityEngine_Vector2_o)0x3f73333300000000,0.27,pSVar5);
			if (iVar4 != 0) {
				return iVar4;
			}
			iVar4 = SunsetCourt_FxSet.Spike(p,(UnityEngine_Vector2_o)0xbf6147aebdcccccd, (UnityEngine_Vector2_o)0x3eb851ecbf3d70a4,0.2);
			if (iVar4 != 0) {
				return iVar4;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = ((fVar10 - 0.1) * 0.47137728 + (fVar14 - -0.88) * 0.88193166) / 1.3152946;
			bVar3 = false;
			bVar1 = false;
			bVar2 = false;
			if (0.0 <= fVar11) {
				bVar3 = false;
				bVar1 = false;
				bVar2 = true;
				if (!NAN(fVar11)) {
					bVar3 = fVar11 < 1.0;
					bVar1 = fVar11 == 1.0;
					bVar2 = false;
				}
			}
			if (bVar1 || bVar3 != bVar2) {
				fVar10 = (fVar14 - -0.88) * 0.47137728 - (fVar10 - 0.1) * 0.88193166;
				if (0.62 <= fVar11) {
					fVar14 = (1.0 - fVar11) / 0.38;
				}
				else {
					fVar11 = fVar11 / 0.62;
					fVar14 = 0.0;
					if ((0.0 <= fVar11) && (fVar14 = fVar11, 1.0 < fVar11)) {
						fVar14 = 1.0;
					}
					fVar14 = fVar14 * 0.27999997 + 0.72;
				}
				if (ABS(fVar10) <= fVar14 * 0.2) {
					if (0.0 < fVar10) {
						return 2;
					}
					return 1;
				}
			}
			return 0;
		case 0x13:
			fVar15 = fVar14 + -0.2;
			fVar16 = SQRT(fVar10 * fVar10 + fVar15 * fVar15);
			fVar11 = (float)func_0x05c33a40(fVar15,fVar10);
			fVar12 = (float)func_0x05c33a30(fVar11 * 5.0 + 0.6);
			fVar13 = (float)func_0x05c33a30(fVar11 * 9.0 + 2.0);
			if (fVar13 * 0.045 + fVar12 * 0.07 + 0.48 <= fVar16) {
				fVar12 = (fVar11 / 6.2831855) * 7.0 + 0.12;
				fVar12 = fVar12 - (float)(int)fVar12;
				fVar11 = 0.0;
				if ((0.0 <= fVar12) && (fVar11 = fVar12, 1.0 < fVar12)) {
					fVar11 = 1.0;
				}
				if (((fVar15 <= -0.1) || (0.8 <= fVar16)) || ((1.15 - fVar16) * 0.075 <= fVar16 * ABS(fVar11 + -0.5) * 0.8975979)) {
					pSVar5 = SunsetCourt_FxSet_TypeInfo;
					if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
						pSVar5 = func_0x02615088();
					}
					bVar3 = SunsetCourt_FxSet.Drip(fVar10,fVar14,-0.22,0.66,pSVar5);
					if (((!bVar3) && (bVar3 = SunsetCourt_FxSet.Drip(fVar10,fVar14,0.07,0.95), !bVar3)) && (bVar3 = SunsetCourt_FxSet.Drip(fVar10,fVar14,0.31,0.52), !bVar3)) {
						uStack_78 = CONCAT44(fVar14 + -0.72,fVar10 + -0.74);
						fVar11 = (float)func_0x028bef04(&uStack_78,0);
						if (0.09 <= fVar11) {
							uStack_78 = CONCAT44(fVar14 + -0.64,fVar10 + 0.72);
							fVar11 = (float)func_0x028bef04(&uStack_78,0);
							if (0.07 <= fVar11) {
								uStack_78 = CONCAT44(fVar14 + 0.22,fVar10 + 0.66);
								fVar11 = (float)func_0x028bef04(&uStack_78,0);
								if (0.06 <= fVar11) {
									uStack_78 = CONCAT44(fVar14 + 0.12,fVar10 + -0.66);
									fVar10 = (float)func_0x028bef04(&uStack_78,0);
									fVar14 = 0.05;
									goto code_r0x02a055a4;
								}
							}
						}
					}
				}
			}
		code_r0x02a05ee0:
			uVar7 = 1;
			break;
		case 0x14:
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar10 = SQRT(fVar10 * fVar10 + fVar14 * fVar14);
			if (fVar10 <= 0.92) {
				if (0.8 < fVar10) goto code_r0x02a05ee0;
				if (fVar10 <= 0.74) {
					if (fVar10 <= 0.34) {
						if (0.27 < fVar10) {
							return 2;
						}
						return 1;
					}
					if (0.035 <= ABS(fVar10 + -0.55)) {
						return 2;
					}
					return 1;
				}
				goto code_r0x02a05cc8;
			}
			goto LAB_02a05a58;
		}
		return uVar7;
	}

	private static int Spike(Vector2 p, Vector2 a, Vector2 b, float hw)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		fVar9 = b.x - a.x;
		fVar8 = b.y - a.y;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar6 = p.x - a.x;
		fVar7 = p.y - a.y;
		fVar4 = SQRT(fVar9 * fVar9 + fVar8 * fVar8);
		fVar5 = (fVar6 * (fVar9 / fVar4) + fVar7 * (fVar8 / fVar4)) / fVar4;
		bVar1 = false;
		bVar2 = false;
		bVar3 = false;
		if (0.0 <= fVar5) {
			bVar1 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar5)) {
				bVar1 = fVar5 < 1.0;
				bVar2 = fVar5 == 1.0;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar1 != bVar3) {
			fVar8 = fVar7 * (fVar9 / fVar4) - fVar6 * (fVar8 / fVar4);
			if (0.62 <= fVar5) {
				fVar9 = (1.0 - fVar5) / 0.38;
			}
			else {
				fVar5 = fVar5 / 0.62;
				fVar9 = 0.0;
				if ((0.0 <= fVar5) && (fVar9 = fVar5, 1.0 < fVar5)) {
					fVar9 = 1.0;
				}
				fVar9 = fVar9 * 0.27999997 + 0.72;
			}
			if (ABS(fVar8) <= fVar9 * hw) {
				if (0.0 < fVar8) {
					return 2;
				}
				return 1;
			}
		}
		return 0;
	}

	private static bool Drip(float x, float y, float x0, float len)
	{
		bool bVar1;
		float fVar2;

		fVar2 = (float)func_0x05c33a30(y * 7.0 + x0 * 9.0);
		if (((y <= -len) || (-0.05 <= y)) || (fVar2 * 0.02 + 0.06 <= ABS(x - x0))) {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = SQRT((x - x0) * (x - x0) + (y + len) * (y + len)) < 0.095;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	private static float Cross2(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	private static bool InTri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
	{
		float fVar1;
		float fVar2;
		undefined4 uVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar10 = c.y;
		fVar9 = b.y;
		fVar8 = a.y;
		fVar4 = p.y;
		fVar6 = c.x;
		fVar5 = b.x;
		fVar7 = a.x;
		fVar1 = p.x;
		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar2 = (fVar4 - fVar8) * (fVar5 - fVar7) - (fVar1 - fVar7) * (fVar9 - fVar8);
		fVar5 = (fVar4 - fVar9) * (fVar6 - fVar5) - (fVar1 - fVar5) * (fVar10 - fVar9);
		fVar7 = (fVar7 - fVar6) * (fVar4 - fVar10) - (fVar8 - fVar10) * (fVar1 - fVar6);
		fVar6 = fVar2;
		if (fVar2 <= fVar5) {
			fVar6 = fVar5;
		}
		uVar3 = NEON_fminnm(fVar2,fVar5);
		if (fVar6 <= fVar7) {
			fVar6 = fVar7;
		}
		fVar5 = (float)NEON_fminnm(uVar3,fVar7);
		return 0.0 <= fVar5 || fVar6 <= 0.0;
	}

	private static bool InQuad(Vector2 p, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
	{
		float fVar1;
		bool bVar2;
		SunsetCourt_FxSet_c *method_00;
		float fVar3;
		undefined4 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		fVar6 = c.y;
		fVar9 = a.y;
		fVar5 = p.y;
		fVar7 = c.x;
		fVar8 = a.x;
		fVar1 = p.x;
		method_00 = SunsetCourt_FxSet_TypeInfo;
		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar2 = SunsetCourt_FxSet.InTri(p,a,b,c,method_00);
		if (bVar2) {
			return true;
		}
		if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar3 = (fVar5 - fVar9) * (fVar7 - fVar8) - (fVar1 - fVar8) * (fVar6 - fVar9);
		fVar6 = (fVar5 - fVar6) * (d.x - fVar7) - (fVar1 - fVar7) * (d.y - fVar6);
		fVar8 = (fVar8 - d.x) * (fVar5 - d.y) - (fVar9 - d.y) * (fVar1 - d.x);
		fVar7 = fVar3;
		if (fVar3 <= fVar6) {
			fVar7 = fVar6;
		}
		uVar4 = NEON_fminnm(fVar3,fVar6);
		if (fVar7 <= fVar8) {
			fVar7 = fVar8;
		}
		fVar8 = (float)NEON_fminnm(uVar4,fVar8);
		return 0.0 <= fVar8 || fVar7 <= 0.0;
	}

	private static void .cctor()
	{
		Il2CppClass *pIVar1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *method_11;
		MethodInfo *method_12;
		MethodInfo *method_13;
		MethodInfo *method_14;
		MethodInfo *method_15;
		MethodInfo *method_16;
		MethodInfo *method_17;
		MethodInfo *method_18;
		MethodInfo *method_19;
		MethodInfo *method_20;
		MethodInfo *method_21;
		MethodInfo *method_22;
		MethodInfo *method_23;
		MethodInfo *method_24;
		MethodInfo *method_25;
		MethodInfo *method_26;
		MethodInfo *method_27;
		MethodInfo *method_28;
		MethodInfo *method_29;
		MethodInfo *method_30;
		MethodInfo *method_31;
		MethodInfo *method_32;
		MethodInfo *method_33;
		MethodInfo *method_34;
		MethodInfo *method_35;
		MethodInfo *method_36;
		MethodInfo *method_37;
		MethodInfo *method_38;
		MethodInfo *method_39;
		MethodInfo *method_40;
		MethodInfo *method_41;
		MethodInfo *method_42;
		MethodInfo *method_43;
		MethodInfo *method_44;
		MethodInfo *method_45;
		MethodInfo *method_46;
		MethodInfo *method_47;
		MethodInfo *method_48;
		MethodInfo *method_49;
		MethodInfo *method_50;
		MethodInfo *method_51;
		MethodInfo *method_52;
		MethodInfo *method_53;
		MethodInfo *method_54;
		MethodInfo *method_55;
		MethodInfo *method_56;
		MethodInfo *method_57;
		MethodInfo *method_58;
		MethodInfo *method_59;
		MethodInfo *method_60;
		MethodInfo *method_61;
		MethodInfo *method_62;
		UnityEngine_Color_o UVar2;
		undefined8 uStack_c0;
		System_String_o *pSStack_b8;
		System_String_o *pSStack_b0;
		System_String_o *pSStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		ulong uStack_70;

		pIVar1 = func_0x02614ff8(SunsetCourt_FxSet_Set___TypeInfo,0x15);
		pSStack_b8 = "chainreact";
		uStack_70 = 0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_c0 = 0x2d;
		func_0x02614f88((ulong)&uStack_c0 | 8);
		pSStack_b0 = "CHAIN REACT";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "GOLD LINKS  ·  STAR MEDALLIONS";
		func_0x02614f88(&pSStack_a8);
		UVar2 = SunsetCourt_FxSet.H("FFF1B8",method_00);
		uStack_a0 = UVar2._0_8_;
		uStack_98 = UVar2._8_8_;
		UVar2 = SunsetCourt_FxSet.H("FFC83A",method_01);
		uStack_90 = UVar2._0_8_;
		uStack_88 = UVar2._8_8_;
		UVar2 = SunsetCourt_FxSet.H("7A4A08",method_02);
		uStack_80 = UVar2._0_8_;
		uStack_78 = UVar2._8_8_;
		uStack_70 = uStack_70 & 0xffffffff00000000;
		if (pIVar1 != null) {
			if (*(int *)&pIVar1.namespaze != 0) {
				func_0x05c33a70(&pIVar1.byval_arg,&uStack_c0,0x58);
				func_0x02614f88(&(pIVar1.byval_arg).bits,0);
				pSStack_b8 = "blockparty";
				uStack_70 = 0;
				pSStack_a8 = 0x0;
				pSStack_b0 = 0x0;
				uStack_98 = 0;
				uStack_a0 = 0;
				uStack_88 = 0;
				uStack_90 = 0;
				uStack_78 = 0;
				uStack_80 = 0;
				uStack_c0 = 0x2e;
				func_0x02614f88((ulong)&uStack_c0 | 8);
				pSStack_b0 = "BLOCK PARTY";
				func_0x02614f88(&pSStack_b0);
				pSStack_a8 = "PARTY PURPLE  ·  MINT BEATS";
				func_0x02614f88(&pSStack_a8);
				UVar2 = SunsetCourt_FxSet.H("8DFFE0",method_03);
				uStack_a0 = UVar2._0_8_;
				uStack_98 = UVar2._8_8_;
				UVar2 = SunsetCourt_FxSet.H("9B4DFF",method_04);
				uStack_90 = UVar2._0_8_;
				uStack_88 = UVar2._8_8_;
				UVar2 = SunsetCourt_FxSet.H("161736",method_05);
				uStack_80 = UVar2._0_8_;
				uStack_78 = UVar2._8_8_;
				uStack_70 = CONCAT44(uStack_70._4_4_,1);
				if (((ulong)pIVar1.namespaze & 0xfffffffe) != 0) {
					func_0x05c33a70(&pIVar1.field_0x78,&uStack_c0,0x58);
					func_0x02614f88(&pIVar1.field_0x80,0);
					pSStack_b8 = "galaxyportal";
					uStack_70 = 0;
					pSStack_a8 = 0x0;
					pSStack_b0 = 0x0;
					uStack_98 = 0;
					uStack_a0 = 0;
					uStack_88 = 0;
					uStack_90 = 0;
					uStack_78 = 0;
					uStack_80 = 0;
					uStack_c0 = 0x2f;
					func_0x02614f88((ulong)&uStack_c0 | 8);
					pSStack_b0 = "GALAXY PORTAL";
					func_0x02614f88(&pSStack_b0);
					pSStack_a8 = "VIOLET VORTEX  ·  STARFIELD";
					func_0x02614f88(&pSStack_a8);
					UVar2 = SunsetCourt_FxSet.H("E3CCFF",method_06);
					uStack_a0 = UVar2._0_8_;
					uStack_98 = UVar2._8_8_;
					UVar2 = SunsetCourt_FxSet.H("9952FF",method_07);
					uStack_90 = UVar2._0_8_;
					uStack_88 = UVar2._8_8_;
					UVar2 = SunsetCourt_FxSet.H("1C0B4A",method_08);
					uStack_80 = UVar2._0_8_;
					uStack_78 = UVar2._8_8_;
					uStack_70 = CONCAT44(uStack_70._4_4_,2);
					if (2 < *(uint *)&pIVar1.namespaze) {
						func_0x05c33a70(&pIVar1.field_0xd0,&uStack_c0,0x58);
						func_0x02614f88(&pIVar1.field_0xd8,0);
						pSStack_b8 = "abduction";
						uStack_70 = 0;
						pSStack_a8 = 0x0;
						pSStack_b0 = 0x0;
						uStack_98 = 0;
						uStack_a0 = 0;
						uStack_88 = 0;
						uStack_90 = 0;
						uStack_78 = 0;
						uStack_80 = 0;
						uStack_c0 = 0x30;
						func_0x02614f88((ulong)&uStack_c0 | 8);
						pSStack_b0 = "ABDUCTION";
						func_0x02614f88(&pSStack_b0);
						pSStack_a8 = "TRACTOR BEAM  ·  UFO GREEN";
						func_0x02614f88(&pSStack_a8);
						UVar2 = SunsetCourt_FxSet.H("D2FFEC",method_09);
						uStack_a0 = UVar2._0_8_;
						uStack_98 = UVar2._8_8_;
						UVar2 = SunsetCourt_FxSet.H("42FFAF",method_10);
						uStack_90 = UVar2._0_8_;
						uStack_88 = UVar2._8_8_;
						UVar2 = SunsetCourt_FxSet.H("073B33",method_11);
						uStack_80 = UVar2._0_8_;
						uStack_78 = UVar2._8_8_;
						uStack_70 = CONCAT44(uStack_70._4_4_,3);
						if (((ulong)pIVar1.namespaze & 0xfffffffc) != 0) {
							func_0x05c33a70(&pIVar1.field_0x128,&uStack_c0,0x58);
							func_0x02614f88(&pIVar1.typeHierarchyDepth,0);
							pSStack_b8 = "courtfire";
							uStack_70 = 0;
							pSStack_a8 = 0x0;
							pSStack_b0 = 0x0;
							uStack_98 = 0;
							uStack_a0 = 0;
							uStack_88 = 0;
							uStack_90 = 0;
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_c0 = 0x31;
							func_0x02614f88((ulong)&uStack_c0 | 8);
							pSStack_b0 = "COURT ON FIRE";
							func_0x02614f88(&pSStack_b0);
							pSStack_a8 = "BLACKTOP FLAMES  ·  EMBERS";
							func_0x02614f88(&pSStack_a8);
							UVar2 = SunsetCourt_FxSet.H("FFE7A0",method_12);
							uStack_a0 = UVar2._0_8_;
							uStack_98 = UVar2._8_8_;
							UVar2 = SunsetCourt_FxSet.H("FF5218",method_13);
							uStack_90 = UVar2._0_8_;
							uStack_88 = UVar2._8_8_;
							UVar2 = SunsetCourt_FxSet.H("5A0E06",method_14);
							uStack_80 = UVar2._0_8_;
							uStack_78 = UVar2._8_8_;
							uStack_70 = CONCAT44(uStack_70._4_4_,4);
							if (4 < *(uint *)&pIVar1.namespaze) {
								func_0x05c33a70(&pIVar1.vtable[4].method,&uStack_c0,0x58);
								func_0x02614f88(pIVar1.vtable + 5,0);
								pSStack_b8 = "snow";
								uStack_70 = 0;
								pSStack_a8 = 0x0;
								pSStack_b0 = 0x0;
								uStack_98 = 0;
								uStack_a0 = 0;
								uStack_88 = 0;
								uStack_90 = 0;
								uStack_78 = 0;
								uStack_80 = 0;
								uStack_c0 = 0x32;
								func_0x02614f88((ulong)&uStack_c0 | 8);
								pSStack_b0 = "SNOWFALL";
								func_0x02614f88(&pSStack_b0);
								pSStack_a8 = "ICE BLUE  ·  CRYSTAL FLAKES";
								func_0x02614f88(&pSStack_a8);
								UVar2 = SunsetCourt_FxSet.H("F2FDFF",method_15);
								uStack_a0 = UVar2._0_8_;
								uStack_98 = UVar2._8_8_;
								UVar2 = SunsetCourt_FxSet.H("65E7FF",method_16);
								uStack_90 = UVar2._0_8_;
								uStack_88 = UVar2._8_8_;
								UVar2 = SunsetCourt_FxSet.H("123A6E",method_17);
								uStack_80 = UVar2._0_8_;
								uStack_78 = UVar2._8_8_;
								uStack_70 = CONCAT44(uStack_70._4_4_,5);
								if (5 < *(uint *)&pIVar1.namespaze) {
									func_0x05c33a70(pIVar1.vtable + 10,&uStack_c0,0x58);
									func_0x02614f88(&pIVar1.vtable[10].method,0);
									pSStack_b8 = "watersplash";
									uStack_70 = 0;
									pSStack_a8 = 0x0;
									pSStack_b0 = 0x0;
									uStack_98 = 0;
									uStack_a0 = 0;
									uStack_88 = 0;
									uStack_90 = 0;
									uStack_78 = 0;
									uStack_80 = 0;
									uStack_c0 = 0x33;
									func_0x02614f88((ulong)&uStack_c0 | 8);
									pSStack_b0 = "WATER SPLASH";
									func_0x02614f88(&pSStack_b0);
									pSStack_a8 = "DEEP BLUE  ·  SPLASH DROPS";
									func_0x02614f88(&pSStack_a8);
									UVar2 = SunsetCourt_FxSet.H("CFEBFF",method_18);
									uStack_a0 = UVar2._0_8_;
									uStack_98 = UVar2._8_8_;
									UVar2 = SunsetCourt_FxSet.H("168FFF",method_19);
									uStack_90 = UVar2._0_8_;
									uStack_88 = UVar2._8_8_;
									UVar2 = SunsetCourt_FxSet.H("06235A",method_20);
									uStack_80 = UVar2._0_8_;
									uStack_78 = UVar2._8_8_;
									uStack_70 = CONCAT44(uStack_70._4_4_,6);
									if (6 < *(uint *)&pIVar1.namespaze) {
										func_0x05c33a70(&pIVar1.vtable[0xf].method,&uStack_c0,0x58);
										func_0x02614f88(pIVar1.vtable + 0x10,0);
										pSStack_b8 = "domain";
										uStack_70 = 0;
										pSStack_a8 = 0x0;
										pSStack_b0 = 0x0;
										uStack_98 = 0;
										uStack_a0 = 0;
										uStack_88 = 0;
										uStack_90 = 0;
										uStack_78 = 0;
										uStack_80 = 0;
										uStack_c0 = 0x34;
										func_0x02614f88((ulong)&uStack_c0 | 8);
										pSStack_b0 = "CRIMSON ECLIPSE";
										func_0x02614f88(&pSStack_b0);
										pSStack_a8 = "CRIMSON GATES  ·  ECLIPSE EYES";
										func_0x02614f88(&pSStack_a8);
										UVar2 = SunsetCourt_FxSet.H("FFC2CC",method_21);
										uStack_a0 = UVar2._0_8_;
										uStack_98 = UVar2._8_8_;
										UVar2 = SunsetCourt_FxSet.H("FF163D",method_22);
										uStack_90 = UVar2._0_8_;
										uStack_88 = UVar2._8_8_;
										UVar2 = SunsetCourt_FxSet.H("2A0410",method_23);
										uStack_80 = UVar2._0_8_;
										uStack_78 = UVar2._8_8_;
										uStack_70 = CONCAT44(uStack_70._4_4_,7);
										if (((ulong)pIVar1.namespaze & 0xfffffff8) != 0) {
											func_0x05c33a70(pIVar1.vtable + 0x15,&uStack_c0,0x58);
											func_0x02614f88(&pIVar1.vtable[0x15].method,0);
											pSStack_b8 = "moneyrain";
											uStack_70 = 0;
											pSStack_a8 = 0x0;
											pSStack_b0 = 0x0;
											uStack_98 = 0;
											uStack_a0 = 0;
											uStack_88 = 0;
											uStack_90 = 0;
											uStack_78 = 0;
											uStack_80 = 0;
											uStack_c0 = 0x35;
											func_0x02614f88((ulong)&uStack_c0 | 8);
											pSStack_b0 = "MONEY RAIN";
											func_0x02614f88(&pSStack_b0);
											pSStack_a8 = "CASH GREEN  ·  FALLING BILLS";
											func_0x02614f88(&pSStack_a8);
											UVar2 = SunsetCourt_FxSet.H("DFFFE6",method_24);
											uStack_a0 = UVar2._0_8_;
											uStack_98 = UVar2._8_8_;
											UVar2 = SunsetCourt_FxSet.H("55EE83",method_25);
											uStack_90 = UVar2._0_8_;
											uStack_88 = UVar2._8_8_;
											UVar2 = SunsetCourt_FxSet.H("0C4A24",method_26);
											uStack_80 = UVar2._0_8_;
											uStack_78 = UVar2._8_8_;
											uStack_70 = CONCAT44(uStack_70._4_4_,8);
											if (8 < *(uint *)&pIVar1.namespaze) {
												func_0x05c33a70(&pIVar1.vtable[0x1a].method,&uStack_c0,0x58);
												func_0x02614f88(pIVar1.vtable + 0x1b,0);
												pSStack_b8 = "phoenix";
												uStack_70 = 0;
												pSStack_a8 = 0x0;
												pSStack_b0 = 0x0;
												uStack_98 = 0;
												uStack_a0 = 0;
												uStack_88 = 0;
												uStack_90 = 0;
												uStack_78 = 0;
												uStack_80 = 0;
												uStack_c0 = 0x37;
												func_0x02614f88((ulong)&uStack_c0 | 8);
												pSStack_b0 = "STORM PHOENIX";
												func_0x02614f88(&pSStack_b0);
												pSStack_a8 = "FIREBIRD ORANGE  ·  FEATHERS";
												func_0x02614f88(&pSStack_a8);
												UVar2 = SunsetCourt_FxSet.H("FFE4B0",method_27);
												uStack_a0 = UVar2._0_8_;
												uStack_98 = UVar2._8_8_;
												UVar2 = SunsetCourt_FxSet.H("FF861B",method_28);
												uStack_90 = UVar2._0_8_;
												uStack_88 = UVar2._8_8_;
												UVar2 = SunsetCourt_FxSet.H("5C1A06",method_29);
												uStack_80 = UVar2._0_8_;
												uStack_78 = UVar2._8_8_;
												uStack_70 = CONCAT44(uStack_70._4_4_,9);
												if (9 < *(uint *)&pIVar1.namespaze) {
													func_0x05c33a70(pIVar1 + 1,&uStack_c0,0x58);
													func_0x02614f88(&pIVar1[1].gc_desc,0);
													pSStack_b8 = "sakura";
													uStack_70 = 0;
													pSStack_a8 = 0x0;
													pSStack_b0 = 0x0;
													uStack_98 = 0;
													uStack_a0 = 0;
													uStack_88 = 0;
													uStack_90 = 0;
													uStack_78 = 0;
													uStack_80 = 0;
													uStack_c0 = 0x38;
													func_0x02614f88((ulong)&uStack_c0 | 8);
													pSStack_b0 = "SAKURA BLOOM";
													func_0x02614f88(&pSStack_b0);
													pSStack_a8 = "BLOSSOM PINK  ·  PETALS";
													func_0x02614f88(&pSStack_a8);
													UVar2 = SunsetCourt_FxSet.H("FFE6F1",method_30);
													uStack_a0 = UVar2._0_8_;
													uStack_98 = UVar2._8_8_;
													UVar2 = SunsetCourt_FxSet.H("FF85BC",method_31);
													uStack_90 = UVar2._0_8_;
													uStack_88 = UVar2._8_8_;
													UVar2 = SunsetCourt_FxSet.H("6A1844",method_32);
													uStack_80 = UVar2._0_8_;
													uStack_78 = UVar2._8_8_;
													uStack_70 = CONCAT44(uStack_70._4_4_,10);
													if (10 < *(uint *)&pIVar1.namespaze) {
														func_0x05c33a70(&pIVar1[1].field_0x58,&uStack_c0,0x58);
														func_0x02614f88(&pIVar1[1].field_0x60,0);
														pSStack_b8 = "skybreaker";
														uStack_70 = 0;
														pSStack_a8 = 0x0;
														pSStack_b0 = 0x0;
														uStack_98 = 0;
														uStack_a0 = 0;
														uStack_88 = 0;
														uStack_90 = 0;
														uStack_78 = 0;
														uStack_80 = 0;
														uStack_c0 = 0x3d;
														func_0x02614f88((ulong)&uStack_c0 | 8);
														pSStack_b0 = "SKYBREAKER";
														func_0x02614f88(&pSStack_b0);
														pSStack_a8 = "SKY BEAM CYAN  ·  LIGHTNING";
														func_0x02614f88(&pSStack_a8);
														UVar2 = SunsetCourt_FxSet.H("DDF8FF",method_33);
														uStack_a0 = UVar2._0_8_;
														uStack_98 = UVar2._8_8_;
														UVar2 = SunsetCourt_FxSet.H("25CFFF",method_34);
														uStack_90 = UVar2._0_8_;
														uStack_88 = UVar2._8_8_;
														UVar2 = SunsetCourt_FxSet.H("072A5C",method_35);
														uStack_80 = UVar2._0_8_;
														uStack_78 = UVar2._8_8_;
														uStack_70 = CONCAT44(uStack_70._4_4_,0xb);
														if (0xb < *(uint *)&pIVar1.namespaze) {
															func_0x05c33a70(&pIVar1[1].typeHierarchy,&uStack_c0,0x58);
															func_0x02614f88(&pIVar1[1].field_0xb8,0);
															pSStack_b8 = "cometrush";
															uStack_70 = 0;
															pSStack_a8 = 0x0;
															pSStack_b0 = 0x0;
															uStack_98 = 0;
															uStack_a0 = 0;
															uStack_88 = 0;
															uStack_90 = 0;
															uStack_78 = 0;
															uStack_80 = 0;
															uStack_c0 = 0x3e;
															func_0x02614f88((ulong)&uStack_c0 | 8);
															pSStack_b0 = "COMET RUSH";
															func_0x02614f88(&pSStack_b0);
															pSStack_a8 = "COSMIC ORCHID  ·  SHOOTING STARS";
															func_0x02614f88(&pSStack_a8);
															UVar2 = SunsetCourt_FxSet.H("F5DDFF",method_36);
															uStack_a0 = UVar2._0_8_;
															uStack_98 = UVar2._8_8_;
															UVar2 = SunsetCourt_FxSet.H("D766FF",method_37);
															uStack_90 = UVar2._0_8_;
															uStack_88 = UVar2._8_8_;
															UVar2 = SunsetCourt_FxSet.H("2E0A4E",method_38);
															uStack_80 = UVar2._0_8_;
															uStack_78 = UVar2._8_8_;
															uStack_70 = CONCAT44(uStack_70._4_4_,0xc);
															if (0xc < *(uint *)&pIVar1.namespaze) {
																func_0x05c33a70(&pIVar1[1].field_0x108,&uStack_c0,0x58);
																func_0x02614f88(&pIVar1[1].field_0x110,0);
																pSStack_b8 = "xmaslights";
																uStack_70 = 0;
																pSStack_a8 = 0x0;
																pSStack_b0 = 0x0;
																uStack_98 = 0;
																uStack_a0 = 0;
																uStack_88 = 0;
																uStack_90 = 0;
																uStack_78 = 0;
																uStack_80 = 0;
																uStack_c0 = 0x36;
																func_0x02614f88((ulong)&uStack_c0 | 8);
																pSStack_b0 = "CHRISTMAS LIGHTS";
																func_0x02614f88(&pSStack_b0);
																pSStack_a8 = "STRING LIGHTS  ·  RED, GREEN & GOLD";
																func_0x02614f88(&pSStack_a8);
																UVar2 = SunsetCourt_FxSet.H("FFE9A8",method_39);
																uStack_a0 = UVar2._0_8_;
																uStack_98 = UVar2._8_8_;
																UVar2 = SunsetCourt_FxSet.H("FF3249",method_40);
																uStack_90 = UVar2._0_8_;
																uStack_88 = UVar2._8_8_;
																UVar2 = SunsetCourt_FxSet.H("0E5A32",method_41);
																uStack_80 = UVar2._0_8_;
																uStack_78 = UVar2._8_8_;
																uStack_70 = CONCAT35(uStack_70._5_3_,0x10000000d);
																if (0xd < *(uint *)&pIVar1.namespaze) {
																	func_0x05c33a70(&pIVar1[1].vtable[2].method,&uStack_c0,0x58);
																	func_0x02614f88(pIVar1[1].vtable + 3,0);
																	pSStack_b8 = "sleighride";
																	uStack_70 = 0;
																	pSStack_a8 = 0x0;
																	pSStack_b0 = 0x0;
																	uStack_98 = 0;
																	uStack_a0 = 0;
																	uStack_88 = 0;
																	uStack_90 = 0;
																	uStack_78 = 0;
																	uStack_80 = 0;
																	uStack_c0 = 0x39;
																	func_0x02614f88((ulong)&uStack_c0 | 8);
																	pSStack_b0 = "SLEIGH RIDE";
																	func_0x02614f88(&pSStack_b0);
																	pSStack_a8 = "SANTA RED  ·  GOLD BELLS";
																	func_0x02614f88(&pSStack_a8);
																	UVar2 = SunsetCourt_FxSet.H("FFE3A0",method_42);
																	uStack_a0 = UVar2._0_8_;
																	uStack_98 = UVar2._8_8_;
																	UVar2 = SunsetCourt_FxSet.H("FF2644",method_43);
																	uStack_90 = UVar2._0_8_;
																	uStack_88 = UVar2._8_8_;
																	UVar2 = SunsetCourt_FxSet.H("5A0812",method_44);
																	uStack_80 = UVar2._0_8_;
																	uStack_78 = UVar2._8_8_;
																	uStack_70 = CONCAT35(uStack_70._5_3_,0x10000000e);
																	if (0xe < *(uint *)&pIVar1.namespaze) {
																		func_0x05c33a70(pIVar1[1].vtable + 8,&uStack_c0,0x58);
																		func_0x02614f88(&pIVar1[1].vtable[8].method,0);
																		pSStack_b8 = "giftburst";
																		uStack_70 = 0;
																		pSStack_a8 = 0x0;
																		pSStack_b0 = 0x0;
																		uStack_98 = 0;
																		uStack_a0 = 0;
																		uStack_88 = 0;
																		uStack_90 = 0;
																		uStack_78 = 0;
																		uStack_80 = 0;
																		uStack_c0 = 0x3a;
																		func_0x02614f88((ulong)&uStack_c0 | 8);
																		pSStack_b0 = "GIFT BURST";
																		func_0x02614f88(&pSStack_b0);
																		pSStack_a8 = "WRAPPED GOLD  ·  PRESENTS";
																		func_0x02614f88(&pSStack_a8);
																		UVar2 = SunsetCourt_FxSet.H("FFF2C6",method_45);
																		uStack_a0 = UVar2._0_8_;
																		uStack_98 = UVar2._8_8_;
																		UVar2 = SunsetCourt_FxSet.H("FFB61D",method_46);
																		uStack_90 = UVar2._0_8_;
																		uStack_88 = UVar2._8_8_;
																		UVar2 = SunsetCourt_FxSet.H("8A1730",method_47);
																		uStack_80 = UVar2._0_8_;
																		uStack_78 = UVar2._8_8_;
																		uStack_70 = CONCAT35(uStack_70._5_3_,0x10000000f);
																		if (((ulong)pIVar1.namespaze & 0xfffffff0) != 0) {
																			func_0x05c33a70(&pIVar1[1].vtable[0xd].method,&uStack_c0,0x58);
																			func_0x02614f88(pIVar1[1].vtable + 0xe,0);
																			pSStack_b8 = "frostking";
																			uStack_70 = 0;
																			pSStack_a8 = 0x0;
																			pSStack_b0 = 0x0;
																			uStack_98 = 0;
																			uStack_a0 = 0;
																			uStack_88 = 0;
																			uStack_90 = 0;
																			uStack_78 = 0;
																			uStack_80 = 0;
																			uStack_c0 = 0x3b;
																			func_0x02614f88((ulong)&uStack_c0 | 8);
																			pSStack_b0 = "FROST KING";
																			func_0x02614f88(&pSStack_b0);
																			pSStack_a8 = "ICE CROWN  ·  SNOWFLAKES";
																			func_0x02614f88(&pSStack_a8);
																			UVar2 = SunsetCourt_FxSet.H("FFFFFF",method_48);
																			uStack_a0 = UVar2._0_8_;
																			uStack_98 = UVar2._8_8_;
																			UVar2 = SunsetCourt_FxSet.H("8CFFFF",method_49);
																			uStack_90 = UVar2._0_8_;
																			uStack_88 = UVar2._8_8_;
																			UVar2 = SunsetCourt_FxSet.H("172956",method_50);
																			uStack_80 = UVar2._0_8_;
																			uStack_78 = UVar2._8_8_;
																			uStack_70 = CONCAT35(uStack_70._5_3_,0x100000010);
																			if (0x10 < *(uint *)&pIVar1.namespaze) {
																				func_0x05c33a70(pIVar1[1].vtable + 0x13,&uStack_c0,0x58);
																				func_0x02614f88(&pIVar1[1].vtable[0x13].method,0);
																				pSStack_b8 = "candystorm";
																				uStack_70 = 0;
																				pSStack_a8 = 0x0;
																				pSStack_b0 = 0x0;
																				uStack_98 = 0;
																				uStack_a0 = 0;
																				uStack_88 = 0;
																				uStack_90 = 0;
																				uStack_78 = 0;
																				uStack_80 = 0;
																				uStack_c0 = 0x3c;
																				func_0x02614f88((ulong)&uStack_c0 | 8);
																				pSStack_b0 = "CANDY STORM";
																				func_0x02614f88(&pSStack_b0);
																				pSStack_a8 = "PEPPERMINT  ·  CANDY CANES";
																				func_0x02614f88(&pSStack_a8);
																				UVar2 = SunsetCourt_FxSet.H("FFFFFF",method_51);
																				uStack_a0 = UVar2._0_8_;
																				uStack_98 = UVar2._8_8_;
																				UVar2 = SunsetCourt_FxSet.H("FF1144",method_52);
																				uStack_90 = UVar2._0_8_;
																				uStack_88 = UVar2._8_8_;
																				UVar2 = SunsetCourt_FxSet.H("0F7A4A",method_53);
																				uStack_80 = UVar2._0_8_;
																				uStack_78 = UVar2._8_8_;
																				uStack_70 = CONCAT35(uStack_70._5_3_,0x100000011);
																				if (0x11 < *(uint *)&pIVar1.namespaze) {
																					func_0x05c33a70(&pIVar1[1].vtable[0x18].method,&uStack_c0, 0x58);
																					func_0x02614f88(pIVar1[1].vtable + 0x19,0);
																					pSStack_b8 = "coldblooded";
																					uStack_70 = 0;
																					pSStack_a8 = 0x0;
																					pSStack_b0 = 0x0;
																					uStack_98 = 0;
																					uStack_a0 = 0;
																					uStack_88 = 0;
																					uStack_90 = 0;
																					uStack_78 = 0;
																					uStack_80 = 0;
																					uStack_c0 = 0x2a;
																					func_0x02614f88((ulong)&uStack_c0 | 8);
																					pSStack_b0 = "COLD BLOODED";
																					func_0x02614f88(&pSStack_b0);
																					pSStack_a8 = "FROST WHITE  ·  COBALT ICE SPIKES";
																					func_0x02614f88(&pSStack_a8);
																					UVar2 = SunsetCourt_FxSet.H("F2FDFF",method_54);
																					uStack_a0 = UVar2._0_8_;
																					uStack_98 = UVar2._8_8_;
																					UVar2 = SunsetCourt_FxSet.H("A8EEFF",method_55);
																					uStack_90 = UVar2._0_8_;
																					uStack_88 = UVar2._8_8_;
																					UVar2 = SunsetCourt_FxSet.H("1446D8",method_56);
																					uStack_80 = UVar2._0_8_;
																					uStack_78 = UVar2._8_8_;
																					uStack_70 = CONCAT44(uStack_70._4_4_,0x12);
																					if (0x12 < *(uint *)&pIVar1.namespaze) {
																						func_0x05c33a70(pIVar1[1].vtable + 0x1e,&uStack_c0,0x58);
																						func_0x02614f88(&pIVar1[1].vtable[0x1e].method,0);
																						pSStack_b8 = "wetpaint";
																						uStack_70 = 0;
																						pSStack_a8 = 0x0;
																						pSStack_b0 = 0x0;
																						uStack_98 = 0;
																						uStack_a0 = 0;
																						uStack_88 = 0;
																						uStack_90 = 0;
																						uStack_78 = 0;
																						uStack_80 = 0;
																						uStack_c0 = 0x2b;
																						func_0x02614f88((ulong)&uStack_c0 | 8);
																						pSStack_b0 = "WET PAINT";
																						func_0x02614f88(&pSStack_b0);
																						pSStack_a8 = "HOT PINK DRIPS  ·  LIME SPLATS";
																						func_0x02614f88(&pSStack_a8);
																						UVar2 = SunsetCourt_FxSet.H("B6FF3B",method_57);
																						uStack_a0 = UVar2._0_8_;
																						uStack_98 = UVar2._8_8_;
																						UVar2 = SunsetCourt_FxSet.H("FF3184",method_58);
																						uStack_90 = UVar2._0_8_;
																						uStack_88 = UVar2._8_8_;
																						UVar2 = SunsetCourt_FxSet.H("3A1580",method_59);
																						uStack_80 = UVar2._0_8_;
																						uStack_78 = UVar2._8_8_;
																						uStack_70 = CONCAT44(uStack_70._4_4_,0x13);
																						if (0x13 < *(uint *)&pIVar1.namespaze) {
																							func_0x05c33a70(&pIVar1[2].this_arg.bits,&uStack_c0,0x58);
																							func_0x02614f88(&pIVar1[2].element_class,0);
																							pSStack_b8 = "bassdrop";
																							uStack_70 = 0;
																							pSStack_a8 = 0x0;
																							pSStack_b0 = 0x0;
																							uStack_98 = 0;
																							uStack_a0 = 0;
																							uStack_88 = 0;
																							uStack_90 = 0;
																							uStack_78 = 0;
																							uStack_80 = 0;
																							uStack_c0 = 0x2c;
																							func_0x02614f88((ulong)&uStack_c0 | 8);
																							pSStack_b0 = "BASS DROP";
																							func_0x02614f88(&pSStack_b0);
																							pSStack_a8 = "SUB TEAL  ·  SPEAKERS & VINYL";
																							func_0x02614f88(&pSStack_a8);
																							UVar2 = SunsetCourt_FxSet.H("FF7AC0",method_60);
																							uStack_a0 = UVar2._0_8_;
																							uStack_98 = UVar2._8_8_;
																							UVar2 = SunsetCourt_FxSet.H("16EDFA",method_61);
																							uStack_90 = UVar2._0_8_;
																							uStack_88 = UVar2._8_8_;
																							UVar2 = SunsetCourt_FxSet.H("20143B",method_62);
																							uStack_80 = UVar2._0_8_;
																							uStack_78 = UVar2._8_8_;
																							uStack_70 = CONCAT44(uStack_70._4_4_,0x14);
																							if (0x14 < *(uint *)&pIVar1.namespaze) {
																								func_0x05c33a70(&pIVar1[2].field_0x90,&uStack_c0,0x58);
																								func_0x02614f88(&pIVar1[2].interfaceOffsets,0);
																								SunsetCourt_FxSet_TypeInfo.interfaceOffsets. interfaceType = pIVar1;
																								func_0x02614f88(SunsetCourt_FxSet_TypeInfo. interfaceOffsets,pIVar1);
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

