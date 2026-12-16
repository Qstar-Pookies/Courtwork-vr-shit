// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class Style // TypeDefIndex: 2638
{
	// Fields
	private static readonly HashSet<string> maps; // 0x0

	// Methods

	public static bool V3(string scene)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		Il2CppClass *pIVar7;
		undefined8 *puVar8;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		long lVar9;
		char *pcVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		long *plVar15;
		int iVar16;

		bVar5 = System_String.IsNullOrEmpty(scene);
		if (bVar5) {
			return false;
		}
		if (scene != null) {
			bVar5 = System_String.EndsWith(scene,"_Quest");
			if (bVar5) {
				scene = System_String.Substring(scene,0,scene._stringLength + -6);
			}
			if (*(int *)&SunsetCourt_Style_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pMVar4 = Method_System_Collections_Generic_HashSet<string>_Contains__;
			pIVar7 = SunsetCourt_Style_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 != null) {
				if (pIVar7.name != (char *)0x0) {
					iVar6 = FUN_045d6e5c(pIVar7,scene, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x38) + 0x98));
					pcVar10 = pIVar7.name;
					if (pcVar10 == (char *)0x0) {
		LAB_045d2270:
						ThrowNullReferenceException();
					}
					uVar2 = *(uint *)(pcVar10 + 0x18);
					iVar16 = 0;
					if (uVar2 != 0) {
						iVar16 = iVar6 / (int)uVar2;
					}
					uVar3 = iVar6 - iVar16 * uVar2;
					if (uVar2 <= uVar3) {
		LAB_045d2230:
						ThrowIndexOutOfRangeException();
					}
					uVar2 = *(int *)(pcVar10 + (ulong)uVar3 * 4 + 0x20) - 1;
					if (-1 < (int)uVar2) {
						pcVar10 = pIVar7.namespaze;
						if (pcVar10 == (char *)0x0) goto LAB_045d2270;
						uVar11 = *(undefined8 *)(pcVar10 + 0x18);
						iVar16 = 0;
						do {
							if ((uint)uVar11 <= uVar2) goto LAB_045d2230;
							lVar1 = (ulong)uVar2 * 0x10;
							if (*(int *)(pcVar10 + (ulong)uVar2 * 0x10 + 0x20) == iVar6) {
								plVar15 = (pIVar7.this_arg).data;
								if (plVar15 == (long *)0x0) goto LAB_045d2270;
								uVar11 = *(undefined8 *)(pcVar10 + lVar1 + 0x28);
								lVar9 = *(long *)(*(long *)(pMVar4 + 0x38) + 0xa0);
								if ((*(ushort *)(lVar9 + 0x12d) & 1) == 0) {
									lVar9 = func_0x02650e4c(lVar9);
								}
								lVar12 = *plVar15;
								uVar13 = (ulong)*(ushort *)(lVar12 + 0x126);
								if (uVar13 != 0) {
									piVar14 = (int *)(*(long *)(lVar12 + 0x90) + 8);
									do {
										if (*(long *)(piVar14 + -2) == lVar9) {
											puVar8 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x130);
											goto LAB_045d21d0;
										}
										uVar13 = uVar13 - 1;
										piVar14 = piVar14 + 4;
									} while (uVar13 != 0);
								}
								puVar8 = (undefined8 *)func_0x0265150c(plVar15,lVar9,0);
		LAB_045d21d0:
								uVar13 = (*(code *)*puVar8)(plVar15,uVar11,scene,puVar8[1]);
								if ((uVar13 & 1) != 0) {
									return true;
								}
								uVar11 = *(undefined8 *)(pcVar10 + 0x18);
							}
							if ((int)(uint)uVar11 <= iVar16) {
								func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
								this = func_0x02615454();
								message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02615078(this,pMVar4);
							}
							if ((uint)uVar11 <= uVar2) goto LAB_045d2230;
							uVar2 = *(uint *)(pcVar10 + lVar1 + 0x24);
							iVar16 = iVar16 + 1;
						} while (-1 < (int)uVar2);
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(this, Method_System_Collections_Generic_HashSet<string>__ctor__);
		if (this != null) {
			System_Collections_Generic_HashSet<__Canon>.Add(this, "Backyard", Method_System_Collections_Generic_HashSet<string>_Add__);
			SunsetCourt_Style_TypeInfo.interfaceOffsets.interfaceType = this;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_Style_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Style_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

