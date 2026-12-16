// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class CardArt.<>c__DisplayClass29_0 // TypeDefIndex: 1984
{
	// Fields
	public int mine; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Pixels>b__0()
	{
		int iVar1;
		bool bVar2;
		int key;
		System_Collections_Generic_Queue_int__o *__this_00;
		UnityEngine_Color32_array *value;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		bool bVar4;
		int iVar5;
		bool abStack_6c [4];
		Il2CppClass *pIStack_68;

		iVar1 = this.mine;
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
		}
		pIStack_68 = 0x0;
		abStack_6c[0] = false;
		bVar2 = false;
		key = 0;
		do {
			if (!bVar2) {
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			abStack_6c[0] = false;
			pIStack_68 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
			System_Threading_Monitor.Enter(pIStack_68,abStack_6c);
			pIVar3 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			if (*(int *)((long)&pIVar3[3].interfaceType + 4) == iVar1) {
				__this_00 = *(System_Collections_Generic_Queue_int__o **)&pIVar3[1].offset;
				if (*(int *)(__this_00 + 0x20) == 0) {
					*(undefined1 *)&pIVar3[3].interfaceType = 0;
					goto LAB_029ed7a4;
				}
				key = System_Collections_Generic_Queue<int>.Dequeue(__this_00, Method_System_Collections_Generic_Queue<int>_Dequeue__);
				iVar5 = 6;
				method_00 = extraout_x1_00;
			}
			else {
		LAB_029ed7a4:
				iVar5 = 4;
				method_00 = extraout_x1;
			}
			if (abStack_6c[0] != false) {
				System_Threading_Monitor.Exit(pIStack_68);
				method_00 = extraout_x1_01;
			}
			if ((iVar5 != 6) && (iVar5 != 0)) {
				return;
			}
			value = SunsetCourt_CardArt.Draw(key,method_00);
			abStack_6c[0] = false;
			pIStack_68 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
			System_Threading_Monitor.Enter(pIStack_68,abStack_6c);
			if (*(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) == iVar1) {
				__this_01 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
				System_Collections_Generic_Dictionary<int,___Canon>.set_Item(__this_01,key,value,  Method_System_Collections_Generic_Dictionary<int,_Color32[]>_set_Item__);
				bVar4 = true;
			}
			else {
				bVar4 = false;
			}
			if (abStack_6c[0] != false) {
				System_Threading_Monitor.Exit(pIStack_68);
			}
			if (!bVar4) {
				return;
			}
		} while( true );
	}
}

// Namespace: SunsetCourt
public static class CardArt // TypeDefIndex: 1985
{
	// Fields
	public const float BannerW = 280;
	public const float BannerH = 100;
	private const int BW = 420;
	private const int BH = 150;
	private const float BPx = 1.5;
	public const float FrameSize = 140;
	public const float PictureSize = 120;
	private const int FN = 280;
	private const float FPx = 2;
	private const float RIn = 116;
	private const float ROut = 133;
	private static Sprite[] banners; // 0x0
	private static Sprite[] frames; // 0x8
	private const int FrameKey = 100;
	private static readonly object gate; // 0x10
	private static readonly Queue<int> waiting; // 0x18
	private static readonly HashSet<int> asked; // 0x20
	private static readonly Dictionary<int, Color32[]> ready; // 0x28
	private static bool working; // 0x30
	private static int run; // 0x34
	private static readonly HashSet<int> failed; // 0x38
	private static int madeFrame; // 0x40

	// Methods

	public static Sprite Banner(int style, bool spread = False)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Sprite_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		long lVar4;
		Il2CppClass *pIVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Color32_array *pUStack_38;

		pUStack_38 = 0x0;
		if (*(int *)&SunsetCourt_PlayerCard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar4 = *(long *)&SunsetCourt_PlayerCard_TypeInfo.interfaceOffsets[3].offset;
		if (lVar4 == 0) {
		LAB_029ec700:
			ThrowNullReferenceException();
		}
		if ((style < 1) || (iVar1 = *(int *)(lVar4 + 0x18), iVar1 <= style)) {
			return 0x0;
		}
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar5 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType;
		if ((pIVar5 == null) || (*(int *)&pIVar5.namespaze != iVar1)) {
			pIVar5 = func_0x02614ff8(UnityEngine_Sprite___TypeInfo,iVar1);
			SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType = pIVar5;
			func_0x02614f88(SunsetCourt_CardArt_TypeInfo.interfaceOffsets,pIVar5);
			pIVar5 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar5 == null) goto LAB_029ec700;
		}
		if ((uint)style < *(uint *)&pIVar5.namespaze) {
			x = (&(pIVar5.byval_arg).data)[(uint)style];
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				method_00 = &pUStack_38;
				bVar2 = SunsetCourt_CardArt.Pixels(style,spread,(UnityEngine_Color32_array **)method_00,in_x3);
				if (bVar2) {
					pIVar5 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType;
					pUVar3 = SunsetCourt_CardArt.BannerSprite(style,pUStack_38,method_00);
					if (pIVar5 == null) goto LAB_029ec700;
					if (*(uint *)&pIVar5.namespaze <= (uint)style) goto LAB_029ec704;
					(&(pIVar5.byval_arg).data)[(uint)style] = pUVar3;
					func_0x02614f88();
				}
			}
			pIVar5 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar5 == null) goto LAB_029ec700;
			if ((uint)style < *(uint *)&pIVar5.namespaze) {
				return (&(pIVar5.byval_arg).data)[(uint)style];
			}
		}
		LAB_029ec704:
		ThrowIndexOutOfRangeException();
	}

	public static Sprite Frame(int frame, bool spread = False)
	{
		int iVar1;
		SunsetCourt_CardArt_c *pSVar2;
		bool bVar3;
		undefined8 uVar4;
		UnityEngine_Sprite_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		long lVar6;
		ulong uVar7;
		UnityEngine_Object_o *x;
		UnityEngine_Color32_array *pUStack_38;

		uVar7 = (ulong)(uint)frame;
		pUStack_38 = 0x0;
		if (*(int *)&SunsetCourt_PlayerCard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar6 = *(long *)&SunsetCourt_PlayerCard_TypeInfo.interfaceOffsets[4].offset;
		if (lVar6 == 0) {
		LAB_029ecec4:
			ThrowNullReferenceException();
		}
		if ((frame < 1) || (iVar1 = *(int *)(lVar6 + 0x18), iVar1 <= frame)) {
			return 0x0;
		}
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar6 = *(long *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset;
		if ((lVar6 == 0) || (*(int *)(lVar6 + 0x18) != iVar1)) {
			uVar4 = func_0x02614ff8(UnityEngine_Sprite___TypeInfo,iVar1);
			pSVar2 = SunsetCourt_CardArt_TypeInfo;
			*(undefined8 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset = uVar4;
			func_0x02614f88(&pSVar2.interfaceOffsets.offset,uVar4);
			lVar6 = *(long *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset;
			if (lVar6 == 0) goto LAB_029ecec4;
		}
		if ((uint)frame < *(uint *)(lVar6 + 0x18)) {
			x = *(UnityEngine_Object_o **)(lVar6 + uVar7 * 8 + 0x20);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				method_00 = &pUStack_38;
				bVar3 = SunsetCourt_CardArt.Pixels(frame + 100,spread,(UnityEngine_Color32_array **)method_00,in_x3);
				if (bVar3) {
					lVar6 = *(long *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset;
					pUVar5 = SunsetCourt_CardArt.FrameSprite(frame,pUStack_38,method_00);
					if (lVar6 == 0) goto LAB_029ecec4;
					if (*(uint *)(lVar6 + 0x18) <= (uint)frame) goto LAB_029ecec8;
					*(UnityEngine_Sprite_o **)(lVar6 + uVar7 * 8 + 0x20) = pUVar5;
					func_0x02614f88();
				}
			}
			lVar6 = *(long *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset;
			if (lVar6 == 0) goto LAB_029ecec4;
			if ((uint)frame < *(uint *)(lVar6 + 0x18)) {
				return *(UnityEngine_Sprite_o **)(lVar6 + uVar7 * 8 + 0x20);
			}
		}
		LAB_029ecec8:
		ThrowIndexOutOfRangeException();
	}

	public static bool BannerDrawn(int style)
	{
		long lVar1;
		undefined4 uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		undefined8 *puVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar8;
		long lVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		long lVar11;
		undefined8 uVar12;
		long lVar13;
		Il2CppClass *pIVar14;
		ulong uVar15;
		int *piVar16;
		UnityEngine_Object_o *x;
		long *plVar17;
		int iVar18;
		uint uVar19;

		if (style < 1) {
			return true;
		}
		if (*(int *)&SunsetCourt_PlayerCard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerCard_TypeInfo,method);
			method = extraout_x1_00;
		}
		lVar9 = *(long *)&SunsetCourt_PlayerCard_TypeInfo.interfaceOffsets[3].offset;
		if (lVar9 != 0) {
			if (*(int *)(lVar9 + 0x18) <= style) {
				return true;
			}
			if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				method = extraout_x1_01;
			}
			pIVar10 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			pIVar14 = pIVar10.interfaceType;
			if ((pIVar14 != null) && (style < (int)*(uint *)&pIVar14.namespaze)) {
				x = (&(pIVar14.byval_arg).data)[(uint)style];
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo,method);
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					return true;
				}
				pIVar10 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			}
			pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
			lVar9 = *(long *)&pIVar10[3].offset;
			if (lVar9 != 0) {
				if (*(long *)(lVar9 + 0x10) != 0) {
					iVar6 = FUN_045a77f4(lVar9,style, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x38) + 0x98));
					lVar11 = *(long *)(lVar9 + 0x10);
					if (lVar11 == 0) {
		LAB_045a77f0:
						ThrowNullReferenceException();
					}
					uVar19 = *(uint *)(lVar11 + 0x18);
					iVar18 = 0;
					if (uVar19 != 0) {
						iVar18 = iVar6 / (int)uVar19;
					}
					uVar3 = iVar6 - iVar18 * uVar19;
					if (uVar19 <= uVar3) {
		LAB_045a77b0:
						ThrowIndexOutOfRangeException();
					}
					uVar19 = *(int *)(lVar11 + (ulong)uVar3 * 4 + 0x20) - 1;
					if (-1 < (int)uVar19) {
						lVar11 = *(long *)(lVar9 + 0x18);
						if (lVar11 == 0) goto LAB_045a77f0;
						uVar12 = *(undefined8 *)(lVar11 + 0x18);
						iVar18 = 0;
						lVar1 = lVar11 + 0x20;
						do {
							if ((uint)uVar12 <= uVar19) goto LAB_045a77b0;
							if (*(int *)(lVar1 + (ulong)uVar19 * 0xc) == iVar6) {
								plVar17 = *(long **)(lVar9 + 0x30);
								if (plVar17 == (long *)0x0) goto LAB_045a77f0;
								lVar8 = *(long *)(*(long *)(pMVar4 + 0x38) + 0xa0);
								uVar2 = *(undefined4 *)(lVar1 + (ulong)uVar19 * 0xc + 8);
								if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
									lVar8 = func_0x02650e4c(lVar8);
								}
								lVar13 = *plVar17;
								uVar15 = (ulong)*(ushort *)(lVar13 + 0x126);
								if (uVar15 != 0) {
									piVar16 = (int *)(*(long *)(lVar13 + 0x90) + 8);
									do {
										if (*(long *)(piVar16 + -2) == lVar8) {
											puVar7 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x130);
											goto LAB_045a7740;
										}
										uVar15 = uVar15 - 1;
										piVar16 = piVar16 + 4;
									} while (uVar15 != 0);
								}
								puVar7 = (undefined8 *)func_0x0265150c(plVar17,lVar8,0);
		LAB_045a7740:
								uVar15 = (*(code *)*puVar7)(plVar17,uVar2,style,puVar7[1]);
								if ((uVar15 & 1) != 0) {
									return true;
								}
								uVar12 = *(undefined8 *)(lVar11 + 0x18);
							}
							if ((int)(uint)uVar12 <= iVar18) {
								func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
								this = func_0x02615454();
								message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02615078(this,pMVar4);
							}
							if ((uint)uVar12 <= uVar19) goto LAB_045a77b0;
							iVar18 = iVar18 + 1;
							uVar19 = *(uint *)(lVar1 + (ulong)uVar19 * 0xc + 4);
						} while (-1 < (int)uVar19);
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool FrameDrawn(int frame)
	{
		long lVar1;
		undefined4 uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		undefined8 *puVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar8;
		long lVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		long lVar11;
		undefined8 uVar12;
		long lVar13;
		ulong uVar14;
		int *piVar15;
		UnityEngine_Object_o *x;
		long *plVar16;
		int iVar17;
		uint uVar18;

		if (frame < 1) {
			return true;
		}
		if (*(int *)&SunsetCourt_PlayerCard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerCard_TypeInfo,method);
			method = extraout_x1_00;
		}
		lVar9 = *(long *)&SunsetCourt_PlayerCard_TypeInfo.interfaceOffsets[4].offset;
		if (lVar9 != 0) {
			if (*(int *)(lVar9 + 0x18) <= frame) {
				return true;
			}
			if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				method = extraout_x1_01;
			}
			pIVar10 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			lVar9 = *(long *)&pIVar10.offset;
			if ((lVar9 != 0) && (frame < (int)*(uint *)(lVar9 + 0x18))) {
				x = *(UnityEngine_Object_o **)(lVar9 + (ulong)(uint)frame * 8 + 0x20);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo,method);
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					return true;
				}
				pIVar10 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			}
			pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
			lVar9 = *(long *)&pIVar10[3].offset;
			if (lVar9 != 0) {
				if (*(long *)(lVar9 + 0x10) != 0) {
					iVar6 = FUN_045a77f4(lVar9,frame + 100, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x38) + 0x98));
					lVar11 = *(long *)(lVar9 + 0x10);
					if (lVar11 == 0) {
		LAB_045a77f0:
						ThrowNullReferenceException();
					}
					uVar18 = *(uint *)(lVar11 + 0x18);
					iVar17 = 0;
					if (uVar18 != 0) {
						iVar17 = iVar6 / (int)uVar18;
					}
					uVar3 = iVar6 - iVar17 * uVar18;
					if (uVar18 <= uVar3) {
		LAB_045a77b0:
						ThrowIndexOutOfRangeException();
					}
					uVar18 = *(int *)(lVar11 + (ulong)uVar3 * 4 + 0x20) - 1;
					if (-1 < (int)uVar18) {
						lVar11 = *(long *)(lVar9 + 0x18);
						if (lVar11 == 0) goto LAB_045a77f0;
						uVar12 = *(undefined8 *)(lVar11 + 0x18);
						iVar17 = 0;
						lVar1 = lVar11 + 0x20;
						do {
							if ((uint)uVar12 <= uVar18) goto LAB_045a77b0;
							if (*(int *)(lVar1 + (ulong)uVar18 * 0xc) == iVar6) {
								plVar16 = *(long **)(lVar9 + 0x30);
								if (plVar16 == (long *)0x0) goto LAB_045a77f0;
								lVar8 = *(long *)(*(long *)(pMVar4 + 0x38) + 0xa0);
								uVar2 = *(undefined4 *)(lVar1 + (ulong)uVar18 * 0xc + 8);
								if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
									lVar8 = func_0x02650e4c(lVar8);
								}
								lVar13 = *plVar16;
								uVar14 = (ulong)*(ushort *)(lVar13 + 0x126);
								if (uVar14 != 0) {
									piVar15 = (int *)(*(long *)(lVar13 + 0x90) + 8);
									do {
										if (*(long *)(piVar15 + -2) == lVar8) {
											puVar7 = (undefined8 *)(lVar13 + (long)*piVar15 * 0x10 + 0x130);
											goto LAB_045a7740;
										}
										uVar14 = uVar14 - 1;
										piVar15 = piVar15 + 4;
									} while (uVar14 != 0);
								}
								puVar7 = (undefined8 *)func_0x0265150c(plVar16,lVar8,0);
		LAB_045a7740:
								uVar14 = (*(code *)*puVar7)(plVar16,uVar2,frame + 100,puVar7[1]);
								if ((uVar14 & 1) != 0) {
									return true;
								}
								uVar12 = *(undefined8 *)(lVar11 + 0x18);
							}
							if ((int)(uint)uVar12 <= iVar17) {
								func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
								this = func_0x02615454();
								message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02615078(this,pMVar4);
							}
							if ((uint)uVar12 <= uVar18) goto LAB_045a77b0;
							iVar17 = iVar17 + 1;
							uVar18 = *(uint *)(lVar1 + (ulong)uVar18 * 0xc + 4);
						} while (-1 < (int)uVar18);
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_CardArt_c *pSVar1;
		Il2CppClass *obj;
		System_Collections_Generic_Queue_int__o *this;
		Il2CppClass *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		System_Collections_Generic_HashSet_T__o *__this_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		bool abStack_24 [4];

		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		abStack_24[0] = false;
		obj = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
		System_Threading_Monitor.Enter(obj,abStack_24);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		*(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) = *(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) + 1;
		this = *(System_Collections_Generic_Queue_int__o **)&pSVar1.interfaceOffsets[1].offset;
		System_Collections_Generic_Queue<int>.Clear(this,null);
		__this_00 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].interfaceType;
		System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(__this_00,null);
		__this_01 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
		if (__this_01 != null) {
			System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(__this_01,null);
			*(undefined1 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType = 0;
			if (abStack_24[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
			__this_02 = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].offset;
			System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(__this_02,null);
			pSVar1 = SunsetCourt_CardArt_TypeInfo;
			*(undefined4 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[4].interfaceType = 0xffffffff;
			SunsetCourt_CardArt.Drop(pSVar1.interfaceOffsets.interfaceType,method_00);
			SunsetCourt_CardArt.Drop(*(UnityEngine_Sprite_array **)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset,method_01);
			SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			func_0x02614f88(SunsetCourt_CardArt_TypeInfo.interfaceOffsets,0);
			pSVar1 = SunsetCourt_CardArt_TypeInfo;
			*(undefined8 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset = 0;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,0);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Forget()
	{
		SunsetCourt_CardArt_c *pSVar1;
		Il2CppClass *obj;
		System_Collections_Generic_Queue_int__o *this;
		Il2CppClass *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		System_Collections_Generic_HashSet_T__o *__this_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		bool abStack_24 [4];

		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		abStack_24[0] = false;
		obj = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
		System_Threading_Monitor.Enter(obj,abStack_24);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		*(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) = *(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) + 1;
		this = *(System_Collections_Generic_Queue_int__o **)&pSVar1.interfaceOffsets[1].offset;
		System_Collections_Generic_Queue<int>.Clear(this,null);
		__this_00 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].interfaceType;
		System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(__this_00,null);
		__this_01 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
		if (__this_01 != null) {
			System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(__this_01,null);
			*(undefined1 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType = 0;
			if (abStack_24[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
			__this_02 = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].offset;
			System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(__this_02,null);
			pSVar1 = SunsetCourt_CardArt_TypeInfo;
			*(undefined4 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[4].interfaceType = 0xffffffff;
			SunsetCourt_CardArt.Drop(pSVar1.interfaceOffsets.interfaceType,method_00);
			SunsetCourt_CardArt.Drop(*(UnityEngine_Sprite_array **)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset,method_01);
			SunsetCourt_CardArt_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			func_0x02614f88(SunsetCourt_CardArt_TypeInfo.interfaceOffsets,0);
			pSVar1 = SunsetCourt_CardArt_TypeInfo;
			*(undefined8 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets.offset = 0;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,0);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Drop(Sprite[] list)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Texture2D_o *x;
		ulong uVar5;
		UnityEngine_Object_o *x_00;
		ulong uVar6;

		if ((list != null) && (0 < (int)list.Length)) {
			uVar6 = 0;
			bVar3 = false;
			bVar2 = false;
			uVar5 = list.Length & 0xffffffff;
			do {
				x_00 = list[uVar6];
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar4 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar4) {
					x = UnityEngine_Sprite.get_texture(x_00);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar4 = UnityEngine_Application.get_isPlaying();
					if (bVar4) {
						UnityEngine_Object.Destroy(x_00);
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							UnityEngine_Object.Destroy(x);
						}
					}
					else {
						UnityEngine_Object.DestroyImmediate(x_00);
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							UnityEngine_Object.DestroyImmediate(x);
						}
					}
				}
				uVar1 = (uint)list.Length;
				uVar5 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		return;
	}

	private static bool Pixels(int key, bool spread, out Color32[] px)
	{
		System_Action_c *pSVar1;
		SunsetCourt_CardArt_c *pSVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_HashSet_int__o *pSVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		System_Collections_Generic_Queue_int__o *this;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		Il2CppClass *pIVar7;
		byte bVar8;
		byte bVar9;
		bool abStack_3c [4];
		Il2CppClass *pIStack_38;

		*px = 0x0;
		func_0x02614f88(px,0);
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar5 = *(System_Collections_Generic_HashSet_int__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].offset;
		bVar3 = System_Collections_Generic_HashSet<int>.Contains(pSVar5,key, Method_System_Collections_Generic_HashSet<int>_Contains__);
		if (bVar3) {
			return false;
		}
		abStack_3c[0] = false;
		pIStack_38 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
		System_Threading_Monitor.Enter(pIStack_38,abStack_3c);
		pSVar6 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
		bVar3 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(pSVar6,key,(System___Canon_o **)px,  Method_System_Collections_Generic_Dictionary<int,_Color32[]>_TryGetValue__);
		if (!bVar3) {
			pIVar7 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].interfaceType;
			bVar3 = System_Collections_Generic_HashSet<int>.Add(pIVar7,key, Method_System_Collections_Generic_HashSet<int>_Add__);
			if (bVar3) {
				this = *(System_Collections_Generic_Queue_int__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].offset;
				System_Collections_Generic_Queue<int>.Enqueue(this,key, Method_System_Collections_Generic_Queue<int>_Enqueue__);
				if (*(char *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType == '\0') {
					__this_00 =  func_0x02615454(SunsetCourt_CardArt_<>c__DisplayClass29_0_TypeInfo);
					System_Object.ctor(__this_00);
					pSVar2 = SunsetCourt_CardArt_TypeInfo;
					*(undefined1 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType = 1;
					pSVar1 = System_Action_TypeInfo;
					*(undefined4 *)&__this_00[1].klass = *(undefined4 *)((long)&pSVar2.interfaceOffsets[3].interfaceType + 4);
					__this_01 = func_0x02615454(pSVar1);
					System_Action.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_CardArt_<>c__DisplayClass29_0_<Pixels>b__0__);
					if (*(int *)&System_Threading_Tasks_Task_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					System_Threading_Tasks_Task.Run(__this_01);
				}
			}
			bVar8 = 0;
			bVar9 = 0;
			goto LAB_029eca68;
		}
		if (spread) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Application.get_isPlaying();
			if ((!bVar3) || (iVar4 = UnityEngine_Time.get_frameCount(), iVar4 != *(int *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[4].interfaceType)) goto LAB_029ec9cc;
			*px = 0x0;
			func_0x02614f88(px,0);
		}
		else {
		LAB_029ec9cc:
			pSVar6 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
			System_Collections_Generic_Dictionary<int,___Canon>.Remove(pSVar6,key,  Method_System_Collections_Generic_Dictionary<int,_Color32[]>_Remove__);
			pIVar7 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].interfaceType;
			System_Collections_Generic_HashSet<int>.Remove(pIVar7,key, Method_System_Collections_Generic_HashSet<int>_Remove__);
			if (*px != null) {
				iVar4 = UnityEngine_Time.get_frameCount();
				bVar8 = 1;
				bVar9 = 1;
				*(int *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[4].interfaceType = iVar4;
				goto LAB_029eca68;
			}
			pSVar5 = *(System_Collections_Generic_HashSet_int__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].offset;
			System_Collections_Generic_HashSet<int>.Add(pSVar5,key,Method_System_Collections_Generic_HashSet<int>_Add__);
		}
		bVar9 = 0;
		bVar8 = 1;
		LAB_029eca68:
		if (abStack_3c[0] != false) {
			System_Threading_Monitor.Exit(pIStack_38);
		}
		return (bool)(bVar8 & bVar9);
	}

	private static void Work(int mine)
	{
		bool bVar1;
		int key;
		System_Collections_Generic_Queue_int__o *this;
		UnityEngine_Color32_array *value;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		bool bVar3;
		int iVar4;
		bool abStack_6c [4];
		Il2CppClass *pIStack_68;

		pIStack_68 = 0x0;
		abStack_6c[0] = false;
		bVar1 = false;
		key = 0;
		do {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			abStack_6c[0] = false;
			pIStack_68 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
			System_Threading_Monitor.Enter(pIStack_68,abStack_6c);
			pIVar2 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets;
			if (*(int *)((long)&pIVar2[3].interfaceType + 4) == mine) {
				this = *(System_Collections_Generic_Queue_int__o **)&pIVar2[1].offset;
				if (*(int *)(this + 0x20) == 0) {
					*(undefined1 *)&pIVar2[3].interfaceType = 0;
					goto LAB_029ed7a4;
				}
				key = System_Collections_Generic_Queue<int>.Dequeue(this, Method_System_Collections_Generic_Queue<int>_Dequeue__);
				iVar4 = 6;
				method_00 = extraout_x1_00;
			}
			else {
		LAB_029ed7a4:
				iVar4 = 4;
				method_00 = extraout_x1;
			}
			if (abStack_6c[0] != false) {
				System_Threading_Monitor.Exit(pIStack_68);
				method_00 = extraout_x1_01;
			}
			if ((iVar4 != 6) && (iVar4 != 0)) {
				return;
			}
			value = SunsetCourt_CardArt.Draw(key,method_00);
			abStack_6c[0] = false;
			pIStack_68 = SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType;
			System_Threading_Monitor.Enter(pIStack_68,abStack_6c);
			if (*(int *)((long)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].interfaceType + 4) == mine) {
				__this_00 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset;
				System_Collections_Generic_Dictionary<int,___Canon>.set_Item(__this_00,key,value,  Method_System_Collections_Generic_Dictionary<int,_Color32[]>_set_Item__);
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if (abStack_6c[0] != false) {
				System_Threading_Monitor.Exit(pIStack_68);
			}
			if (!bVar3) {
				return;
			}
		} while( true );
	}

	private static Color32[] Draw(int key)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Color32_array *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		long lVar7;
		long lVar8;
		UnityEngine_Color32_o *pUVar9;
		long lVar10;
		float fVar11;
		double dVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		double dVar18;
		undefined1 auVar19 [16];
		UnityEngine_Color_o UVar20;
		double dStack_a8;

		if (99 < key) {
			if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
			}
			auVar19 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x13240);
			pMVar6 = auVar19._8_8_;
			pUVar5 = auVar19._0_8_;
			lVar7 = 0;
			lVar8 = 0;
			bVar1 = false;
			pUVar9 = pUVar5.m_Items;
			do {
				lVar10 = 0;
				fVar15 = (float)(int)lVar8 + 0.5 + -140.0;
				do {
					fVar17 = (float)(int)lVar10 + 0.5 + -140.0;
					fVar11 = fVar15 * fVar15 + fVar17 * fVar17;
					if ((11449.0 <= fVar11) && (fVar11 <= 20449.0)) {
						if (!bVar1) {
							if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								pMVar6 = extraout_x1_02;
							}
							bVar1 = true;
						}
						uVar13 = 0;
						UVar20 = SunsetCourt_CardArt.FramePixel(key + -100,fVar17,fVar15,pMVar6);
						iVar4 = func_0x02793148(UVar20.r,CONCAT44(uVar13,UVar20.g),UVar20.b,UVar20.a,0);
						(&pUVar9.rgba)[lVar10] = iVar4;
						pMVar6 = extraout_x1_03;
					}
					lVar10 = lVar10 + 1;
				} while (lVar10 != 0x118);
				lVar8 = lVar8 + 1;
				lVar7 = lVar7 + 0x118;
				pUVar9 = pUVar9 + 0x8c;
				if (lVar8 == 0x118) {
					return pUVar5;
				}
			} while( true );
		}
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
		}
		auVar19 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,63000);
		pMVar6 = auVar19._8_8_;
		pUVar5 = auVar19._0_8_;
		pUVar9 = pUVar5.m_Items + 0x7a3a;
		lVar8 = 0;
		bVar1 = false;
		lVar7 = 0xf474;
		do {
			lVar10 = 0;
			fVar11 = (float)(int)lVar8 + 0.5;
			fVar15 = ABS(fVar11 + -75.0) + -63.5;
			if (fVar15 <= 0.0) {
				fVar15 = 0.0;
			}
			bVar2 = true;
			if ((fVar11 <= 137.5) && (bVar2 = false, !NAN(fVar11))) {
				bVar2 = fVar11 < 12.5;
			}
			do {
				if (!bVar1) {
					if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						pMVar6 = extraout_x1_00;
					}
					bVar1 = true;
				}
				fVar16 = (float)(int)lVar10 + 0.5;
				fVar17 = SunsetCourt_CardArt.BannerInk(key,fVar16,fVar11,pMVar6);
				bVar3 = true;
				if ((fVar16 <= 407.5) && (bVar3 = false, !NAN(fVar16))) {
					bVar3 = fVar16 < 12.5;
				}
				if (bVar3 && bVar2) {
					fVar16 = ABS(fVar16 + -210.0) + -198.5;
					if (fVar16 <= 0.0) {
						fVar16 = 0.0;
					}
					fVar14 = (11.5 - SQRT(fVar15 * fVar15 + fVar16 * fVar16)) + 0.5;
					fVar16 = 0.0;
					if ((0.0 <= fVar14) && (fVar16 = fVar14, 1.0 < fVar14)) {
						fVar16 = 1.0;
					}
					fVar17 = fVar17 * fVar16;
				}
				fVar16 = 0.0;
				if ((0.0 <= fVar17) && (fVar16 = fVar17, 1.0 < fVar17)) {
					fVar16 = 1.0;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar18 = (double)(fVar16 * 255.0);
				dVar12 = (double)func_0x05c33aa0(dVar18,&dStack_a8);
				if (0.0 <= fVar16 * 255.0) {
					if (dVar12 == 0.5) {
						dVar12 = 1.0;
						goto LAB_029edcfc;
					}
					dVar18 = (double)(long)(dVar18 + 0.5);
				}
				else if (dVar12 == -0.5) {
					dVar12 = -1.0;
		LAB_029edcfc:
					dVar18 = dStack_a8;
					if (((long)dStack_a8 & 1U) != 0) {
						dVar18 = dStack_a8 + dVar12;
					}
				}
				else {
					dVar18 = (double)(long)(dVar18 + -0.5);
				}
				(&pUVar9.rgba)[lVar10] = (int)dVar18 << 0x18 | 0xffffff;
				lVar10 = lVar10 + 1;
				pMVar6 = extraout_x1_01;
			} while (lVar10 != 0x1a4);
			lVar7 = lVar7 + -0x1a4;
			pUVar9 = pUVar9 + -0xd2;
			lVar8 = lVar8 + 1;
			if (lVar8 == 0x96) {
				return pUVar5;
			}
		} while( true );
	}

	public static Color Ink(Color banner)
	{
		UnityEngine_Color_o UVar1;
		UnityEngine_Color_o UVar2;

		if (0.6 < banner.b * 0.0722 + banner.r * 0.2126 + banner.g * 0.7152) {
			UVar1.g = 0.05;
			UVar1.r = 0.03;
			UVar1.a = 0.92;
			UVar1.b = 0.13;
			return UVar1;
		}
		UVar2.g = 0.97;
		UVar2.r = 1.0;
		UVar2.a = 0.6;
		UVar2.b = 0.88;
		return UVar2;
	}

	private static float Smooth(float a, float b, float t)
	{
		float fVar1;
		float fVar2;

		fVar2 = (t - a) / (b - a);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static float Dist(float x, float y, float cx, float cy)
	{
		return SQRT((x - cx) * (x - cx) + (y - cy) * (y - cy));
	}

	private static float Line(float dist, float half)
	{
		float fVar1;
		float fVar2;

		fVar2 = (half - dist) + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1;
	}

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
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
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

	private static float Corner(float x, float y, float w, float h, float r)
	{
		undefined8 uVar1;
		float fVar2;
		float fVar3;

		uVar1 = NEON_fmaxnm(CONCAT44(ABS(y - h * 0.5) + (r - h * 0.5),ABS(x - w * 0.5) + (r - w * 0.5)),0, 4);
		fVar2 = (float)((ulong)uVar1 >> 0x20);
		fVar3 = (r - SQRT((float)uVar1 * (float)uVar1 + fVar2 * fVar2)) + 0.5;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		return fVar2;
	}

	private static Color32[] BannerPixels(int style)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Color32_array *pUVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		long lVar5;
		long lVar6;
		UnityEngine_Color32_o *pUVar7;
		long lVar8;
		float fVar9;
		float fVar10;
		double dVar11;
		float fVar12;
		float y;
		float fVar13;
		double dVar14;
		undefined1 auVar15 [16];
		double dStack_a8;

		auVar15 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,63000);
		method_00 = auVar15._8_8_;
		pUVar4 = auVar15._0_8_;
		pUVar7 = pUVar4.m_Items + 0x7a3a;
		lVar5 = 0;
		bVar1 = false;
		lVar6 = 0xf474;
		do {
			lVar8 = 0;
			y = (float)(int)lVar5 + 0.5;
			fVar9 = ABS(y + -75.0) + -63.5;
			if (fVar9 <= 0.0) {
				fVar9 = 0.0;
			}
			bVar2 = true;
			if ((y <= 137.5) && (bVar2 = false, !NAN(y))) {
				bVar2 = y < 12.5;
			}
			do {
				if (!bVar1) {
					if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1;
					}
					bVar1 = true;
				}
				fVar13 = (float)(int)lVar8 + 0.5;
				fVar10 = SunsetCourt_CardArt.BannerInk(style,fVar13,y,method_00);
				bVar3 = true;
				if ((fVar13 <= 407.5) && (bVar3 = false, !NAN(fVar13))) {
					bVar3 = fVar13 < 12.5;
				}
				if (bVar3 && bVar2) {
					fVar13 = ABS(fVar13 + -210.0) + -198.5;
					if (fVar13 <= 0.0) {
						fVar13 = 0.0;
					}
					fVar12 = (11.5 - SQRT(fVar9 * fVar9 + fVar13 * fVar13)) + 0.5;
					fVar13 = 0.0;
					if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
						fVar13 = 1.0;
					}
					fVar10 = fVar10 * fVar13;
				}
				fVar13 = 0.0;
				if ((0.0 <= fVar10) && (fVar13 = fVar10, 1.0 < fVar10)) {
					fVar13 = 1.0;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar14 = (double)(fVar13 * 255.0);
				dVar11 = (double)func_0x05c33aa0(dVar14,&dStack_a8);
				if (0.0 <= fVar13 * 255.0) {
					if (dVar11 == 0.5) {
						dVar11 = 1.0;
						goto LAB_029edcfc;
					}
					dVar14 = (double)(long)(dVar14 + 0.5);
				}
				else if (dVar11 == -0.5) {
					dVar11 = -1.0;
		LAB_029edcfc:
					dVar14 = dStack_a8;
					if (((long)dStack_a8 & 1U) != 0) {
						dVar14 = dStack_a8 + dVar11;
					}
				}
				else {
					dVar14 = (double)(long)(dVar14 + -0.5);
				}
				(&pUVar7.rgba)[lVar8] = (int)dVar14 << 0x18 | 0xffffff;
				lVar8 = lVar8 + 1;
				method_00 = extraout_x1_00;
			} while (lVar8 != 0x1a4);
			lVar6 = lVar6 + -0x1a4;
			pUVar7 = pUVar7 + -0xd2;
			lVar5 = lVar5 + 1;
			if (lVar5 == 0x96) {
				return pUVar4;
			}
		} while( true );
	}

	private static Sprite BannerSprite(int style, Color32[] px)
	{
		UnityEngine_Texture_o *this;
		System_String_o *pSVar1;
		UnityEngine_Object_o *__this_00;
		int iStack_24;

		iStack_24 = style;
		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x1a4,0x96,4,true);
		pSVar1 = System_Int32.ToString((int)&iStack_24);
		pSVar1 = System_String.Concat("CardBanner",pSVar1);
		if (this != null) {
			UnityEngine_Object.set_name(this,pSVar1);
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			UnityEngine_Texture2D.SetPixels32(this,px);
			UnityEngine_Texture2D.Apply(this,true,true);
			__this_00 =  UnityEngine_Sprite.Create(this, (UnityEngine_Rect_o)(ZEXT816(0x4316000043d20000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0);
			if (__this_00 != null) {
				UnityEngine_Object.set_hideFlags(__this_00,0x34);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private static float BannerInk(int style, float x, float y)
	{
		uint uVar1;
		SunsetCourt_CardArt_c *pSVar2;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		char cVar3;
		float fVar4;
		float fVar5;
		uint uVar6;
		int iVar7;
		uint uVar10;
		byte bVar12;
		int iVar11;
		ulong uVar8;
		undefined8 uVar9;
		undefined8 uVar13;
		float fVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;

		if (style < 4) {
			if (style == 1) {
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				}
				fVar17 = ((x * 0.55) / 420.0 + (y * 0.45) / 150.0 + -0.12) / 0.88;
				fVar4 = 0.0;
				if ((0.0 <= fVar17) && (fVar4 = fVar17, 1.0 < fVar17)) {
					fVar4 = 1.0;
				}
				fVar4 = fVar4 * fVar4 * (3.0 - (fVar4 + fVar4));
				fVar17 = 0.62;
			}
			else if (style == 2) {
				fVar17 = ((150.0 - y) * 0.6 + x) * 0.015625;
				fVar17 = fVar17 - (float)(int)fVar17;
				fVar4 = 0.0;
				if ((0.0 <= fVar17) && (fVar4 = fVar17, 1.0 < fVar17)) {
					fVar4 = 1.0;
				}
				fVar17 = (0.25 - ABS(fVar4 + -0.25)) * 64.0 * 0.857 + 0.5;
				fVar4 = 0.0;
				if ((0.0 <= fVar17) && (fVar4 = fVar17, 1.0 < fVar17)) {
					fVar4 = 1.0;
				}
				fVar17 = 0.3;
			}
			else {
				if (style != 3) {
					return 0.0;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088(System_Math_TypeInfo,method);
					iVar11 = (int)(float)(int)(x / 25.0);
					method = extraout_x1_03;
				}
				else {
					iVar11 = (int)(float)(int)(x / 25.0);
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088(System_Math_TypeInfo,method);
					method = extraout_x1_05;
				}
				if (((int)(float)(int)(y / 25.0) + iVar11 & 1U) != 0) {
					return 0.0;
				}
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				}
				fVar17 = (x / 420.0 + -0.06) / 0.84;
				fVar4 = 0.0;
				if ((0.0 <= fVar17) && (fVar4 = fVar17, 1.0 < fVar17)) {
					fVar4 = 1.0;
				}
				fVar4 = fVar4 * fVar4 * (3.0 - (fVar4 + fVar4));
				fVar17 = 0.4;
			}
		}
		else if (style < 6) {
			if (style == 4) {
				pSVar2 = SunsetCourt_CardArt_TypeInfo;
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					pSVar2 = func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				}
				fVar4 = SunsetCourt_CardArt.CourtLines(x,y,pSVar2);
				fVar17 = 0.85;
			}
			else {
				if (style != 5) {
					return 0.0;
				}
				fVar17 = (x + y) - (float)(int)((x + y) / 30.0) * 30.0;
				fVar4 = 0.0;
				if ((0.0 <= fVar17) && (fVar4 = fVar17, 30.0 < fVar17)) {
					fVar4 = 30.0;
				}
				fVar14 = (x - y) - (float)(int)((x - y) / 30.0) * 30.0;
				fVar17 = 0.0;
				if ((0.0 <= fVar14) && (fVar17 = fVar14, 30.0 < fVar14)) {
					fVar17 = 30.0;
				}
				if (30.0 - fVar4 <= fVar4) {
					fVar4 = 30.0 - fVar4;
				}
				if (30.0 - fVar17 <= fVar17) {
					fVar17 = 30.0 - fVar17;
				}
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				}
				fVar14 = (1.25 - fVar4 * 0.7071) + 0.5;
				fVar4 = 0.0;
				if ((0.0 <= fVar14) && (fVar4 = fVar14, 1.0 < fVar14)) {
					fVar4 = 1.0;
				}
				fVar14 = (1.25 - fVar17 * 0.7071) + 0.5;
				fVar17 = 0.0;
				if ((0.0 <= fVar14) && (fVar17 = fVar14, 1.0 < fVar14)) {
					fVar17 = 1.0;
				}
				if (fVar4 <= fVar17) {
					fVar4 = fVar17;
				}
				fVar17 = 0.55;
			}
		}
		else {
			if (style != 6) {
				if (style != 7) {
					return 0.0;
				}
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
				}
				fVar4 = (y - (x * -0.16 + 96.0)) / 34.0;
				fVar17 = -(fVar4 * fVar4);
				fVar4 = (float)func_0x05c33a20(fVar17);
				pSVar2 = SunsetCourt_CardArt_TypeInfo;
				if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
					pSVar2 = func_0x02615088();
				}
				fVar14 = SunsetCourt_CardArt.Noise(x / 34.0,y / 22.0,pSVar2);
				fVar5 = SunsetCourt_CardArt.Noise(x / 9.0 + 7.0,y / 9.0 + 3.0,method_00);
				fVar14 = (fVar4 * (fVar14 * 0.6 + fVar5 * 0.4 + 0.45) + -0.28) / 0.42;
				fVar4 = 0.0;
				if ((0.0 <= fVar14) && (fVar4 = fVar14, 1.0 < fVar14)) {
					fVar4 = 1.0;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					cVar3 = cRam000000000639d59c;
				}
				else {
					cVar3 = '\x01';
				}
				if (cVar3 == '\0') {
					func_0x02614fd4(&System_Math_TypeInfo);
					cRam000000000639d59c = '\x01';
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				iVar11 = (int)(float)(int)(x / 7.0) * 0x165667b1;
				fVar4 = fVar4 * fVar4 * (3.0 - (fVar4 + fVar4)) * 0.5;
				iVar7 = (int)(float)(int)(y / 7.0) * 0x27d4eb2f;
				uVar1 = (iVar7 + iVar11 ^ (uint)(iVar7 + iVar11) >> 0xd) * 0x4bf19f61;
				fVar17 = (float)func_0x05c33a20(fVar17 * 0.35);
				if (fVar17 * -0.22 + 0.965 < (float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777215.0) {
					uVar1 = iVar11 + iVar7 + 0xa581e850;
					uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
					uVar6 = iVar7 + iVar11 + 0xf0b6dbeb;
					uVar10 = iVar7 + iVar11 + 0xde685d77;
					bVar12 = (byte)(uVar6 >> 0x18);
					iVar11 = CONCAT13(bVar12,CONCAT12(bVar12 >> 5 ^ (byte)(uVar6 >> 0x10), CONCAT11((byte)((uVar6 >> 0xd) >> 8) ^ (byte)(uVar6 >> 8), (byte)(uVar6 >> 0xd) ^ (byte)uVar6)));
					bVar12 = (byte)(uVar10 >> 0x18);
					iVar7 = iVar11 * 0x4bf19f61;
					iVar11 = (int)(CONCAT17(bVar12,CONCAT16(bVar12 >> 5 ^ (byte)(uVar10 >> 0x10), CONCAT15((byte)((uVar10 >> 0xd) >> 8) ^ (byte)(uVar10 >> 8), CONCAT14((byte)(uVar10 >> 0xd) ^ (byte)uVar10,iVar11)))) >> 0x20) * 0x4bf19f61;
					uVar15 = NEON_fmov(0x3e800000,4);
					uVar8 = CONCAT44(iVar11,iVar7) & 0xffffff00ffffff;
					uVar9 = NEON_ucvtf((ulong)CONCAT16((char)(uVar8 >> 0x30), CONCAT15((byte)(uVar8 >> 0x28) ^ (byte)((uint)iVar11 >> 0x18), CONCAT14((byte)(uVar8 >> 0x20) ^ (byte)((uint)iVar11 >> 0x10), (uint)CONCAT12((char)(uVar8 >> 0x10), CONCAT11((byte)(uVar8 >> 8) ^ (byte)((uint) iVar7 >> 0x18), (byte)uVar8 ^ (byte)((uint)iVar7 >> 0x10)))))),4);
					uVar13 = NEON_scvtf(CONCAT44((int)(float)(int)(y / 7.0),(int)(float)(int)(x / 7.0)),4);
					uVar16 = NEON_fmov(0xc0e00000,4);
					fVar17 = x + ((float)uVar13 + (float)uVar15 + ((float)uVar9 / 16777215.0) * 0.5) * (float)uVar16;
					fVar14 = y + ((float)((ulong)uVar13 >> 0x20) + (float)((ulong)uVar15 >> 0x20) + ((float)((ulong)uVar9 >> 0x20) / 16777215.0) * 0.5) * (float)((ulong)uVar16 >> 0x20);
					fVar14 = ((((float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777215.0) * 1.6 + 0.8) - SQRT(fVar17 * fVar17 + fVar14 * fVar14)) + 0.5;
					fVar17 = 0.0;
					if ((0.0 <= fVar14) && (fVar17 = fVar14, 1.0 < fVar14)) {
						fVar17 = 1.0;
					}
					if (fVar4 <= fVar17 * 0.6) {
						fVar4 = fVar17 * 0.6;
					}
				}
				if (90.26104 <= y) {
					if (y <= 123.62296) {
						fVar17 = ABS(x + -85.868484);
					}
					else {
						fVar17 = SQRT((x + -85.868484) * (x + -85.868484) + (y + -123.62296) * (y + -123.62296)) + -1.2;
					}
				}
				else {
					fVar17 = 999.0;
				}
				fVar14 = (2.2 - fVar17) + 0.5;
				fVar17 = 0.0;
				if ((0.0 <= fVar14) && (fVar17 = fVar14, 1.0 < fVar14)) {
					fVar17 = 1.0;
				}
				if (74.9888 <= y) {
					if (y <= 122.40998) {
						fVar14 = ABS(x + -181.31998);
					}
					else {
						fVar14 = SQRT((x + -181.31998) * (x + -181.31998) + (y + -122.40998) * (y + -122.40998)) + -1.2;
					}
				}
				else {
					fVar14 = 999.0;
				}
				fVar5 = (2.2 - fVar14) + 0.5;
				fVar14 = 0.0;
				if ((0.0 <= fVar5) && (fVar14 = fVar5, 1.0 < fVar5)) {
					fVar14 = 1.0;
				}
				if (60.76522 <= y) {
					if (y <= 88.9994) {
						fVar5 = ABS(x + -270.21738);
					}
					else {
						fVar5 = SQRT((x + -270.21738) * (x + -270.21738) + (y + -88.9994) * (y + -88.9994)) + -1.2;
					}
				}
				else {
					fVar5 = 999.0;
				}
				fVar18 = (2.2 - fVar5) + 0.5;
				fVar5 = 0.0;
				if ((0.0 <= fVar18) && (fVar5 = fVar18, 1.0 < fVar18)) {
					fVar5 = 1.0;
				}
				if (47.219402 <= y) {
					if (y <= 84.78587) {
						fVar18 = ABS(x + -354.87875);
					}
					else {
						fVar18 = SQRT((x + -354.87875) * (x + -354.87875) + (y + -84.78587) * (y + -84.78587)) + -1.2;
					}
				}
				else {
					fVar18 = 999.0;
				}
				fVar19 = (2.2 - fVar18) + 0.5;
				fVar18 = 0.0;
				if ((0.0 <= fVar19) && (fVar18 = fVar19, 1.0 < fVar19)) {
					fVar18 = 1.0;
				}
				if (fVar4 <= fVar17 * 0.5) {
					fVar4 = fVar17 * 0.5;
				}
				if (fVar4 <= fVar14 * 0.5) {
					fVar4 = fVar14 * 0.5;
				}
				if (fVar4 <= fVar5 * 0.5) {
					fVar4 = fVar5 * 0.5;
				}
				if (fVar4 <= fVar18 * 0.5) {
					fVar4 = fVar18 * 0.5;
				}
				return fVar4;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088(System_Math_TypeInfo,method);
				method = extraout_x1_02;
			}
			fVar4 = 0.0;
			if (((int)(float)(int)(y / 13.0) & 1U) != 0) {
				fVar4 = 7.5;
			}
			fVar4 = fVar4 + ((float)(int)((x - fVar4) / 15.0) + 0.5) * 15.0;
			fVar17 = ((float)(int)(float)(int)(y / 13.0) + 0.5) * 13.0;
			if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_CardArt_TypeInfo,method);
			}
			fVar5 = ((fVar17 / -150.0 + 1.0) * 0.2 + (fVar4 * 0.8) / 420.0 + -0.05) / 0.95;
			fVar14 = 0.0;
			if ((0.0 <= fVar5) && (fVar14 = fVar5, 1.0 < fVar5)) {
				fVar14 = 1.0;
			}
			fVar14 = fVar14 * fVar14 * (3.0 - (fVar14 + fVar14)) * 6.4;
			if (fVar14 < 0.5) {
				return 0.0;
			}
			fVar17 = y - fVar17;
			fVar4 = x - fVar4;
			fVar17 = (fVar14 - SQRT(fVar17 * fVar17 + fVar4 * fVar4)) + 0.5;
			fVar4 = 0.0;
			if ((0.0 <= fVar17) && (fVar4 = fVar17, 1.0 < fVar17)) {
				fVar4 = 1.0;
			}
			fVar17 = 0.5;
		}
		return fVar4 * fVar17;
	}

	private static float CourtLines(float x, float y)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar1 = (1.5 - ABS(x + -12.0)) + 0.5;
		fVar3 = 0.0;
		if ((0.0 <= fVar1) && (fVar3 = fVar1, 1.0 < fVar1)) {
			fVar3 = 1.0;
		}
		fVar4 = y + -69.0;
		fVar1 = ABS(x + -70.0) + -58.0;
		fVar5 = ABS(fVar4) + -36.0;
		fVar2 = fVar1;
		if (fVar1 <= 0.0) {
			fVar2 = 0.0;
		}
		fVar6 = fVar5;
		if (fVar5 <= 0.0) {
			fVar6 = 0.0;
		}
		if (fVar1 <= fVar5) {
			fVar1 = fVar5;
		}
		fVar1 = (float)NEON_fminnm(fVar1,0);
		fVar2 = (1.5 - ABS(fVar1 + SQRT(fVar2 * fVar2 + fVar6 * fVar6))) + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		if (fVar3 <= fVar1) {
			fVar3 = fVar1;
		}
		fVar2 = fVar4 * fVar4;
		fVar5 = (1.5 - ABS(SQRT((x + -128.0) * (x + -128.0) + fVar2) + -36.0)) + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar5) && (fVar1 = fVar5, 1.0 < fVar5)) {
			fVar1 = 1.0;
		}
		if (fVar3 <= fVar1) {
			fVar3 = fVar1;
		}
		if (12.0 < x) {
			fVar5 = (1.5 - ABS(SQRT((x + -40.0) * (x + -40.0) + fVar2) + -150.0)) + 0.5;
			fVar1 = 0.0;
			if ((0.0 <= fVar5) && (fVar1 = fVar5, 1.0 < fVar5)) {
				fVar1 = 1.0;
			}
			if (fVar3 <= fVar1) {
				fVar3 = fVar1;
			}
		}
		fVar5 = (1.5 - ABS(SQRT((x + -31.0) * (x + -31.0) + fVar2) + -7.0)) + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar5) && (fVar1 = fVar5, 1.0 < fVar5)) {
			fVar1 = 1.0;
		}
		if (fVar3 <= fVar1) {
			fVar3 = fVar1;
		}
		if (ABS(fVar4) < 13.0) {
			fVar4 = (1.5 - ABS(x + -21.0)) + 0.5;
			fVar1 = 0.0;
			if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
				fVar1 = 1.0;
			}
			if (fVar3 <= fVar1) {
				fVar3 = fVar1;
			}
		}
		fVar2 = (1.5 - ABS(SQRT((x + -424.0) * (x + -424.0) + fVar2) + -46.0)) + 0.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		if (fVar3 <= fVar1) {
			fVar3 = fVar1;
		}
		return fVar3;
	}

	private static float Spray(float x, float y)
	{
		uint uVar1;
		SunsetCourt_CardArt_c *method_00;
		MethodInfo *method_01;
		char cVar2;
		float fVar3;
		float fVar4;
		uint uVar5;
		int iVar6;
		uint uVar9;
		byte bVar11;
		int iVar10;
		ulong uVar7;
		undefined8 uVar8;
		undefined8 uVar12;
		float fVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;

		fVar13 = (y - (x * -0.16 + 96.0)) / 34.0;
		fVar18 = -(fVar13 * fVar13);
		fVar13 = (float)func_0x05c33a20(fVar18,method);
		method_00 = SunsetCourt_CardArt_TypeInfo;
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar3 = SunsetCourt_CardArt.Noise(x / 34.0,y / 22.0,method_00);
		fVar4 = SunsetCourt_CardArt.Noise(x / 9.0 + 7.0,y / 9.0 + 3.0,method_01);
		fVar3 = (fVar13 * (fVar3 * 0.6 + fVar4 * 0.4 + 0.45) + -0.28) / 0.42;
		fVar13 = 0.0;
		if ((0.0 <= fVar3) && (fVar13 = fVar3, 1.0 < fVar3)) {
			fVar13 = 1.0;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			cVar2 = cRam000000000639d59c;
		}
		else {
			cVar2 = '\x01';
		}
		if (cVar2 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo);
			cRam000000000639d59c = '\x01';
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar10 = (int)(float)(int)(x / 7.0) * 0x165667b1;
		fVar13 = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13)) * 0.5;
		iVar6 = (int)(float)(int)(y / 7.0) * 0x27d4eb2f;
		uVar1 = (iVar6 + iVar10 ^ (uint)(iVar6 + iVar10) >> 0xd) * 0x4bf19f61;
		fVar18 = (float)func_0x05c33a20(fVar18 * 0.35);
		if (fVar18 * -0.22 + 0.965 < (float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777215.0) {
			uVar1 = iVar10 + iVar6 + 0xa581e850;
			uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
			uVar5 = iVar6 + iVar10 + 0xf0b6dbeb;
			uVar9 = iVar6 + iVar10 + 0xde685d77;
			bVar11 = (byte)(uVar5 >> 0x18);
			iVar10 = CONCAT13(bVar11,CONCAT12(bVar11 >> 5 ^ (byte)(uVar5 >> 0x10), CONCAT11((byte)((uVar5 >> 0xd) >> 8) ^ (byte)(uVar5 >> 8), (byte)(uVar5 >> 0xd) ^ (byte)uVar5)));
			bVar11 = (byte)(uVar9 >> 0x18);
			iVar6 = iVar10 * 0x4bf19f61;
			iVar10 = (int)(CONCAT17(bVar11,CONCAT16(bVar11 >> 5 ^ (byte)(uVar9 >> 0x10), CONCAT15((byte)((uVar9 >> 0xd) >> 8) ^ (byte)(uVar9 >> 8), CONCAT14((byte)(uVar9 >> 0xd) ^ (byte)uVar9, iVar10)))) >> 0x20) * 0x4bf19f61;
			uVar14 = NEON_fmov(0x3e800000,4);
			uVar7 = CONCAT44(iVar10,iVar6) & 0xffffff00ffffff;
			uVar8 = NEON_ucvtf((ulong)CONCAT16((char)(uVar7 >> 0x30), CONCAT15((byte)(uVar7 >> 0x28) ^ (byte)((uint)iVar10 >> 0x18),CONCAT14((byte)(uVar7 >> 0x20) ^ (byte)((uint)iVar10 >> 0x10), (uint)CONCAT12((char)(uVar7 >> 0x10), CONCAT11((byte)(uVar7 >> 8) ^ (byte)((uint) iVar6 >> 0x18), (byte)uVar7 ^ (byte)((uint)iVar6 >> 0x10)))))),4);
			uVar12 = NEON_scvtf(CONCAT44((int)(float)(int)(y / 7.0),(int)(float)(int)(x / 7.0)),4);
			uVar15 = NEON_fmov(0xc0e00000,4);
			fVar18 = x + ((float)uVar12 + (float)uVar14 + ((float)uVar8 / 16777215.0) * 0.5) * (float)uVar15;
			fVar3 = y + ((float)((ulong)uVar12 >> 0x20) + (float)((ulong)uVar14 >> 0x20) + ((float)((ulong)uVar8 >> 0x20) / 16777215.0) * 0.5) * (float)((ulong)uVar15 >> 0x20);
			fVar3 = ((((float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777215.0) * 1.6 + 0.8) - SQRT(fVar18 * fVar18 + fVar3 * fVar3)) + 0.5;
			fVar18 = 0.0;
			if ((0.0 <= fVar3) && (fVar18 = fVar3, 1.0 < fVar3)) {
				fVar18 = 1.0;
			}
			if (fVar13 <= fVar18 * 0.6) {
				fVar13 = fVar18 * 0.6;
			}
		}
		if (90.26104 <= y) {
			if (y <= 123.62296) {
				fVar18 = ABS(x + -85.868484);
			}
			else {
				fVar18 = SQRT((x + -85.868484) * (x + -85.868484) + (y + -123.62296) * (y + -123.62296)) + -1.2;
			}
		}
		else {
			fVar18 = 999.0;
		}
		fVar3 = (2.2 - fVar18) + 0.5;
		fVar18 = 0.0;
		if ((0.0 <= fVar3) && (fVar18 = fVar3, 1.0 < fVar3)) {
			fVar18 = 1.0;
		}
		if (74.9888 <= y) {
			if (y <= 122.40998) {
				fVar3 = ABS(x + -181.31998);
			}
			else {
				fVar3 = SQRT((x + -181.31998) * (x + -181.31998) + (y + -122.40998) * (y + -122.40998)) + -1.2;
			}
		}
		else {
			fVar3 = 999.0;
		}
		fVar4 = (2.2 - fVar3) + 0.5;
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
			fVar3 = 1.0;
		}
		if (60.76522 <= y) {
			if (y <= 88.9994) {
				fVar4 = ABS(x + -270.21738);
			}
			else {
				fVar4 = SQRT((x + -270.21738) * (x + -270.21738) + (y + -88.9994) * (y + -88.9994)) + -1.2;
			}
		}
		else {
			fVar4 = 999.0;
		}
		fVar16 = (2.2 - fVar4) + 0.5;
		fVar4 = 0.0;
		if ((0.0 <= fVar16) && (fVar4 = fVar16, 1.0 < fVar16)) {
			fVar4 = 1.0;
		}
		if (47.219402 <= y) {
			if (y <= 84.78587) {
				fVar16 = ABS(x + -354.87875);
			}
			else {
				fVar16 = SQRT((x + -354.87875) * (x + -354.87875) + (y + -84.78587) * (y + -84.78587)) + -1.2;
			}
		}
		else {
			fVar16 = 999.0;
		}
		fVar17 = (2.2 - fVar16) + 0.5;
		fVar16 = 0.0;
		if ((0.0 <= fVar17) && (fVar16 = fVar17, 1.0 < fVar17)) {
			fVar16 = 1.0;
		}
		if (fVar13 <= fVar18 * 0.5) {
			fVar13 = fVar18 * 0.5;
		}
		if (fVar13 <= fVar3 * 0.5) {
			fVar13 = fVar3 * 0.5;
		}
		if (fVar13 <= fVar4 * 0.5) {
			fVar13 = fVar4 * 0.5;
		}
		if (fVar13 <= fVar16 * 0.5) {
			fVar13 = fVar16 * 0.5;
		}
		return fVar13;
	}

	private static Color32[] FramePixels(int frame)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Color32_array *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		long lVar4;
		long lVar5;
		UnityEngine_Color32_o *pUVar6;
		long lVar7;
		float fVar8;
		float dy;
		float dx;
		UnityEngine_Color_o UVar9;
		undefined1 auVar10 [16];

		auVar10 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x13240);
		method_00 = auVar10._8_8_;
		pUVar3 = auVar10._0_8_;
		lVar4 = 0;
		lVar5 = 0;
		bVar1 = false;
		pUVar6 = pUVar3.m_Items;
		do {
			lVar7 = 0;
			dy = (float)(int)lVar5 + 0.5 + -140.0;
			do {
				dx = (float)(int)lVar7 + 0.5 + -140.0;
				fVar8 = dy * dy + dx * dx;
				if ((11449.0 <= fVar8) && (fVar8 <= 20449.0)) {
					if (!bVar1) {
						if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							method_00 = extraout_x1;
						}
						bVar1 = true;
					}
					UVar9 = SunsetCourt_CardArt.FramePixel(frame,dx,dy,method_00);
					iVar2 = func_0x02793148(UVar9.r,UVar9.g,UVar9.b,UVar9.a,0);
					(&pUVar6.rgba)[lVar7] = iVar2;
					method_00 = extraout_x1_00;
				}
				lVar7 = lVar7 + 1;
			} while (lVar7 != 0x118);
			lVar5 = lVar5 + 1;
			lVar4 = lVar4 + 0x118;
			pUVar6 = pUVar6 + 0x8c;
			if (lVar5 == 0x118) {
				return pUVar3;
			}
		} while( true );
	}

	private static Sprite FrameSprite(int frame, Color32[] px)
	{
		UnityEngine_Texture_o *this;
		System_String_o *pSVar1;
		UnityEngine_Object_o *__this_00;
		int iStack_24;

		iStack_24 = frame;
		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x118,0x118,4,true);
		pSVar1 = System_Int32.ToString((int)&iStack_24);
		pSVar1 = System_String.Concat("CardFrame",pSVar1);
		if (this != null) {
			UnityEngine_Object.set_name(this,pSVar1);
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			UnityEngine_Texture2D.SetPixels32(this,px);
			UnityEngine_Texture2D.Apply(this,true,true);
			__this_00 =  UnityEngine_Sprite.Create(this, (UnityEngine_Rect_o)(ZEXT816(0x438c0000438c0000) << 0x40), (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0);
			if (__this_00 != null) {
				UnityEngine_Object.set_hideFlags(__this_00,0x34);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private static Color FramePixel(int frame, float dx, float dy)
	{
		undefined1 auVar1 [12];
		ulong uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		uint uVar6;
		undefined1 auVar7 [12];
		undefined1 auVar8 [16];
		undefined1 auVar9 [16];
		undefined1 auVar10 [16];
		float fVar11;
		undefined8 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Color_o UVar18;
		undefined1 auVar19 [16];

		uVar2 = (ulong)(uint)frame;
		fVar16 = SQRT(dx * dx + dy * dy);
		func_0x05c33a40(uVar2,method);
		if (frame == 4) {
			func_0x05c33a30();
			fVar3 = (float)func_0x05c33a90();
			fVar4 = (float)func_0x05c33a30();
			fVar3 = (fVar4 * 0.38 + 0.62) * fVar3 * 12.0 + 127.0;
		}
		else {
			fVar3 = 133.0;
		}
		fVar13 = (fVar16 + -116.0) / (fVar3 + -116.0);
		fVar4 = 0.0;
		if ((0.0 <= fVar13) && (fVar4 = fVar13, 1.0 < fVar13)) {
			fVar4 = 1.0;
		}
		fVar11 = fVar16 + -116.0 + 0.5;
		fVar13 = 0.0;
		if ((0.0 <= fVar11) && (fVar13 = fVar11, 1.0 < fVar11)) {
			fVar13 = 1.0;
		}
		fVar11 = (fVar3 - fVar16) + 0.5;
		fVar3 = 0.0;
		if ((0.0 <= fVar11) && (fVar3 = fVar11, 1.0 < fVar11)) {
			fVar3 = 1.0;
		}
		fVar5 = (dy / 133.0) * 0.5 + 0.5;
		fVar11 = 0.0;
		if ((0.0 <= fVar5) && (fVar11 = fVar5, 1.0 < fVar5)) {
			fVar11 = 1.0;
		}
		fVar5 = (float)func_0x05c33a30();
		if (*(int *)&SunsetCourt_CardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar14 = (fVar4 + -0.05) / 0.120000005;
		fVar17 = 0.0;
		if ((0.0 <= fVar14) && (fVar17 = fVar14, 1.0 < fVar14)) {
			fVar17 = 1.0;
		}
		fVar15 = (fVar4 + -0.83) / 0.120000005;
		fVar14 = 0.0;
		if ((0.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
			fVar14 = 1.0;
		}
		fVar15 = fVar17 * fVar17 * (3.0 - (fVar17 + fVar17)) * (1.0 - fVar14 * fVar14 * (3.0 - (fVar14 + fVar14)));
		fVar14 = 0.0;
		fVar17 = 0.0;
		if ((0.0 <= fVar15) && (fVar17 = fVar15, 1.0 < fVar15)) {
			fVar17 = 1.0;
		}
		fVar13 = fVar13 * fVar3;
		fVar17 = fVar17 * 0.39999998 + 0.6;
		fVar3 = fVar13;
		if (frame < 4) {
			if (frame != 1) {
				if (frame == 2) {
					fVar16 = (float)func_0x05c33a30();
					fVar4 = (fVar16 * 0.5 + 0.5 + -0.15) / 0.70000005;
					fVar16 = 0.0;
					if ((0.0 <= fVar4) && (fVar16 = fVar4, 1.0 < fVar4)) {
						fVar16 = 1.0;
					}
					fVar4 = fVar16 * fVar16 * (3.0 - (fVar16 + fVar16));
					fVar16 = 0.0;
					if ((0.0 <= fVar4) && (fVar16 = fVar4, 1.0 < fVar4)) {
						fVar16 = 1.0;
					}
					fVar5 = fVar5 * fVar5 * 0.3;
					fVar4 = fVar16 * 0.69803923 + 0.22745098;
					fVar13 = fVar16 * 0.6823529 + 0.25882354;
					fVar15 = fVar16 * 0.6431372 + 0.32941177;
					fVar16 = 0.0;
					if ((0.0 <= fVar5) && (fVar16 = fVar5, 1.0 < fVar5)) {
						fVar16 = 1.0;
					}
					auVar19 = NEON_fmov(0x3f800000,4);
					fVar14 = (fVar4 + (auVar19._0_4_ - fVar4) * fVar16) * fVar17;
					fVar11 = (fVar13 + (auVar19._4_4_ - fVar13) * fVar16) * fVar17;
					fVar17 = (fVar15 + (auVar19._8_4_ - fVar15) * fVar16) * fVar17;
				}
				else {
					fVar11 = 0.0;
					fVar17 = 0.0;
					fVar3 = 0.0;
					if (frame == 3) {
						fVar16 = (2.6 - ABS(fVar16 + -125.0)) + 0.5;
						fVar3 = 0.0;
						if ((0.0 <= fVar16) && (fVar3 = fVar16, 1.0 < fVar16)) {
							fVar3 = 1.0;
						}
						fVar4 = (float)func_0x05c33a20();
						fVar16 = (float)func_0x05c33a30();
						fVar13 = fVar16 * 0.5 + 0.5;
						fVar16 = 0.0;
						if ((0.0 <= fVar13) && (fVar16 = fVar13, 1.0 < fVar13)) {
							fVar16 = 1.0;
						}
						fVar14 = fVar16 * 0.84313726 + 0.15686275;
						fVar11 = 0.9019608 - fVar16 * 0.62745094;
						fVar17 = 1.0 - fVar16 * 0.17647058;
						fVar13 = fVar3 * 0.8;
						fVar16 = 0.0;
						if ((0.0 <= fVar13) && (fVar16 = fVar13, 1.0 < fVar13)) {
							fVar16 = 1.0;
						}
						auVar19 = NEON_fmov(0x3f800000,4);
						if (fVar3 <= fVar4 * 0.7) {
							fVar3 = fVar4 * 0.7;
						}
						fVar14 = fVar14 + (auVar19._0_4_ - fVar14) * fVar16;
						fVar11 = fVar11 + (auVar19._4_4_ - fVar11) * fVar16;
						fVar17 = fVar17 + (auVar19._8_4_ - fVar17) * fVar16;
					}
				}
				goto LAB_029efb40;
			}
			fVar3 = (float)func_0x05c33a90();
			fVar16 = 0.0;
			if ((0.0 <= fVar3) && (fVar16 = fVar3, 1.0 < fVar3)) {
				fVar16 = 1.0;
			}
			fVar3 = fVar5 * fVar5 * 0.38 * (fVar11 * 0.6 + 0.4);
			fVar4 = fVar16 * 0.41176468 + 0.5882353;
			fVar11 = fVar16 * 0.47843137 + 0.36078432;
			fVar5 = fVar16 * 0.32941177 + 0.03137255;
			fVar16 = 0.0;
			if ((0.0 <= fVar3) && (fVar16 = fVar3, 1.0 < fVar3)) {
				fVar16 = 1.0;
			}
			auVar19 = NEON_fmov(0x3f800000,4);
			func_0x05c33a80();
			fVar3 = (float)func_0x05c33a90();
			fVar3 = fVar3 * 0.45;
			auVar7._0_4_ = fVar3 + fVar4 + (auVar19._0_4_ - fVar4) * fVar16;
			auVar7._4_4_ = fVar3 + fVar11 + (auVar19._4_4_ - fVar11) * fVar16;
			auVar7._8_4_ = fVar3 + fVar5 + (auVar19._8_4_ - fVar5) * fVar16;
		}
		else {
			if (frame - 5U < 2) {
				uVar6 = 0xffe26228;
				if (frame != 5) {
					uVar6 = 0xff1e6aee;
				}
				auVar19._4_4_ = 0;
				auVar19._0_4_ = uVar6;
				fVar13 = (float)(uVar6 & 0x1fe) / 255.0;
				auVar19._8_4_ = uVar6;
				auVar19._12_4_ = 0;
				auVar19 = NEON_ushl(auVar19,_UNK_0110db60,8);
				fVar14 = (fVar4 + -0.34) / 0.06999999;
				uVar12 = NEON_ucvtf(CONCAT44(auVar19._8_4_,auVar19._0_4_) & 0xff000000ff,4);
				fVar11 = (float)uVar12 / 255.0;
				fVar5 = (float)((ulong)uVar12 >> 0x20) / 255.0;
				fVar16 = 0.0;
				if ((0.0 <= fVar14) && (fVar16 = fVar14, 1.0 < fVar14)) {
					fVar16 = 1.0;
				}
				fVar15 = (fVar4 + -0.59) / 0.07000005;
				fVar14 = 0.0;
				if ((0.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
					fVar14 = 1.0;
				}
				NEON_fmov(0x3f800000,4);
				uVar6 = -(uint)(fVar4 < 0.5);
				fVar4 = fVar16 * fVar16 * (3.0 - (fVar16 + fVar16)) * (1.0 - fVar14 * fVar14 * (3.0 - (fVar14 + fVar14)));
				fVar13 = (float)((uint)fVar13 ^ ((uint)fVar13 ^ (uint)(fVar13 * 0.62)) & uVar6);
				fVar11 = (float)((uint)fVar11 ^ ((uint)fVar11 ^ (uint)(fVar11 * 0.62)) & uVar6);
				fVar5 = (float)((uint)fVar5 ^ ((uint)fVar5 ^ (uint)(fVar5 * 0.62)) & uVar6);
				fVar16 = 0.0;
				if ((0.0 <= fVar4) && (fVar16 = fVar4, 1.0 < fVar4)) {
					fVar16 = 1.0;
				}
				fVar14 = (fVar13 + (0.96862745 - fVar13) * fVar16) * fVar17;
				fVar11 = (fVar11 + (0.93333334 - fVar11) * fVar16) * fVar17;
				fVar17 = (fVar5 + (0.83137256 - fVar5) * fVar16) * fVar17;
				goto LAB_029efb40;
			}
			fVar11 = 0.0;
			fVar17 = 0.0;
			fVar3 = 0.0;
			if (frame != 4) goto LAB_029efb40;
			if (0.45 <= fVar4) {
				fVar3 = (fVar4 + -0.45) / 0.55;
				fVar16 = 0.0;
				if ((0.0 <= fVar3) && (fVar16 = fVar3, 1.0 < fVar3)) {
					fVar16 = 1.0;
				}
				NEON_fmov(0x3f800000,4);
				auVar7._0_4_ = 1.0 - fVar16 * 0.19215685;
				auVar7._4_4_ = 0.5411765 - fVar16 * 0.3686275;
				auVar7._8_4_ = 0.14117648 - fVar16 * 0.031372555;
			}
			else {
				fVar3 = fVar4 / 0.45;
				fVar16 = 0.0;
				if ((0.0 <= fVar3) && (fVar16 = fVar3, 1.0 < fVar3)) {
					fVar16 = 1.0;
				}
				auVar8._0_4_ = fVar16 * 0.0;
				auVar8._4_4_ = fVar16 * 0.35294116;
				auVar8._8_4_ = fVar16 * 0.29019606;
				auVar8._12_4_ = fVar16 * 0.0;
				auVar19 = NEON_fmov(0x3f800000,4);
				auVar1._4_8_ = auVar8._8_8_;
				auVar1._0_4_ = 0.89411765 - auVar8._4_4_;
				auVar9._0_8_ = auVar1._0_8_ << 0x20;
				auVar9._8_4_ = 0.43137255 - auVar8._8_4_;
				auVar9._12_4_ = 0.0 - auVar8._12_4_;
				auVar10._4_12_ = auVar9._4_12_;
				auVar10._0_4_ = auVar8._0_4_ + auVar19._0_4_;
				auVar7 = auVar10._0_12_;
			}
			fVar4 = fVar4 / 0.12;
			fVar16 = 0.0;
			if ((0.0 <= fVar4) && (fVar16 = fVar4, 1.0 < fVar4)) {
				fVar16 = 1.0;
			}
			fVar3 = fVar16 * fVar16 * (3.0 - (fVar16 + fVar16));
			fVar16 = 0.0;
			if ((0.0 <= fVar3) && (fVar16 = fVar3, 1.0 < fVar3)) {
				fVar16 = 1.0;
			}
			fVar17 = fVar16 * 0.3 + 0.7;
		}
		fVar14 = auVar7._0_4_ * fVar17;
		fVar11 = auVar7._4_4_ * fVar17;
		fVar17 = auVar7._8_4_ * fVar17;
		fVar3 = fVar13;
		LAB_029efb40:
		UVar18.g = fVar11;
		UVar18.r = fVar14;
		UVar18.a = fVar3;
		UVar18.b = fVar17;
		return UVar18;
	}

	private static void .cctor()
	{
		SunsetCourt_CardArt_c *pSVar1;
		Il2CppClass *pIVar2;
		System_Collections_Generic_Queue_int__o *this;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		System_Collections_Generic_HashSet_int__o *__this_01;

		pIVar2 = func_0x02615454(object_TypeInfo);
		System_Object.ctor(pIVar2);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].interfaceType = pIVar2;
		func_0x02614f88(pSVar1.interfaceOffsets + 1,pIVar2);
		this =  func_0x02615454(System_Collections_Generic_Queue<int>_TypeInfo);
		System_Collections_Generic_Queue<int>.ctor(this,Method_System_Collections_Generic_Queue<int>__ctor__);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		*(System_Collections_Generic_Queue_int__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[1].offset = this;
		func_0x02614f88(&pSVar1.interfaceOffsets[1].offset,this);
		pIVar2 = func_0x02615454(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pIVar2, Method_System_Collections_Generic_HashSet<int>__ctor__);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].interfaceType = pIVar2;
		func_0x02614f88(pSVar1.interfaceOffsets + 2,pIVar2);
		__this_00 =  func_0x02615454(System_Collections_Generic_Dictionary<int,_Color32[]>_TypeInfo);
		System_Collections_Generic_Dictionary<int,___Canon>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_Color32[]>__ctor__);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[2].offset = __this_00;
		func_0x02614f88(&pSVar1.interfaceOffsets[2].offset,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(__this_01,Method_System_Collections_Generic_HashSet<int>__ctor__);
		pSVar1 = SunsetCourt_CardArt_TypeInfo;
		*(System_Collections_Generic_HashSet_int__o **) &SunsetCourt_CardArt_TypeInfo.interfaceOffsets[3].offset = __this_01;
		func_0x02614f88(&pSVar1.interfaceOffsets[3].offset,__this_01);
		*(undefined4 *)&SunsetCourt_CardArt_TypeInfo.interfaceOffsets[4].interfaceType = 0xffffffff;
		return;
	}
}

