// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GibHost : MonoBehaviour // TypeDefIndex: 2154
{
	// Methods

	private void LateUpdate()
	{
		int iVar1;
		uint uVar2;
		undefined8 uVar3;
		char cVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Il2CppClass *pIVar8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar10;
		SunsetCourt_GunGibs_c *pSVar11;
		char *pcVar12;
		float fVar13;
		float fVar14;
		undefined1 auStack_e8 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_e0;
		char cStack_d8;
		undefined7 uStack_d7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_d0;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_c8;
		undefined1 auStack_c0 [32];
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_a0;
		undefined1 auStack_90 [32];
		undefined1 auStack_70 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_68;
		System_Int32_array *pSStack_60;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_58;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_50;

		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunGibs_TypeInfo,method);
			method = extraout_x1_01;
		}
		pSStack_50 = 0x0;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_8_ = 0x0;
		auStack_90._16_8_ = 0x0;
		pSStack_a0 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		pSStack_68 = 0x0;
		auStack_70 = (undefined1  [8])0x0;
		auStack_c0._8_8_ = 0x0;
		auStack_c0._0_8_ = 0x0;
		auStack_c0._24_8_ = 0x0;
		auStack_c0._16_8_ = 0x0;
		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunGibs_TypeInfo,method);
		}
		pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar8 != null) {
			iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar8, 0x0);
			pSVar11 = SunsetCourt_GunGibs_TypeInfo;
			if (iVar7 == 0) {
				return;
			}
			pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar8 != null) {
				iVar7 = *(int *)&pIVar8.namespaze;
				iVar1 = *(int *)((long)&pIVar8.namespaze + 4);
				*(undefined4 *)&pIVar8.namespaze = 0;
				*(int *)((long)&pIVar8.namespaze + 4) = iVar1 + 1;
				if (0 < iVar7) {
					System_Array.Clear(pIVar8.name,0,iVar7);
					pSVar11 = SunsetCourt_GunGibs_TypeInfo;
				}
				pIVar8 = pSVar11.interfaceOffsets.interfaceType;
				if (pIVar8 != null) {
					System_Collections_Generic_Dictionary<__Canon,_float>.GetEnumerator(auStack_e8, pIVar8, 0x0);
					pSStack_68 = pSStack_e0;
					pSStack_60 = CONCAT71(uStack_d7,cStack_d8);
					pSStack_e0 = 0x0;
					auStack_70 = auStack_e8;
					pSStack_58 = pSStack_d0;
					pSStack_50 = pSStack_c8;
					cStack_d8 = '\0';
					auStack_e8 = (undefined1  [8])auStack_70;
					while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_float>.MoveNext(auStack_70,null), pMVar10 = Method_System_Collections_Generic_List<CourtworkAvatar>_Add__, bVar5) {
						pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
						if (pIVar8 == null) {
		LAB_02aaf8b4:
							ThrowNullReferenceException();
						}
						pcVar12 = pIVar8.name;
						*(int *)((long)&pIVar8.namespaze + 4) = *(int *)((long)&pIVar8.namespaze + 4) + 1;
						if (pcVar12 == (char *)0x0) goto LAB_02aaf8b4;
						uVar2 = *(uint *)&pIVar8.namespaze;
						if (uVar2 < *(uint *)(pcVar12 + 0x18)) {
							*(uint *)&pIVar8.namespaze = uVar2 + 1;
							*(System_Int32_array **)(pcVar12 + (long)(int)uVar2 * 8 + 0x20) = pSStack_60;
							func_0x02614f88();
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pIVar8,pSStack_60,*(MethodInfo_35D41F4 **)(*(long *)(pMVar10 + 0x38) + 0x58));
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
					if (cStack_d8 != '\0') {
		LAB_02aaf8d0:
						FUN_0264fc44();
					}
					pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
					if (pIVar8 != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_e8, pIVar8,null);
						auStack_90._16_8_ = CONCAT71(uStack_d7,cStack_d8);
						auStack_90._8_8_ = pSStack_e0;
						auStack_90._0_8_ = auStack_e8;
						bVar5 = false;
						pSStack_e0 = 0x0;
						cStack_d8 = '\0';
						auStack_e8 = (undefined1  [8])auStack_90;
						while (bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_90, 0x0), uVar3 = auStack_90._16_8_, bVar6) {
							if (!bVar5) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar5 = true;
							}
							bVar6 = UnityEngine_Object.op_Equality(uVar3,null);
							if (bVar6) {
								pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
								System_Collections_Generic_Dictionary<__Canon,_float>.Remove(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__);
							}
							else {
								fVar13 = UnityEngine_Time.get_time();
								pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
								pMVar10 = Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_get_Item__;
								fVar14 = System_Collections_Generic_Dictionary<__Canon,_float>.get_Item(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_get_Item__);
								if (fVar14 <= fVar13) {
									pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
									pMVar10 = Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__;
									System_Collections_Generic_Dictionary<__Canon,_float>.Remove(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__);
									SunsetCourt_GunGibs.Hide(uVar3,false,pMVar10);
								}
								else {
									SunsetCourt_GunGibs.Hide(uVar3,true,pMVar10);
								}
							}
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
						if (cStack_d8 != '\0') goto LAB_02aaf8d0;
						pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
						if (pIVar8 != null) {
							iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar8, 0x0);
							if (iVar7 != 0) {
								return;
							}
							pSVar9 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
							if (pSVar9 != null) {
								System_Collections_Generic_Dictionary<__Canon,_bool>.GetEnumerator( auStack_e8,pSVar9,null);
								auStack_c0._8_8_ = pSStack_e0;
								auStack_c0._16_8_ = CONCAT71(uStack_d7,cStack_d8);
								pSStack_e0 =  0x0;
								auStack_c0._0_8_ = auStack_e8;
								auStack_c0._24_8_ = pSStack_d0;
								pSStack_a0 = pSStack_c8;
								cStack_d8 = '\0';
								auStack_e8 = (undefined1  [8])auStack_c0;
								while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_bool>.MoveNext(auStack_c0,null), uVar3 = auStack_c0._16_8_, bVar6) {
									cVar4 = auStack_c0[0x18];
									if (!bVar5) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar5 = true;
									}
									bVar6 = UnityEngine_Object.op_Inequality(uVar3,null);
									if (bVar6) {
										UnityEngine_Renderer.set_forceRenderingOff(uVar3,cVar4 != '\0');
									}
								}
								System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_e8,null);
								if (cStack_d8 != '\0') goto LAB_02aaf8d0;
								pSVar9 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
								if (pSVar9 != null) {
									System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(pSVar9,null);
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

