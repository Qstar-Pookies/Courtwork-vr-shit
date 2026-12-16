// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum BoardTheme.Crest // TypeDefIndex: 1981
{
	// Fields
	public int value__; // 0x0
	public const BoardTheme.Crest None = 0;
	public const BoardTheme.Crest Rivets = 1;
	public const BoardTheme.Crest Pagoda = 2;
	public const BoardTheme.Crest Lights = 3;
	public const BoardTheme.Crest Thatch = 4;
	public const BoardTheme.Crest Sun = 5;
	public const BoardTheme.Crest Cabin = 6;
	public const BoardTheme.Crest Gable = 7;
	public const BoardTheme.Crest Trident = 8;
	public const BoardTheme.Crest Leaves = 9;
	public const BoardTheme.Crest Pyramid = 10;
	public const BoardTheme.Crest Crystals = 11;
	public const BoardTheme.Crest Crenels = 12;
	public const BoardTheme.Crest WoodSign = 13;
}

// Namespace: SunsetCourt
public class BoardTheme // TypeDefIndex: 1982
{
	// Fields
	public string title; // 0x10
	public Color frame; // 0x18
	public Color accent; // 0x28
	public Color header; // 0x38
	public Color plate; // 0x48
	public BoardTheme.Crest crest; // 0x58
	public Color crestA; // 0x5C
	public Color crestB; // 0x6C
	public static readonly BoardTheme Default; // 0x0

	// Properties
	public static BoardTheme Current { get; }

	// Methods

	private static BoardTheme T(string title, Color frame, Color accent, Color header, BoardTheme.Crest crest, Color a, Color b, Nullable<Color> plate)
	{
		SunsetCourt_BoardTheme_o *this;
		undefined8 uVar1;
		undefined8 uVar2;

		this = func_0x02615454(SunsetCourt_BoardTheme_TypeInfo);
		System_Object.ctor(this);
		if (this != null) {
			this.title = title;
			func_0x02614f88(&this.title,title);
			(this.header).r = header.r;
			(this.header).g = header.g;
			(this.header).b = header.b;
			(this.header).a = header.a;
			this.crest = crest;
			(this.frame).r = frame.r;
			(this.frame).g = frame.g;
			(this.crestA).b = a.b;
			(this.crestA).a = a.a;
			(this.crestB).b = b.b;
			(this.crestB).a = b.a;
			(this.frame).b = frame.b;
			(this.frame).a = frame.a;
			(this.accent).r = accent.r;
			(this.accent).g = accent.g;
			(this.accent).b = accent.b;
			(this.accent).a = accent.a;
			(this.crestA).r = a.r;
			(this.crestA).g = a.g;
			(this.crestB).r = b.r;
			(this.crestB).g = b.g;
			if (plate.hasValue == false) {
				uVar2 = 0x3f8000003f70a3d7;
				uVar1 = 0x3f6b851f3f6b851f;
			}
			else {
				uVar2._0_4_ = (plate.value).b;
				uVar2._4_4_ = (plate.value).a;
				uVar1._0_4_ = (plate.value).r;
				uVar1._4_4_ = (plate.value).g;
			}
			(this.plate).b = (float)(int)uVar2;
			(this.plate).a = (float)(int)((ulong)uVar2 >> 0x20);
			(this.plate).r = (float)(int)uVar1;
			(this.plate).g = (float)(int)((ulong)uVar1 >> 0x20);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static Color H(int rgb)
	{
		ulong uVar1;
		undefined8 uVar2;
		UnityEngine_Color_o UVar3;

		uVar1 = NEON_ushl(CONCAT44(rgb,rgb),0xfffffff8fffffff0,4);
		uVar2 = NEON_scvtf(uVar1 & 0xff000000ff,4);
		UVar3.r = (float)uVar2 / 255.0;
		UVar3.b = (float)(rgb & 0xff) / 255.0;
		UVar3.g = (float)((ulong)uVar2 >> 0x20) / 255.0;
		UVar3.a = 1.0;
		return UVar3;
	}

	public static BoardTheme For(string scene)
	{
		UnityEngine_Color_o header;
		UnityEngine_Color_o a;
		UnityEngine_Color_o b;
		bool bVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		SunsetCourt_BoardTheme_o *pSVar4;
		int iVar5;
		MethodInfo *extraout_x1;
		System_Nullable_Color__o *plate;
		MethodInfo *method_00;
		ulong uVar6;
		ulong uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Color_o value_04;
		UnityEngine_Color_o value_05;
		UnityEngine_Color_o value_06;
		UnityEngine_Color_o value_07;
		UnityEngine_Color_o value_08;
		UnityEngine_Color_o value_09;
		UnityEngine_Color_o value_10;
		UnityEngine_Color_o value_11;
		UnityEngine_Color_o value_12;
		UnityEngine_Color_o value_13;
		UnityEngine_Color_o value_14;
		UnityEngine_Color_o value_15;
		UnityEngine_Color_o frame;
		UnityEngine_Color_o value_16;
		UnityEngine_Color_o value_17;
		UnityEngine_Color_o value_18;
		UnityEngine_Color_o value_19;
		UnityEngine_Color_o value_20;
		UnityEngine_Color_o value_21;
		UnityEngine_Color_o accent;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		System_Nullable_Color__o SStack_488;
		System_Nullable_Color__o SStack_470;
		System_Nullable_Color__o SStack_458;
		System_Nullable_Color__o SStack_440;
		System_Nullable_Color__o SStack_420;
		System_Nullable_Color__o SStack_400;
		System_Nullable_Color__o SStack_3e0;
		System_Nullable_Color__o SStack_3c8;
		System_Nullable_Color__o SStack_3b0;
		System_Nullable_Color__o SStack_398;
		System_Nullable_Color__o SStack_380;
		System_Nullable_Color__o SStack_368;
		System_Nullable_Color__o SStack_350;
		System_Nullable_Color__o SStack_330;
		System_Nullable_Color__o SStack_318;
		System_Nullable_Color__o SStack_300;
		System_Nullable_Color__o SStack_2e0;
		System_Nullable_Color__o SStack_2c0;
		System_Nullable_Color__o SStack_2a8;
		System_Nullable_Color__o SStack_290;
		System_Nullable_Color__o SStack_278;
		System_Nullable_Color__o SStack_260;
		System_Nullable_Color__o SStack_248;
		System_Nullable_Color__o SStack_230;
		System_Nullable_Color__o SStack_210;
		System_Nullable_Color__o SStack_1f0;
		System_Nullable_Color__o SStack_1d0;
		System_Nullable_Color__o SStack_1b0;
		System_Nullable_Color__o SStack_198;
		System_Nullable_Color__o SStack_180;
		System_Nullable_Color__o SStack_160;
		System_Nullable_Color__o SStack_140;
		System_Nullable_Color__o SStack_120;
		System_Nullable_Color__o SStack_100;
		System_Nullable_Color__o SStack_e0;
		System_Nullable_Color__o SStack_c0;
		System_Nullable_Color__o SStack_a8;
		System_Nullable_Color__o SStack_90;
		System_Nullable_Color__o SStack_78;
		System_Nullable_Color__o SStack_60;
		System_Nullable_Color__o SStack_48;

		pSVar3 = "";
		if (scene != null) {
			pSVar3 = scene;
		}
		if (pSVar3 == null) {
			ThrowNullReferenceException(0,method);
		}
		method_00 = 0x0;
		pSVar3 = System_String.Replace(pSVar3,"_Quest","");
		if (pSVar3 == null) goto LAB_029ea2e8;
		iVar5 = pSVar3._stringLength;
		if (6 < iVar5) {
			if (iVar5 < 9) {
				if (iVar5 == 7) {
					uVar2 = System_String.get_Chars(pSVar3,0);
					if (uVar2 < 0x4c) {
						if (uVar2 == 0x43) {
							bVar1 = System_String.op_Equality(pSVar3,"Crystal");
							if (bVar1) {
								if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								uVar16 = 0x3f68e8e93eb8b8b9;
								uVar17 = 0x3f8000003f800000;
								uVar14 = 0x3efafafb3f47c7c8;
								uVar15 = 0x3f8000003f800000;
								uVar8 = 0x3e38b8b9;
								uVar10 = 0x3e808081;
								uVar11 = 0x3f38b8b9;
								uVar9 = 0x3e20a0a1;
								uVar12 = 0x3ed8d8d9;
								SStack_198.value.g = 0.0;
								SStack_198.value.b = 0.0;
								uVar6 = 0x3d20a0a13da0a0a1;
								SStack_198.hasValue = false;
								SStack_198._1_3_ = 0;
								SStack_198.value.r = 0.0;
								uVar13 = 0x3f800000;
								SStack_198.value.a = 0.0;
								plate = &SStack_198;
								iVar5 = 0xb;
								uVar7 = 0x3f8000003e109091;
								pSVar3 = "CRYSTAL CAVERN";
								goto LAB_029e98f0;
							}
		LAB_029ea2e8:
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							return  SunsetCourt_BoardTheme_TypeInfo.interfaceOffsets.interfaceType;
						}
						if ((uVar2 != 0x4b) || (bVar1 = System_String.op_Equality(pSVar3,"Kings78"), !bVar1)) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						uVar11 = 0x3f76f6f7;
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value_01.b = 0.72156864;
						value_01.a = 1.0;
						value_01.r = 0.9647059;
						value_01.g = 0.90588236;
						System_Nullable<Color>.ctor(&SStack_a8,value_01,null);
						SStack_470.value.a = SStack_a8.value.a;
						uVar9 = 0x3e68e8e9;
						uVar10 = 0x3e109091;
						SStack_470.value.g = SStack_a8.value.g;
						SStack_470.value.b = SStack_a8.value.b;
						SStack_470.hasValue = SStack_a8.hasValue;
						SStack_470._1_3_ = SStack_a8._1_3_;
						SStack_470.value.r = SStack_a8.value.r;
						uVar12 = 0x3f22a2a3;
						uVar8 = 0x3eb4b4b5;
						plate = &SStack_470;
						pSVar3 = "KINGS COURT '78";
						uVar13 = uVar9;
		LAB_029e9dc8:
						uVar17 = 0x3f8000003e008081;
						uVar16 = 0x3e1090913e28a8a9;
						uVar15 = 0x3f8000003e808081;
						uVar14 = 0x3ec8c8c93f0a8a8b;
						uVar7 = 0x3f8000003d20a0a1;
						uVar6 = 0x3db0b0b13e109091;
						iVar5 = 0xd;
						goto LAB_029e98f0;
					}
					if (uVar2 != 0x4d) {
						if (uVar2 == 0x52) {
							bVar1 = System_String.op_Equality(pSVar3,"Rooftop");
							if (!bVar1) goto LAB_029ea2e8;
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							uVar7 = 0x3d40c0c1;
							plate = &SStack_78;
							SStack_78.value.g = 0.0;
							SStack_78.value.b = 0.0;
							SStack_78.hasValue = false;
							SStack_78._1_3_ = 0;
							SStack_78.value.r = 0.0;
							SStack_78.value.a = 0.0;
							uVar14 = 0x3e58d8d93e50d0d1;
							uVar15 = 0x3f8000003e6ceced;
							uVar8 = 0x3e189899;
							uVar9 = 0x3e20a0a1;
							uVar10 = 0x3e30b0b1;
							uVar12 = 0x3f48c8c9;
							uVar13 = 0x3df0f0f1;
							uVar6 = 0x3da8a8a9;
							pSVar3 = "SKYLINE CAGE";
						}
						else {
							if ((uVar2 != 0x53) || (bVar1 = System_String.op_Equality(pSVar3,"SkyDeck"), !bVar1)) goto LAB_029ea2e8;
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SStack_380.hasValue = false;
							SStack_380._1_3_ = 0;
							SStack_380.value.r = 0.0;
							SStack_380.value.g = 0.0;
							SStack_380.value.b = 0.0;
							SStack_380.value.a = 0.0;
							plate = &SStack_380;
							uVar14 = 0x3e58d8d93e50d0d1;
							uVar15 = 0x3f8000003e6ceced;
							uVar8 = 0x3e189899;
							uVar9 = 0x3e20a0a1;
							uVar10 = 0x3e30b0b1;
							uVar12 = 0x3f34b4b5;
							uVar13 = 0x3e58d8d9;
							pSVar3 = "SKY DECK";
		LAB_029e9fbc:
							uVar7 = 0x3e109091;
							uVar6 = 0x3d60e0e1;
						}
						uVar17 = 0x3f8000003f30b0b1;
						uVar16 = 0x3f72f2f33f800000;
						uVar6 = uVar6 | 0x3da0a0a100000000;
		LAB_029e9fc8:
						uVar11 = 0x3f800000;
						uVar7 = uVar7 | 0x3f80000000000000;
		LAB_029e9fcc:
						iVar5 = 3;
						goto LAB_029e98f0;
					}
					bVar1 = System_String.op_Equality(pSVar3,"Mission");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_12.b = 0.0627451;
					value_12.a = 1.0;
					value_12.r = 0.22745098;
					value_12.g = 0.14901961;
					System_Nullable<Color>.ctor(&SStack_a8,value_12,null);
					SStack_440.value.a = SStack_a8.value.a;
					SStack_440.value.g = SStack_a8.value.g;
					SStack_440.value.b = SStack_a8.value.b;
					SStack_440.hasValue = SStack_a8.hasValue;
					SStack_440._1_3_ = SStack_a8._1_3_;
					SStack_440.value.r = SStack_a8.value.r;
					plate = &SStack_440;
					uVar16 = 0x3f69e9ea3f74f4f5;
					uVar17 = 0x3f8000003f50d0d1;
					uVar8 = 0x3f5cdcdd;
					uVar14 = 0x3ea4a4a53f38b8b9;
					uVar15 = 0x3f8000003e38b8b9;
					uVar9 = 0x3f39b9ba;
					uVar10 = 0x3ef4f4f5;
					uVar11 = 0x3e38b8b9;
					uVar12 = 0x3ebcbcbd;
					uVar13 = 0x3f58d8d9;
					uVar7 = 0x3f8000003d008081;
					uVar6 = 0x3dd0d0d13e189899;
					pSVar3 = "MISSION HALL";
				}
				else {
					if (iVar5 != 8) goto LAB_029ea2e8;
					uVar2 = System_String.get_Chars(pSVar3,2);
					if (uVar2 < 0x6a) {
						if (uVar2 == 99) {
							bVar1 = System_String.op_Equality(pSVar3,"Backyard");
							if (bVar1) {
								if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								SStack_a8.value.g = 0.0;
								SStack_a8.value.b = 0.0;
								SStack_a8.hasValue = false;
								SStack_a8._1_3_ = 0;
								SStack_a8.value.r = 0.0;
								SStack_a8.value.a = 0.0;
								value_10.b = 0.2509804;
								value_10.a = 1.0;
								value_10.r = 0.13333334;
								value_10.g = 0.1882353;
								System_Nullable<Color>.ctor(&SStack_a8,value_10,null);
								SStack_120.value.a = SStack_a8.value.a;
								SStack_120.value.g = SStack_a8.value.g;
								SStack_120.value.b = SStack_a8.value.b;
								SStack_120.hasValue = SStack_a8.hasValue;
								SStack_120._1_3_ = SStack_a8._1_3_;
								SStack_120.value.r = SStack_a8.value.r;
								uVar9 = 0x3f72f2f3;
								uVar15 = 0x3f8000003ee0e0e1;
								uVar10 = 0x3f6eeeef;
								uVar11 = 0x3e989899;
								uVar16 = 0x3f8000003f800000;
								uVar17 = 0x3f8000003f800000;
								uVar14 = 0x3ecacacb3ebcbcbd;
								uVar13 = 0x3f800000;
								uVar12 = 0x3f40c0c1;
								plate = &SStack_120;
								iVar5 = 7;
								uVar6 = 0x3dd0d0d13d20a0a1;
								uVar7 = 0x3f8000003e189899;
								pSVar3 = "POOLSIDE ESTATE";
								uVar8 = uVar9;
								goto LAB_029e98f0;
							}
							goto LAB_029ea2e8;
						}
						if ((uVar2 != 0x69) || (bVar1 = System_String.op_Equality(pSVar3,"BrickRow"), !bVar1)) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_368.hasValue = false;
						SStack_368._1_3_ = 0;
						SStack_368.value.r = 0.0;
						SStack_368.value.g = 0.0;
						SStack_368.value.b = 0.0;
						SStack_368.value.a = 0.0;
						plate = &SStack_368;
						uVar14 = 0x3e68e8e93ef4f4f5;
						uVar15 = 0x3f8000003e30b0b1;
						uVar8 = 0x3e68e8e9;
						uVar9 = 0x3e109091;
						uVar10 = 0x3e008081;
						pSVar3 = "BRICK ROW";
						goto LAB_029e8248;
					}
					if (uVar2 == 0x6c) {
						bVar1 = System_String.op_Equality(pSVar3,"Atlantis");
						if (bVar1) {
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SStack_a8.value.g = 0.0;
							SStack_a8.value.b = 0.0;
							SStack_a8.hasValue = false;
							SStack_a8._1_3_ = 0;
							SStack_a8.value.r = 0.0;
							SStack_a8.value.a = 0.0;
							value_15.b = 0.72156864;
							value_15.a = 1.0;
							value_15.r = 0.9607843;
							value_15.g = 0.9019608;
							System_Nullable<Color>.ctor(&SStack_a8,value_15,null);
							uVar12 = 0x3f800000;
							SStack_140.value.a = SStack_a8.value.a;
							SStack_140.value.g = SStack_a8.value.g;
							SStack_140.value.b = SStack_a8.value.b;
							SStack_140.hasValue = SStack_a8.hasValue;
							SStack_140._1_3_ = SStack_a8._1_3_;
							SStack_140.value.r = SStack_a8.value.r;
							plate = &SStack_140;
							uVar16 = 0x3f8000003ec8c8c9;
							uVar17 = 0x3f8000003f70f0f1;
							uVar7 = 0x3f8000003e109091;
							iVar5 = 8;
							uVar14 = 0x3f34b4b53f58d8d9;
							uVar15 = 0x3f8000003ebcbcbd;
							uVar8 = 0x3edcdcdd;
							uVar9 = 0x3eb4b4b5;
							uVar10 = 0x3e848485;
							uVar11 = 0x3ec8c8c9;
							uVar13 = 0x3f70f0f1;
							uVar6 = 0x3e0080813cc0c0c1;
							pSVar3 = "SUNKEN PALACE";
							goto LAB_029e98f0;
						}
						goto LAB_029ea2e8;
					}
					if (uVar2 == 0x6f) {
						bVar1 = System_String.op_Equality(pSVar3,"HoopTest");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_488.hasValue = false;
						SStack_488._1_3_ = 0;
						SStack_488.value.r = 0.0;
						SStack_488.value.g = 0.0;
						SStack_488.value.b = 0.0;
						SStack_488.value.a = 0.0;
						plate = &SStack_488;
						uVar6 = 0x3d9898993d30b0b1;
						uVar7 = 0x3f8000003df0f0f1;
						uVar8 = 0x3df0f0f1;
						uVar9 = 0x3e109091;
						uVar10 = 0x3e38b8b9;
						uVar11 = 0x3e70f0f1;
						uVar12 = 0x3f58d8d9;
						uVar13 = 0x3ef0f0f1;
						pSVar3 = "BIG HOOPS";
						goto LAB_029e99a0;
					}
					if ((uVar2 != 0x76) || (bVar1 = System_String.op_Equality(pSVar3,"Pavilion"), !bVar1)) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_04.b = 0.85490197;
					value_04.a = 1.0;
					value_04.r = 0.92941177;
					value_04.g = 0.9019608;
					System_Nullable<Color>.ctor(&SStack_a8,value_04,null);
					SStack_1f0.value.a = SStack_a8.value.a;
					SStack_1f0.value.g = SStack_a8.value.g;
					SStack_1f0.value.b = SStack_a8.value.b;
					SStack_1f0.hasValue = SStack_a8.hasValue;
					SStack_1f0._1_3_ = SStack_a8._1_3_;
					SStack_1f0.value.r = SStack_a8.value.r;
					uVar16 = 0x3de0e0e13de0e0e1;
					uVar17 = 0x3f8000003df0f0f1;
					uVar9 = 0x3de0e0e1;
					uVar14 = 0x3e78f8f93f0a8a8b;
					uVar15 = 0x3f8000003df0f0f1;
					uVar11 = 0x3f52d2d3;
					uVar12 = 0x3ed2d2d3;
					uVar10 = 0x3df0f0f1;
					uVar13 = 0x3e38b8b9;
					uVar6 = 0x3d60e0e13dd0d0d1;
					plate = &SStack_1f0;
					uVar7 = 0x3f8000003d008081;
					pSVar3 = "GLASS RIDGE";
					uVar8 = uVar9;
				}
		LAB_029ea2e0:
				iVar5 = 7;
				goto LAB_029e98f0;
			}
			if (iVar5 == 10) {
				bVar1 = System_String.op_Equality(pSVar3,"Greenhouse");
				if (!bVar1) goto LAB_029ea2e8;
				if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_a8.value.g = 0.0;
				SStack_a8.value.b = 0.0;
				SStack_a8.hasValue = false;
				SStack_a8._1_3_ = 0;
				SStack_a8.value.r = 0.0;
				SStack_a8.value.a = 0.0;
				value_02.b = 0.9019608;
				value_02.a = 1.0;
				value_02.r = 0.9490196;
				value_02.g = 0.9411765;
				System_Nullable<Color>.ctor(&SStack_a8,value_02,null);
				SStack_300.value.a = SStack_a8.value.a;
				SStack_300.value.g = SStack_a8.value.g;
				SStack_300.value.b = SStack_a8.value.b;
				SStack_300.hasValue = SStack_a8.hasValue;
				SStack_300._1_3_ = SStack_a8._1_3_;
				SStack_300.value.r = SStack_a8.value.r;
				plate = &SStack_300;
				uVar12 = 0x3f0a8a8b;
				uVar13 = 0x3f30b0b1;
				pSVar3 = "GREENHOUSE";
			}
			else {
				if (iVar5 != 9) goto LAB_029ea2e8;
				uVar2 = System_String.get_Chars(pSVar3,2);
				if (uVar2 < 0x6b) {
					if (uVar2 < 0x65) {
						if (uVar2 != 0x62) {
							if ((uVar2 != 100) || (bVar1 = System_String.op_Equality(pSVar3,"CedarLake"), !bVar1)) goto LAB_029ea2e8;
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SStack_a8.value.g = 0.0;
							SStack_a8.value.b = 0.0;
							SStack_a8.hasValue = false;
							SStack_a8._1_3_ = 0;
							SStack_a8.value.r = 0.0;
							SStack_a8.value.a = 0.0;
							value_00.b = 0.8235294;
							value_00.a = 1.0;
							value_00.r = 0.9490196;
							value_00.g = 0.9019608;
							System_Nullable<Color>.ctor(&SStack_a8,value_00,null);
							SStack_420.value.a = SStack_a8.value.a;
							SStack_420.value.g = SStack_a8.value.g;
							SStack_420.value.b = SStack_a8.value.b;
							SStack_420.hasValue = SStack_a8.hasValue;
							SStack_420._1_3_ = SStack_a8._1_3_;
							SStack_420.value.r = SStack_a8.value.r;
							plate = &SStack_420;
							pSVar3 = "CEDAR LAKE";
							goto LAB_029e9e88;
						}
						bVar1 = System_String.op_Equality(pSVar3,"LobbyHall");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_248.value.g = 0.0;
						SStack_248.value.b = 0.0;
						SStack_248.hasValue = false;
						SStack_248._1_3_ = 0;
						SStack_248.value.r = 0.0;
						SStack_248.value.a = 0.0;
						uVar11 = 0x3f800000;
						plate = &SStack_248;
						uVar6 = 0x3d9898993db0b0b1;
						uVar7 = 0x3f8000003d70f0f1;
						uVar9 = 0x3de0e0e1;
						uVar10 = 0x3df0f0f1;
						uVar12 = 0x3ee0e0e1;
						uVar13 = 0x3e109091;
						pSVar3 = "THE LOBBY HALL";
						uVar8 = uVar9;
						goto LAB_029e99a0;
					}
					if (uVar2 == 0x65) {
						bVar1 = System_String.op_Equality(pSVar3,"Treehouse");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value_17.b = 0.8235294;
						value_17.a = 1.0;
						value_17.r = 0.9490196;
						value_17.g = 0.9019608;
						System_Nullable<Color>.ctor(&SStack_a8,value_17,null);
						SStack_2c0.value.a = SStack_a8.value.a;
						SStack_2c0.value.g = SStack_a8.value.g;
						SStack_2c0.value.b = SStack_a8.value.b;
						SStack_2c0.hasValue = SStack_a8.hasValue;
						SStack_2c0._1_3_ = SStack_a8._1_3_;
						SStack_2c0.value.r = SStack_a8.value.r;
						plate = &SStack_2c0;
						uVar11 = 0x3f0c8c8d;
						uVar12 = 0x3f60e0e1;
						uVar13 = 0x3eb4b4b5;
						pSVar3 = "TREEHOUSE";
						goto LAB_029e9ee0;
					}
					if ((uVar2 != 0x68) || (bVar1 = System_String.op_Equality(pSVar3,"SchoolGym"), !bVar1)) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_09.b = 0.84705883;
					value_09.a = 1.0;
					value_09.r = 0.9490196;
					value_09.g = 0.91764706;
					System_Nullable<Color>.ctor(&SStack_a8,value_09,null);
					SStack_260.value.a = SStack_a8.value.a;
					SStack_260.value.g = SStack_a8.value.g;
					SStack_260.value.b = SStack_a8.value.b;
					SStack_260.hasValue = SStack_a8.hasValue;
					SStack_260._1_3_ = SStack_a8._1_3_;
					SStack_260.value.r = SStack_a8.value.r;
					plate = &SStack_260;
					pSVar3 = "OLD SCHOOL GYM";
					goto LAB_029e9588;
				}
				if (0x6d < uVar2) {
					if (uVar2 == 0x6e) {
						bVar1 = System_String.op_Equality(pSVar3,"Penthouse");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_278.value.g = 0.0;
						SStack_278.value.b = 0.0;
						SStack_278.hasValue = false;
						SStack_278._1_3_ = 0;
						SStack_278.value.r = 0.0;
						SStack_278.value.a = 0.0;
						plate = &SStack_278;
						uVar16 = 0x3f66e6e73f800000;
						uVar17 = 0x3f8000003f30b0b1;
						uVar7 = 0x3f8000003d20a0a1;
						uVar14 = 0x3e28a8a93e28a8a9;
						uVar15 = 0x3f8000003e38b8b9;
						uVar9 = 0x3da0a0a1;
						uVar10 = 0x3db0b0b1;
						uVar11 = 0x3f60e0e1;
						uVar12 = 0x3f34b4b5;
						uVar13 = 0x3ed4d4d5;
						uVar6 = 0x3d8080813da0a0a1;
						pSVar3 = "SKY PENTHOUSE";
						uVar8 = uVar9;
						goto LAB_029e9fcc;
					}
					if ((uVar2 != 0x72) || (bVar1 = System_String.op_Equality(pSVar3,"Warehouse"), !bVar1)) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					uVar7 = 0x3f8000003d70f0f1;
					plate = &SStack_48;
					SStack_48.value.g = 0.0;
					SStack_48.value.b = 0.0;
					uVar16 = 0x3ee0e0e13f800000;
					uVar17 = 0x3f8000003e109091;
					SStack_48.hasValue = false;
					SStack_48._1_3_ = 0;
					SStack_48.value.r = 0.0;
					SStack_48.value.a = 0.0;
					uVar14 = 0x3edededf3edcdcdd;
					uVar15 = 0x3f8000003ee6e6e7;
					uVar8 = 0x3e28a8a9;
					uVar9 = 0x3e2cacad;
					uVar10 = 0x3e38b8b9;
					uVar12 = 0x3ee0e0e1;
					uVar13 = 0x3e109091;
					uVar6 = 0x3d9898993db0b0b1;
					pSVar3 = "BRICKYARD GYM";
					goto LAB_029e98e4;
				}
				if (uVar2 == 0x6b) {
					bVar1 = System_String.op_Equality(pSVar3,"Lakeshore");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_16.b = 0.2509804;
					value_16.a = 1.0;
					value_16.r = 0.13333334;
					value_16.g = 0.1882353;
					System_Nullable<Color>.ctor(&SStack_a8,value_16,null);
					SStack_400.value.a = SStack_a8.value.a;
					SStack_400.value.g = SStack_a8.value.g;
					SStack_400.value.b = SStack_a8.value.b;
					SStack_400.hasValue = SStack_a8.hasValue;
					SStack_400._1_3_ = SStack_a8._1_3_;
					SStack_400.value.r = SStack_a8.value.r;
					plate = &SStack_400;
					uVar16 = 0x3ed6d6d73e38b8b9;
					uVar17 = 0x3f8000003f58d8d9;
					uVar11 = 0x3e38b8b9;
					uVar12 = 0x3ed6d6d7;
					uVar13 = 0x3f58d8d9;
					uVar7 = 0x3f8000003e189899;
					uVar6 = 0x3db0b0b13d20a0a1;
					pSVar3 = "LAKESHORE";
					goto LAB_029e9ac0;
				}
				if ((uVar2 != 0x6c) || (bVar1 = System_String.op_Equality(pSVar3,"Hillcrest"), !bVar1)) goto LAB_029ea2e8;
				if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_a8.value.g = 0.0;
				SStack_a8.value.b = 0.0;
				SStack_a8.hasValue = false;
				SStack_a8._1_3_ = 0;
				SStack_a8.value.r = 0.0;
				SStack_a8.value.a = 0.0;
				value_05.b = 0.9019608;
				value_05.a = 1.0;
				value_05.r = 0.9490196;
				value_05.g = 0.9411765;
				System_Nullable<Color>.ctor(&SStack_a8,value_05,null);
				SStack_3e0.value.g = SStack_a8.value.g;
				SStack_3e0.value.b = SStack_a8.value.b;
				SStack_3e0.hasValue = SStack_a8.hasValue;
				SStack_3e0._1_3_ = SStack_a8._1_3_;
				SStack_3e0.value.r = SStack_a8.value.r;
				SStack_3e0.value.a = SStack_a8.value.a;
				plate = &SStack_3e0;
				uVar12 = 0x3f42c2c3;
				uVar13 = 0x3e4ccccd;
				pSVar3 = "HILLCREST PARK";
			}
			uVar8 = 0x3e38b8b9;
			uVar10 = 0x3e58d8d9;
			uVar9 = 0x3eb4b4b5;
			uVar7 = 0x3d808081;
			uVar11 = 0x3f800000;
			uVar6 = 0x3d20a0a1;
		LAB_029e8378:
			uVar17 = 0x3f8000003e50d0d1;
			uVar16 = 0x3ef4f4f53e30b0b1;
			uVar15 = 0x3f8000003e909091;
			uVar14 = 0x3f25a5a63e7cfcfd;
			uVar7 = uVar7 | 0x3f80000000000000;
			uVar6 = uVar6 | 0x3df0f0f100000000;
			iVar5 = 9;
			goto LAB_029e98f0;
		}
		if (iVar5 < 5) {
			if (iVar5 == 3) {
				uVar2 = System_String.get_Chars(pSVar3,2);
				if (uVar2 == 99) {
					bVar1 = System_String.op_Equality(pSVar3,"Rec");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_08.b = 0.84705883;
					value_08.a = 1.0;
					value_08.r = 0.9490196;
					value_08.g = 0.91764706;
					System_Nullable<Color>.ctor(&SStack_a8,value_08,null);
					SStack_350.value.a = SStack_a8.value.a;
					SStack_350.value.g = SStack_a8.value.g;
					SStack_350.value.b = SStack_a8.value.b;
					SStack_350.hasValue = SStack_a8.hasValue;
					SStack_350._1_3_ = SStack_a8._1_3_;
					SStack_350.value.r = SStack_a8.value.r;
					plate = &SStack_350;
					pSVar3 = "EASTSIDE REC";
		LAB_029e9588:
					uVar17 = 0x3f8000003e088889;
					uVar16 = 0x3dd0d0d13edcdcdd;
					uVar7 = 0x3f8000003d40c0c1;
					uVar14 = 0x3f42c2c33f800000;
					uVar15 = 0x3f8000003e4ccccd;
					uVar8 = 0x3edcdcdd;
					uVar9 = 0x3dd0d0d1;
					uVar10 = 0x3e088889;
					uVar12 = 0x3f42c2c3;
					uVar13 = 0x3e4ccccd;
					uVar6 = 0x3d20a0a13df0f0f1;
				}
				else if (uVar2 == 0x6e) {
					bVar1 = System_String.op_Equality(pSVar3,"Pen");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_3b0.hasValue = false;
					SStack_3b0._1_3_ = 0;
					SStack_3b0.value.r = 0.0;
					SStack_3b0.value.g = 0.0;
					SStack_3b0.value.b = 0.0;
					uVar7 = 0x3f8000003d808081;
					SStack_3b0.value.a = 0.0;
					uVar16 = 0x3e1090913f58d8d9;
					uVar17 = 0x3f8000003e30b0b1;
					plate = &SStack_3b0;
					uVar14 = 0x3ebcbcbd3eb4b4b5;
					uVar15 = 0x3f8000003ec4c4c5;
					uVar8 = 0x3df0f0f1;
					uVar9 = 0x3e68e8e9;
					uVar10 = 0x3e20a0a1;
					uVar12 = 0x3f42c2c3;
					uVar13 = 0x3e4ccccd;
					uVar6 = 0x3dc0c0c13d20a0a1;
					pSVar3 = "THE PEN";
				}
				else {
					if ((uVar2 != 0x74) || (bVar1 = System_String.op_Equality(pSVar3,"Pit"), !bVar1)) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_398.hasValue = false;
					SStack_398._1_3_ = 0;
					SStack_398.value.r = 0.0;
					SStack_398.value.g = 0.0;
					SStack_398.value.b = 0.0;
					uVar7 = 0x3f8000003d20a0a1;
					SStack_398.value.a = 0.0;
					plate = &SStack_398;
					uVar16 = 0x3f0a8a8b3f800000;
					uVar17 = 0x3f8000003e28a8a9;
					uVar14 = 0x3e9696973e949495;
					uVar15 = 0x3f8000003ea0a0a1;
					uVar8 = 0x3df0f0f1;
					uVar9 = 0x3df8f8f9;
					uVar10 = 0x3e088889;
					uVar12 = 0x3f0a8a8b;
					uVar13 = 0x3e28a8a9;
					uVar6 = 0x3d8080813da0a0a1;
					pSVar3 = "THE PIT";
				}
			}
			else {
				if ((iVar5 != 4) || (bVar1 = System_String.op_Equality(pSVar3,"Yard"), !bVar1)) goto LAB_029ea2e8;
				if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_3c8.hasValue = false;
				SStack_3c8._1_3_ = 0;
				SStack_3c8.value.r = 0.0;
				SStack_3c8.value.g = 0.0;
				SStack_3c8.value.b = 0.0;
				uVar7 = 0x3f8000003e088889;
				SStack_3c8.value.a = 0.0;
				uVar16 = 0x3ea8a8a93f3dbdbe;
				uVar17 = 0x3f8000003e24a4a5;
				plate = &SStack_3c8;
				uVar14 = 0x3ecececf3ec6c6c7;
				uVar15 = 0x3f8000003ec8c8c9;
				uVar8 = 0x3e189899;
				uVar9 = 0x3e70f0f1;
				uVar10 = 0x3e8e8e8f;
				uVar12 = 0x3f19999a;
				uVar13 = 0x3e7cfcfd;
				uVar6 = 0x3de8e8e93d909091;
				pSVar3 = "THE YARD";
			}
		}
		else {
			if (iVar5 == 5) {
				uVar2 = System_String.get_Chars(pSVar3,0);
				if (uVar2 < 0x43) {
					if (uVar2 != 0x41) {
						if ((uVar2 != 0x42) || (bVar1 = System_String.op_Equality(pSVar3,"Block"), !bVar1)) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_318.hasValue = false;
						SStack_318._1_3_ = 0;
						SStack_318.value.r = 0.0;
						SStack_318.value.g = 0.0;
						SStack_318.value.b = 0.0;
						SStack_318.value.a = 0.0;
						plate = &SStack_318;
						uVar14 = 0x3edededf3edcdcdd;
						uVar15 = 0x3f8000003ee6e6e7;
						uVar8 = 0x3e28a8a9;
						uVar9 = 0x3e2cacad;
						uVar10 = 0x3e38b8b9;
						pSVar3 = "THE BLOCK";
		LAB_029e8248:
						uVar17 = 0x3f8000003e4ccccd;
						uVar16 = 0x3f42c2c33f800000;
						uVar7 = 0x3f8000003e109091;
						uVar12 = 0x3f42c2c3;
						uVar13 = 0x3e4ccccd;
						uVar6 = 0x3da0a0a13d60e0e1;
						goto LAB_029e98e4;
					}
					bVar1 = System_String.op_Equality(pSVar3,"Arena");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					uVar13 = 0x3f800000;
					uVar8 = 0x3d50d0d1;
					plate = &SStack_90;
					SStack_90.value.g = 0.0;
					SStack_90.value.b = 0.0;
					uVar6 = 0x3d9090913d008081;
					uVar7 = 0x3f8000003e008081;
					uVar9 = 0x3d70f0f1;
					SStack_90.hasValue = false;
					SStack_90._1_3_ = 0;
					SStack_90.value.r = 0.0;
					uVar10 = 0x3da0a0a1;
					SStack_90.value.a = 0.0;
					uVar11 = 0x3e38b8b9;
					uVar12 = 0x3f1b9b9c;
					pSVar3 = "CENTER STAGE";
				}
				else {
					if (0x4f < uVar2) {
						if (uVar2 != 0x50) {
							if (uVar2 == 0x52) {
								bVar1 = System_String.op_Equality(pSVar3,"Ruins");
								if (bVar1) {
									if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									SStack_a8.value.g = 0.0;
									SStack_a8.value.b = 0.0;
									SStack_a8.hasValue = false;
									SStack_a8._1_3_ = 0;
									SStack_a8.value.r = 0.0;
									SStack_a8.value.a = 0.0;
									value_20.b = 0.0627451;
									value_20.a = 1.0;
									value_20.r = 0.22745098;
									value_20.g = 0.14901961;
									System_Nullable<Color>.ctor(&SStack_a8,value_20,null);
									SStack_180.value.g = SStack_a8.value.g;
									SStack_180.value.b = SStack_a8.value.b;
									SStack_180.hasValue = SStack_a8.hasValue;
									SStack_180._1_3_ = SStack_a8._1_3_;
									SStack_180.value.r = SStack_a8.value.r;
									SStack_180.value.a = SStack_a8.value.a;
									uVar11 = 0x3f800000;
									uVar16 = 0x3eb8b8b93e2cacad;
									uVar17 = 0x3f8000003f48c8c9;
									plate = &SStack_180;
									uVar7 = 0x3f8000003d008081;
									iVar5 = 10;
									uVar14 = 0x3f49c9ca3f68e8e9;
									uVar15 = 0x3f8000003f0a8a8b;
									uVar8 = 0x3f5cdcdd;
									uVar9 = 0x3f39b9ba;
									uVar10 = 0x3ef4f4f5;
									uVar12 = 0x3f48c8c9;
									uVar13 = 0x3e70f0f1;
									uVar6 = 0x3dd0d0d13e189899;
									pSVar3 = "PHARAOH'S TEMPLE";
									goto LAB_029e98f0;
								}
								goto LAB_029ea2e8;
							}
							if ((uVar2 != 0x54) || (bVar1 = System_String.op_Equality(pSVar3,"Tokyo"), !bVar1)) goto LAB_029ea2e8;
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SStack_60.value.g = 0.0;
							SStack_60.value.b = 0.0;
							SStack_60.hasValue = false;
							SStack_60._1_3_ = 0;
							SStack_60.value.r = 0.0;
							SStack_60.value.a = 0.0;
							uVar11 = 0x3f800000;
							uVar16 = 0x3dd8d8d93dd8d8d9;
							uVar17 = 0x3f8000003e088889;
							plate = &SStack_60;
							uVar7 = 0x3f8000003db0b0b1;
							iVar5 = 2;
							uVar14 = 0x3e1090913f48c8c9;
							uVar15 = 0x3f8000003e30b0b1;
							uVar8 = 0x3da8a8a9;
							uVar9 = 0x3d808081;
							uVar10 = 0x3dd0d0d1;
							uVar12 = 0x3e74f4f5;
							uVar13 = 0x3f1a9a9b;
							uVar6 = 0x3d30b0b13dd0d0d1;
							pSVar3 = "NEON SHRINE";
							goto LAB_029e98f0;
						}
						bVar1 = System_String.op_Equality(pSVar3,"Pines");
						if (!bVar1) {
							bVar1 = System_String.op_Equality(pSVar3,"Plaza");
							if (!bVar1) goto LAB_029ea2e8;
							if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SStack_a8.value.g = 0.0;
							SStack_a8.value.b = 0.0;
							SStack_a8.hasValue = false;
							SStack_a8._1_3_ = 0;
							SStack_a8.value.r = 0.0;
							SStack_a8.value.a = 0.0;
							value_21.b = 0.84705883;
							value_21.a = 1.0;
							value_21.r = 0.9490196;
							value_21.g = 0.91764706;
							System_Nullable<Color>.ctor(&SStack_a8,value_21,null);
							uVar11 = 0x3f800000;
							SStack_230.value.a = SStack_a8.value.a;
							SStack_230.value.g = SStack_a8.value.g;
							SStack_230.value.b = SStack_a8.value.b;
							SStack_230.hasValue = SStack_a8.hasValue;
							SStack_230._1_3_ = SStack_a8._1_3_;
							SStack_230.value.r = SStack_a8.value.r;
							uVar16 = 0x3f58d8d93f68e8e9;
							uVar17 = 0x3f8000003f30b0b1;
							plate = &SStack_230;
							uVar7 = 0x3f8000003e109091;
							uVar14 = 0x3f20a0a13e9e9e9f;
							uVar15 = 0x3f8000003f109091;
							uVar9 = 0x3e54d4d5;
							uVar10 = 0x3ea0a0a1;
							uVar12 = 0x3f42c2c3;
							uVar13 = 0x3e949495;
							uVar6 = 0x3da0a0a13d60e0e1;
							pSVar3 = "OLD TOWN SQUARE";
							uVar8 = 0x3e28a8a9;
							goto LAB_029ea2e0;
						}
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value_19.b = 0.8235294;
						value_19.a = 1.0;
						value_19.r = 0.9490196;
						value_19.g = 0.9019608;
						System_Nullable<Color>.ctor(&SStack_a8,value_19,null);
						SStack_100.value.a = SStack_a8.value.a;
						SStack_100.value.g = SStack_a8.value.g;
						SStack_100.value.b = SStack_a8.value.b;
						SStack_100.hasValue = SStack_a8.hasValue;
						SStack_100._1_3_ = SStack_a8._1_3_;
						SStack_100.value.r = SStack_a8.value.r;
						plate = &SStack_100;
						pSVar3 = "TIMBER CABIN";
		LAB_029e9e88:
						uVar11 = 0x3f70f0f1;
						uVar12 = 0x3f008081;
						uVar13 = 0x3e70f0f1;
		LAB_029e9ee0:
						uVar17 = 0x3f8000003e008081;
						uVar16 = 0x3e60e0e13eb4b4b5;
						uVar15 = 0x3f8000003e68e8e9;
						uVar14 = 0x3ed6d6d73e78f8f9;
						uVar8 = 0x3ed6d6d7;
						uVar10 = 0x3e20a0a1;
						uVar9 = 0x3e8a8a8b;
						uVar6 = 0x3d9090913df0f0f1;
						uVar7 = 0x3f8000003d20a0a1;
		LAB_029e9ef0:
						iVar5 = 6;
						goto LAB_029e98f0;
					}
					if (uVar2 == 0x47) {
						bVar1 = System_String.op_Equality(pSVar3,"Ghost");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value_18.b = 0.7607843;
						value_18.a = 1.0;
						value_18.r = 0.9490196;
						value_18.g = 0.8862745;
						System_Nullable<Color>.ctor(&SStack_a8,value_18,null);
						uVar11 = 0x3f800000;
						SStack_1d0.value.a = SStack_a8.value.a;
						SStack_1d0.value.g = SStack_a8.value.g;
						SStack_1d0.value.b = SStack_a8.value.b;
						SStack_1d0.hasValue = SStack_a8.hasValue;
						SStack_1d0._1_3_ = SStack_a8._1_3_;
						SStack_1d0.value.r = SStack_a8.value.r;
						plate = &SStack_1d0;
						uVar8 = 0x3ed4d4d5;
						uVar9 = 0x3e949495;
						uVar10 = 0x3e40c0c1;
						uVar12 = 0x3f20a0a1;
						pSVar3 = "OUTLAW CANYON";
						uVar13 = 0x3e808081;
						goto LAB_029e9dc8;
					}
					if (uVar2 == 0x4b) {
						bVar1 = System_String.op_Equality(pSVar3,"Kings");
						if (!bVar1) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_458.hasValue = false;
						SStack_458._1_3_ = 0;
						SStack_458.value.r = 0.0;
						SStack_458.value.g = 0.0;
						SStack_458.value.b = 0.0;
						SStack_458.value.a = 0.0;
						plate = &SStack_458;
						uVar14 = 0x3e30b0b13e28a8a9;
						uVar15 = 0x3f8000003e4ccccd;
						uVar8 = 0x3da8a8a9;
						uVar9 = 0x3db8b8b9;
						uVar10 = 0x3de0e0e1;
						uVar12 = 0x3f42c2c3;
						uVar13 = 0x3e4ccccd;
						pSVar3 = "KINGS COURT";
						goto LAB_029e9fbc;
					}
					if ((uVar2 != 0x4f) || (bVar1 = System_String.op_Equality(pSVar3,"Orbit"), !bVar1)) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_03.b = 0.17254902;
					value_03.a = 1.0;
					value_03.r = 0.078431375;
					value_03.g = 0.1254902;
					System_Nullable<Color>.ctor(&SStack_a8,value_03,null);
					uVar13 = 0x3f800000;
					SStack_2e0.value.a = SStack_a8.value.a;
					SStack_2e0.value.g = SStack_a8.value.g;
					SStack_2e0.value.b = SStack_a8.value.b;
					SStack_2e0.hasValue = SStack_a8.hasValue;
					SStack_2e0._1_3_ = SStack_a8._1_3_;
					SStack_2e0.value.r = SStack_a8.value.r;
					uVar8 = 0x3f66e6e7;
					uVar6 = 0x3da0a0a13d008081;
					uVar7 = 0x3f8000003e008081;
					uVar9 = 0x3f68e8e9;
					uVar10 = 0x3f6ceced;
					plate = &SStack_2e0;
					uVar11 = 0x3e74f4f5;
					uVar12 = 0x3f58d8d9;
					pSVar3 = "ORBIT STATION";
				}
		LAB_029e99a0:
				uVar17 = 0x3f80000000000000;
				uVar16 = 0;
				uVar15 = 0x3f80000000000000;
				iVar5 = 0;
				uVar14 = 0;
				goto LAB_029e98f0;
			}
			if (iVar5 != 6) goto LAB_029ea2e8;
			uVar2 = System_String.get_Chars(pSVar3,0);
			if (0x45 < uVar2) {
				if (uVar2 < 0x49) {
					if (uVar2 != 0x46) {
						if ((uVar2 != 0x47) || (bVar1 = System_String.op_Equality(pSVar3,"Golden"), !bVar1)) goto LAB_029ea2e8;
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value.b = 0.07058824;
						value.a = 1.0;
						value.r = 0.3529412;
						value.g = 0.22745098;
						System_Nullable<Color>.ctor(&SStack_a8,value,null);
						uVar11 = 0x3f800000;
						SStack_e0.value.a = SStack_a8.value.a;
						SStack_e0.value.g = SStack_a8.value.g;
						SStack_e0.value.b = SStack_a8.value.b;
						SStack_e0.hasValue = SStack_a8.hasValue;
						SStack_e0._1_3_ = SStack_a8._1_3_;
						SStack_e0.value.r = SStack_a8.value.r;
						plate = &SStack_e0;
						uVar16 = 0x3f0a8a8b3f800000;
						uVar17 = 0x3f8000003e28a8a9;
						uVar7 = 0x3f8000003d008081;
						uVar12 = 0x3f34b4b5;
						uVar13 = 0x3e58d8d9;
						uVar6 = 0x3db8b8b93e0c8c8d;
						pSVar3 = "SUNSET PIER";
		LAB_029e9ac0:
						uVar15 = 0x3f8000003e949495;
						uVar14 = 0x3f42c2c33f800000;
						uVar8 = 0x3f6dedee;
						uVar10 = 0x3f52d2d3;
						uVar9 = 0x3f64e4e5;
						iVar5 = 5;
						goto LAB_029e98f0;
					}
					bVar1 = System_String.op_Equality(pSVar3,"FxRoom");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_13.b = 0.84705883;
					value_13.a = 1.0;
					value_13.r = 0.9490196;
					value_13.g = 0.91764706;
					System_Nullable<Color>.ctor(&SStack_a8,value_13,null);
					SStack_330.value.a = SStack_a8.value.a;
					SStack_330.value.g = SStack_a8.value.g;
					SStack_330.value.b = SStack_a8.value.b;
					SStack_330.hasValue = SStack_a8.hasValue;
					SStack_330._1_3_ = SStack_a8._1_3_;
					SStack_330.value.r = SStack_a8.value.r;
					plate = &SStack_330;
					pSVar3 = "FX ROOM";
					goto LAB_029e9588;
				}
				if (uVar2 == 0x49) {
					bVar1 = System_String.op_Equality(pSVar3,"Island");
					if (bVar1) {
						if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SStack_a8.value.g = 0.0;
						SStack_a8.value.b = 0.0;
						SStack_a8.hasValue = false;
						SStack_a8._1_3_ = 0;
						SStack_a8.value.r = 0.0;
						SStack_a8.value.a = 0.0;
						value_14.b = 0.05490196;
						value_14.a = 1.0;
						value_14.r = 0.16862746;
						value_14.g = 0.10980392;
						System_Nullable<Color>.ctor(&SStack_a8,value_14,null);
						SStack_c0.value.a = SStack_a8.value.a;
						SStack_c0.value.g = SStack_a8.value.g;
						SStack_c0.value.b = SStack_a8.value.b;
						SStack_c0.hasValue = SStack_a8.hasValue;
						SStack_c0._1_3_ = SStack_a8._1_3_;
						SStack_c0.value.r = SStack_a8.value.r;
						plate = &SStack_c0;
						uVar16 = 0x3ed4d4d53f0a8a8b;
						uVar17 = 0x3f8000003e70f0f1;
						uVar8 = 0x3f38b8b9;
						iVar5 = 4;
						uVar14 = 0x3f21a1a23f49c9ca;
						uVar15 = 0x3f8000003ebcbcbd;
						uVar9 = 0x3f139394;
						uVar10 = 0x3eb4b4b5;
						uVar11 = 0x3e38b8b9;
						uVar12 = 0x3f66e6e7;
						uVar13 = 0x3f56d6d7;
						uVar7 = 0x3f8000003df8f8f9;
						uVar6 = 0x3e0888893d008081;
						pSVar3 = "PALM COVE";
						goto LAB_029e98f0;
					}
					goto LAB_029ea2e8;
				}
				if ((uVar2 != 0x4a) || (bVar1 = System_String.op_Equality(pSVar3,"Jungle"), !bVar1)) goto LAB_029ea2e8;
				if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_a8.value.g = 0.0;
				SStack_a8.value.b = 0.0;
				SStack_a8.hasValue = false;
				SStack_a8._1_3_ = 0;
				SStack_a8.value.r = 0.0;
				SStack_a8.value.a = 0.0;
				value_07.b = 0.8235294;
				value_07.a = 1.0;
				value_07.r = 0.9490196;
				value_07.g = 0.92156863;
				System_Nullable<Color>.ctor(&SStack_a8,value_07,null);
				SStack_160.value.g = SStack_a8.value.g;
				SStack_160.value.b = SStack_a8.value.b;
				SStack_160.hasValue = SStack_a8.hasValue;
				SStack_160._1_3_ = SStack_a8._1_3_;
				SStack_160.value.r = SStack_a8.value.r;
				SStack_160.value.a = SStack_a8.value.a;
				uVar12 = 0x3f800000;
				uVar7 = 0x3d40c0c1;
				plate = &SStack_160;
				uVar8 = 0x3edcdcdd;
				uVar9 = 0x3eaaaaab;
				uVar10 = 0x3e40c0c1;
				uVar11 = 0x3eb8b8b9;
				uVar13 = 0x3ed4d4d5;
				uVar6 = 0x3d30b0b1;
				pSVar3 = "JUNGLE FALLS";
				goto LAB_029e8378;
			}
			if (uVar2 == 0x41) {
				bVar1 = System_String.op_Equality(pSVar3,"Alpine");
				if (!bVar1) {
					bVar1 = System_String.op_Equality(pSVar3,"Arcade");
					if (!bVar1) goto LAB_029ea2e8;
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					uVar7 = 0x3dd0d0d1;
					SStack_290.value.g = 0.0;
					SStack_290.value.b = 0.0;
					uVar16 = 0x3f66e6e73e74f4f5;
					uVar17 = 0x3f8000003f800000;
					SStack_290.hasValue = false;
					SStack_290._1_3_ = 0;
					SStack_290.value.r = 0.0;
					SStack_290.value.a = 0.0;
					uVar14 = 0x3dd0d0d13e28a8a9;
					uVar15 = 0x3f8000003e68e8e9;
					uVar8 = 0x3da0a0a1;
					uVar9 = 0x3d40c0c1;
					uVar10 = 0x3de0e0e1;
					uVar12 = 0x3e74f4f5;
					uVar13 = 0x3f4bcbcc;
					plate = &SStack_290;
					uVar6 = 0x3cc0c0c13d808081;
					pSVar3 = "NEON ARCADE";
					goto LAB_029e9fc8;
				}
				if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_a8.value.g = 0.0;
				SStack_a8.value.b = 0.0;
				SStack_a8.hasValue = false;
				SStack_a8._1_3_ = 0;
				SStack_a8.value.r = 0.0;
				SStack_a8.value.a = 0.0;
				value_11.b = 0.98039216;
				value_11.a = 1.0;
				value_11.r = 0.9490196;
				value_11.g = 0.95686275;
				System_Nullable<Color>.ctor(&SStack_a8,value_11,null);
				SStack_210.value.a = SStack_a8.value.a;
				SStack_210.value.g = SStack_a8.value.g;
				SStack_210.value.b = SStack_a8.value.b;
				SStack_210.hasValue = SStack_a8.hasValue;
				SStack_210._1_3_ = SStack_a8._1_3_;
				SStack_210.value.r = SStack_a8.value.r;
				uVar8 = 0x3eb4b4b5;
				uVar11 = 0x3f800000;
				uVar16 = 0x3f76f6f73f74f4f5;
				uVar17 = 0x3f8000003f800000;
				uVar14 = 0x3ed6d6d73e38b8b9;
				uVar9 = 0x3e68e8e9;
				uVar15 = 0x3f8000003e8c8c8d;
				uVar10 = 0x3e109091;
				uVar12 = 0x3e949495;
				plate = &SStack_210;
				uVar7 = 0x3f8000003d008081;
				uVar6 = 0x3d60e0e13dd0d0d1;
				pSVar3 = "ALPINE LODGE";
				uVar13 = uVar9;
				goto LAB_029e9ef0;
			}
			if (uVar2 != 0x42) {
				if ((uVar2 == 0x43) && (bVar1 = System_String.op_Equality(pSVar3,"Castle"), bVar1)) {
					if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					uVar13 = 0x3e38b8b9;
					SStack_a8.value.g = 0.0;
					SStack_a8.value.b = 0.0;
					SStack_a8.hasValue = false;
					SStack_a8._1_3_ = 0;
					SStack_a8.value.r = 0.0;
					SStack_a8.value.a = 0.0;
					value_06.b = 0.18039216;
					value_06.a = 1.0;
					value_06.r = 0.16470589;
					value_06.g = 0.16470589;
					System_Nullable<Color>.ctor(&SStack_a8,value_06,null);
					SStack_1b0.value.a = SStack_a8.value.a;
					SStack_1b0.value.g = SStack_a8.value.g;
					SStack_1b0.value.b = SStack_a8.value.b;
					SStack_1b0.hasValue = SStack_a8.hasValue;
					SStack_1b0._1_3_ = SStack_a8._1_3_;
					SStack_1b0.value.r = SStack_a8.value.r;
					uVar16 = 0x3e1090913f48c8c9;
					uVar17 = 0x3f8000003e30b0b1;
					uVar14 = 0x3f1d9d9e3f1c9c9d;
					uVar15 = 0x3f8000003f23a3a4;
					uVar8 = 0x3f0e8e8f;
					uVar9 = 0x3f0f8f90;
					uVar12 = 0x3e68e8e9;
					uVar10 = 0x3f149495;
					uVar11 = 0x3f800000;
					plate = &SStack_1b0;
					uVar7 = 0x3f8000003d008081;
					uVar6 = 0x3d20a0a13e008081;
					iVar5 = 0xc;
					pSVar3 = "MOONLIT CASTLE";
					goto LAB_029e98f0;
				}
				goto LAB_029ea2e8;
			}
			bVar1 = System_String.op_Equality(pSVar3,"Bunker");
			if (!bVar1) goto LAB_029ea2e8;
			if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SStack_2a8.value.g = 0.0;
			SStack_2a8.value.b = 0.0;
			uVar7 = 0x3f8000003d60e0e1;
			SStack_2a8.hasValue = false;
			SStack_2a8._1_3_ = 0;
			SStack_2a8.value.r = 0.0;
			SStack_2a8.value.a = 0.0;
			uVar16 = 0x3f42c2c33f800000;
			uVar17 = 0x3f8000003e4ccccd;
			plate = &SStack_2a8;
			uVar14 = 0x3ebcbcbd3eb4b4b5;
			uVar15 = 0x3f8000003ea4a4a5;
			uVar8 = 0x3e68e8e9;
			uVar9 = 0x3e74f4f5;
			uVar10 = 0x3e50d0d1;
			uVar12 = 0x3f42c2c3;
			uVar13 = 0x3e4ccccd;
			uVar6 = 0x3da8a8a93da0a0a1;
			pSVar3 = "THE BUNKER";
		}
		LAB_029e98e4:
		uVar11 = 0x3f800000;
		iVar5 = 1;
		LAB_029e98f0:
		header.b = (float)(int)uVar7;
		header.a = (float)(int)(uVar7 >> 0x20);
		header.r = (float)(int)uVar6;
		header.g = (float)(int)(uVar6 >> 0x20);
		a.b = (float)(int)uVar15;
		a.a = (float)(int)((ulong)uVar15 >> 0x20);
		a.r = (float)(int)uVar14;
		a.g = (float)(int)((ulong)uVar14 >> 0x20);
		b.b = (float)(int)uVar17;
		b.a = (float)(int)((ulong)uVar17 >> 0x20);
		b.r = (float)(int)uVar16;
		b.g = (float)(int)((ulong)uVar16 >> 0x20);
		frame.g = (float)uVar9;
		frame.r = (float)uVar8;
		frame.a = 1.0;
		frame.b = (float)uVar10;
		accent.g = (float)uVar12;
		accent.r = (float)uVar11;
		accent.a = 1.0;
		accent.b = (float)uVar13;
		pSVar4 = SunsetCourt_BoardTheme.T(pSVar3,frame,accent,header,iVar5,a,b,plate,method_00);
		return pSVar4;
	}

	public static BoardTheme get_Current()
	{
		System_String_o *scene;
		SunsetCourt_BoardTheme_o *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_SceneManagement_Scene_o UStack_18;

		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_18 = UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		scene = UnityEngine_SceneManagement_Scene.get_name(&UStack_18);
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BoardTheme_TypeInfo);
			method_00 = extraout_x1_00;
		}
		pSVar1 = SunsetCourt_BoardTheme.For(scene,method_00);
		return pSVar1;
	}

	public static string Hex(Color c)
	{
		System_String_o *pSVar1;
		UnityEngine_Color_o UStack_20;

		UStack_20.a = c.a;
		UStack_20.b = c.b;
		UStack_20.g = c.g;
		UStack_20.r = c.r;
		pSVar1 = UnityEngine_ColorUtility.ToHtmlStringRGB(&UStack_20);
		return pSVar1;
	}

	public void .ctor()
	{
		return;
	}

	private static void .cctor()
	{
		UnityEngine_Color_o header;
		Il2CppClass *pIVar1;
		MethodInfo *in_x3;
		UnityEngine_Color_o frame;
		UnityEngine_Color_o accent;
		System_Nullable_Color__o SStack_38;

		SStack_38.hasValue = false;
		SStack_38._1_3_ = 0;
		SStack_38.value.r = 0.0;
		SStack_38.value.g = 0.0;
		SStack_38.value.b = 0.0;
		SStack_38.value.a = 0.0;
		header.b = 0.078431375;
		header.a = 1.0;
		header.r = 0.05490196;
		header.g = 0.05882353;
		frame.b = 0.10980392;
		frame.a = 1.0;
		frame.r = 0.09411765;
		frame.g = 0.09803922;
		accent.b = 0.14117648;
		accent.a = 1.0;
		accent.r = 1.0;
		accent.g = 0.4392157;
		pIVar1 =  SunsetCourt_BoardTheme.T("COURTWORK",frame,accent,header,0, (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40), (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40),&SStack_38,in_x3);
		SunsetCourt_BoardTheme_TypeInfo.interfaceOffsets.interfaceType = pIVar1;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_BoardTheme_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_BoardTheme_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

