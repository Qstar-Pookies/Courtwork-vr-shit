// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class ControlMap // TypeDefIndex: 2181
{
	// Fields
	public const int Grip = 0;
	public const int Trigger = 1;
	public const int Primary = 2;
	public const int Secondary = 3;
	public static readonly string[] ButtonNames; // 0x0
	public const int Grab = 0;
	public const int Sprint = 1;
	public const int Jump = 2;
	public const int Spawn = 3;
	public static readonly string[] ActionNames; // 0x8
	private static readonly int[] Defaults; // 0x10
	private const string Key = "Courtwork.Bind";
	private static int[] map; // 0x18

	// Properties
	private static int[] Map { get; }
	public static bool IsDefault { get; }

	// Methods

	private static int[] get_Map()
	{
		long lVar1;
		SunsetCourt_ControlMap_c *pSVar2;
		uint uVar3;
		System_Int32_array *pSVar4;
		undefined8 uVar5;
		System_String_o *pSVar6;
		System_Array_o *destinationArray;
		Il2CppClass *pIVar7;
		uint uVar8;
		long lVar9;
		long lVar10;
		uint uStack_34;

		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = *(System_Int32_array **)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
		if (pSVar4 == null) {
			uVar5 = func_0x02614ff8(int___TypeInfo,4);
			pSVar2 = SunsetCourt_ControlMap_TypeInfo;
			*(undefined8 *)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset = uVar5;
			func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,uVar5);
			uStack_34 = 0;
			do {
				uVar8 = uStack_34;
				lVar10 = *(long *)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
				pSVar6 = System_Int32.ToString((int)&uStack_34);
				pSVar6 = System_String.Concat("Courtwork.Bind",pSVar6);
				pIVar7 = SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].interfaceType;
				if (pIVar7 == null) {
		LAB_027b4630:
					ThrowNullReferenceException();
				}
				if (*(uint *)&pIVar7.namespaze <= uStack_34) {
		LAB_027b462c:
					ThrowIndexOutOfRangeException();
				}
				uVar3 = UnityEngine_PlayerPrefs.GetInt(pSVar6,*(int *)((long)&(pIVar7.byval_arg).data + (long)(int)uStack_34 * 4));
				if (2 < (int)uVar3) {
					uVar3 = 3;
				}
				if (lVar10 == 0) goto LAB_027b4630;
				if (*(uint *)(lVar10 + 0x18) <= uVar8) goto LAB_027b462c;
				*(uint *)(lVar10 + (long)(int)uVar8 * 4 + 0x20) = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
				uStack_34 = uStack_34 + 1;
			} while ((int)uStack_34 < 4);
			uVar8 = 0;
			lVar10 = 9;
			do {
				lVar9 = lVar10;
				while (lVar9 != 0xc) {
					destinationArray = *(System_Array_o **)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
					if (destinationArray == null) goto LAB_027b4630;
					if ((*(uint *)(destinationArray + 0x18) <= uVar8) || (*(uint *)(destinationArray + 0x18) <= (int)lVar9 - 8U)) goto LAB_027b462c;
					lVar1 = lVar9 * 4;
					lVar9 = lVar9 + 1;
					if (*(int *)(destinationArray + (long)(int)uVar8 * 4 + 0x20) == *(int *)(destinationArray + lVar1)) {
						System_Array.Copy( SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].interfaceType, destinationArray,4);
						goto LAB_027b4610;
					}
				}
				uVar8 = uVar8 + 1;
				lVar10 = lVar10 + 1;
			} while ((int)uVar8 < 4);
		LAB_027b4610:
			pSVar4 = *(System_Int32_array **)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
		}
		return pSVar4;
	}

	public static int Get(int action)
	{
		uint uVar1;
		SunsetCourt_ControlMap_c *method_00;
		System_Int32_array *pSVar2;
		MethodInfo *extraout_x1;

		method_00 = SunsetCourt_ControlMap_TypeInfo;
		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_ControlMap_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_ControlMap.get_Map(method_00);
		if (pSVar2 != null) {
			if (2 < action) {
				action = 3;
			}
			uVar1 = action & (action >> 0x1f ^ 0xffffffffU);
			if (uVar1 < (uint)pSVar2.Length) {
				return pSVar2[uVar1];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static void Set(int action, int button)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		SunsetCourt_ControlMap_c *method_00;
		System_Int32_array *pSVar5;
		System_String_o *pSVar6;
		long lVar7;
		ulong uVar8;
		uint uStack_24;

		method_00 = SunsetCourt_ControlMap_TypeInfo;
		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		pSVar5 = SunsetCourt_ControlMap.get_Map(method_00);
		if (2 < action) {
			action = 3;
		}
		if (2 < button) {
			button = 3;
		}
		uVar1 = action & (action >> 0x1f ^ 0xffffffffU);
		if (uVar1 < (uint)pSVar5.Length) {
			uVar2 = button & (button >> 0x1f ^ 0xffffffffU);
			uVar8 = 0;
			iVar3 = pSVar5[uVar1];
			do {
				if (uVar1 != uVar8) {
					if ((uint)pSVar5.Length <= uVar8) goto LAB_027b4790;
					if (pSVar5[uVar8] == uVar2) {
						pSVar5[uVar8] = iVar3;
					}
				}
				uVar8 = uVar8 + 1;
			} while (uVar8 != 4);
			if (uVar1 < (uint)pSVar5.Length) {
				pSVar5[uVar1] = uVar2;
				bVar4 = false;
				uStack_24 = 0;
				do {
					pSVar6 = System_Int32.ToString((int)&uStack_24);
					pSVar6 = System_String.Concat("Courtwork.Bind",pSVar6);
					if (!bVar4) {
						if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
							func_0x02615088(SunsetCourt_ControlMap_TypeInfo);
						}
						bVar4 = true;
					}
					lVar7 = *(long *)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
					UnityEngine_PlayerPrefs.SetInt(pSVar6,*(int *)(lVar7 + (long)(int)uStack_24 * 4 + 0x20));
					uStack_24 = uStack_24 + 1;
				} while ((int)uStack_24 < 4);
				UnityEngine_PlayerPrefs.Save();
				return;
			}
		}
		LAB_027b4790:
		ThrowIndexOutOfRangeException();
	}

	public static void Reset()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Int32_array *destinationArray;
		long lVar3;
		Il2CppClass *sourceArray;
		uint uStack_24;

		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		sourceArray = SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].interfaceType;
		destinationArray = SunsetCourt_ControlMap.get_Map(SunsetCourt_ControlMap_TypeInfo);
		System_Array.Copy(sourceArray,destinationArray,4);
		bVar1 = false;
		uStack_24 = 0;
		do {
			pSVar2 = System_Int32.ToString((int)&uStack_24);
			pSVar2 = System_String.Concat("Courtwork.Bind",pSVar2);
			if (!bVar1) {
				if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_ControlMap_TypeInfo);
				}
				bVar1 = true;
			}
			lVar3 = *(long *)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
			UnityEngine_PlayerPrefs.SetInt(pSVar2,*(int *)(lVar3 + (long)(int)uStack_24 * 4 + 0x20));
			uStack_24 = uStack_24 + 1;
		} while ((int)uStack_24 < 4);
		UnityEngine_PlayerPrefs.Save();
		return;
	}

	public static bool get_IsDefault()
	{
		ulong uVar1;
		SunsetCourt_ControlMap_c *method_00;
		System_Int32_array *pSVar2;
		ulong uVar3;
		bool bVar4;
		Il2CppClass *pIVar5;

		method_00 = SunsetCourt_ControlMap_TypeInfo;
		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		pSVar2 = SunsetCourt_ControlMap.get_Map(method_00);
		if (pSVar2 != null) {
			bVar4 = false;
			uVar3 = 0;
			do {
				if ((uint)pSVar2.Length == uVar3) {
		LAB_027b49b4:
					ThrowIndexOutOfRangeException();
				}
				pIVar5 = SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].interfaceType;
				if (pIVar5 == null) break;
				if (*(uint *)&pIVar5.namespaze <= uVar3) goto LAB_027b49b4;
				if (pSVar2[uVar3] != *(int *)((long)&(pIVar5.byval_arg).data + uVar3 * 4)) {
					return bVar4;
				}
				uVar1 = uVar3 + 1;
				bVar4 = 2 < uVar3;
				uVar3 = uVar1;
				if (uVar1 == 4) {
					return bVar4;
				}
			} while( true );
		}
		ThrowNullReferenceException();
	}

	private static void Save()
	{
		bool bVar1;
		System_String_o *pSVar2;
		long lVar3;
		uint uStack_24;

		bVar1 = false;
		uStack_24 = 0;
		do {
			pSVar2 = System_Int32.ToString((int)&uStack_24);
			pSVar2 = System_String.Concat("Courtwork.Bind",pSVar2);
			if (!bVar1) {
				if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_ControlMap_TypeInfo);
				}
				bVar1 = true;
			}
			lVar3 = *(long *)&SunsetCourt_ControlMap_TypeInfo.interfaceOffsets[1].offset;
			UnityEngine_PlayerPrefs.SetInt(pSVar2,*(int *)(lVar3 + (long)(int)uStack_24 * 4 + 0x20));
			uStack_24 = uStack_24 + 1;
		} while ((int)uStack_24 < 4);
		UnityEngine_PlayerPrefs.Save();
		return;
	}

	public static VRHandInput Apply(VRHandInput raw)
	{
		char cVar1;
		undefined2 uVar2;
		long lVar3;
		float fVar4;
		float fVar5;
		undefined3 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		bool bVar16;
		int iVar17;
		SunsetCourt_ControlMap_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined8 uVar18;
		long lVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;

		lVar3 = tpidr_el0;
		lVar19 = *(long *)(lVar3 + 0x28);
		method_00 = SunsetCourt_ControlMap_TypeInfo;
		if (*(int *)&SunsetCourt_ControlMap_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_ControlMap_TypeInfo,method);
		}
		bVar16 = SunsetCourt_ControlMap.get_IsDefault(method_00);
		if (bVar16) {
			if (*(long *)(lVar3 + 0x28) == lVar19) {
				memcpy(__return_storage_ptr__,raw,0x44);
				return;
			}
		}
		else {
			fVar4 = (raw.pos).y;
			fVar5 = (raw.pos).z;
			bVar16 = raw.tracked;
			uVar6 = *(undefined3 *)&raw.field_0x1;
			fVar7 = (raw.pos).x;
			fVar8 = (raw.rot).z;
			fVar9 = (raw.rot).w;
			fVar10 = (raw.rot).x;
			fVar11 = (raw.rot).y;
			fVar12 = (raw.aimRot).z;
			fVar13 = (raw.aimRot).w;
			fVar14 = (raw.aimRot).x;
			fVar15 = (raw.aimRot).y;
			uVar18 = *(undefined8 *)&raw.menu;
			uVar2 = *(undefined2 *)((long)&(raw.stick).y + 2);
			iVar17 = SunsetCourt_ControlMap.Get(0,method_01);
			if (iVar17 == 0) {
				fVar22 = raw.grip;
			}
			else if (iVar17 == 1) {
				fVar22 = raw.trigger;
			}
			else {
				if (iVar17 == 2) {
					cVar1 = raw.primary;
				}
				else {
					cVar1 = raw.secondary;
				}
				fVar22 = 0.0;
				if (cVar1 != '\0') {
					fVar22 = 1.0;
				}
			}
			iVar17 = SunsetCourt_ControlMap.Get(1,method_02);
			if (iVar17 == 0) {
				fVar23 = raw.grip;
			}
			else if (iVar17 == 1) {
				fVar23 = raw.trigger;
			}
			else {
				if (iVar17 == 2) {
					cVar1 = raw.primary;
				}
				else {
					cVar1 = raw.secondary;
				}
				fVar23 = 0.0;
				if (cVar1 != '\0') {
					fVar23 = 1.0;
				}
			}
			iVar17 = SunsetCourt_ControlMap.Get(2,method_03);
			if (iVar17 == 0) {
				fVar20 = raw.grip;
			}
			else if (iVar17 == 1) {
				fVar20 = raw.trigger;
			}
			else {
				if (iVar17 == 2) {
					cVar1 = raw.primary;
				}
				else {
					cVar1 = raw.secondary;
				}
				fVar20 = 0.0;
				if (cVar1 != '\0') {
					fVar20 = 1.0;
				}
			}
			iVar17 = SunsetCourt_ControlMap.Get(3,method_04);
			if (iVar17 == 0) {
				fVar21 = raw.grip;
			}
			else if (iVar17 == 1) {
				fVar21 = raw.trigger;
			}
			else {
				if (iVar17 == 2) {
					cVar1 = raw.primary;
				}
				else {
					cVar1 = raw.secondary;
				}
				fVar21 = 0.0;
				if (cVar1 != '\0') {
					fVar21 = 1.0;
				}
			}
			__return_storage_ptr__.grip = fVar22;
			__return_storage_ptr__.trigger = fVar23;
			__return_storage_ptr__.primary = 0.5 < fVar20;
			*(undefined8 *)&__return_storage_ptr__.menu = uVar18;
			(__return_storage_ptr__.pos).y = fVar4;
			(__return_storage_ptr__.pos).z = fVar5;
			__return_storage_ptr__.tracked = bVar16;
			*(undefined3 *)&__return_storage_ptr__.field_0x1 = uVar6;
			(__return_storage_ptr__.pos).x = fVar7;
			(__return_storage_ptr__.rot).z = fVar8;
			(__return_storage_ptr__.rot).w = fVar9;
			(__return_storage_ptr__.rot).x = fVar10;
			(__return_storage_ptr__.rot).y = fVar11;
			(__return_storage_ptr__.aimRot).z = fVar12;
			(__return_storage_ptr__.aimRot).w = fVar13;
			(__return_storage_ptr__.aimRot).x = fVar14;
			(__return_storage_ptr__.aimRot).y = fVar15;
			*(undefined2 *)((long)&(__return_storage_ptr__.stick).y + 2) = uVar2;
			__return_storage_ptr__.secondary = 0.5 < fVar21;
			if (*(long *)(lVar3 + 0x28) == lVar19) {
				return;
			}
		}
		FUN_05c33a60();
	}

	private static float Value(in VRHandInput h, int button)
	{
		char cVar1;
		float fVar2;

		if (button == 0) {
			return h.grip;
		}
		if (button != 1) {
			if (button == 2) {
				cVar1 = h.primary;
			}
			else {
				cVar1 = h.secondary;
			}
			fVar2 = 0.0;
			if (cVar1 != '\0') {
				fVar2 = 1.0;
			}
			return fVar2;
		}
		return h.trigger;
	}

	private static void .cctor()
	{
		long lVar1;
		undefined8 *puVar2;

		lVar1 = func_0x02614ff8(string___TypeInfo,4);
		if (lVar1 != 0) {
			if (*(int *)(lVar1 + 0x18) != 0) {
				puVar2 = (undefined8 *)(lVar1 + 0x20);
				*puVar2 = "GRIP";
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

