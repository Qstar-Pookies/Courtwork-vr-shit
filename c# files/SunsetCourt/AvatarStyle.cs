// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct AvatarStyle.<>c__DisplayClass49_0 // TypeDefIndex: 1940
{
	// Fields
	public ulong v5; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct AvatarStyle.<>c__DisplayClass61_0 // TypeDefIndex: 1941
{
	// Fields
	public ulong v4; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct AvatarStyle.<>c__DisplayClass64_0 // TypeDefIndex: 1942
{
	// Fields
	public ulong v3; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct AvatarStyle.<>c__DisplayClass72_0 // TypeDefIndex: 1943
{
	// Fields
	public ulong v2; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct AvatarStyle.<>c__DisplayClass91_0 // TypeDefIndex: 1944
{
	// Fields
	public ulong v; // 0x0
}

// Namespace: SunsetCourt
[Serializable]
public struct AvatarStyle : IEquatable<AvatarStyle> // TypeDefIndex: 1945
{
	// Fields
	public int skin; // 0x0
	public int shirt; // 0x4
	public int pants; // 0x8
	public int shoes; // 0xC
	public int hair; // 0x10
	public int hairColor; // 0x14
	public int head; // 0x18
	public int face; // 0x1C
	public int wrist; // 0x20
	public int neck; // 0x24
	public int shirtType; // 0x28
	public int pantsType; // 0x2C
	public int shoeType; // 0x30
	public int gender; // 0x34
	public int wristR; // 0x38
	public int headCol; // 0x3C
	public int faceCol; // 0x40
	public int wristCol; // 0x44
	public int wristColR; // 0x48
	public int neckCol; // 0x4C
	public int ball; // 0x50
	public int shirtAcc; // 0x54
	public int pantsAcc; // 0x58
	public int shoeAcc; // 0x5C
	public int trail; // 0x60
	public int makeFx; // 0x64
	public int makeSound; // 0x68
	public int tatArmL; // 0x6C
	public int tatArmR; // 0x70
	public int tatLegL; // 0x74
	public int tatLegR; // 0x78
	public int tatNeck; // 0x7C
	public int tatFace; // 0x80
	public int tatInk; // 0x84
	public int jerseyNum; // 0x88
	public int jerseyCol; // 0x8C
	public int shoeSole; // 0x90
	public int shoeLace; // 0x94
	public int sockLen; // 0x98
	public int sockCol; // 0x9C
	public int back; // 0xA0
	public int backCol; // 0xA4
	public int beard; // 0xA8
	public int ballOnline; // 0xAC
	public int kitRole; // 0xB0
	public int kitParts; // 0xB4
	public int outfit; // 0xB8
	public int ballCol; // 0xBC
	public const int HairExtFirst = 32;
	private static readonly int[] HairFallbacks; // 0x0
	public const int HairPack5First = 47;

	// Properties
	public int EffTrail { get; }
	public int EffMakeFx { get; }
	public int EffMakeSound { get; }
	public bool Female { get; }
	public int BallCode { get; }
	public Color SkinColor { get; }
	public Color ShirtColor { get; }
	public Color PantsColor { get; }
	public Color ShoesColor { get; }
	public bool Barefoot { get; }
	public Color HairColor { get; }

	// Methods

	public ulong Pack5()
	{
		uint uVar1;
		long lVar2;
		ulong uVar3;
		int iVar4;
		long lVar5;
		uint uVar6;
		uint *puVar7;
		ulong uVar8;

		uVar1 = this.trail & 0x7f;
		if (this.trail < 0x20) {
			uVar1 = 0;
		}
		lVar2 = func_0x02614ff8(int___TypeInfo,4);
		if (lVar2 != 0) {
			uVar6 = (uint)*(ulong *)(lVar2 + 0x18);
			if ((((uVar6 != 0) && (*(int *)(lVar2 + 0x20) = this.tatArmL, uVar6 != 1)) && (*(int *)(lVar2 + 0x24) = this.tatArmR, 2 < uVar6)) && (*(int *)(lVar2 + 0x28) = this.tatLegL, uVar6 != 3)) {
				uVar3 = (ulong)uVar1 | 0x8000000000000000;
				*(int *)(lVar2 + 0x2c) = this.tatLegR;
				if (0 < (int)uVar6) {
					lVar5 = 0;
					puVar7 = (uint *)(lVar2 + 0x20);
					do {
						iVar4 = (int)lVar5;
						lVar5 = lVar5 + 6;
						if (0x1c < (int)*puVar7) {
							uVar3 = ((ulong)*puVar7 & 0x3f) << (iVar4 + 0xcU & 0x3e) | uVar3;
						}
						puVar7 = puVar7 + 1;
					} while ((*(ulong *)(lVar2 + 0x18) & 0xffffffff) * 6 - lVar5 != 0);
				}
				uVar8 = (ulong)(this.hair & 0x7f) << 0x24;
				if (this.hair < 0x2f) {
					uVar8 = 0;
				}
				return uVar3 | ((ulong)(uint)this.outfit & 0x1f) << 7 | uVar8;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private static int Tat5(int pack3, int at5)
	{
		int iVar1;
		Il2CppClass *pIVar2;

		if (0x1c < at5) {
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar2 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[0xe].interfaceType;
			iVar1 = *(int *)&pIVar2.namespaze + -1;
			pack3 = at5;
			if (iVar1 <= at5) {
				pack3 = iVar1;
			}
		}
		return pack3;
	}

	public static AvatarStyle Unpack(ulong v, ulong v2, ulong v3, ulong v4, ulong v5)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		MethodInfo *pMVar5;
		uint uVar6;
		Il2CppClass *pIVar7;
		long lVar8;
		uint uVar9;
		uint uVar10;
		char *pcVar11;
		uint uVar12;
		SunsetCourt_AvatarStyle_o SStack_1c0;
		int iStack_100;
		int iStack_fc;
		int iStack_f8;
		int iStack_f4;
		int iStack_f0;
		int iStack_ec;
		int iStack_e8;
		int iStack_e4;
		int iStack_e0;
		int iStack_dc;
		int iStack_d8;
		int iStack_d4;
		int iStack_d0;
		int iStack_cc;
		int iStack_c8;
		undefined1 auStack_c0 [80];
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		int iStack_64;

		pMVar5 = v5;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_AvatarStyle.Unpack(&SStack_1c0,v,v2,v3,v4,pMVar5);
		pMVar5 = 0x4c;
		iStack_68 = SStack_1c0.pants;
		iStack_64 = SStack_1c0.shoes;
		iStack_70 = SStack_1c0.skin;
		iStack_6c = SStack_1c0.shirt;
		func_0x05c33a00(auStack_c0,&SStack_1c0.hairColor);
		uVar9 = (uint)v5;
		uVar10 = uVar9 & 0x7f;
		iStack_f8 = SStack_1c0.tatInk;
		iStack_f4 = SStack_1c0.jerseyNum;
		iStack_100 = SStack_1c0.tatNeck;
		iStack_fc = SStack_1c0.tatFace;
		iStack_e8 = SStack_1c0.shoeLace;
		iStack_e4 = SStack_1c0.sockLen;
		iStack_f0 = SStack_1c0.jerseyCol;
		iStack_ec = SStack_1c0.shoeSole;
		iStack_d8 = SStack_1c0.backCol;
		iStack_e0 = SStack_1c0.sockCol;
		iStack_dc = SStack_1c0.back;
		iStack_cc = SStack_1c0.kitRole;
		iStack_c8 = SStack_1c0.kitParts;
		iStack_d4 = SStack_1c0.beard;
		iStack_d0 = SStack_1c0.ballOnline;
		uVar6 = SStack_1c0.trail;
		if (0x1f < uVar10) {
			if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar7 = SunsetCourt_BallFx_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 == null) goto LAB_027a6d40;
			uVar6 = uVar10;
			if (*(int *)&pIVar7.namespaze <= (int)uVar10) {
				uVar6 = 0;
			}
		}
		iVar1 = SunsetCourt_AvatarStyle.Tat5(SStack_1c0.tatArmL,uVar9 >> 0xc & 0x3f,pMVar5);
		iVar2 = SunsetCourt_AvatarStyle.Tat5(SStack_1c0.tatArmR,uVar9 >> 0x12 & 0x3f,pMVar5);
		iVar3 = SunsetCourt_AvatarStyle.Tat5(SStack_1c0.tatLegL,uVar9 >> 0x18 & 0x3f,pMVar5);
		iVar4 = SunsetCourt_AvatarStyle.Tat5(SStack_1c0.tatLegR,(uint)(v5 >> 0x1e) & 0x3f,pMVar5);
		if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FullOutfits_TypeInfo);
		}
		pIVar7 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 == null) {
		LAB_027a6d40:
			ThrowNullReferenceException();
		}
		uVar12 = (uint)(v5 >> 0x24) & 0x7f;
		pcVar11 = pIVar7.namespaze;
		uVar10 = SStack_1c0.hair;
		if (0x2e < uVar12) {
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[5].offset;
			if (lVar8 == 0) goto LAB_027a6d40;
			uVar10 = uVar12;
			if (*(int *)(lVar8 + 0x18) <= (int)uVar12) {
				uVar10 = SStack_1c0.hair;
			}
		}
		uVar9 = uVar9 >> 7 & 0x1f;
		__return_storage_ptr__.hair = uVar10;
		__return_storage_ptr__.pants = iStack_68;
		__return_storage_ptr__.shoes = iStack_64;
		__return_storage_ptr__.skin = iStack_70;
		__return_storage_ptr__.shirt = iStack_6c;
		if ((int)pcVar11 <= (int)uVar9) {
			uVar9 = 0;
		}
		func_0x05c33a00(&__return_storage_ptr__.hairColor,auStack_c0,0x4c);
		__return_storage_ptr__.makeFx = SStack_1c0.makeFx;
		__return_storage_ptr__.makeSound = SStack_1c0.makeSound;
		__return_storage_ptr__.trail = uVar6;
		__return_storage_ptr__.tatInk = iStack_f8;
		__return_storage_ptr__.jerseyNum = iStack_f4;
		__return_storage_ptr__.tatNeck = iStack_100;
		__return_storage_ptr__.tatFace = iStack_fc;
		__return_storage_ptr__.shoeLace = iStack_e8;
		__return_storage_ptr__.sockLen = iStack_e4;
		__return_storage_ptr__.jerseyCol = iStack_f0;
		__return_storage_ptr__.shoeSole = iStack_ec;
		__return_storage_ptr__.backCol = iStack_d8;
		__return_storage_ptr__.beard = iStack_d4;
		__return_storage_ptr__.sockCol = iStack_e0;
		__return_storage_ptr__.back = iStack_dc;
		__return_storage_ptr__.tatArmL = iVar1;
		__return_storage_ptr__.tatArmR = iVar2;
		__return_storage_ptr__.tatLegL = iVar3;
		__return_storage_ptr__.tatLegR = iVar4;
		__return_storage_ptr__.kitRole = iStack_cc;
		__return_storage_ptr__.kitParts = iStack_c8;
		__return_storage_ptr__.beard = iStack_d4;
		__return_storage_ptr__.ballOnline = iStack_d0;
		__return_storage_ptr__.outfit = uVar9;
		__return_storage_ptr__.ballCol = SStack_1c0.ballCol;
		return;
	}

	private static int Keep(int v, int count, int fallback = 0)
	{
		if (count <= v || 0x7fffffff < (uint)v) {
			v = fallback;
		}
		return v;
	}

	public AvatarStyle ShopChecked(Func<string, bool> owns)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		int iVar12;
		int iVar13;
		int iVar14;
		int iVar15;
		int iVar16;
		int iVar17;
		int iVar18;
		int iVar19;
		int iVar20;
		int iVar21;
		int iVar22;
		int iVar23;
		int iVar24;
		int iVar25;
		int iVar26;
		int iVar27;
		int iVar28;
		int iVar29;
		int iVar30;
		int iVar31;
		int iVar32;
		int iVar33;
		int iVar34;
		int iVar35;
		int iVar36;
		int iVar37;
		int iVar38;
		int iVar39;
		int iVar40;
		int iVar41;
		int iVar42;
		int iVar43;
		System_String_o *pSVar44;
		ulong uVar45;
		MethodInfo *in_x4;
		int trail;
		int kind;
		int i;
		int skin;
		int iStack_f4;

		iVar38 = this.head;
		iVar39 = this.face;
		iVar8 = this.hair;
		iVar9 = this.hairColor;
		iVar10 = this.pants;
		iVar11 = this.shoes;
		iVar12 = this.skin;
		iVar13 = this.shirt;
		iVar34 = this.shirtType;
		iVar35 = this.pantsType;
		iVar41 = this.wristR;
		kind = this.makeFx;
		iVar30 = this.tatArmR;
		iVar31 = this.tatLegL;
		iVar32 = this.makeSound;
		iVar33 = this.tatArmL;
		iVar22 = this.tatFace;
		iVar23 = this.tatInk;
		iVar24 = this.tatLegR;
		iVar25 = this.tatNeck;
		iVar14 = this.wristCol;
		iVar15 = this.wristColR;
		iVar16 = this.headCol;
		iVar17 = this.faceCol;
		iVar18 = this.shoeSole;
		iVar19 = this.shoeLace;
		iVar20 = this.jerseyNum;
		iVar21 = this.jerseyCol;
		iVar40 = this.wrist;
		iVar42 = this.neck;
		iVar36 = this.shoeType;
		iVar4 = this.gender;
		iVar26 = this.shirtAcc;
		iVar27 = this.pantsAcc;
		iVar1 = this.neckCol;
		skin = this.ball;
		iVar37 = this.sockLen;
		iVar5 = this.sockCol;
		iVar2 = this.shoeAcc;
		trail = this.trail;
		iVar28 = this.ballOnline;
		iVar29 = this.kitRole;
		iVar3 = this.kitParts;
		i = this.outfit;
		iStack_f4 = this.beard;
		iVar43 = this.back;
		iVar6 = this.backCol;
		iVar7 = this.ballCol;
		if (*(int *)&SunsetCourt_ShopItems_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar44 = SunsetCourt_ShopItems.ItemOfBall(skin);
		if (pSVar44 != null) {
			if (owns == null) goto LAB_027a7398;
			uVar45 = (*(code *)owns.invoke_impl)(owns.method_code,pSVar44,owns.method);
			if ((uVar45 & 1) == 0) {
				skin = 0;
			}
		}
		pSVar44 = SunsetCourt_ShopItems.ItemOfMake(kind);
		if (pSVar44 != null) {
			if (owns == null) goto LAB_027a7398;
			uVar45 = (*(code *)owns.invoke_impl)(owns.method_code,pSVar44,owns.method);
			if ((uVar45 & 1) == 0) {
				kind = 0;
			}
		}
		pSVar44 = SunsetCourt_ShopItems.ItemOfTrail(trail);
		if (pSVar44 != null) {
			if (owns == null) goto LAB_027a7398;
			uVar45 = (*(code *)owns.invoke_impl)(owns.method_code,pSVar44,owns.method);
			if ((uVar45 & 1) == 0) {
				trail = 0;
			}
		}
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar34 = SunsetCourt_AvatarStyle.Cl(0,iVar34,0,owns,in_x4);
		iVar35 = SunsetCourt_AvatarStyle.Cl(1,iVar35,0,owns,in_x4);
		iVar36 = SunsetCourt_AvatarStyle.Cl(2,iVar36,0,owns,in_x4);
		iVar37 = SunsetCourt_AvatarStyle.Cl(3,iVar37,2,owns,in_x4);
		iVar38 = SunsetCourt_AvatarStyle.Cl(4,iVar38,0,owns,in_x4);
		iVar39 = SunsetCourt_AvatarStyle.Cl(5,iVar39,0,owns,in_x4);
		iVar40 = SunsetCourt_AvatarStyle.Cl(6,iVar40,0,owns,in_x4);
		iVar41 = SunsetCourt_AvatarStyle.Cl(6,iVar41,0,owns,in_x4);
		iVar42 = SunsetCourt_AvatarStyle.Cl(7,iVar42,0,owns,in_x4);
		iVar43 = SunsetCourt_AvatarStyle.Cl(8,iVar43,0,owns,in_x4);
		if (iStack_f4 == 0x14) {
			if (owns == null) goto LAB_027a7398;
			uVar45 = (*(code *)owns.invoke_impl)(owns.method_code,"outfit.santa",owns.method);
			iStack_f4 = 0x14;
			if ((uVar45 & 1) == 0) {
				iStack_f4 = 0;
			}
		}
		if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar44 = SunsetCourt_FullOutfits.ItemOf(i);
		if (pSVar44 != null) {
			if (owns == null) {
		LAB_027a7398:
				ThrowNullReferenceException();
			}
			uVar45 = (*(code *)owns.invoke_impl)(owns.method_code,pSVar44,owns.method);
			if ((uVar45 & 1) == 0) {
				i = 0;
			}
		}
		__return_storage_ptr__.head = iVar38;
		__return_storage_ptr__.face = iVar39;
		__return_storage_ptr__.hair = iVar8;
		__return_storage_ptr__.hairColor = iVar9;
		__return_storage_ptr__.pants = iVar10;
		__return_storage_ptr__.shoes = iVar11;
		__return_storage_ptr__.skin = iVar12;
		__return_storage_ptr__.shirt = iVar13;
		__return_storage_ptr__.wristCol = iVar14;
		__return_storage_ptr__.wristColR = iVar15;
		__return_storage_ptr__.headCol = iVar16;
		__return_storage_ptr__.faceCol = iVar17;
		__return_storage_ptr__.wrist = iVar40;
		__return_storage_ptr__.neck = iVar42;
		__return_storage_ptr__.shirtType = iVar34;
		__return_storage_ptr__.pantsType = iVar35;
		__return_storage_ptr__.shoeSole = iVar18;
		__return_storage_ptr__.shoeLace = iVar19;
		__return_storage_ptr__.jerseyNum = iVar20;
		__return_storage_ptr__.jerseyCol = iVar21;
		__return_storage_ptr__.shoeType = iVar36;
		__return_storage_ptr__.gender = iVar4;
		__return_storage_ptr__.tatFace = iVar22;
		__return_storage_ptr__.tatInk = iVar23;
		__return_storage_ptr__.tatLegR = iVar24;
		__return_storage_ptr__.tatNeck = iVar25;
		__return_storage_ptr__.neckCol = iVar1;
		__return_storage_ptr__.ball = skin;
		__return_storage_ptr__.shirtAcc = iVar26;
		__return_storage_ptr__.pantsAcc = iVar27;
		__return_storage_ptr__.shoeAcc = iVar2;
		__return_storage_ptr__.trail = trail;
		__return_storage_ptr__.wristR = iVar41;
		__return_storage_ptr__.makeFx = kind;
		__return_storage_ptr__.sockLen = iVar37;
		__return_storage_ptr__.sockCol = iVar5;
		__return_storage_ptr__.back = iVar43;
		__return_storage_ptr__.backCol = iVar6;
		__return_storage_ptr__.beard = iStack_f4;
		__return_storage_ptr__.ballOnline = iVar28;
		__return_storage_ptr__.kitRole = iVar29;
		__return_storage_ptr__.tatArmR = iVar30;
		__return_storage_ptr__.tatLegL = iVar31;
		__return_storage_ptr__.makeSound = iVar32;
		__return_storage_ptr__.tatArmL = iVar33;
		__return_storage_ptr__.kitParts = iVar3;
		__return_storage_ptr__.outfit = i;
		__return_storage_ptr__.ballCol = iVar7;
		return;
	}

	private static int Cl(ShopItems.Cloth c, int v, int fallback, Func<string, bool> owns)
	{
		System_String_o *pSVar1;
		ulong uVar2;

		if (*(int *)&SunsetCourt_ShopItems_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_ShopItems.ItemOfCloth(c,v);
		if (pSVar1 != null) {
			uVar2 = (*(code *)owns.invoke_impl)(owns.method_code,pSVar1,owns.method);
			if ((uVar2 & 1) == 0) {
				return fallback;
			}
		}
		return v;
	}

	public int get_EffTrail()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;

		iVar2 = this.trail;
		if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallFx_TypeInfo,method);
		}
		bVar1 = SunsetCourt_BallFx.IsStreetTrail(iVar2);
		if (bVar1) {
			iVar2 = this.trail;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public int get_EffMakeFx()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;

		iVar2 = this.makeFx;
		if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallFx_TypeInfo,method);
		}
		bVar1 = SunsetCourt_BallFx.IsGreenFx(iVar2);
		if (bVar1) {
			iVar2 = this.makeFx;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public int get_EffMakeSound()
	{
		return 0;
	}

	public ulong Pack4()
	{
		uint5 uVar1;
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		uint uVar5;
		undefined1 auVar6 [16];
		undefined1 auVar7 [16];
		undefined1 auVar8 [16];
		undefined1 auVar9 [16];
		undefined1 auVar2 [13];

		uVar1 = CONCAT14((char)this.backCol,(uint)((byte)this.back & 0x1f)) & 0x1fffffffff;
		auVar2._0_12_ = ZEXT112((byte)this.beard & 0x1f) << 0x40;
		auVar2[0xc] = (byte)this.ballOnline & 0x7f;
		auVar3._0_4_ = this.jerseyCol;
		auVar3._4_4_ = this.shoeSole;
		auVar3._8_4_ = this.shoeLace;
		auVar3._12_4_ = this.sockLen;
		auVar6 = NEON_ushl(auVar3,_UNK_0110c580,4);
		auVar9._0_8_ = (ulong)uVar1 & 0xffffffff;
		auVar9._8_5_ = uVar1 >> 0x20;
		auVar9._13_3_ = 0;
		auVar8._0_8_ = (ulong)auVar2._8_5_ & 0xffffffff;
		auVar8._8_5_ = auVar2._8_5_ >> 0x20;
		auVar8._13_3_ = 0;
		auVar3 = NEON_ushl(auVar8,_UNK_0110f420,8);
		auVar8 = NEON_ushl(auVar9,_UNK_0110c590,8);
		auVar7._0_7_ = CONCAT16(auVar6[6],CONCAT15(auVar6[5],(uint5)(auVar6._0_2_ & 0xf80))) & 0x1f0ffffffffff;
		auVar7._7_3_ = 0;
		auVar7[10] = auVar6[10] & 0x3e;
		auVar7._11_3_ = 0;
		auVar7[0xe] = auVar6[0xe] & 0xc0;
		auVar7[0xf] = auVar6[0xf] & 1;
		auVar4[0] = auVar8[0] | auVar3[0];
		auVar4[1] = auVar8[1] | auVar3[1];
		auVar4[2] = auVar8[2] | auVar3[2];
		auVar4[3] = auVar8[3] | auVar3[3];
		auVar4[4] = auVar8[4] | auVar3[4];
		auVar4[5] = auVar8[5] | auVar3[5];
		auVar4[6] = auVar8[6] | auVar3[6];
		auVar4[7] = auVar8[7] | auVar3[7];
		auVar4[8] = auVar8[8] | auVar3[8];
		auVar4[9] = auVar8[9] | auVar3[9];
		auVar4[10] = auVar8[10] | auVar3[10];
		auVar4[0xb] = auVar8[0xb] | auVar3[0xb];
		auVar4[0xc] = auVar8[0xc] | auVar3[0xc];
		auVar4[0xd] = auVar8[0xd] | auVar3[0xd];
		auVar4[0xe] = auVar8[0xe] | auVar3[0xe];
		auVar4[0xf] = auVar8[0xf] | auVar3[0xf];
		auVar3 = NEON_ext(auVar7,auVar7,8,1);
		auVar8 = NEON_ext(auVar4,auVar4,8,1);
		uVar5 = CONCAT13(auVar3[3], CONCAT12(auVar3[2], CONCAT11(auVar6[1] & 0xf | auVar3[1],auVar6[0] & 0x80 | auVar3[0])));
		return CONCAT17(auVar4[7] | auVar8[7], CONCAT16(auVar4[6] | auVar8[6], CONCAT15(auVar4[5] | auVar8[5], CONCAT14(auVar4[4] | auVar8[4], CONCAT13(auVar4[3] | auVar8[3], CONCAT12(auVar4[2] | auVar8[2], CONCAT11(auVar4[1] | auVar8[1], auVar4[0] | auVar8[0]))))))) | (ulong)(byte)this.kitRole << 0x34 | (ulong)(uint)this.kitParts << 0x3c | (ulong)(uVar5 | (uint)(CONCAT17(auVar3[7], CONCAT16(auVar6[6] & 1 | auVar3[6], CONCAT15(auVar6[5] & 0xf0 | auVar3[5], CONCAT14(auVar3[4],uVar5)))) >> 0x20)) | (ulong)(uint)this.jerseyNum & 0x7f | ((ulong)(uint)this.sockCol & 0x1f) << 0x19 | 0x8000000000000000;
	}

	public void Pack4Defaults()
	{
		this.back = 0;
		this.backCol = 0;
		this.beard = 0;
		this.ballOnline = 0;
		this.kitRole = 0;
		this.shoeSole = 0;
		this.shoeLace = 0;
		this.jerseyNum = 0x17;
		this.jerseyCol = 0;
		this.sockLen = 2;
		this.sockCol = 1;
		return;
	}

	public static AvatarStyle Unpack(ulong v, ulong v2, ulong v3, ulong v4)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		undefined1 auVar6 [16];
		undefined8 uVar7;
		uint uVar8;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		uint uVar10;
		uint uVar11;
		undefined1 auVar12 [16];
		undefined1 auVar13 [16];
		undefined1 auVar17 [16];
		SunsetCourt_AvatarStyle_o SStack_1a8;
		undefined1 auStack_e8 [136];
		undefined1 auVar14 [16];
		undefined1 auVar15 [16];
		undefined1 auVar16 [16];

		method_00 = v4;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_AvatarStyle.Unpack(&SStack_1a8,v,v2,v3,method_00);
		func_0x05c33a00(auStack_e8,&SStack_1a8,0x88);
		if (v4 == 0) {
			func_0x05c33a00(__return_storage_ptr__,auStack_e8,0x88);
			__return_storage_ptr__.back = 0;
			__return_storage_ptr__.backCol = 0;
			__return_storage_ptr__.beard = 0;
			__return_storage_ptr__.ballOnline = 0;
			__return_storage_ptr__.kitRole = 0;
			__return_storage_ptr__.kitParts = SStack_1a8.kitParts;
			__return_storage_ptr__.shoeSole = 0;
			__return_storage_ptr__.shoeLace = 0;
			__return_storage_ptr__.jerseyNum = 0x17;
			__return_storage_ptr__.jerseyCol = 0;
			__return_storage_ptr__.sockLen = 2;
			__return_storage_ptr__.sockCol = 1;
		LAB_027a6f48:
			__return_storage_ptr__.outfit = SStack_1a8.outfit;
			__return_storage_ptr__.ballCol = SStack_1a8.ballCol;
			return;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar9 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets;
		if ((pIVar9[10].interfaceType != null) && (pIVar9[4].interfaceType != null)) {
			uVar10 = (uint)v4;
			uVar5 = uVar10 >> 0x16 & 7;
			uVar2 = *(int *)&(pIVar9[4].interfaceType).namespaze - 1;
			if ((int)uVar2 <= (int)uVar5) {
				uVar5 = uVar2;
			}
			if (*(long *)&pIVar9[1].offset != 0) {
				uVar2 = uVar10 >> 0x19 & 0x1f;
				if (*(int *)(*(long *)&pIVar9[1].offset + 0x18) <= (int)uVar2) {
					uVar2 = 1;
				}
				if ((pIVar9[5].interfaceType != null) && (*(long *)&pIVar9[4].offset != 0)) {
					auVar17._8_4_ = 99;
					auVar17._0_8_ = 0x6300000063;
					auVar17._12_4_ = 99;
					uVar3 = *(int *)&(pIVar9[10].interfaceType).namespaze - 1;
					uVar1 = (uint)(v4 >> 0x1e) & 0x1f;
					uVar8 = (uint)(v4 >> 0x20);
					uVar11 = uVar8 >> 8 & 0x1f;
					auVar12._8_8_ = auVar17._8_8_;
					auVar12._4_4_ = uVar3;
					auVar12._0_4_ = 99;
					uVar7 = NEON_ushl(CONCAT17((char)(v4 >> 0x18), CONCAT16((char)(v4 >> 0x10), CONCAT15((char)(v4 >> 8),CONCAT14((byte)v4,uVar10)))), 0xffffffeffffffff4,4);
					uVar10 = uVar8 >> 3 & 0x1f;
					if ((int)uVar3 <= (int)uVar10) {
						uVar10 = uVar3;
					}
					uVar4 = *(int *)(*(long *)&pIVar9[4].offset + 0x18) - 1;
					auVar13._4_12_ = auVar12._4_12_;
					auVar13._0_4_ = 99;
					auVar15._0_8_ = auVar13._0_8_;
					auVar15._8_4_ = uVar3;
					auVar15._12_4_ = 99;
					auVar14._8_8_ = auVar15._8_8_;
					auVar14._4_4_ = uVar3;
					auVar14._0_4_ = 99;
					auVar16._0_12_ = auVar14._0_12_;
					auVar16._12_4_ = (int)(CONCAT17((char)(uVar3 >> 0x18), CONCAT16((char)(uVar3 >> 0x10), CONCAT15((char)(uVar3 >> 8),CONCAT14((char)uVar3,uVar3)))) >> 0x20);
					if (*(int *)&(pIVar9[5].interfaceType).namespaze <= (int)uVar1) {
						uVar1 = 0;
					}
					if ((int)uVar4 <= (int)uVar11) {
						uVar11 = uVar4;
					}
					uVar3 = 0;
					if ((v4 >> 0x34 & 0xff) != 0) {
						uVar3 = uVar8 >> 0x1c & 7 | SStack_1a8.kitParts & 0xfffffff8U;
					}
					auVar6._5_3_ = 0;
					auVar6._0_5_ = CONCAT14((char)(v4 >> 7),(uint)((byte)v4 & 0x7f)) & 0x1fffffffff;
					auVar6[8] = (byte)uVar7 & 0x1f;
					auVar6._9_3_ = 0;
					auVar6[0xc] = (byte)((ulong)uVar7 >> 0x20) & 0x1f;
					auVar6._13_3_ = 0;
					auVar17 = NEON_smin(auVar6,auVar16,4);
					func_0x05c33a00(__return_storage_ptr__,auStack_e8,0x88);
					__return_storage_ptr__.sockLen = uVar5;
					__return_storage_ptr__.sockCol = uVar2;
					__return_storage_ptr__.back = uVar1;
					__return_storage_ptr__.backCol = uVar10;
					__return_storage_ptr__.shoeSole = (int)auVar17._8_8_;
					__return_storage_ptr__.shoeLace = (int)((ulong)auVar17._8_8_ >> 0x20);
					__return_storage_ptr__.jerseyNum = (int)auVar17._0_8_;
					__return_storage_ptr__.jerseyCol = (int)((ulong)auVar17._0_8_ >> 0x20);
					__return_storage_ptr__.beard = uVar11;
					__return_storage_ptr__.ballOnline = uVar8 >> 0xd & 0x7f;
					__return_storage_ptr__.kitRole = uVar8 >> 0x14 & 0xff;
					__return_storage_ptr__.kitParts = uVar3;
					goto LAB_027a6f48;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public ulong Pack3()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		ulong uVar6;
		long lVar7;
		uint uVar8;
		ulong uVar9;
		ulong uVar10;
		ulong uVar11;
		uint uVar12;

		uVar2 = this.makeFx;
		uVar1 = this.shirtType;
		uVar3 = this.pantsType;
		uVar4 = this.makeSound;
		uVar12 = this.trail & 0x1f;
		iVar5 = this.shoeType;
		if (0x1f < this.trail) {
			uVar12 = 0;
		}
		lVar7 = func_0x02614ff8(int___TypeInfo,7);
		if (lVar7 != 0) {
			uVar8 = (uint)*(ulong *)(lVar7 + 0x18);
			if (((((uVar8 != 0) && (*(int *)(lVar7 + 0x20) = this.tatArmL, uVar8 != 1)) && (*(int *)(lVar7 + 0x24) = this.tatArmR, 2 < uVar8)) && ((*(int *)(lVar7 + 0x28) = this.tatLegL, uVar8 != 3 && (*(int *)(lVar7 + 0x2c) = this.tatLegR, 4 < uVar8)))) && ((*(int *)(lVar7 + 0x30) = this.tatNeck, uVar8 != 5 && (*(int *)(lVar7 + 0x34) = this.tatFace, 6 < uVar8)))) {
				uVar9 = (ulong)uVar12 | ((ulong)uVar2 & 0x1f) << 5 | ((ulong)uVar4 & 0x1f) << 10 | ((ulong)(uVar1 >> 3) & 3) << 0xf | ((ulong)(uVar3 >> 3) & 3) << 0x11 | (ulong)(uint)(iVar5 << 0x10) & 0x180000;
				*(int *)(lVar7 + 0x38) = this.tatInk;
				if (0 < (int)uVar8) {
					uVar10 = 0;
					uVar11 = 0x15;
					do {
						if ((uVar10 < 4) && (0x1c < *(int *)(lVar7 + 0x20 + uVar10 * 4))) {
							uVar12 = 0;
						}
						else {
							uVar12 = *(uint *)(lVar7 + 0x20 + uVar10 * 4);
						}
						uVar10 = uVar10 + 1;
						uVar6 = uVar11 & 0x3f;
						uVar11 = uVar11 + 5;
						uVar9 = (ulong)(uVar12 & 0x1f) << uVar6 | uVar9;
					} while ((*(ulong *)(lVar7 + 0x18) & 0xffffffff) != uVar10);
				}
				return uVar9 | ((ulong)(uint)this.kitParts & 0x3f8) << 0x35 | 0x8000000000000000;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static Color InkColor(int i)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		pIVar3 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[0x10].interfaceType;
		if (pIVar3 != null) {
			uVar2 = *(uint *)&pIVar3.namespaze - 1;
			uVar1 = i;
			if ((int)uVar2 <= i) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < i) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)&pIVar3.namespaze) {
				return *(&pIVar3.byval_arg + (int)uVar2);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static AvatarStyle Unpack(ulong v, ulong v2, ulong v3)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		int iVar6;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		uint uVar8;
		undefined8 uVar9;
		undefined1 auVar10 [16];
		undefined1 auVar11 [16];
		undefined1 auVar12 [16];
		undefined1 auStack_180 [124];
		uint uStack_104;
		uint uStack_100;
		uint uStack_fc;
		uint uStack_cc;
		int iStack_c8;
		int iStack_c4;
		int iStack_c0;
		int iStack_bc;
		int iStack_b8;
		int iStack_b4;
		undefined8 uStack_b0;
		undefined4 uStack_a8;
		int iStack_a4;
		undefined4 uStack_a0;
		undefined8 uStack_9c;
		int iStack_90;
		int iStack_8c;
		int iStack_88;
		int iStack_84;
		int iStack_80;
		int iStack_7c;
		int iStack_78;
		int iStack_74;
		int iStack_70;
		int iStack_6c;

		method_00 = v3;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_AvatarStyle.Unpack(auStack_180,v,v2,method_00);
		iStack_70 = auStack_180._32_4_;
		iStack_6c = auStack_180._36_4_;
		iStack_88 = auStack_180._8_4_;
		iStack_84 = auStack_180._12_4_;
		iStack_90 = auStack_180._0_4_;
		iStack_8c = auStack_180._4_4_;
		iStack_78 = auStack_180._24_4_;
		iStack_74 = auStack_180._28_4_;
		iStack_80 = auStack_180._16_4_;
		iStack_7c = auStack_180._20_4_;
		uStack_b0 = auStack_180._68_8_;
		iStack_b8 = auStack_180._60_4_;
		iStack_b4 = auStack_180._64_4_;
		iStack_c0 = auStack_180._52_4_;
		iStack_bc = auStack_180._56_4_;
		uStack_a8 = auStack_180._76_4_;
		uStack_9c = auStack_180._88_8_;
		iStack_a4 = auStack_180._80_4_;
		uStack_a0 = auStack_180._84_4_;
		if (v3 == 0) {
		LAB_027a7878:
			__return_storage_ptr__.shirtType = auStack_180._40_4_;
			__return_storage_ptr__.pantsType = auStack_180._44_4_;
			__return_storage_ptr__.tatLegL = (int)auStack_180._116_8_;
			__return_storage_ptr__.tatLegR = (int)((ulong)auStack_180._116_8_ >> 0x20);
			__return_storage_ptr__.tatArmL = (int)auStack_180._108_8_;
			__return_storage_ptr__.tatArmR = (int)((ulong)auStack_180._108_8_ >> 0x20);
			__return_storage_ptr__.shoeType = auStack_180._48_4_;
			__return_storage_ptr__.pants = iStack_88;
			__return_storage_ptr__.shoes = iStack_84;
			__return_storage_ptr__.skin = iStack_90;
			__return_storage_ptr__.shirt = iStack_8c;
			__return_storage_ptr__.head = iStack_78;
			__return_storage_ptr__.face = iStack_74;
			__return_storage_ptr__.hair = iStack_80;
			__return_storage_ptr__.hairColor = iStack_7c;
			__return_storage_ptr__.wrist = iStack_70;
			__return_storage_ptr__.neck = iStack_6c;
			__return_storage_ptr__.trail = auStack_180._96_4_;
			__return_storage_ptr__.makeFx = auStack_180._100_4_;
			__return_storage_ptr__.makeSound = auStack_180._104_4_;
			__return_storage_ptr__.neckCol = uStack_a8;
			__return_storage_ptr__.ball = iStack_a4;
			__return_storage_ptr__.wristCol = (undefined4)uStack_b0;
			__return_storage_ptr__.wristColR = uStack_b0._4_4_;
			__return_storage_ptr__.headCol = iStack_b8;
			__return_storage_ptr__.faceCol = iStack_b4;
			__return_storage_ptr__.gender = iStack_c0;
			__return_storage_ptr__.wristR = iStack_bc;
			__return_storage_ptr__.pantsAcc = (undefined4)uStack_9c;
			__return_storage_ptr__.shoeAcc = uStack_9c._4_4_;
			__return_storage_ptr__.ball = iStack_a4;
			__return_storage_ptr__.shirtAcc = uStack_a0;
			__return_storage_ptr__.tatNeck = uStack_104;
			__return_storage_ptr__.tatFace = uStack_100;
			__return_storage_ptr__.tatInk = uStack_fc;
			__return_storage_ptr__.shoeSole = 0;
			__return_storage_ptr__.shoeLace = 0;
			__return_storage_ptr__.jerseyNum = 0x17;
			__return_storage_ptr__.jerseyCol = 0;
			__return_storage_ptr__.sockLen = 2;
			__return_storage_ptr__.sockCol = 1;
			__return_storage_ptr__.back = 0;
			__return_storage_ptr__.backCol = 0;
			__return_storage_ptr__.beard = 0;
			__return_storage_ptr__.ballOnline = 0;
			__return_storage_ptr__.kitRole = 0;
			__return_storage_ptr__.kitParts = uStack_cc;
			__return_storage_ptr__.outfit = iStack_c8;
			__return_storage_ptr__.ballCol = iStack_c4;
			return;
		}
		if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar7 = SunsetCourt_BallFx_TypeInfo.interfaceOffsets;
		if (pIVar7.interfaceType != null) {
			uVar8 = (uint)v3;
			uVar1 = uVar8 & 0x1f;
			if (*(int *)&pIVar7.interfaceType.namespaze <= (int)uVar1) {
				uVar1 = 0;
			}
			if (*(long *)&pIVar7[1].offset != 0) {
				uVar2 = (byte)(v2 >> 0x38) & 0x20 | uVar8 >> 5 & 0x1f;
				if (*(int *)(*(long *)&pIVar7[1].offset + 0x18) <= (int)uVar2) {
					uVar2 = 0;
				}
				if (*(long *)&pIVar7[4].offset != 0) {
					uVar3 = (uint)(v2 >> 0x39) & 0x20 | uVar8 >> 10 & 0x1f;
					if (*(int *)(*(long *)&pIVar7[4].offset + 0x18) <= (int)uVar3) {
						uVar3 = 0;
					}
					if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar7 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets;
					if (*(long *)&pIVar7[2].offset != 0) {
						uVar5 = (uint)(v >> 0x20);
						auStack_180._40_4_ = uVar8 >> 0xc & 0x18 | uVar5 >> 0x12 & 7;
						if (*(int *)(*(long *)&pIVar7[2].offset + 0x18) <= (int)auStack_180._40_4_) {
							auStack_180._40_4_ = 0;
						}
						if (pIVar7[3].interfaceType != null) {
							uVar4 = *(int *)&(pIVar7[3].interfaceType).namespaze - 1;
							auStack_180._44_4_ = uVar8 >> 0xe & 0x18 | uVar5 >> 0x15 & 7;
							if ((int)uVar4 <= (int)auStack_180._44_4_) {
								auStack_180._44_4_ = uVar4;
							}
							if (*(long *)&pIVar7[3].offset != 0) {
								auStack_180._48_4_ = uVar8 >> 0x10 & 0x18 | (byte)(v >> 0x38) & 7;
								if (*(int *)(*(long *)&pIVar7[3].offset + 0x18) <= (int)auStack_180._48_4_) {
									auStack_180._48_4_ = 0;
								}
								if ((pIVar7[0xe].interfaceType != null) && (*(long *)&pIVar7[0xe].offset != 0)) {
									uVar4 = (uint)(v3 >> 0x20);
									uStack_104 = uVar4 >> 9 & 0x1f;
									uVar5 = *(int *)(*(long *)&pIVar7[0xe].offset + 0x18) - 1;
									if ((int)uVar5 <= (int)uStack_104) {
										uStack_104 = uVar5;
									}
									if ((pIVar7[0xf].interfaceType != null) && (pIVar7[0x10].interfaceType != null)) {
										auVar11._8_8_ = v3;
										auVar11._0_8_ = v3;
										uStack_fc = uVar4 >> 0x13 & 0x1f;
										iVar6 = *(int *)&(pIVar7[0xe].interfaceType).namespaze + -1;
										auVar11 = NEON_ushl(auVar11,_UNK_0110b670,8);
										uVar9 = NEON_ushl(CONCAT44(uVar8,uVar8),0xffffffe6ffffffeb,4);
										auVar12._4_4_ = iVar6;
										auVar12._0_4_ = iVar6;
										auVar12._8_4_ = iVar6;
										auVar12._12_4_ = iVar6;
										uStack_100 = uVar4 >> 0xe & 0x1f;
										uVar8 = *(int *)&(pIVar7[0xf].interfaceType).namespaze - 1;
										auVar10._0_5_ = CONCAT14((char)((ulong)uVar9 >> 0x20),(uint)((byte)uVar9 & 0x1f)) & 0x1fffffffff;
										auVar10._5_3_ = 0;
										auVar10[8] = auVar11[0] & 0x1f;
										auVar10._9_3_ = 0;
										auVar10[0xc] = auVar11[8] & 0x1f;
										auVar10._13_3_ = 0;
										if ((int)uVar8 <= (int)uStack_100) {
											uStack_100 = uVar8;
										}
										if (*(int *)&(pIVar7[0x10].interfaceType).namespaze <= (int)uStack_fc) {
											uStack_fc = 0;
										}
										uStack_cc = uVar4 >> 0x15 & 0x3f8;
										auStack_180._108_16_ = NEON_smin(auVar10,auVar12,4);
										auStack_180._96_4_ = uVar1;
										auStack_180._100_4_ = uVar2;
										auStack_180._104_4_ = uVar3;
										goto LAB_027a7878;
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

	public bool get_Female()
	{
		return this.gender == 1;
	}

	public static Color AccColor(int i)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		pIVar3 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[10].interfaceType;
		if (pIVar3 != null) {
			uVar2 = *(uint *)&pIVar3.namespaze - 1;
			uVar1 = i;
			if ((int)uVar2 <= i) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < i) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)&pIVar3.namespaze) {
				return *(&pIVar3.byval_arg + (int)uVar2);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public ulong Pack2()
	{
		ulong uVar1;
		long lVar2;
		uint uVar3;
		ulong uVar4;
		ulong uVar5;
		uint *puVar6;
		undefined4 uVar7;
		undefined4 uVar9;
		undefined1 auVar8 [16];

		lVar2 = func_0x02614ff8(int___TypeInfo,0xb);
		uVar3 = (uint)*(ulong *)(lVar2 + 0x18);
		if ((((((uVar3 != 0) && (*(int *)(lVar2 + 0x20) = this.gender, uVar3 != 1)) && (*(int *)(lVar2 + 0x24) = this.wristR, 2 < uVar3)) && ((*(int *)(lVar2 + 0x28) = this.headCol, uVar3 != 3 && (*(int *)(lVar2 + 0x2c) = this.faceCol, 4 < uVar3)))) && ((*(int *)(lVar2 + 0x30) = this.wristCol, uVar3 != 5 && ((*(int *)(lVar2 + 0x34) = this.wristColR, 6 < uVar3 && (*(int *)(lVar2 + 0x38) = this.neckCol, uVar3 != 7)))))) && ((*(int *)(lVar2 + 0x3c) = this.ball, 8 < uVar3 && ((*(int *)(lVar2 + 0x40) = this.shirtAcc, uVar3 != 9 && (*(int *)(lVar2 + 0x44) = this.pantsAcc, 10 < uVar3)))))) {
			*(int *)(lVar2 + 0x48) = this.shoeAcc;
			if ((int)uVar3 < 1) {
				uVar4 = 0;
			}
			else {
				uVar5 = 0;
				uVar4 = 0;
				puVar6 = (uint *)(lVar2 + 0x20);
				do {
					uVar1 = uVar5 & 0x3f;
					uVar5 = uVar5 + 5;
					uVar4 = ((ulong)*puVar6 & 0x1f) << uVar1 | uVar4;
					puVar6 = puVar6 + 1;
				} while ((*(ulong *)(lVar2 + 0x18) & 0xffffffff) * 5 != uVar5);
			}
			uVar7 = this.makeFx;
			uVar9 = this.makeSound;
			auVar8._0_8_ = (ulong)((uint)uVar7 >> 5) & 1;
			auVar8._8_8_ = (CONCAT44((uint)uVar9 >> 5,(uint)uVar7 >> 5) & 0x100000001) >> 0x20;
			auVar8 = NEON_ushl(auVar8,_UNK_0110cfe0,8);
			return uVar4 | auVar8._0_8_ | (ulong)((uint)this.ball >> 5 & 3) << 0x3b | auVar8._8_8_ | (ulong)(this.ballCol & 0xf) << 0x37 | 0x8000000000000000;
		}
		ThrowIndexOutOfRangeException();
	}

	public int get_BallCode()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		uint uVar4;
		MethodInfo *extraout_x1;
		uint uVar5;
		long lVar6;

		iVar1 = this.ball;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		bVar3 = SunsetCourt_BallSkins.StreetOk(iVar1);
		if (bVar3) {
			uVar4 = this.ball;
		}
		else {
			uVar4 = 0;
		}
		if ((int)uVar4 < 0x1f) {
			if (uVar4 == 0x14) {
				if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar6 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
				uVar4 = 0x14;
				iVar2 = *(int *)(lVar6 + 0x18) + -1;
				iVar1 = 0;
				if (iVar2 < 1) {
					iVar1 = iVar2;
				}
				uVar5 = iVar1 << 5;
			}
			else {
				uVar5 = 0;
			}
		}
		else {
			uVar5 = 0;
			uVar4 = uVar4 + 1;
		}
		return uVar5 | uVar4 & 0x1f | (uVar4 & 0xe0) << 0xb;
	}

	public static AvatarStyle Unpack(ulong v, ulong v2)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		uint uVar5;
		undefined1 auVar6 [16];
		undefined1 auVar7 [16];
		uint uVar8;
		int iVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *pIVar10;
		long lVar11;
		uint uVar12;
		uint uVar13;
		undefined1 auVar14 [16];
		undefined1 auVar15 [16];
		undefined1 auVar16 [16];
		undefined1 auVar17 [16];
		SunsetCourt_AvatarStyle_o SStack_1b0;
		undefined1 auStack_f0 [96];
		undefined8 uStack_90;
		undefined8 uStack_88;
		int iStack_80;
		int iStack_7c;
		int iStack_78;
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		int iStack_64;

		method_00 = v2;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		SunsetCourt_AvatarStyle.Unpack(&SStack_1b0,v,method_00);
		iStack_78 = SStack_1b0.pants;
		iStack_74 = SStack_1b0.shoes;
		iStack_80 = SStack_1b0.skin;
		iStack_7c = SStack_1b0.shirt;
		iStack_68 = SStack_1b0.head;
		iStack_64 = SStack_1b0.face;
		iStack_70 = SStack_1b0.hair;
		iStack_6c = SStack_1b0.hairColor;
		uStack_88 = SStack_1b0._44_8_;
		uStack_90 = SStack_1b0._36_8_;
		auVar17._4_4_ = SStack_1b0.headCol;
		auVar17._0_4_ = SStack_1b0.wrist;
		func_0x05c33a00(auStack_f0,&SStack_1b0.trail,0x5c);
		if (v2 != 0) {
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar10 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[10].interfaceType;
			if (pIVar10 != null) {
				uVar13 = (uint)v2;
				uVar1 = uVar13 & 0x1f;
				lVar11 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[8].offset;
				if ((v2 & 0x1f) != 0) {
					uVar1 = 1;
				}
				if (lVar11 != 0) {
					iVar2 = *(int *)&pIVar10.namespaze;
					iVar3 = *(int *)(lVar11 + 0x18);
					if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar9 = SunsetCourt_BallSkins.get_Count();
					lVar11 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
					if (lVar11 != 0) {
						auVar14._8_8_ = v2;
						auVar14._0_8_ = v2;
						uVar4 = iVar2 - 1;
						auVar16._4_4_ = uVar13;
						auVar16._0_4_ = uVar13;
						auVar16._8_4_ = uVar13;
						auVar16._12_4_ = uVar13;
						auVar15[9] = 0xff;
						auVar15._0_9_ = _UNK_0110ec50;
						auVar15[10] = 0xff;
						auVar15[0xb] = 0xff;
						auVar15[0xc] = 0xff;
						auVar15[0xd] = 0xff;
						auVar15[0xe] = 0xff;
						auVar15[0xf] = 0xff;
						auVar15 = NEON_ushl(auVar14,auVar15,8);
						auVar17 = NEON_ushl(auVar16,_UNK_0110ca70,4);
						uVar8 = (uint)(v2 >> 0x20);
						uVar12 = uVar8 >> 0x17 & 0xf;
						SStack_1b0.ball = uVar8 >> 3 & 0x1f | uVar8 >> 0x16 & 0x60;
						uVar5 = *(int *)(lVar11 + 0x18) - 1;
						SStack_1b0.shoeAcc = uVar8 >> 0x12 & 0x1f;
						if (iVar9 <= SStack_1b0.ball) {
							SStack_1b0.ball = 0;
						}
						if ((int)uVar5 <= (int)uVar12) {
							uVar12 = uVar5;
						}
						if ((int)uVar4 <= SStack_1b0.shoeAcc) {
							SStack_1b0.shoeAcc = uVar4;
						}
						SStack_1b0._72_8_ = NEON_smin(CONCAT44((int)(v2 >> 0x1e),uVar13 >> 0x19) & 0x1f0000001f, CONCAT44(uVar4,uVar4),4);
						auVar6._4_4_ = uVar4;
						auVar6._0_4_ = iVar3 + -1;
						auVar6._8_4_ = uVar4;
						auVar6._12_4_ = uVar4;
						auVar7._5_3_ = 0;
						auVar7._0_5_ = CONCAT14(auVar17[4],(uint)(auVar17[0] & 0x1f)) & 0x1fffffffff;
						auVar7[8] = auVar17[8] & 0x1f;
						auVar7._9_3_ = 0;
						auVar7[0xc] = auVar17[0xc] & 0x1f;
						auVar7._13_3_ = 0;
						auVar17 = NEON_smin(auVar7,auVar6,4);
						SStack_1b0._84_8_ = NEON_smin(CONCAT44(auVar15._8_4_,auVar15._0_4_) & 0x1f0000001f,CONCAT44(uVar4,uVar4), 4);
						SStack_1b0.gender = uVar1;
						goto LAB_027a7d34;
					}
				}
			}
			ThrowNullReferenceException();
		}
		auVar17._8_4_ = SStack_1b0.faceCol;
		auVar17._12_4_ = SStack_1b0.wristCol;
		uVar12 = SStack_1b0.ballCol;
		LAB_027a7d34:
		__return_storage_ptr__.wrist = SStack_1b0.wrist;
		__return_storage_ptr__.pants = iStack_78;
		__return_storage_ptr__.shoes = iStack_74;
		__return_storage_ptr__.skin = iStack_80;
		__return_storage_ptr__.shirt = iStack_7c;
		__return_storage_ptr__.head = iStack_68;
		__return_storage_ptr__.face = iStack_64;
		__return_storage_ptr__.hair = iStack_70;
		__return_storage_ptr__.hairColor = iStack_6c;
		__return_storage_ptr__.pantsType = (undefined4)uStack_88;
		__return_storage_ptr__.shoeType = uStack_88._4_4_;
		__return_storage_ptr__.neck = (undefined4)uStack_90;
		__return_storage_ptr__.shirtType = uStack_90._4_4_;
		__return_storage_ptr__.gender = SStack_1b0.gender;
		__return_storage_ptr__.faceCol = (int)auVar17._8_8_;
		__return_storage_ptr__.wristCol = (int)((ulong)auVar17._8_8_ >> 0x20);
		__return_storage_ptr__.wristR = (int)auVar17._0_8_;
		__return_storage_ptr__.headCol = (int)((ulong)auVar17._0_8_ >> 0x20);
		__return_storage_ptr__.wristColR = SStack_1b0.wristColR;
		__return_storage_ptr__.neckCol = SStack_1b0.neckCol;
		__return_storage_ptr__.ball = SStack_1b0.ball;
		__return_storage_ptr__.shirtAcc = SStack_1b0.shirtAcc;
		__return_storage_ptr__.pantsAcc = SStack_1b0.pantsAcc;
		__return_storage_ptr__.shoeAcc = SStack_1b0.shoeAcc;
		func_0x05c33a00(&__return_storage_ptr__.trail,auStack_f0,0x5c);
		__return_storage_ptr__.ballCol = uVar12;
		return;
	}

	public Color get_SkinColor()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		long lVar4;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		lVar4 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets.offset;
		if (lVar4 != 0) {
			uVar2 = this.skin;
			uVar3 = *(uint *)(lVar4 + 0x18) - 1;
			uVar1 = uVar2;
			if ((int)uVar3 <= (int)uVar2) {
				uVar1 = uVar3;
			}
			uVar3 = 0;
			if (-1 < (int)uVar2) {
				uVar3 = uVar1;
			}
			if (uVar3 < *(uint *)(lVar4 + 0x18)) {
				return *(lVar4 + (long)(int)uVar3 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public Color get_ShirtColor()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar4;

		uVar2 = this.shirt;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_AvatarStyle_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		lVar4 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
		if (lVar4 != 0) {
			uVar3 = *(uint *)(lVar4 + 0x18) - 1;
			uVar1 = uVar2;
			if ((int)uVar3 <= (int)uVar2) {
				uVar1 = uVar3;
			}
			uVar3 = 0;
			if (-1 < (int)uVar2) {
				uVar3 = uVar1;
			}
			if (uVar3 < *(uint *)(lVar4 + 0x18)) {
				return *(lVar4 + (long)(int)uVar3 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public Color get_PantsColor()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar4;

		uVar2 = this.pants;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_AvatarStyle_TypeInfo,method);
			method = extraout_x1_01;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		lVar4 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
		if (lVar4 != 0) {
			uVar3 = *(uint *)(lVar4 + 0x18) - 1;
			uVar1 = uVar2;
			if ((int)uVar3 <= (int)uVar2) {
				uVar1 = uVar3;
			}
			uVar3 = 0;
			if (-1 < (int)uVar2) {
				uVar3 = uVar1;
			}
			if (uVar3 < *(uint *)(lVar4 + 0x18)) {
				return *(lVar4 + (long)(int)uVar3 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public Color get_ShoesColor()
	{
		uint uVar1;
		int shoes;
		uint uVar2;
		bool bVar3;
		uint uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		long lVar5;

		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		bVar3 = SunsetCourt_AvatarStyle.get_Barefoot(this,method);
		if (!bVar3) {
			shoes = this.shoes;
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar4 = SunsetCourt_PlayerProfile.ShoeCloth(shoes);
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar5 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
			uVar2 = *(uint *)(lVar5 + 0x18) - 1;
			uVar1 = uVar4;
			if ((int)uVar2 <= (int)uVar4) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < (int)uVar4) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)(lVar5 + 0x18)) {
				return *(lVar5 + (long)(int)uVar2 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar5 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets.offset;
		uVar1 = this.skin;
		uVar2 = *(uint *)(lVar5 + 0x18) - 1;
		uVar4 = uVar1;
		if ((int)uVar2 <= (int)uVar1) {
			uVar4 = uVar2;
		}
		uVar2 = 0;
		if (-1 < (int)uVar1) {
			uVar2 = uVar4;
		}
		if (uVar2 < *(uint *)(lVar5 + 0x18)) {
			return *(lVar5 + (long)(int)uVar2 * 0x10 + 0x20);
		}
		ThrowIndexOutOfRangeException();
	}

	public bool get_Barefoot()
	{
		int shoes;
		bool bVar1;
		MethodInfo *extraout_x1;

		shoes = this.shoes;
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		bVar1 = SunsetCourt_PlayerProfile.IsBarefoot(shoes);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = this.shoeType == 6;
		}
		return bVar1;
	}

	public Color get_HairColor()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		long lVar4;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		lVar4 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[6].offset;
		if (lVar4 != 0) {
			uVar2 = this.hairColor;
			uVar3 = *(uint *)(lVar4 + 0x18) - 1;
			uVar1 = uVar2;
			if ((int)uVar3 <= (int)uVar2) {
				uVar1 = uVar3;
			}
			uVar3 = 0;
			if (-1 < (int)uVar2) {
				uVar3 = uVar1;
			}
			if (uVar3 < *(uint *)(lVar4 + 0x18)) {
				return *(lVar4 + (long)(int)uVar3 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private static Color Cloth(int i)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		long lVar3;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		lVar3 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
		if (lVar3 != 0) {
			uVar2 = *(uint *)(lVar3 + 0x18) - 1;
			uVar1 = i;
			if ((int)uVar2 <= i) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < i) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)(lVar3 + 0x18)) {
				return *(lVar3 + (long)(int)uVar2 * 0x10 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static int HairFallback(int h)
	{
		uint uVar1;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar2;

		uVar1 = h - 0x20;
		if (0x1f < h) {
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_AvatarStyle_TypeInfo,method);
			}
			pIVar2 = SunsetCourt_AvatarStyle_TypeInfo.interfaceOffsets.interfaceType;
			if ((int)uVar1 < (int)*(uint *)&pIVar2.namespaze) {
				h = *(int *)((long)&(pIVar2.byval_arg).data + (ulong)uVar1 * 4);
			}
		}
		return h;
	}

	public ulong Pack()
	{
		int iVar1;
		ulong uVar2;
		int h;
		long lVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		uint uVar4;
		ulong uVar5;
		ulong uVar6;
		ulong uVar7;
		uint *puVar8;
		undefined1 auVar9 [16];

		iVar1 = this.hair;
		auVar9 = func_0x02614ff8(int___TypeInfo,10);
		method_00 = auVar9._8_8_;
		lVar3 = auVar9._0_8_;
		uVar4 = (uint)*(ulong *)(lVar3 + 0x18);
		if ((((uVar4 != 0) && (*(int *)(lVar3 + 0x20) = this.skin, uVar4 != 1)) && (*(int *)(lVar3 + 0x24) = this.shirt, 2 < uVar4)) && (*(int *)(lVar3 + 0x28) = this.pants, uVar4 != 3)) {
			*(int *)(lVar3 + 0x2c) = this.shoes;
			h = this.hair;
			if (h < 0x20) {
				uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
			}
			else {
				if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1;
				}
				h = SunsetCourt_AvatarStyle.HairFallback(h,method_00);
				uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
			}
			uVar4 = (uint)uVar6;
			if ((((4 < uVar4) && (*(int *)(lVar3 + 0x30) = h, uVar4 != 5)) && ((*(int *)(lVar3 + 0x34) = this.hairColor, 6 < uVar4 && ((*(int *)(lVar3 + 0x38) = this.head, uVar4 != 7 && (*(int *)(lVar3 + 0x3c) = this.face, 8 < uVar4)))))) && (*(int *)(lVar3 + 0x40) = this.wrist, uVar4 != 9)) {
				*(int *)(lVar3 + 0x44) = this.neck;
				if ((int)uVar4 < 1) {
					uVar5 = 0;
				}
				else {
					uVar7 = 0;
					uVar5 = 0;
					puVar8 = (uint *)(lVar3 + 0x20);
					do {
						uVar2 = uVar7 & 0x3f;
						uVar7 = uVar7 + 5;
						uVar5 = ((ulong)*puVar8 & 0x1f) << uVar2 | uVar5;
						puVar8 = puVar8 + 1;
					} while (uVar6 * 5 != uVar7);
				}
				uVar6._0_4_ = this.pantsType;
				uVar6._4_4_ = this.shoeType;
				auVar9._0_8_ = uVar6 & 7;
				auVar9._8_8_ = (uVar6 & 0x700000007) >> 0x20;
				auVar9 = NEON_ushl(auVar9,_UNK_0110b310,8);
				uVar4 = 0;
				if (iVar1 - 0x20U < 0xf) {
					uVar4 = iVar1 + 1;
				}
				return uVar5 | auVar9._0_8_ | (ulong)(this.shirtType & 7) << 0x32 | auVar9._8_8_ | (ulong)uVar4 << 0x3b | 0x8000000000000000;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static AvatarStyle Unpack(ulong v)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		SunsetCourt_AvatarStyle_c *pSVar6;
		uint uVar7;
		uint uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		long lVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		uint uVar11;
		long lVar12;
		uint uVar13;
		uint uVar14;
		uint uVar15;
		uint uVar16;
		uint uVar17;
		undefined8 uVar18;
		int iVar19;
		undefined8 uVar20;
		ulong uVar21;
		undefined1 auStack_d0 [144];

		uVar14 = (uint)(v >> 0x20);
		uVar17 = uVar14 >> 0x1b & 0xf;
		uVar15 = (uint)v;
		if (uVar17 == 0) {
		LAB_027a80fc:
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_AvatarStyle_TypeInfo,method);
			}
			uVar16 = uVar15 >> 0x14 & 0x1f;
			func_0x05c33a50(auStack_d0,0,0x8c);
			pSVar6 = SunsetCourt_PlayerProfile_TypeInfo;
			if (uVar17 == 0) goto LAB_027a8128;
		}
		else {
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
				method = extraout_x1_00;
			}
			lVar9 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[5].offset;
			if (lVar9 == 0) goto LAB_027a82d4;
			uVar16 = uVar17 + 0x1f;
			if (*(int *)(lVar9 + 0x18) <= (int)uVar16) goto LAB_027a80fc;
			func_0x05c33a50(auStack_d0,0,0x8c);
			pSVar6 = SunsetCourt_AvatarStyle_TypeInfo;
		LAB_027a8128:
			if (*(int *)&pSVar6.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		lVar9 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets.offset;
		if ((lVar9 != 0) && (lVar12 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset, lVar12 != 0)) {
			uVar18 = *(undefined8 *)(lVar9 + 0x18);
			uVar20 = *(undefined8 *)(lVar12 + 0x18);
			iVar5 = SunsetCourt_PlayerProfile.get_ShoeCount();
			pIVar10 = SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets;
			if ((((*(long *)&pIVar10[5].offset != 0) && ((((*(long *)&pIVar10[6].offset != 0 && (*(long *)&pIVar10[7].offset != 0)) && (pIVar10[8].interfaceType != null)) && ((*(long *)&pIVar10[8].offset != 0 && (pIVar10[9].interfaceType != null)))))) && (*(long *)&pIVar10[2].offset != 0)) && ((pIVar10[3].interfaceType != 0x0 && (lVar9 = *(long *)&pIVar10[3].offset, lVar9 != 0)))) {
				uVar17 = uVar14 >> 0x15 & 7;
				uVar7 = uVar14 >> 0x12 & 7;
				uVar13 = *(int *)&(pIVar10[3].interfaceType).namespaze - 1;
				if ((int)uVar13 <= (int)uVar17) {
					uVar17 = uVar13;
				}
				uVar13 = uVar14 >> 0xd & 0x1f;
				if ((int)*(undefined8 *)(*(long *)&pIVar10[2].offset + 0x18) <= (int)uVar7) {
					uVar7 = 0;
				}
				uVar8 = uVar14 >> 8 & 0x1f;
				uVar1 = (int)*(undefined8 *)(*(long *)&pIVar10[8].offset + 0x18) - 1;
				uVar21 = NEON_ushl(CONCAT44(uVar15,uVar15),0xfffffff6fffffffb,4);
				if ((int)(pIVar10[9].interfaceType).namespaze <= (int)uVar13) {
					uVar13 = 0;
				}
				uVar14 = uVar14 >> 3 & 0x1f;
				if ((int)uVar1 <= (int)uVar8) {
					uVar8 = uVar1;
				}
				uVar1 = (uint)(v >> 0x1e) & 0x1f;
				iVar19 = (int)uVar20;
				uVar3 = uVar15 >> 0x19 & 0x1f;
				uVar21 = uVar21 & 0x1f0000001f;
				if ((int)(pIVar10[8].interfaceType).namespaze <= (int)uVar14) {
					uVar14 = 0;
				}
				uVar11 = (int)*(undefined8 *)(*(long *)&pIVar10[6].offset + 0x18) - 1;
				if ((int)*(undefined8 *)(*(long *)&pIVar10[7].offset + 0x18) <= (int)uVar1) {
					uVar1 = 0;
				}
				uVar2 = (int)*(undefined8 *)(*(long *)&pIVar10[5].offset + 0x18) - 1;
				uVar4 = uVar15 >> 0xf & 0x1f;
				if ((int)uVar11 <= (int)uVar3) {
					uVar3 = uVar11;
				}
				if ((int)uVar2 <= (int)uVar16) {
					uVar16 = uVar2;
				}
				if (iVar5 <= (int)uVar4) {
					uVar4 = 0;
				}
				uVar2 = (int)uVar18 - 1;
				uVar21 = uVar21 ^ (uVar21 ^ 0x100000000) & ~CONCAT44(-(uint)((int)(uVar21 >> 0x20) < iVar19), -(uint)((int)uVar21 < iVar19));
				__return_storage_ptr__.shoes = uVar4;
				__return_storage_ptr__.hair = uVar16;
				uVar11 = (byte)(v >> 0x38) & 7;
				uVar16 = uVar15 & 0x1f;
				if ((int)uVar2 <= (int)(uVar15 & 0x1f)) {
					uVar16 = uVar2;
				}
				if (*(int *)(lVar9 + 0x18) <= (int)uVar11) {
					uVar11 = 0;
				}
				__return_storage_ptr__.skin = uVar16;
				__return_storage_ptr__.shirt = (int)uVar21;
				__return_storage_ptr__.pants = (int)(uVar21 >> 0x20);
				__return_storage_ptr__.hairColor = uVar3;
				__return_storage_ptr__.head = uVar1;
				__return_storage_ptr__.face = uVar14;
				__return_storage_ptr__.wrist = uVar8;
				__return_storage_ptr__.neck = uVar13;
				__return_storage_ptr__.shirtType = uVar7;
				__return_storage_ptr__.pantsType = uVar17;
				__return_storage_ptr__.shoeType = uVar11;
				func_0x05c33a00(&__return_storage_ptr__.gender,auStack_d0,0x8c);
				return;
			}
		}
		LAB_027a82d4:
		ThrowNullReferenceException();
	}

	public float TagClearance()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		float fVar4;
		float fVar5;

		if (this.shirtType == 10) {
			fVar4 = 0.05;
		}
		else {
			iVar1 = this.head;
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
			}
			bVar3 = SunsetCourt_PlayerProfile.CoversHair(iVar1);
			if (bVar3) {
				iVar1 = this.head;
				if (iVar1 == 5) {
					fVar4 = 0.09;
				}
				else if (iVar1 == 0x10) {
					fVar4 = 0.11;
				}
				else if (iVar1 == 0x17) {
					fVar4 = 0.21;
				}
				else {
					fVar4 = *(float *)(&UNK_01107a48 /* constant table: float[] {0.07, 0.11, 0.2443461, 0} or int[] {1032805417, 1038174126, 1048196573, 0} */ + (ulong)(iVar1 == 9) * 4);
				}
			}
			else {
				fVar4 = 0.0;
				uVar2 = this.hair - 1;
				if (uVar2 < 0x2d) {
					fVar4 = *(float *)(&UNK_011b3098 /* constant table: float[] {0.2, 0, 0.13, 0.09} or int[] {1045220557, 0, 1040522936, 1035489772} */ + (ulong)uVar2 * 4);
				}
				iVar1 = this.head;
				if (iVar1 < 0x13) {
					if (iVar1 < 0xd) {
						if (iVar1 == 6) {
							fVar5 = 0.05;
						}
						else if (iVar1 == 10) {
							fVar5 = 0.09;
						}
						else {
							if (iVar1 != 0xc) {
								return fVar4;
							}
							fVar5 = 0.06;
						}
					}
					else if (iVar1 == 0xd) {
						fVar5 = 0.03;
					}
					else if (iVar1 == 0xe) {
						fVar5 = 0.08;
					}
					else {
						if (iVar1 != 0x10) {
							return fVar4;
						}
						fVar5 = 0.1;
					}
				}
				else {
					if (0x15 < iVar1) {
						if (1 < iVar1 - 0x16U) {
							return fVar4;
						}
						return 0.2;
					}
					if (iVar1 == 0x13) {
						fVar5 = 0.19;
					}
					else if (iVar1 == 0x14) {
						fVar5 = 0.07;
					}
					else {
						if (iVar1 != 0x15) {
							return fVar4;
						}
						fVar5 = 0.12;
					}
				}
				if (fVar4 <= fVar5) {
					fVar4 = fVar5;
				}
			}
		}
		return fVar4;
	}

	public bool Equals(AvatarStyle o)
	{
		ulonglong uVar1;
		ulonglong uVar2;
		SunsetCourt_AvatarStyle_o *extraout_x1;
		SunsetCourt_AvatarStyle_o *extraout_x1_00;
		SunsetCourt_AvatarStyle_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;

		method_00 = o;
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		uVar1 = SunsetCourt_AvatarStyle.Pack(this,method_00);
		uVar2 = SunsetCourt_AvatarStyle.Pack(o,method_01);
		if (uVar1 == uVar2) {
			uVar1 = SunsetCourt_AvatarStyle.Pack2(this,method_02);
			uVar2 = SunsetCourt_AvatarStyle.Pack2(o,method_03);
			if (uVar1 == uVar2) {
				uVar1 = SunsetCourt_AvatarStyle.Pack3(this,method_04);
				uVar2 = SunsetCourt_AvatarStyle.Pack3(o,method_05);
				if (uVar1 == uVar2) {
					uVar1 = SunsetCourt_AvatarStyle.Pack4(this,method_06);
					uVar2 = SunsetCourt_AvatarStyle.Pack4(o,method_07);
					if (uVar1 == uVar2) {
						uVar1 = SunsetCourt_AvatarStyle.Pack5(this,method_08);
						uVar2 = SunsetCourt_AvatarStyle.Pack5(o,method_09);
						return uVar1 == uVar2;
					}
				}
			}
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		SunsetCourt_AvatarStyle_c *pSVar1;
		bool bVar2;
		MethodInfo *method_00;
		SunsetCourt_AvatarStyle_o SStack_e0;

		pSVar1 = SunsetCourt_AvatarStyle_TypeInfo;
		if ((obj != null) && (obj.klass == SunsetCourt_AvatarStyle_TypeInfo)) {
			method_00 = 0xc0;
			func_0x05c33a00(&SStack_e0,obj + 1);
			if (*(int *)&pSVar1.field_0xdc == 0) {
				func_0x02615088(pSVar1);
			}
			bVar2 = SunsetCourt_AvatarStyle.Equals(this,&SStack_e0,method_00);
			return bVar2;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int iVar1;
		ulonglong uVar2;
		ulonglong uVar3;
		ulonglong uVar4;
		ulonglong uVar5;
		ulonglong uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		ulong uStack_38;

		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		uVar2 = SunsetCourt_AvatarStyle.Pack(this,method);
		uVar3 = SunsetCourt_AvatarStyle.Pack2(this,method_00);
		uVar4 = SunsetCourt_AvatarStyle.Pack3(this,method_01);
		uVar5 = SunsetCourt_AvatarStyle.Pack4(this,method_02);
		uVar6 = SunsetCourt_AvatarStyle.Pack5(this,method_03);
		uStack_38 = uVar3 * 0x1f ^ uVar2 ^ uVar4 * 0x83 ^ uVar5 * 0x407 ^ uVar6 * 0x283d;
		iVar1 = System_UInt64.GetHashCode((ulonglong)&uStack_38);
		return iVar1;
	}

	private static void .cctor()
	{
		Il2CppClass *pIVar1;
		undefined8 uVar2;

		pIVar1 = func_0x02614ff8(int___TypeInfo,0x12);
		if (pIVar1 == null) {
			uVar2 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if ((long)pIVar1.namespaze * (ulong)*(uint *)(pIVar1.image + 0xfc) < 0x49) {
				func_0x05c33a00(&pIVar1.byval_arg,_DAT_06081a88);
				SunsetCourt_AvatarStyle_TypeInfo.interfaceOffsets.interfaceType = pIVar1;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)SunsetCourt_AvatarStyle_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_AvatarStyle_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar2 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar2,0);
	}

	[CompilerGenerated]
	internal static int <Unpack>g__T|49_0(int i, ref AvatarStyle.<>c__DisplayClass49_0 )
	{
		return (uint)(*param_2 >> (param_1 * 6 + 0xcU & 0x3e)) & 0x3f;
	}

	[CompilerGenerated]
	internal static int <Unpack>g__F|61_0(int at, int bits, ref AvatarStyle.<>c__DisplayClass61_0 )
	{
		return (uint)(*param_3 >> (param_1 & 0x3f)) & ((uint)(-1L << (param_2 & 0x3f)) ^ 0xffffffff);
	}

	[CompilerGenerated]
	internal static int <Unpack>g__F|64_0(int at, int bits, ref AvatarStyle.<>c__DisplayClass64_0 )
	{
		return (uint)(*param_3 >> (param_1 & 0x3f)) & ((uint)(-1L << (param_2 & 0x3f)) ^ 0xffffffff);
	}

	[CompilerGenerated]
	internal static int <Unpack>g__F|72_0(int i, ref AvatarStyle.<>c__DisplayClass72_0 )
	{
		return (uint)(*param_2 >> ((ulong)(uint)(param_1 * 5) & 0x3f)) & 0x1f;
	}

	[CompilerGenerated]
	internal static int <Unpack>g__F|91_0(int i, ref AvatarStyle.<>c__DisplayClass91_0 )
	{
		return (uint)(*param_2 >> ((ulong)(uint)(param_1 * 5) & 0x3f)) & 0x1f;
	}

	[CompilerGenerated]
	internal static int <Unpack>g__C|91_1(int at, ref AvatarStyle.<>c__DisplayClass91_0 )
	{
		return (uint)(*param_2 >> (param_1 & 0x3f)) & 7;
	}
}

