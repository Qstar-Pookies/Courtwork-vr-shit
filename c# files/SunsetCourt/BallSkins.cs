// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BallSkins.<>c // TypeDefIndex: 1970
{
	// Fields
	public static readonly BallSkins.<>c <>9; // 0x0

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_BallSkins_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_BallSkins_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_BallSkins_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_BallSkins_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal string <.cctor>b__61_0(FxSet.Set s)
	{
		return s.name;
	}

	internal string <.cctor>b__61_1(FxSet.Set s)
	{
		return s.blurb;
	}

	internal Color <.cctor>b__61_2(FxSet.Set s)
	{
		return s.main;
	}

	internal Color <.cctor>b__61_3(FxSet.Set s)
	{
		return s.deep;
	}

	internal bool <.cctor>b__61_4(FxSet.Set s)
	{
		return (bool)((uint)s.motif < 0x15 & (byte)(0x14380c >> (ulong)(s.motif & 0x1f)));
	}
}

// Namespace: SunsetCourt
[Extension]
public static class BallSkins // TypeDefIndex: 1971
{
	// Fields
	public static readonly string[] Names; // 0x0
	public static readonly string[] Blurbs; // 0x8
	public static readonly Color[] Leather; // 0x10
	public static readonly Color[] Seams; // 0x18
	public static readonly bool[] Glows; // 0x20
	public const int DiscordSkin = 60;
	private static int[] streetBalls; // 0x28
	private static int[] pausedBalls; // 0x30
	private static int pausedVersion; // 0x38
	public const int Honeycomb = 20;
	public static readonly string[] HoneyNames; // 0x40
	public static readonly Color[] HoneyColors; // 0x48
	public static readonly List<OnlineContent.BallDef> Online; // 0x50
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x58
	private static Mesh catalogShell; // 0x60
	private static Mesh skinBallMesh; // 0x68
	private static bool skinBallTried; // 0x70
	private static readonly HashSet<Material> ownLayout; // 0x78
	private static Mesh classicLookMesh; // 0x80
	private static Material classicLookMat; // 0x88
	private static bool classicLookTried; // 0x90
	private static Material[] cache; // 0x98
	private static Material[] honey; // 0xA0

	// Properties
	public static int Count { get; }
	public static int[] StreetBalls { get; }
	public static int[] PausedBalls { get; }
	public static int Version { get; set; }
	public static int SlotCount { get; }

	// Methods

	public static int get_Count()
	{
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar1 != null) {
			return *(int *)&pIVar1.namespaze;
		}
		ThrowNullReferenceException();
	}

	[Extension]
	private static T[] Plus<T>(T[] a, T[] more)
	{
		// compiled for BallSkins.Plus<bool>
		System_Boolean_array *array;

		if (*(long *)(method + 0x38) == 0) {
			func_0x02650e78(method);
		}
		if ((a != null) && (more != null)) {
			array =  func_0x02614ff8(**(undefined8 **)(method + 0x38), (int)more.Length + (int)a.Length);
			System_Array.CopyTo(a,array,0);
			System_Array.CopyTo(more,array,(int)a.Length);
			return array;
		}
		ThrowNullReferenceException();
	}

	private static T[] Sets<T>(Func<FxSet.Set, T> f, T[] older)
	{
		// compiled for BallSkins.Sets<bool>
		byte bVar1;
		int iVar2;
		System_Boolean_array *array;
		uint uVar3;
		Il2CppClass *pIVar4;
		longlong lVar5;
		ulong uVar6;
		long lVar7;
		ulonglong uVar8;
		code *pcVar9;
		undefined1 auStack_110 [88];
		undefined1 auStack_b8 [88];

		if (*(long *)(method + 0x38) == 0) {
			func_0x02614fd4(&SunsetCourt_FxSet_TypeInfo);
			if (*(long *)(method + 0x38) == 0) {
				func_0x02650e78(method);
			}
		}
		if (older != null) {
			uVar8 = older.Length;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = SunsetCourt_FxSet.get_Count();
			array =  func_0x02614ff8(**(undefined8 **)(method + 0x38),iVar2 + (int)uVar8);
			System_Array.CopyTo(older,array,0);
			iVar2 = SunsetCourt_FxSet.get_Count();
			if (0 < iVar2) {
				uVar6 = 0;
				lVar7 = 0x20;
				do {
					pIVar4 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar4 == null) goto LAB_030096f0;
					if (*(uint *)&pIVar4.namespaze <= uVar6) {
		LAB_030096f4:
						ThrowIndexOutOfRangeException();
					}
					if (f == null) goto LAB_030096f0;
					uVar8 = older.Length;
					func_0x05c33a00(auStack_110,(long)&pIVar4.image + lVar7,0x58);
					pcVar9 = (code *)f.invoke_impl;
					lVar5 = f.method_code;
					func_0x05c33a00(auStack_b8,auStack_110,0x58);
					bVar1 = (*pcVar9)(lVar5,auStack_b8,f.method);
					if (array == null) goto LAB_030096f0;
					uVar3 = (int)uVar6 + (int)uVar8;
					if ((uint)array.Length <= uVar3) goto LAB_030096f4;
					uVar6 = uVar6 + 1;
					array[(int)uVar3] = (bool)(bVar1 & 1);
					iVar2 = SunsetCourt_FxSet.get_Count();
					lVar7 = lVar7 + 0x58;
				} while ((long)uVar6 < (long)iVar2);
			}
			return array;
		}
		LAB_030096f0:
		ThrowNullReferenceException();
	}

	private static Color[] Sets(Func<FxSet.Set, Color> f, Color32[] older)
	{
		UnityEngine_Color_o *pUVar1;
		int iVar2;
		UnityEngine_Color_array *pUVar3;
		uint uVar4;
		ulong uVar5;
		Il2CppClass *pIVar6;
		ulong uVar7;
		longlong lVar8;
		long lVar9;
		ulonglong uVar10;
		code *pcVar11;
		undefined8 in_d1;
		float fVar12;
		undefined8 uVar13;
		float fVar15;
		undefined1 in_q2 [16];
		undefined1 auVar14 [16];
		float in_s3;
		undefined1 auStack_110 [88];
		undefined1 auStack_b8 [88];

		if (older != null) {
			uVar10 = older.Length;
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = SunsetCourt_FxSet.get_Count();
			pUVar3 =  func_0x02614ff8(UnityEngine_Color___TypeInfo,iVar2 + (int)uVar10);
			if (0 < (int)older.Length) {
				uVar5 = 0;
				in_d1 = 0xffffffe8fffffff0;
				uVar7 = older.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar5) goto LAB_029dbca8;
					if (pUVar3 == null) goto LAB_029dbca4;
					if ((uint)pUVar3.Length <= uVar5) goto LAB_029dbca8;
					in_s3 = (float)(&older[0].rgba)[uVar5];
					uVar13 = NEON_ushl(CONCAT44(in_s3,in_s3),0xffffffe8fffffff0,4);
					uVar7 = CONCAT26((short)((ulong)uVar13 >> 0x20), CONCAT24((short)uVar13,CONCAT22((short)((uint)in_s3 >> 8),SUB42(in_s3,0)))) & 0xff00ff00ff00ff;
					auVar14._2_2_ = 0;
					auVar14._0_2_ = (ushort)uVar7;
					auVar14._4_2_ = (short)(uVar7 >> 0x10);
					auVar14._6_2_ = 0;
					auVar14._8_2_ = (short)(uVar7 >> 0x20);
					auVar14._10_2_ = 0;
					auVar14._12_2_ = (short)(uVar7 >> 0x30);
					auVar14._14_2_ = 0;
					auVar14 = NEON_ucvtf(auVar14,4);
					fVar12 = auVar14._0_4_ / 255.0;
					fVar15 = auVar14._4_4_ / 255.0;
					in_q2 = CONCAT412(auVar14._12_4_ / 255.0, CONCAT48(auVar14._8_4_ / 255.0,CONCAT44(fVar15,fVar12)));
					pUVar1 = pUVar3.m_Items + uVar5;
					pUVar1.b = (float)(int)in_q2._8_8_;
					pUVar1.a = (float)(int)((ulong)in_q2._8_8_ >> 0x20);
					pUVar1.r = fVar12;
					pUVar1.g = fVar15;
					uVar5 = uVar5 + 1;
					uVar4 = (uint)older.Length;
					uVar7 = (ulong)uVar4;
				} while ((long)uVar5 < (long)(int)uVar4);
			}
			iVar2 = SunsetCourt_FxSet.get_Count();
			if (0 < iVar2) {
				uVar5 = 0;
				lVar9 = 0x20;
				do {
					pIVar6 = SunsetCourt_FxSet_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar6 == null) goto LAB_029dbca4;
					if (*(uint *)&pIVar6.namespaze <= uVar5) {
		LAB_029dbca8:
						ThrowIndexOutOfRangeException();
					}
					if (f == null) goto LAB_029dbca4;
					uVar10 = older.Length;
					func_0x05c33a00(auStack_110,(long)&pIVar6.image + lVar9,0x58);
					pcVar11 = (code *)f.invoke_impl;
					lVar8 = f.method_code;
					func_0x05c33a00(auStack_b8,auStack_110,0x58);
					fVar12 = (float)(*pcVar11)(lVar8,auStack_b8,f.method);
					if (pUVar3 == null) goto LAB_029dbca4;
					uVar4 = (int)uVar5 + (int)uVar10;
					if ((uint)pUVar3.Length <= uVar4) goto LAB_029dbca8;
					uVar5 = uVar5 + 1;
					pUVar3[(int)uVar4].r = fVar12;
					pUVar3[(int)uVar4].g = (float)in_d1;
					pUVar3[(int)uVar4].b = in_q2._0_4_;
					pUVar3[(int)uVar4].a = in_s3;
					iVar2 = SunsetCourt_FxSet.get_Count();
					lVar9 = lVar9 + 0x58;
				} while ((long)uVar5 < (long)iVar2);
			}
			return pUVar3;
		}
		LAB_029dbca4:
		ThrowNullReferenceException();
	}

	public static int[] get_StreetBalls()
	{
		ulong uVar1;
		SunsetCourt_BallSkins_c *pSVar2;
		int iVar3;
		System_Int32_array *pSVar4;
		undefined8 uVar5;
		ulong uVar6;
		long lVar7;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = *(System_Int32_array **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[2].offset;
		if (pSVar4 == null) {
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar3 = SunsetCourt_FxSet.get_Count();
			uVar5 = func_0x02614ff8(int___TypeInfo,iVar3 + 2);
			pSVar2 = SunsetCourt_BallSkins_TypeInfo;
			*(undefined8 *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[2].offset = uVar5;
			func_0x02614f88(&pSVar2.interfaceOffsets[2].offset,uVar5);
			iVar3 = SunsetCourt_FxSet.get_Count();
			if (0 < iVar3) {
				uVar6 = 0;
				do {
					lVar7 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[2].offset;
					iVar3 = SunsetCourt_FxSet.BallOf((int)uVar6);
					if (lVar7 == 0) goto LAB_029dbe18;
					uVar1 = uVar6 + 1;
					if (*(uint *)(lVar7 + 0x18) <= uVar1) goto LAB_029dbe1c;
					*(int *)(lVar7 + uVar6 * 4 + 0x24) = iVar3;
					iVar3 = SunsetCourt_FxSet.get_Count();
					uVar6 = uVar1;
				} while ((long)uVar1 < (long)iVar3);
			}
			lVar7 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[2].offset;
			iVar3 = SunsetCourt_FxSet.get_Count();
			if (lVar7 == 0) {
		LAB_029dbe18:
				ThrowNullReferenceException();
			}
			if (*(uint *)(lVar7 + 0x18) <= iVar3 + 1U) {
		LAB_029dbe1c:
				ThrowIndexOutOfRangeException();
			}
			*(undefined4 *)(lVar7 + (long)(int)(iVar3 + 1U) * 4 + 0x20) = 0x3c;
			pSVar4 = *(System_Int32_array **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[2].offset;
		}
		return pSVar4;
	}

	public static bool StreetOk(int skin)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if (skin == 0) {
			bVar1 = true;
		}
		else {
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
			}
			bVar1 = SunsetCourt_FxSet.IsBall(skin);
			bVar1 = skin == 0x3c || bVar1;
		}
		return bVar1;
	}

	public static bool Removed(int skin)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if (0 < skin) {
			if (*(int *)&SunsetCourt_FxSet_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_FxSet_TypeInfo,method);
			}
			bVar1 = SunsetCourt_FxSet.IsBall(skin);
			if (!bVar1) {
				return skin != 0x1e && skin != 0x3c;
			}
		}
		return false;
	}

	public static int MapBall(string scene)
	{
		int iVar1;
		bool bVar2;
		ushort uVar3;

		if (scene != null) {
			iVar1 = scene._stringLength;
			if (iVar1 < 8) {
				if (iVar1 == 5) {
					uVar3 = System_String.get_Chars(scene,0);
					if (uVar3 < 0x50) {
						if (uVar3 == 0x41) {
							bVar2 = System_String.op_Equality(scene,"Arena");
							if (bVar2) {
								return 3;
							}
						}
						else if (uVar3 == 0x47) {
							bVar2 = System_String.op_Equality(scene,"Ghost");
							if (bVar2) {
								return 0x1c;
							}
						}
						else if ((uVar3 == 0x4f) && (bVar2 = System_String.op_Equality(scene,"Orbit"), bVar2)) {
							return 0x25;
						}
					}
					else if (uVar3 == 0x50) {
						bVar2 = System_String.op_Equality(scene,"Pines");
						if (bVar2) {
							return 6;
						}
					}
					else if (uVar3 == 0x52) {
						bVar2 = System_String.op_Equality(scene,"Ruins");
						if (bVar2) {
							return 0x19;
						}
					}
					else if ((uVar3 == 0x54) && (bVar2 = System_String.op_Equality(scene,"Tokyo"), bVar2)) {
						return 1;
					}
				}
				else if (iVar1 == 6) {
					uVar3 = System_String.get_Chars(scene,0);
					if (uVar3 < 0x47) {
						if (uVar3 == 0x41) {
							bVar2 = System_String.op_Equality(scene,"Arcade");
							if (bVar2) {
								return 0x22;
							}
						}
						else if (uVar3 == 0x42) {
							bVar2 = System_String.op_Equality(scene,"Bunker");
							if (bVar2) {
								return 0x23;
							}
						}
						else if ((uVar3 == 0x43) && (bVar2 = System_String.op_Equality(scene,"Castle"), bVar2)) {
							return 0x1b;
						}
					}
					else if (uVar3 == 0x47) {
						bVar2 = System_String.op_Equality(scene,"Golden");
						if (bVar2) {
							return 5;
						}
					}
					else if (uVar3 == 0x49) {
						bVar2 = System_String.op_Equality(scene,"Island");
						if (bVar2) {
							return 4;
						}
					}
					else if ((uVar3 == 0x4a) && (bVar2 = System_String.op_Equality(scene,"Jungle"), bVar2)) {
						return 0x18;
					}
				}
				else if (iVar1 == 7) {
					uVar3 = System_String.get_Chars(scene,0);
					if (uVar3 == 0x43) {
						bVar2 = System_String.op_Equality(scene,"Crystal");
						if (bVar2) {
							return 0x1a;
						}
					}
					else if ((uVar3 == 0x52) && (bVar2 = System_String.op_Equality(scene,"Rooftop"), bVar2)) {
						return 2;
					}
				}
			}
			else if (iVar1 == 8) {
				uVar3 = System_String.get_Chars(scene,0);
				if (uVar3 == 0x41) {
					bVar2 = System_String.op_Equality(scene,"Atlantis");
					if (bVar2) {
						return 0x17;
					}
				}
				else if (uVar3 == 0x42) {
					bVar2 = System_String.op_Equality(scene,"Backyard");
					if (bVar2) {
						return 0x16;
					}
				}
				else if ((uVar3 == 0x50) && (bVar2 = System_String.op_Equality(scene,"Pavilion"), bVar2)) {
					return 0x1f;
				}
			}
			else if (iVar1 == 10) {
				bVar2 = System_String.op_Equality(scene,"Greenhouse");
				if (bVar2) {
					return 0x26;
				}
			}
			else if (iVar1 == 9) {
				uVar3 = System_String.get_Chars(scene,0);
				if (uVar3 < 0x54) {
					if (uVar3 == 0x50) {
						bVar2 = System_String.op_Equality(scene,"Penthouse");
						if (bVar2) {
							return 0x21;
						}
					}
					else if ((uVar3 == 0x53) && (bVar2 = System_String.op_Equality(scene,"SchoolGym"), bVar2)) {
						return 0x20;
					}
				}
				else if (uVar3 == 0x54) {
					bVar2 = System_String.op_Equality(scene,"Treehouse");
					if (bVar2) {
						return 0x24;
					}
				}
				else if ((uVar3 == 0x57) && (bVar2 = System_String.op_Equality(scene,"Warehouse"), bVar2)) {
					return 0;
				}
			}
		}
		return -1;
	}

	public static int[] get_PausedBalls()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		int iVar5;
		System_Collections_Generic_List_int__o *this;
		System_Collections_Generic_IEnumerable_int__o *pSVar6;
		MethodInfo **ppMVar7;
		long *plVar8;
		undefined8 *puVar9;
		MethodInfo *method_00;
		System_Int32_array *pSVar10;
		System_Collections_Generic_IEnumerable_int__c *pSVar11;
		long lVar12;
		SunsetCourt_BallSkins_c *pSVar13;
		ulong uVar14;
		int *piVar15;
		Il2CppClass *pIVar16;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar16 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[3].interfaceType;
		if (pIVar16 != null) {
			iVar5 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[3].offset;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar13 = SunsetCourt_BallSkins_TypeInfo;
			if (iVar5 == SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset) goto LAB_029dca50;
		}
		this =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(this,Method_System_Collections_Generic_List<int>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		if (this != null) {
			pSVar10 = this._items;
			this._version = this._version + 1;
			if (pSVar10 != null) {
				uVar4 = this._size;
				if (uVar4 < (uint)pSVar10.Length) {
					this._size = uVar4 + 1;
					if ((uint)pSVar10.Length <= uVar4) {
		LAB_029dca98:
						ThrowIndexOutOfRangeException();
					}
					pSVar10[(int)uVar4] = 0;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
				if ((pIVar16 == null) && (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pSVar6 = SunsetCourt_GameMaps.LiveMaps();
				if (pSVar6 != null) {
					pSVar11 = pSVar6.klass;
					uVar14 = (ulong)*(ushort *)&pSVar11.field_0x126;
					if (uVar14 != 0) {
						piVar15 = (int *)(*(long *)&pSVar11.field_0x90 + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_int__c **)(piVar15 + -2) == System_Collections_Generic_IEnumerable<int>_TypeInfo) {
								ppMVar7 = &pSVar11.vtable[(long)*piVar15 + -1].method;
								goto LAB_029dc71c;
							}
							uVar14 = uVar14 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar14 != 0);
					}
					ppMVar7 = (MethodInfo **) func_0x0265150c(pSVar6,System_Collections_Generic_IEnumerable<int>_TypeInfo,0);
		LAB_029dc71c:
					plVar8 = (long *)(*(code *)*ppMVar7)(pSVar6,ppMVar7[1]);
					do {
						lVar12 = *plVar8;
						uVar14 = (ulong)*(ushort *)(lVar12 + 0x126);
						if (uVar14 != 0) {
							piVar15 = (int *)(*(long *)(lVar12 + 0x90) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar15 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar9 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x130);
									goto LAB_029dc7a8;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						puVar9 = (undefined8 *)func_0x0265150c(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029dc7a8:
						uVar14 = (*(code *)*puVar9)(plVar8,puVar9[1]);
						if ((uVar14 & 1) == 0) {
							if (plVar8 == (long *)0x0) goto LAB_029dc944;
							lVar12 = *plVar8;
							uVar14 = (ulong)*(ushort *)(lVar12 + 0x126);
							if (uVar14 == 0) goto LAB_029dc91c;
							piVar15 = (int *)(*(long *)(lVar12 + 0x90) + 8);
							goto LAB_029dc904;
						}
						lVar12 = *plVar8;
						uVar14 = (ulong)*(ushort *)(lVar12 + 0x126);
						if (uVar14 != 0) {
							piVar15 = (int *)(*(long *)(lVar12 + 0x90) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_int__c **)(piVar15 + -2) == System_Collections_Generic_IEnumerator<int>_TypeInfo) {
									puVar9 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x130);
									goto LAB_029dc80c;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						puVar9 = (undefined8 *) func_0x0265150c(plVar8,System_Collections_Generic_IEnumerator<int>_TypeInfo,0);
		LAB_029dc80c:
						uVar4 = (*(code *)*puVar9)(plVar8,puVar9[1]);
						lVar12 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
						uVar4 = SunsetCourt_BallSkins.MapBall(*(System_String_o **)(lVar12 + (long)(int)uVar4 * 0x58 + 0x38), method_00);
						if (((0 < (int)uVar4) && (iVar5 = SunsetCourt_BallSkins.get_Count((ulong)uVar4), (int)uVar4 < iVar5)) && (bVar3 = System_Collections_Generic_List<int>.Contains(this,uVar4,  Method_System_Collections_Generic_List<int>_Contains__), pMVar2 = Method_System_Collections_Generic_List<int>_Add__, !bVar3)) {
							pSVar10 = this._items;
							this._version = this._version + 1;
							uVar1 = this._size;
							if (uVar1 < (uint)pSVar10.Length) {
								this._size = uVar1 + 1;
								pSVar10[(int)uVar1] = uVar4;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(this,uVar4,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
							}
						}
					} while( true );
				}
			}
		}
		LAB_029dca88:
		ThrowNullReferenceException();
		while( true ) {
			uVar14 = uVar14 - 1;
			piVar15 = piVar15 + 4;
			if (uVar14 == 0) break;
		LAB_029dc904:
			if (*(System_IDisposable_c **)(piVar15 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x130);
				goto LAB_029dc938;
			}
		}
		LAB_029dc91c:
		puVar9 = (undefined8 *)func_0x0265150c(plVar8,System_IDisposable_TypeInfo,0);
		LAB_029dc938:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_029dc944:
		bVar3 = System_Collections_Generic_List<int>.Contains(this,0x1e, Method_System_Collections_Generic_List<int>_Contains__);
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		if (!bVar3) {
			pSVar10 = this._items;
			this._version = this._version + 1;
			if (pSVar10 == null) goto LAB_029dca88;
			uVar4 = this._size;
			if (uVar4 < (uint)pSVar10.Length) {
				this._size = uVar4 + 1;
				if ((uint)pSVar10.Length <= uVar4) goto LAB_029dca98;
				pSVar10[(int)uVar4] = 0x1e;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(this,0x1e,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
		}
		pSVar10 = System_Collections_Generic_List<int>.ToArray(this, Method_System_Collections_Generic_List<int>_ToArray__);
		pSVar13 = SunsetCourt_BallSkins_TypeInfo;
		SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[3].interfaceType = pSVar10;
		func_0x02614f88(pSVar13.interfaceOffsets + 3,pSVar10);
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar13 = SunsetCourt_BallSkins_TypeInfo;
		SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[3].offset = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset;
		LAB_029dca50:
		return pSVar13.interfaceOffsets[3].interfaceType;
	}

	public static bool PausedOk(int skin)
	{
		int iVar1;
		SunsetCourt_BallSkins_c *method_00;
		System_Int32_array *array;
		MethodInfo *extraout_x1;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		array = SunsetCourt_BallSkins.get_PausedBalls(method_00);
		iVar1 = System_Array.IndexOf<int>(array,skin,Method_System_Array_IndexOf<int>__);
		return (bool)((byte)~(byte)((uint)iVar1 >> 0x18) >> 7);
	}

	public static Color HoneyTint(int col)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		long lVar3;
		undefined8 uVar4;
		UnityEngine_Color_o UVar5;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		lVar3 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
		if (lVar3 != 0) {
			uVar2 = *(uint *)(lVar3 + 0x18) - 1;
			uVar1 = col;
			if ((int)uVar2 <= col) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < col) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)(lVar3 + 0x18)) {
				lVar3 = lVar3 + (long)(int)uVar2 * 0x10;
				uVar4 = *(undefined8 *)(lVar3 + 0x20);
				UVar5.r = (float)uVar4 * 1.1;
				UVar5.b = *(float *)(lVar3 + 0x28) * 1.1;
				UVar5.g = (float)((ulong)uVar4 >> 0x20) * 1.1;
				UVar5.a = 1.0;
				return UVar5;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static int Code(int skin, int col, int online = 0)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		long lVar4;

		if (skin < 0x1f) {
			if (skin == 0x14) {
				if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar4 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
				skin = 0x14;
				iVar2 = *(int *)(lVar4 + 0x18) + -1;
				iVar1 = col;
				if (iVar2 <= col) {
					iVar1 = iVar2;
				}
				uVar3 = 0;
				if (-1 < col) {
					uVar3 = iVar1 << 5;
				}
			}
			else {
				uVar3 = 0;
			}
		}
		else {
			skin = skin + 1;
			uVar3 = 0;
		}
		return uVar3 | skin & 0x1fU | (online & 0x7fU) << 9 | (skin & 0xe0U) << 0xb;
	}

	public static int SkinOf(int code)
	{
		uint uVar1;

		uVar1 = code & 0x1fU | ((uint)code >> 0x10 & 7) << 5;
		return uVar1 - (0x1f < uVar1);
	}

	public static int OnlineOf(int code)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_RoleKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_RoleKit_TypeInfo,method);
		}
		bVar2 = SunsetCourt_RoleKit.IsRoleBall(code);
		uVar1 = 0;
		if (!bVar2) {
			uVar1 = (uint)code >> 9 & 0x7f;
		}
		return uVar1;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset = value;
		return;
	}

	public static void SetOnline(IList<OnlineContent.BallDef> defs)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		MethodInfo **ppMVar6;
		long *plVar7;
		undefined8 *puVar8;
		System___Canon_o *item;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar9;
		System_Collections_Generic_IList_OnlineContent_BallDef__c *pSVar10;
		long lVar11;
		char *pcVar12;
		ulong uVar13;
		int *piVar14;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		pIVar9 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
		iVar1 = *(int *)&pIVar9.namespaze;
		iVar2 = *(int *)((long)&pIVar9.namespaze + 4);
		*(undefined4 *)&pIVar9.namespaze = 0;
		*(int *)((long)&pIVar9.namespaze + 4) = iVar2 + 1;
		if (0 < iVar1) {
			System_Array.Clear(pIVar9.name,0,iVar1);
		}
		if (defs != null) {
			pSVar10 = defs.klass;
			uVar13 = (ulong)*(ushort *)&pSVar10.field_0x126;
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)&pSVar10.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_OnlineContent_BallDef__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<OnlineContent_BallDef>_TypeInfo) {
						ppMVar6 = &pSVar10.vtable[(long)*piVar14 + -1].method;
						goto LAB_029dcf80;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(defs, System_Collections_Generic_IEnumerable<OnlineContent_BallDef>_TypeInfo,0);
		LAB_029dcf80:
			plVar7 = (long *)(*(code *)*ppMVar6)(defs,ppMVar6[1]);
		joined_r0x029dcf9c:
			do {
				lVar11 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x126);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar11 + 0x90) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x130);
							goto LAB_029dd008;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar8 = (undefined8 *)func_0x0265150c(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029dd008:
				uVar13 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar13 & 1) == 0) {
					if (plVar7 == (long *)0x0) goto LAB_029dd200;
					lVar11 = *plVar7;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x126);
					if (uVar13 == 0) goto LAB_029dd1c8;
					piVar14 = (int *)(*(long *)(lVar11 + 0x90) + 8);
					goto LAB_029dd1b0;
				}
				lVar11 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x126);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar11 + 0x90) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_OnlineContent_BallDef__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<OnlineContent_BallDef>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x130);
							goto LAB_029dd06c;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar8 = (undefined8 *) func_0x0265150c(plVar7, System_Collections_Generic_IEnumerator<OnlineContent_BallDef>_TypeInfo,0);
		LAB_029dd06c:
				item = (*(code *)*puVar8)(plVar7,puVar8[1]);
			} while (((item == null) || (*(int *)&item.field_0x10 - 0x80U < 0xffffff81)) || (bVar5 = System_String.IsNullOrEmpty(*(System_String_o **)&item[1].field_0x10), pMVar4 = Method_System_Collections_Generic_List<OnlineContent_BallDef>_Add__, bVar5));
			pIVar9 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			if (pIVar9 != null) {
				pcVar12 = pIVar9.name;
				*(int *)((long)&pIVar9.namespaze + 4) = *(int *)((long)&pIVar9.namespaze + 4) + 1;
				if (pcVar12 != (char *)0x0) {
					uVar3 = *(uint *)&pIVar9.namespaze;
					if (uVar3 < *(uint *)(pcVar12 + 0x18)) {
						*(uint *)&pIVar9.namespaze = uVar3 + 1;
						*(System___Canon_o **)(pcVar12 + (long)(int)uVar3 * 8 + 0x20) = item;
						func_0x02614f88(pcVar12 + (long)(int)uVar3 * 8 + 0x20,item);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(pIVar9,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					goto joined_r0x029dcf9c;
				}
			}
			ThrowNullReferenceException();
		}
		goto LAB_029dd200;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_029dd1b0:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x130);
				goto LAB_029dd1e4;
			}
		}
		LAB_029dd1c8:
		puVar8 = (undefined8 *)func_0x0265150c(plVar7,System_IDisposable_TypeInfo,0);
		LAB_029dd1e4:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_029dd200:
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar1 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset = iVar1 + 1;
		return;
	}

	public static OnlineContent.BallDef OnlineDef(int id)
	{
		bool bVar1;
		Il2CppClass *this;
		MethodInfo *extraout_x1;
		SunsetCourt_OnlineContent_BallDef_o *pSVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		this = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
		System_Collections_Generic_List<__Canon>.GetEnumerator(&SStack_38,this,null);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(&SStack_38,null);
			if (!bVar1) {
				pSVar2 = 0x0;
				break;
			}
			pSVar2 = SStack_38._current;
		} while (*(int *)((long)SStack_38._current + 0x10) != id);
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_38,null);
		return pSVar2;
	}

	public static void Arrived(int id)
	{
		bool bVar1;
		System_Object_array *this;
		bool bVar2;
		int iVar3;
		SunsetCourt_Basketball_c *pSVar4;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		undefined1 auStack_68 [8];
		undefined8 uStack_60;
		char cStack_58;
		undefined7 uStack_57;
		undefined1 auStack_50 [8];
		void *pvStack_48;
		System_Object_array *pSStack_40;

		auStack_50 = (undefined1  [8])0x0;
		pvStack_48 = (void *)0x0;
		pSStack_40 = 0x0;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		iVar3 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = SunsetCourt_Basketball_TypeInfo;
		SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].offset = iVar3 + 1;
		if (*(int *)&pSVar4.field_0xdc == 0) {
			func_0x02615088();
			pSVar4 = SunsetCourt_Basketball_TypeInfo;
		}
		__this_00 = *(System_Collections_Generic_List_T__o **)&pSVar4.interfaceOffsets[1].offset;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68,__this_00, 0x0);
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			bVar1 = false;
			cStack_58 = '\0';
			pvStack_48 = uStack_60;
			auStack_50 = auStack_68;
			uStack_60._0_4_ = 0;
			uStack_60._4_4_ = 0;
			auStack_68 = (undefined1  [8])auStack_50;
			while( true ) {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_50, 0x0);
					this = pSStack_40;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
						if (cStack_58 == '\0') {
							return;
						}
						FUN_0264fc44();
					}
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = UnityEngine_Object.op_Inequality(this,null);
				} while (!bVar2);
				if (this == null) break;
				iVar3 = SunsetCourt_BallSkins.OnlineOf(*(int *)(this.m_Items + 10),method_00);
				if (iVar3 == id) {
					SunsetCourt_Basketball.Redress(this,method_01);
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public static int get_SlotCount()
	{
		int iVar1;
		SunsetCourt_BallSkins_c *method_00;
		Il2CppClass *pIVar2;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_BallSkins.get_Count(method_00);
		pIVar2 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
		if (pIVar2 != null) {
			return *(int *)&pIVar2.namespaze + iVar1;
		}
		ThrowNullReferenceException();
	}

	public static string SlotName(int i)
	{
		System___Canon_c *pSVar1;
		uint uVar2;
		int iVar3;
		SunsetCourt_BallSkins_c *method_00;
		System___Canon_o *pSVar4;
		System_Globalization_CultureInfo_o *pSVar5;
		long *plVar6;
		System_String_o *pSVar7;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar8;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		uVar2 = SunsetCourt_BallSkins.get_Count(method_00);
		if (i < (int)uVar2) {
			pIVar8 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar8 != null) {
				uVar2 = i & (i >> 0x1f ^ 0xffffffffU);
				if (uVar2 < *(uint *)&pIVar8.namespaze) {
					return (&(pIVar8.byval_arg).data)[uVar2];
				}
				ThrowIndexOutOfRangeException();
			}
		}
		else {
			pIVar8 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			iVar3 = SunsetCourt_BallSkins.get_Count((ulong)uVar2);
			if ((pIVar8 != null) && (pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(pIVar8,i - iVar3, 0x0), pSVar4 != null)) {
				pSVar1 = "";
				if (pSVar4[1].klass != null) {
					pSVar1 = pSVar4[1].klass;
				}
				if (pSVar1 != null) {
					if (*(int *)&System_Globalization_CultureInfo_TypeInfo.field_0xdc == 0) {
						func_0x02615088(System_Globalization_CultureInfo_TypeInfo,0);
					}
					pSVar5 = System_Globalization_CultureInfo.get_InvariantCulture();
					if (pSVar5 != null) {
						plVar6 = (long *)(**(code **)(*(long *)pSVar5 + 0x1d0)) (pSVar5,*(undefined8 *)(*(long *)pSVar5 + 0x1d8));
						if (plVar6 != (long *)0x0) {
							pSVar7 =  (**(code **)(*plVar6 + 0x1d0))(plVar6,pSVar1,*(undefined8 *)(*plVar6 + 0x1d8));
							return pSVar7;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string SlotBlurb(int i)
	{
		uint uVar1;
		int iVar2;
		SunsetCourt_BallSkins_c *method_00;
		System___Canon_o *pSVar3;
		System_Globalization_CultureInfo_o *pSVar4;
		long *plVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		Il2CppClass *this;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		uVar1 = SunsetCourt_BallSkins.get_Count(method_00);
		if (i < (int)uVar1) {
			lVar7 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets.offset;
			if (lVar7 != 0) {
				uVar1 = i & (i >> 0x1f ^ 0xffffffffU);
				if (uVar1 < *(uint *)(lVar7 + 0x18)) {
					return *(System_String_o **)(lVar7 + (ulong)uVar1 * 8 + 0x20);
				}
				ThrowIndexOutOfRangeException();
			}
		}
		else {
			this = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			iVar2 = SunsetCourt_BallSkins.get_Count((ulong)uVar1);
			if ((this != null) && (pSVar3 = System_Collections_Generic_List<__Canon>.get_Item(this,i - iVar2, 0x0), pSVar3 != null)) {
				pSVar6 = "";
				if (pSVar3[1].monitor != null) {
					pSVar6 = pSVar3[1].monitor;
				}
				if (pSVar6 != null) {
					if (*(int *)&System_Globalization_CultureInfo_TypeInfo.field_0xdc == 0) {
						func_0x02615088(System_Globalization_CultureInfo_TypeInfo,0);
					}
					pSVar4 = System_Globalization_CultureInfo.get_InvariantCulture();
					if (pSVar4 != null) {
						plVar5 = (long *)(**(code **)(*(long *)pSVar4 + 0x1d0)) (pSVar4,*(undefined8 *)(*(long *)pSVar4 + 0x1d8));
						if (plVar5 != (long *)0x0) {
							pSVar6 =  (**(code **)(*plVar5 + 0x1d0))(plVar5,pSVar6,*(undefined8 *)(*plVar5 + 0x1d8));
							return pSVar6;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static Color SlotLeather(int i)
	{
		uint uVar1;
		int iVar2;
		SunsetCourt_BallSkins_c *method_00;
		System___Canon_o *method_01;
		SunsetCourt_OnlineContent_BallDef_o *d;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Il2CppClass *pIVar3;
		System___Canon_c *hex;
		Il2CppClass *pIVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Color_o UVar9;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
		}
		uVar1 = SunsetCourt_BallSkins.get_Count(method_00);
		if (i < (int)uVar1) {
			pIVar3 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar3 != null) {
				uVar1 = i & (i >> 0x1f ^ 0xffffffffU);
				if (*(uint *)&pIVar3.namespaze <= uVar1) {
		LAB_029dda24:
					ThrowIndexOutOfRangeException();
				}
				fVar5 = *(float *)&(&pIVar3.byval_arg)[uVar1].data;
				fVar6 = *(float *)((long)&(&pIVar3.byval_arg)[uVar1].data + 4);
				fVar7 = (float)(&pIVar3.byval_arg)[uVar1].bits;
				fVar8 = *(float *)&(&pIVar3.byval_arg)[uVar1].field_0xc;
		LAB_029dda10:
				UVar9.g = fVar6;
				UVar9.r = fVar5;
				UVar9.a = fVar8;
				UVar9.b = fVar7;
				return UVar9;
			}
		}
		else {
			pIVar3 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			iVar2 = SunsetCourt_BallSkins.get_Count((ulong)uVar1);
			if ((pIVar3 != null) && (method_01 = System_Collections_Generic_List<__Canon>.get_Item(pIVar3,i - iVar2, 0x0), method_01 != null)) {
				hex = method_01[2].klass;
				pIVar4 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[1].interfaceType;
				pIVar3 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
				iVar2 = SunsetCourt_BallSkins.get_Count(method_01);
				if (pIVar3 != null) {
					d =  System_Collections_Generic_List<__Canon>.get_Item(pIVar3,i - iVar2, 0x0);
					uVar1 = SunsetCourt_BallSkins.Fallback(d,method_02);
					if (pIVar4 != null) {
						if (*(uint *)&pIVar4.namespaze <= uVar1) goto LAB_029dda24;
						UVar9 = SunsetCourt_BallSkins.Hex(hex, *(&pIVar4.byval_arg + (int)uVar1),method_03);
						fVar8 = UVar9.a;
						fVar7 = UVar9.b;
						fVar6 = UVar9.g;
						fVar5 = UVar9.r;
						goto LAB_029dda10;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static int SlotCode(int i, int col)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		SunsetCourt_BallSkins_c *method_00;
		SunsetCourt_OnlineContent_BallDef_o *d;
		System___Canon_o *pSVar4;
		MethodInfo *method_01;
		uint uVar5;
		uint uVar6;
		long lVar7;
		Il2CppClass *pIVar8;

		method_00 = SunsetCourt_BallSkins_TypeInfo;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		uVar2 = SunsetCourt_BallSkins.get_Count(method_00);
		if ((int)uVar2 <= i) {
			pIVar8 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			iVar3 = SunsetCourt_BallSkins.get_Count((ulong)uVar2);
			if (pIVar8 != null) {
				d =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8,i - iVar3, 0x0);
				uVar2 = SunsetCourt_BallSkins.Fallback(d,method_01);
				pIVar8 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
				iVar3 = SunsetCourt_BallSkins.get_Count((ulong)uVar2);
				if ((pIVar8 != null) && (pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(pIVar8,i - iVar3, 0x0), pSVar4 != null)) {
					uVar5 = *(uint *)&pSVar4.field_0x10;
					goto SunsetCourt_BallSkins__Code;
				}
			}
			ThrowNullReferenceException();
		}
		uVar5 = 0;
		uVar2 = i;
		SunsetCourt_BallSkins__Code:
		if ((int)uVar2 < 0x1f) {
			if (uVar2 == 0x14) {
				if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar7 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
				uVar2 = 0x14;
				iVar1 = *(int *)(lVar7 + 0x18) + -1;
				iVar3 = col;
				if (iVar1 <= col) {
					iVar3 = iVar1;
				}
				uVar6 = 0;
				if (-1 < col) {
					uVar6 = iVar3 << 5;
				}
			}
			else {
				uVar6 = 0;
			}
		}
		else {
			uVar2 = uVar2 + 1;
			uVar6 = 0;
		}
		return uVar6 | uVar2 & 0x1f | (uVar5 & 0x7f) << 9 | (uVar2 & 0xe0) << 0xb;
	}

	public static int SlotOf(int skin, int online)
	{
		bool bVar1;
		int iVar2;
		Il2CppClass *this;
		System___Canon_o *method_00;
		int iVar3;

		if (online < 1) {
			this = SunsetCourt_BallSkins_TypeInfo;
			if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
				this = func_0x02615088();
			}
		LAB_029ddd08:
			iVar2 = SunsetCourt_BallSkins.get_Count(this);
			iVar3 = skin;
			if (iVar2 + -1 <= skin) {
				iVar3 = iVar2 + -1;
			}
			iVar2 = 0;
			if (-1 < skin) {
				iVar2 = iVar3;
			}
			return iVar2;
		}
		bVar1 = false;
		iVar3 = 0;
		do {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			this = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[5].interfaceType;
			if (this == null) {
		LAB_029ddd3c:
				ThrowNullReferenceException();
			}
			if (*(int *)&this.namespaze <= iVar3) goto LAB_029ddd08;
			method_00 = System_Collections_Generic_List<__Canon>.get_Item(this,iVar3, 0x0);
			if (method_00 == null) goto LAB_029ddd3c;
			if (*(int *)&method_00.field_0x10 == online) {
				iVar2 = SunsetCourt_BallSkins.get_Count(method_00);
				return iVar2 + iVar3;
			}
			iVar3 = iVar3 + 1;
		} while( true );
	}

	public static int Fallback(OnlineContent.BallDef d)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		SunsetCourt_BallSkins_c *method_00;
		MethodInfo *extraout_x1;

		if (d == null) {
			iVar3 = 0;
		}
		else {
			iVar2 = d.fallback;
			method_00 = SunsetCourt_BallSkins_TypeInfo;
			if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_BallSkins_TypeInfo,method);
			}
			iVar3 = SunsetCourt_BallSkins.get_Count(method_00);
			iVar1 = iVar2;
			if (iVar3 + -1 <= iVar2) {
				iVar1 = iVar3 + -1;
			}
			iVar3 = 0;
			if (-1 < iVar2) {
				iVar3 = iVar1;
			}
		}
		return iVar3;
	}

	private static Color Hex(string hex, Color fallback)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Color_o UVar6;
		UnityEngine_Color_o UStack_50;

		UStack_50.r = 0.0;
		UStack_50.g = 0.0;
		UStack_50.b = 0.0;
		UStack_50.a = 0.0;
		bVar1 = System_String.IsNullOrEmpty(hex);
		fVar2 = fallback.a;
		fVar3 = fallback.b;
		fVar4 = fallback.g;
		fVar5 = fallback.r;
		if (!bVar1) {
			bVar1 = System_String.StartsWith(hex,"#");
			if (!bVar1) {
				hex = System_String.Concat("#",hex);
			}
			bVar1 = UnityEngine_ColorUtility.TryParseHtmlString(hex,&UStack_50);
			if (bVar1) {
				fVar2 = UStack_50.a;
				fVar3 = UStack_50.b;
				fVar4 = UStack_50.g;
				fVar5 = UStack_50.r;
			}
		}
		UVar6.g = fVar4;
		UVar6.r = fVar5;
		UVar6.a = fVar2;
		UVar6.b = fVar3;
		return UVar6;
	}

	private static Mesh SkinBall()
	{
		SunsetCourt_BallSkins_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Mesh_o *pUVar4;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[7].interfaceType == '\0') {
			*(undefined1 *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[7].interfaceType = 1;
			pUVar3 =  UnityEngine_Resources.Load<__Canon>("ClassicBall/ClassicBallSkin", Method_UnityEngine_Resources_Load<GameObject>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				if (pUVar3 == null) {
		LAB_029ddea0:
					ThrowNullReferenceException();
				}
				pUVar3 =  UnityEngine_GameObject.GetComponentInChildren<__Canon>(pUVar3,  Method_UnityEngine_GameObject_GetComponentInChildren<MeshFilter>__);
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if (pUVar3 == null) goto LAB_029ddea0;
					pUVar4 = UnityEngine_MeshFilter.get_sharedMesh(pUVar3);
					pSVar1 = SunsetCourt_BallSkins_TypeInfo;
					*(UnityEngine_Mesh_o **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].offset = pUVar4;
					func_0x02614f88(&pSVar1.interfaceOffsets[6].offset,pUVar4);
				}
			}
			else {
				bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
				if (bVar2) goto LAB_029ddea0;
			}
		}
		return *(UnityEngine_Mesh_o **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].offset;
	}

	internal static void MarkOwnLayout(Material m)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		long lVar4;
		undefined8 *puVar5;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		long lVar6;
		long lVar7;
		long lVar8;
		undefined8 uVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		uint uVar13;
		long *plVar14;
		uint uVar15;
		long lVar16;
		int iVar17;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(m,null);
		if (!bVar2) {
			return;
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar4 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[7].offset;
		lVar7 = *(long *)(*(long *)(Method_System_Collections_Generic_HashSet<Material>_Add__ + 0x38) + 0x90);
		if (*(long *)(lVar4 + 0x10) == 0) {
			FUN_045d45fc(lVar4,0,*(undefined8 *)(*(long *)(lVar7 + 0x38) + 0x48));
		}
		iVar3 = FUN_045d6e5c(lVar4,m,*(undefined8 *)(*(long *)(lVar7 + 0x38) + 0x98));
		lVar8 = *(long *)(lVar4 + 0x10);
		if (lVar8 == 0) goto LAB_045d4bc4;
		uVar13 = *(uint *)(lVar8 + 0x18);
		iVar17 = 0;
		if (uVar13 != 0) {
			iVar17 = iVar3 / (int)uVar13;
		}
		uVar15 = iVar3 - iVar17 * uVar13;
		if (uVar15 < uVar13) {
			lVar16 = *(long *)(lVar4 + 0x18);
			uVar13 = *(int *)(lVar8 + (ulong)uVar15 * 4 + 0x20) - 1;
			if (-1 < (int)uVar13) {
				if (lVar16 == 0) goto LAB_045d4bc4;
				uVar9 = *(undefined8 *)(lVar16 + 0x18);
				iVar17 = 0;
				do {
					if ((uint)uVar9 <= uVar13) goto LAB_045d4b84;
					lVar8 = lVar16 + 0x20 + (ulong)uVar13 * 0x10;
					if (*(int *)(lVar16 + 0x20 + (ulong)uVar13 * 0x10) == iVar3) {
						plVar14 = *(long **)(lVar4 + 0x30);
						if (plVar14 == (long *)0x0) goto LAB_045d4bc4;
						uVar9 = *(undefined8 *)(lVar8 + 8);
						lVar6 = *(long *)(*(long *)(lVar7 + 0x38) + 0xa0);
						if ((*(ushort *)(lVar6 + 0x12d) & 1) == 0) {
							lVar6 = func_0x02650e4c(lVar6);
						}
						lVar10 = *plVar14;
						uVar11 = (ulong)*(ushort *)(lVar10 + 0x126);
						if (uVar11 != 0) {
							piVar12 = (int *)(*(long *)(lVar10 + 0x90) + 8);
							do {
								if (*(long *)(piVar12 + -2) == lVar6) {
									puVar5 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x130);
									goto LAB_045d49f0;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						puVar5 = (undefined8 *)func_0x0265150c(plVar14,lVar6,0);
		LAB_045d49f0:
						uVar11 = (*(code *)*puVar5)(plVar14,uVar9,m,puVar5[1]);
						if ((uVar11 & 1) != 0) {
							return;
						}
						uVar9 = *(undefined8 *)(lVar16 + 0x18);
					}
					if ((int)(uint)uVar9 <= iVar17) {
						func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
						this = func_0x02615454();
						message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02615078(this,lVar7);
					}
					if ((uint)uVar9 <= uVar13) goto LAB_045d4b84;
					uVar13 = *(uint *)(lVar8 + 4);
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar13);
			}
			uVar13 = *(uint *)(lVar4 + 0x28);
			uVar11 = (ulong)uVar13;
			if ((int)uVar13 < 0) {
				if (lVar16 == 0) goto LAB_045d4bc4;
				uVar13 = *(uint *)(lVar4 + 0x24);
				uVar11 = (ulong)uVar13;
				if (uVar13 == *(uint *)(lVar16 + 0x18)) {
					FUN_045d46c4(lVar4,*(undefined8 *)(*(long *)(lVar7 + 0x38) + 0x1a8));
					if (*(long *)(lVar4 + 0x10) == 0) goto LAB_045d4bc4;
					uVar11 = (ulong)*(uint *)(lVar4 + 0x24);
					lVar16 = *(long *)(lVar4 + 0x18);
					iVar17 = *(int *)(*(long *)(lVar4 + 0x10) + 0x18);
					*(uint *)(lVar4 + 0x24) = *(uint *)(lVar4 + 0x24) + 1;
					if (lVar16 == 0) goto LAB_045d4bc4;
					iVar1 = 0;
					if (iVar17 != 0) {
						iVar1 = iVar3 / iVar17;
					}
					uVar15 = iVar3 - iVar1 * iVar17;
				}
				else {
					*(uint *)(lVar4 + 0x24) = uVar13 + 1;
				}
			}
			else {
				if (lVar16 == 0) goto LAB_045d4bc4;
				if (*(uint *)(lVar16 + 0x18) <= uVar13) goto LAB_045d4b84;
				*(undefined4 *)(lVar4 + 0x28) = *(undefined4 *)(lVar16 + uVar11 * 0x10 + 0x24);
			}
			uVar13 = (uint)uVar11;
			if (uVar13 < *(uint *)(lVar16 + 0x18)) {
				lVar7 = lVar16 + 0x20;
				*(int *)(lVar7 + (-(uVar11 >> 0x1f) & 0xfffffff000000000 | uVar11 << 4)) = iVar3;
				puVar5 = (undefined8 *)(lVar7 + (long)(int)uVar13 * 0x10 + 8);
				*puVar5 = m;
				if (uVar13 < *(uint *)(lVar16 + 0x18)) {
					func_0x02614f88(puVar5,m);
					lVar8 = *(long *)(lVar4 + 0x10);
					if (lVar8 == 0) {
		LAB_045d4bc4:
						ThrowNullReferenceException();
					}
					if ((uVar15 < *(uint *)(lVar8 + 0x18)) && (uVar13 < *(uint *)(lVar16 + 0x18))) {
						*(int *)(lVar7 + (long)(int)uVar13 * 0x10 + 4) = *(int *)(lVar8 + (ulong)uVar15 * 4 + 0x20) + -1;
						lVar7 = *(long *)(lVar4 + 0x10);
						if (lVar7 == 0) goto LAB_045d4bc4;
						if (uVar15 < *(uint *)(lVar7 + 0x18)) {
							*(uint *)(lVar7 + (ulong)uVar15 * 4 + 0x20) = uVar13 + 1;
							*(int *)(lVar4 + 0x20) = *(int *)(lVar4 + 0x20) + 1;
							*(int *)(lVar4 + 0x38) = *(int *)(lVar4 + 0x38) + 1;
							return;
						}
					}
				}
			}
		}
		LAB_045d4b84:
		ThrowIndexOutOfRangeException();
	}

	internal static Mesh MeshFor(Material skin, Mesh leatherShell)
	{
		bool bVar1;
		SunsetCourt_BallSkins_c *pSVar2;
		System_Collections_Generic_HashSet_T__o *this;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_MeshFilter_o *__this_00;
		Il2CppClass *pIVar4;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(skin,null);
		if (bVar1) {
			pSVar2 = SunsetCourt_BallSkins_TypeInfo;
			if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
				pSVar2 = func_0x02615088();
			}
		}
		else {
			if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[7].offset;
			if (this == null) {
		LAB_029de13c:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this,skin,  Method_System_Collections_Generic_HashSet<Material>_Contains__);
			pSVar2 = (ulong)bVar1;
			if (!bVar1) {
				bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].interfaceType, 0x0);
				if (bVar1) {
					pUVar3 =  UnityEngine_Resources.Load<__Canon>("CompositeSkinShell", Method_UnityEngine_Resources_Load<GameObject>__);
					bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
					if (bVar1) {
						if ((pUVar3 == null) || (__this_00 =  UnityEngine_GameObject.GetComponentInChildren<__Canon>(pUVar3,  Method_UnityEngine_GameObject_GetComponentInChildren<MeshFilter>__), __this_00 == null)) goto LAB_029de13c;
						pIVar4 =  UnityEngine_MeshFilter.get_sharedMesh(__this_00);
						pSVar2 = SunsetCourt_BallSkins_TypeInfo;
						SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].interfaceType = pIVar4;
						func_0x02614f88(pSVar2.interfaceOffsets + 6,pIVar4);
					}
				}
				bVar1 = UnityEngine_Object.op_Inequality( SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].interfaceType, 0x0);
				if (!bVar1) {
					return leatherShell;
				}
				return SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[6].interfaceType;
			}
		}
		pUVar3 = SunsetCourt_BallSkins.SkinBall(pSVar2);
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			pUVar3 = leatherShell;
		}
		return pUVar3;
	}

	public static bool ClassicLook(out Mesh mesh, out Material mat)
	{
		char cVar1;
		SunsetCourt_BallSkins_c *pSVar2;
		bool bVar3;
		byte bVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppClass *pIVar6;
		System___Canon_o *pSVar7;
		UnityEngine_Material_o *pUVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;

		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar9 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets;
		cVar1 = *(char *)&pIVar9[9].interfaceType;
		if (cVar1 == '\0') {
			*(undefined1 *)&pIVar9[9].interfaceType = 1;
			pUVar5 =  UnityEngine_Resources.Load<__Canon>("ClassicBall/ClassicBall", Method_UnityEngine_Resources_Load<GameObject>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar3) {
				if (pUVar5 == null) {
		LAB_029de37c:
					ThrowNullReferenceException();
				}
				pUVar5 =  UnityEngine_GameObject.GetComponentInChildren<__Canon>(pUVar5,  Method_UnityEngine_GameObject_GetComponentInChildren<MeshFilter>__);
				bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar3) {
					if (pUVar5 == null) goto LAB_029de37c;
					pIVar6 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar5);
					pSVar2 = SunsetCourt_BallSkins_TypeInfo;
					SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[8].interfaceType = pIVar6;
					func_0x02614f88(pSVar2.interfaceOffsets + 8,pIVar6);
				}
			}
			else {
				bVar3 = UnityEngine_Object.op_Inequality(0x0,null);
				if (bVar3) goto LAB_029de37c;
			}
			pSVar7 = UnityEngine_Resources.Load<__Canon>("ClassicBall/ClassicBall_Mat", Method_UnityEngine_Resources_Load<Material>__);
			pSVar2 = SunsetCourt_BallSkins_TypeInfo;
			*(System___Canon_o **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[8].offset = pSVar7;
			func_0x02614f88(&pSVar2.interfaceOffsets[8].offset,pSVar7);
			pIVar9 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets;
		}
		*mesh = pIVar9[8].interfaceType;
		func_0x02614f88(mesh);
		*mat = *(UnityEngine_Material_o **)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[8].offset;
		func_0x02614f88(mat);
		pUVar5 = *mesh;
		if (cVar1 != '\0') {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar3) {
			pUVar8 = *mat;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = FUN_05912384(pUVar8,0);
			return (bool)((bVar4 ^ 0xff) & 1);
		}
		return false;
	}

	public static void LookFor(Material skin, Mesh leatherShell, Material prefabMaterial, out Mesh mesh, out Material mat)
	{
		bool bVar1;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *method_00;
		UnityEngine_Material_o *pUStack_50;
		UnityEngine_Mesh_o *pUStack_48;

		pUStack_50 = 0x0;
		pUStack_48 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(skin,null);
		if (bVar1) {
			if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = SunsetCourt_BallSkins.ClassicLook(&pUStack_48,&pUStack_50,method_00);
			if (bVar1) {
				*mesh = pUStack_48;
				func_0x02614f88(mesh);
				skin = pUStack_50;
				goto LAB_029d1804;
			}
		}
		else if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar2 = SunsetCourt_BallSkins.MeshFor(skin,leatherShell,method_00);
		*mesh = pUVar2;
		func_0x02614f88(mesh,pUVar2);
		bVar1 = UnityEngine_Object.op_Inequality(skin,null);
		if (!bVar1) {
			skin = prefabMaterial;
		}
		LAB_029d1804:
		*mat = skin;
		func_0x02614f88(mat);
		return;
	}

	public static Material Material(int code)
	{
		SunsetCourt_BallSkins_c *pSVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		SunsetCourt_OnlineContent_BallDef_o *d;
		UnityEngine_Material_o *pUVar5;
		MethodInfo *pMVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;
		System___Canon_o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		long lVar10;
		Il2CppImage **ppIVar11;
		Il2CppClass *pIVar12;
		ulong uVar13;
		uint uVar14;
		Il2CppClass *pIVar15;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *source;
		UnityEngine_Color_o UVar16;
		UnityEngine_Color_o value;
		uint uStack_34;

		if (*(int *)&SunsetCourt_RoleKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_RoleKit_TypeInfo,method);
		}
		bVar2 = SunsetCourt_RoleKit.IsRoleBall(code);
		if (bVar2) {
			return 0x0;
		}
		pMVar6 = extraout_x1_00;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar6 = extraout_x1_01;
		}
		uVar3 = SunsetCourt_BallSkins.OnlineOf(code,pMVar6);
		pMVar6 = (ulong)uVar3;
		if (0 < (int)uVar3) {
			d = SunsetCourt_BallSkins.OnlineDef(uVar3,method_00);
			pUVar5 = 0x0;
			if (d != null) {
				if (*(int *)&SunsetCourt_OnlineContent_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar5 = SunsetCourt_OnlineContent.BallMaterial(d);
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			pMVar6 = (ulong)bVar2;
			if (bVar2) {
				return pUVar5;
			}
		}
		uVar14 = code & 0x1fU | ((uint)code >> 0x10 & 7) << 5;
		uVar14 = uVar14 - (0x1f < uVar14);
		if (((int)uVar14 < 1) || (uStack_34 = uVar14, iVar4 = SunsetCourt_BallSkins.get_Count(pMVar6), iVar4 <= (int)uVar14)) {
			return 0x0;
		}
		bVar2 = SunsetCourt_BallSkins.Removed(uVar14,method_01);
		if (bVar2) {
			return 0x0;
		}
		lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
		if (lVar10 == 0) {
			iVar4 = SunsetCourt_BallSkins.get_Count();
			uVar7 = func_0x02614ff8(UnityEngine_Material___TypeInfo,iVar4);
			pSVar1 = SunsetCourt_BallSkins_TypeInfo;
			*(undefined8 *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset = uVar7;
			func_0x02614f88(&pSVar1.interfaceOffsets[9].offset,uVar7);
			lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
			if (lVar10 == 0) goto LAB_029d16f8;
		}
		if (*(uint *)(lVar10 + 0x18) <= uVar14) goto LAB_029d16fc;
		x = *(UnityEngine_Object_o **)(lVar10 + (ulong)uVar14 * 8 + 0x20);
		if (((int)uVar3 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
			pSVar8 = System_Int32.ToString((int)&uStack_34);
			pSVar8 = System_String.Concat("BallSkins/Ball_",pSVar8);
			pSVar9 = UnityEngine_Resources.Load<__Canon>(pSVar8,Method_UnityEngine_Resources_Load<Material>__);
			if (lVar10 == 0) goto LAB_029d16f8;
			func_0x022f20cc(lVar10,pSVar9);
			func_0x022edd4c(lVar10,uVar14,pSVar9);
			lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
			if (lVar10 == 0) goto LAB_029d16f8;
			if (*(uint *)(lVar10 + 0x18) <= uStack_34) goto LAB_029d16fc;
			SunsetCourt_BallSkins.MarkOwnLayout(*(UnityEngine_Material_o **)(lVar10 + (long)(int)uStack_34 * 8 + 0x20),method_02);
			uVar14 = uStack_34;
		}
		uVar3 = (uint)code >> 5 & 0xf;
		uVar13 = (ulong)uVar3;
		if ((uVar3 != 0) && (uVar14 == 0x14)) {
			lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
			if (lVar10 == 0) goto LAB_029d16f8;
			if ((int)uVar3 < *(int *)(lVar10 + 0x18)) {
				lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
				if (lVar10 == 0) goto LAB_029d16f8;
				if (*(uint *)(lVar10 + 0x18) < 0x15) goto LAB_029d16fc;
				bVar2 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **)(lVar10 + 0xc0),null);
				if (!bVar2) {
					pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
					if (pIVar12 == null) {
						lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].offset;
						if (lVar10 == 0) goto LAB_029d16f8;
						pIVar12 =  func_0x02614ff8(UnityEngine_Material___TypeInfo,*(undefined4 *)(lVar10 + 0x18));
						pSVar1 = SunsetCourt_BallSkins_TypeInfo;
						SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType = pIVar12;
						func_0x02614f88(pSVar1.interfaceOffsets + 10,pIVar12);
						pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
						if (pIVar12 == null) goto LAB_029d16f8;
					}
					if (*(uint *)&pIVar12.namespaze <= uVar3) goto LAB_029d16fc;
					bVar2 = UnityEngine_Object.op_Equality((&(pIVar12.byval_arg).data)[uVar13],null);
					if (bVar2) {
						lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
						if (lVar10 == 0) goto LAB_029d16f8;
						if (*(uint *)(lVar10 + 0x18) <= uStack_34) goto LAB_029d16fc;
						pIVar15 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
						source = *(UnityEngine_Material_o **)(lVar10 + (long)(int)uStack_34 * 8 + 0x20);
						pUVar5 = func_0x02615454(UnityEngine_Material_TypeInfo);
						UnityEngine_Material.ctor(pUVar5,source);
						pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[4].interfaceType;
						if (pIVar12 == null) goto LAB_029d16f8;
						if (*(uint *)&pIVar12.namespaze <= uVar3) goto LAB_029d16fc;
						pSVar8 = System_String.Concat("Ball_Honeycomb_",(&(pIVar12.byval_arg).data)[uVar13]);
						if ((pUVar5 == null) || (UnityEngine_Object.set_name(pUVar5,pSVar8), pIVar15 == null)) goto LAB_029d16f8;
						func_0x022f20cc(pIVar15,pUVar5);
						func_0x022edd4c(pIVar15,uVar13,pUVar5);
						pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
						if (pIVar12 == null) goto LAB_029d16f8;
						if (*(uint *)&pIVar12.namespaze <= uVar3) goto LAB_029d16fc;
						pUVar5 = (&(pIVar12.byval_arg).data)[uVar13];
						UVar16 = SunsetCourt_BallSkins.HoneyTint(uVar3,method_03);
						value.b = UVar16.b;
						if (pUVar5 == null) goto LAB_029d16f8;
						value.a = 1.0;
						value.r = (float)(int)UVar16._0_8_;
						value.g = (float)(int)((ulong)UVar16._0_8_ >> 0x20);
						UnityEngine_Material.SetColor(pUVar5,"_BaseColor",value);
						pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
						if (pIVar12 == null) goto LAB_029d16f8;
						if (*(uint *)&pIVar12.namespaze <= uVar3) goto LAB_029d16fc;
						SunsetCourt_BallSkins.MarkOwnLayout((&(pIVar12.byval_arg).data)[uVar13],method_04);
					}
					pIVar12 = SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[10].interfaceType;
					if (pIVar12 == null) goto LAB_029d16f8;
					if (*(uint *)&pIVar12.namespaze <= uVar3) goto LAB_029d16fc;
					ppIVar11 = &pIVar12.image + uVar13;
					goto LAB_029d1528;
				}
			}
		}
		lVar10 = *(long *)&SunsetCourt_BallSkins_TypeInfo.interfaceOffsets[9].offset;
		if (lVar10 == 0) {
		LAB_029d16f8:
			ThrowNullReferenceException();
		}
		if (*(uint *)(lVar10 + 0x18) <= uStack_34) {
		LAB_029d16fc:
			ThrowIndexOutOfRangeException();
		}
		ppIVar11 = (Il2CppImage **)(lVar10 + (long)(int)uStack_34 * 8);
		LAB_029d1528:
		return ((Il2CppType *)(ppIVar11 + 4)).data;
	}

	private static void .cctor()
	{
		System_Func_T__TResult__o *this;
		long lVar1;
		Il2CppClass *object;
		undefined8 *puVar2;

		if (*(int *)&SunsetCourt_BallSkins_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		object = SunsetCourt_BallSkins_<>c_TypeInfo.interfaceOffsets.interfaceType;
		this = func_0x02615454(System_Func<FxSet_Set,_string>_TypeInfo);
		System_Func<FxSet_Set,___Canon>.ctor(this,object, (longlong)Method_SunsetCourt_BallSkins_<>c_<_cctor>b__61_0__,null);
		lVar1 = func_0x02614ff8(string___TypeInfo,0x27);
		if (lVar1 != 0) {
			if (*(int *)(lVar1 + 0x18) != 0) {
				puVar2 = (undefined8 *)(lVar1 + 0x20);
				*puVar2 = "DEFAULT";
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)puVar2 >> 0xc & 0x3f), ((ulong)puVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

