// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct CourtworkPlayerSkin.Link // TypeDefIndex: 2677
{
	// Fields
	public Transform t; // 0x0
	public Quaternion a; // 0x8
	public Vector3 rest; // 0x18
}

// Namespace: 
private class CourtworkPlayerSkin.Finder : MonoBehaviour // TypeDefIndex: 2678
{
	// Fields
	private float next; // 0x20

	// Methods

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		SunsetCourt_CourtworkAvatar_c *pSVar3;
		SunsetCourt_CourtworkAvatar_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_T__o *__this_02;
		int index;
		float fVar4;
		System___Canon_o *pSStack_48;

		pSStack_48 = 0x0;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_CourtworkPlayerSkin_TypeInfo,method);
		}
		if (((*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].interfaceType != '\0') && (*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType == '\0')) && (fVar4 = UnityEngine_Time.get_unscaledTime(), this.next <= fVar4)) {
			fVar4 = UnityEngine_Time.get_unscaledTime();
			pSVar3 = SunsetCourt_CourtworkAvatar_TypeInfo;
			this.next = fVar4 + 0.25;
			if (*(int *)&pSVar3.field_0xdc == 0) {
				func_0x02615088();
				pSVar3 = SunsetCourt_CourtworkAvatar_TypeInfo;
			}
			__this_02 = *(System_Collections_Generic_List_T__o **)&pSVar3.interfaceOffsets[0x4c].offset;
			if (__this_02 == null) {
		LAB_029ba01c:
				ThrowNullReferenceException();
			}
			index = __this_02._size;
			if (-1 < index + -1) {
				bVar1 = false;
				do {
					index = index + -1;
					__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_02,index,null);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if (__this_00 == null) goto LAB_029ba01c;
						bVar2 = SunsetCourt_CourtworkAvatar.get_SheetReady(__this_00);
						if ((bVar2) && (bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(__this_00,&pSStack_48,  Method_UnityEngine_Component_TryGetComponent<CourtworkPlayerSkin>__), !bVar2)) {
							__this_01 = UnityEngine_Component.get_gameObject(__this_00);
							if (__this_01 == null) goto LAB_029ba01c;
							UnityEngine_GameObject.AddComponent<__Canon>(__this_01,  Method_UnityEngine_GameObject_AddComponent<CourtworkPlayerSkin>__);
						}
					}
				} while (0 < index);
			}
		}
		return;
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

// Namespace: 
private sealed class CourtworkPlayerSkin.Radial // TypeDefIndex: 2679
{
	// Fields
	private const int NE = 24;
	private const int NA = 48;
	private float[] r; // 0x10

	// Methods

	public void .ctor(List<Vector3> q)
	{
		ulong uVar1;
		uint uVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		System_Single_array *pSVar6;
		System_Array_o *pSVar7;
		Il2CppObject *pIVar8;
		System_Array_o *__this_00;
		System_Single_array *pSVar9;
		uint uVar10;
		long lVar11;
		int iVar12;
		uint uVar13;
		long lVar14;
		uint uVar15;
		long lVar16;
		int iVar17;
		System_Single_array **ppSVar18;
		Il2CppClass *pIVar19;
		int iVar20;
		long lVar21;
		int iVar22;
		ulong uVar23;
		ulong uVar24;
		float fVar25;
		double dVar26;
		float fVar27;
		float fVar28;
		double dVar29;
		float fVar30;
		UnityEngine_Vector3_o u;
		System_Array_o *pSStack_100;
		undefined1 auStack_f8 [8];
		void *pvStack_f0;
		char cStack_e8;
		undefined7 uStack_e7;
		int iStack_e0;
		int iStack_dc;
		undefined8 uStack_d8;
		undefined1 auStack_d0 [16];
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		double dStack_a8;

		uStack_d8 = 0;
		auStack_d0._8_8_ = (void *)0x0;
		auStack_d0._0_8_ = 0x0;
		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0;
		uStack_c0 = 0x0;
		pSVar6 = func_0x02614ff8(float___TypeInfo,0x480);
		ppSVar18 = &this.r;
		*ppSVar18 = pSVar6;
		func_0x02614f88(ppSVar18,pSVar6);
		System_Object.ctor(this);
		pSVar7 = func_0x02614ff8(bool___TypeInfo,0x480);
		if (q != null) {
			System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_f8,q, 0x0);
			uStack_c0 = CONCAT71(uStack_e7,cStack_e8);
			auStack_d0._8_8_ = pvStack_f0;
			auStack_d0._0_8_ = auStack_f8;
			uStack_b8._0_4_ = (float)iStack_e0;
			uStack_b8._4_4_ = iStack_dc;
			pvStack_f0 = (void *)0x0;
			cStack_e8 = '\0';
			auStack_f8 = (undefined1  [8])auStack_d0;
			while (bVar4 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_d0, 0x0), bVar4) {
				fVar25 = (float)uStack_c0;
				fVar27 = uStack_c0._4_4_;
				fVar28 = (float)uStack_b8;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar30 = SQRT(fVar25 * fVar25 + fVar27 * fVar27 + fVar28 * fVar28);
				if (1e-05 <= fVar30) {
					u.x = fVar25 / fVar30;
					u.y = fVar27 / fVar30;
					u.z = fVar28 / fVar30;
					Courtwork_CourtworkPlayerSkin_Radial.Bin(u,(float *)((long)&uStack_d8 + 4),(float *)&uStack_d8,method);
					fVar25 = uStack_d8._4_4_;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					dVar29 = (double)fVar25;
					dVar26 = (double)func_0x05c33aa0(dVar29,&dStack_a8);
					if (0.0 <= fVar25) {
						if (dVar26 == 0.5) {
							dVar26 = dStack_a8 + 1.0;
							goto LAB_029ba22c;
						}
						dVar29 = (double)(long)(dVar29 + 0.5);
					}
					else if (dVar26 == -0.5) {
						dVar26 = dStack_a8 + -1.0;
		LAB_029ba22c:
						dVar29 = dStack_a8;
						if (((long)dStack_a8 & 1U) != 0) {
							dVar29 = dVar26;
						}
					}
					else {
						dVar29 = (double)(long)(dVar29 + -0.5);
					}
					uVar10 = (uint)dVar29;
					fVar25 = (float)uStack_d8;
					if (0x16 < (int)uVar10) {
						uVar10 = 0x17;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					dVar29 = (double)fVar25;
					dVar26 = (double)func_0x05c33aa0(dVar29,&dStack_a8);
					if (0.0 <= fVar25) {
						if (dVar26 == 0.5) {
							dVar26 = dStack_a8 + 1.0;
							goto LAB_029ba2c8;
						}
						dVar29 = (double)(long)(dVar29 + 0.5);
					}
					else if (dVar26 == -0.5) {
						dVar26 = dStack_a8 + -1.0;
		LAB_029ba2c8:
						dVar29 = dStack_a8;
						if (((long)dStack_a8 & 1U) != 0) {
							dVar29 = dVar26;
						}
					}
					else {
						dVar29 = (double)(long)(dVar29 + -0.5);
					}
					uVar15 = (int)dVar29 % 0x30;
					pSVar6 = *ppSVar18;
					uVar13 = uVar15 + 0x30;
					if (uVar15 < 0xffffffd0) {
						uVar13 = uVar15;
					}
					uVar13 = uVar13 + (uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU)) * 0x30;
					if (pSVar6[uVar13] < fVar30) {
						pSVar6[uVar13] = fVar30;
					}
					pSVar7[(ulong)uVar13 + 0x20] = (System_Array_o)0x1;
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_f8, 0x0);
			if (cStack_e8 != '\0') {
				FUN_0264fc44();
			}
			iVar22 = 0;
			do {
				if (*ppSVar18 == null) goto LAB_029bab60;
				pIVar8 = System_Array.Clone(*ppSVar18);
				pIVar19 = float___TypeInfo;
				if (pIVar8 == null) {
					pSVar6 = 0x0;
				}
				else {
					pSVar6 = func_0x0261508c(pIVar8,float___TypeInfo);
					if (pSVar6 == null) goto LAB_029bab84;
				}
				if (pSVar7 == null) goto LAB_029bab60;
				pIVar8 = System_Array.Clone(pSVar7);
				pIVar19 = bool___TypeInfo;
				if (pIVar8 == null) {
					__this_00 = 0x0;
				}
				else {
					__this_00 = func_0x0261508c(pIVar8,bool___TypeInfo);
					if (__this_00 == null) goto LAB_029bab74;
				}
				lVar11 = 0;
				bVar3 = 0;
				do {
					iVar12 = 0;
					lVar16 = 0;
					do {
						uVar23 = lVar16 + lVar11 * 0x30;
						if ((*(ulong *)(pSVar7 + 0x18) & 0xffffffff) <= uVar23) goto LAB_029bab5c;
						if (pSVar7[uVar23 + 0x20] == (System_Array_o)0x0) {
							fVar25 = 0.0;
							iVar17 = -1;
							iVar20 = 0;
							do {
								uVar10 = iVar17 + (int)lVar11;
								iVar5 = -1;
								do {
									if (uVar10 < 0x18) {
										uVar15 = (iVar12 + iVar5) % 0x30;
										uVar13 = uVar15 + 0x30;
										if (uVar15 < 0xffffffd0) {
											uVar13 = uVar15;
										}
										uVar13 = uVar13 + uVar10 * 0x30;
										if ((uint)*(ulong *)(pSVar7 + 0x18) <= uVar13) goto LAB_029bab5c;
										if (pSVar7[(long)(int)uVar13 + 0x20] != (System_Array_o)0x0) {
											pSVar9 = *ppSVar18;
											if (pSVar9 == null) goto LAB_029bab60;
											if ((uint)pSVar9.Length <= uVar13) goto LAB_029bab5c;
											iVar20 = iVar20 + 1;
											fVar25 = fVar25 + pSVar9[(int)uVar13];
										}
									}
									iVar5 = iVar5 + 1;
								} while (iVar5 != 2);
								iVar17 = iVar17 + 1;
							} while (iVar17 != 2);
							if (iVar20 < 1) {
								bVar3 = 1;
							}
							else {
								if (pSVar6 == null) goto LAB_029bab60;
								if ((uint)pSVar6.Length <= uVar23) goto LAB_029bab5c;
								pSVar6[uVar23] = fVar25 / (float)iVar20;
								if (__this_00 == null) goto LAB_029bab60;
								if (*(uint *)(__this_00 + 0x18) <= uVar23) goto LAB_029bab5c;
								__this_00[uVar23 + 0x20] = (System_Array_o)0x1;
							}
						}
						lVar16 = lVar16 + 1;
						iVar12 = iVar12 + 1;
					} while (lVar16 != 0x30);
					lVar11 = lVar11 + 1;
				} while (lVar11 != 0x18);
				*ppSVar18 = pSVar6;
				func_0x02614f88(ppSVar18,pSVar6);
				iVar22 = iVar22 + 1;
				pSVar7 = __this_00;
			} while ((bool)(bVar3 & iVar22 != 0x48));
			pSVar7 = func_0x02614ff8(bool___TypeInfo,0x480);
			pSStack_100 = pSVar7 + 0xe0;
			lVar11 = 0;
			iVar22 = 0xc5;
			iVar12 = 0xeb;
			lVar14 = 4;
			lVar16 = 800;
			do {
				lVar21 = 0;
				uVar23 = 5;
				uVar24 = 0x2b;
				do {
					iVar20 = (int)lVar21;
					fVar25 = (float)iVar20 / 48.0 + -0.5;
					fVar25 = (float)func_0x05c33a30((fVar25 + fVar25) * 3.1415927);
					if (0.8 <= ABS(fVar25)) {
						pSVar6 = *ppSVar18;
						if (pSVar6 == null) goto LAB_029bab60;
						uVar10 = iVar20 + iVar12 + (int)(uVar24 / 0x30) * -0x30;
						uVar13 = (uint)pSVar6.Length;
						if (((uVar13 <= uVar10) || (uVar15 = iVar20 + iVar22 + (int)(uVar23 / 0x30) * -0x30, uVar13 <= uVar15)) || (uVar1 = lVar11 + lVar21 + 0xc0, (pSVar6.Length & 0xffffffff) <= uVar1)) goto LAB_029bab5c;
						if ((pSVar6[(int)uVar10] + pSVar6[(int)uVar15]) * 0.5 + 0.05 < *(float *)((long)pSVar6.m_Items + lVar21 * 4 + lVar16 + -0x20)) {
							if (pSVar7 == null) goto LAB_029bab60;
							if (*(uint *)(pSVar7 + 0x18) <= uVar1) goto LAB_029bab5c;
							pSStack_100[lVar21] = (System_Array_o)0x1;
						}
					}
					lVar21 = lVar21 + 1;
					uVar23 = (ulong)((int)uVar23 + 1);
					uVar24 = (ulong)((int)uVar24 + 1);
				} while (lVar21 != 0x30);
				iVar22 = iVar22 + 0x30;
				iVar12 = iVar12 + 0x30;
				lVar11 = lVar11 + 0x30;
				lVar16 = lVar16 + 0xc0;
				lVar14 = lVar14 + 1;
				pSStack_100 = pSStack_100 + 0x30;
			} while (lVar14 != 0x12);
			if (pSVar7 != null) {
				pIVar8 = System_Array.Clone(pSVar7);
				pIVar19 = bool___TypeInfo;
				lVar11 = 0;
				if ((pIVar8 != null) && (lVar11 = func_0x0261508c(pIVar8,bool___TypeInfo), lVar11 == 0)) {
		LAB_029bab84:
					FUN_026156ac(pIVar8,pIVar19);
				}
				lVar16 = 0;
				do {
					lVar14 = 0;
					do {
						uVar23 = lVar14 + lVar16 * 0x30;
						if (*(uint *)(pSVar7 + 0x18) <= uVar23) goto LAB_029bab5c;
						if (pSVar7[uVar23 + 0x20] != (System_Array_o)0x0) {
							iVar22 = -1;
							do {
								uVar10 = iVar22 + (int)lVar16;
								iVar12 = -1;
								do {
									if (uVar10 < 0x18) {
										if (lVar11 == 0) goto LAB_029bab60;
										uVar15 = ((int)lVar14 + iVar12) % 0x30;
										uVar13 = uVar15 + 0x30;
										if (uVar15 < 0xffffffd0) {
											uVar13 = uVar15;
										}
										uVar13 = uVar13 + uVar10 * 0x30;
										if (*(uint *)(lVar11 + 0x18) <= uVar13) goto LAB_029bab5c;
										*(undefined1 *)(lVar11 + (int)uVar13 + 0x20) = 1;
									}
									iVar12 = iVar12 + 1;
								} while (iVar12 != 2);
								iVar22 = iVar22 + 1;
							} while (iVar22 != 2);
						}
						lVar14 = lVar14 + 1;
					} while (lVar14 != 0x30);
					lVar16 = lVar16 + 1;
				} while (lVar16 != 0x18);
				if (lVar11 != 0) {
					if (0 < (int)*(ulong *)(lVar11 + 0x18)) {
						bVar4 = false;
						uVar23 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
						lVar16 = 0x20;
						do {
							if (uVar23 <= lVar16 - 0x20U) {
		LAB_029bab5c:
								ThrowIndexOutOfRangeException();
							}
							if (*(char *)(lVar11 + lVar16) != '\0') {
								if (__this_00 == null) goto LAB_029bab60;
								if ((ulong)*(uint *)(__this_00 + 0x18) <= lVar16 - 0x20U) goto LAB_029bab5c;
								bVar4 = true;
								__this_00[lVar16] = (System_Array_o)0x0;
							}
							uVar23 = (ulong)*(uint *)(lVar11 + 0x18);
							lVar14 = lVar16 + -0x1f;
							lVar16 = lVar16 + 1;
						} while (lVar14 < (int)*(uint *)(lVar11 + 0x18));
						if (bVar4) {
							uVar10 = 0;
							do {
								if (*ppSVar18 == null) goto LAB_029bab60;
								pIVar8 = System_Array.Clone(*ppSVar18);
								pIVar19 = float___TypeInfo;
								if (pIVar8 == null) {
									pSVar6 = 0x0;
								}
								else {
									pSVar6 = func_0x0261508c(pIVar8,float___TypeInfo);
									if (pSVar6 == null) goto LAB_029bab84;
								}
								if (__this_00 == null) goto LAB_029bab60;
								pIVar8 = System_Array.Clone(__this_00);
								pIVar19 = bool___TypeInfo;
								if (pIVar8 == null) {
									pSVar7 = 0x0;
								}
								else {
									pSVar7 = func_0x0261508c(pIVar8,bool___TypeInfo);
									if (pSVar7 == null) {
		LAB_029bab74:
										FUN_026156ac(pIVar8,pIVar19);
									}
								}
								lVar11 = 0;
								bVar3 = 0;
								do {
									iVar22 = 0;
									lVar16 = 0;
									do {
										uVar23 = lVar16 + lVar11 * 0x30;
										if ((*(ulong *)(__this_00 + 0x18) & 0xffffffff) <= uVar23) goto LAB_029bab5c;
										if (__this_00[uVar23 + 0x20] == (System_Array_o)0x0) {
											fVar25 = 0.0;
											iVar20 = -1;
											iVar12 = 0;
											do {
												uVar13 = iVar20 + (int)lVar11;
												iVar17 = -1;
												do {
													if (uVar13 < 0x18) {
														uVar2 = (iVar22 + iVar17) % 0x30;
														uVar15 = uVar2 + 0x30;
														if (uVar2 < 0xffffffd0) {
															uVar15 = uVar2;
														}
														uVar15 = uVar15 + uVar13 * 0x30;
														if ((uint)*(ulong *)(__this_00 + 0x18) <= uVar15) goto LAB_029bab5c;
														if (__this_00[(long)(int)uVar15 + 0x20] != (System_Array_o)0x0) {
															pSVar9 = *ppSVar18;
															if (pSVar9 == null) goto LAB_029bab60;
															if ((uint)pSVar9.Length <= uVar15) goto LAB_029bab5c;
															iVar12 = iVar12 + 1;
															fVar25 = fVar25 + pSVar9[(int)uVar15];
														}
													}
													iVar17 = iVar17 + 1;
												} while (iVar17 != 2);
												iVar20 = iVar20 + 1;
											} while (iVar20 != 2);
											if (iVar12 < 1) {
												bVar3 = 1;
											}
											else {
												if (pSVar6 == null) goto LAB_029bab60;
												if ((uint)pSVar6.Length <= uVar23) goto LAB_029bab5c;
												pSVar6[uVar23] = fVar25 / (float)iVar12;
												if (pSVar7 == null) goto LAB_029bab60;
												if (*(uint *)(pSVar7 + 0x18) <= uVar23) goto LAB_029bab5c;
												pSVar7[uVar23 + 0x20] = (System_Array_o)0x1;
											}
										}
										lVar16 = lVar16 + 1;
										iVar22 = iVar22 + 1;
									} while (lVar16 != 0x30);
									lVar11 = lVar11 + 1;
								} while (lVar11 != 0x18);
								*ppSVar18 = pSVar6;
								func_0x02614f88(ppSVar18,pSVar6);
								bVar4 = uVar10 < 0x47;
								uVar10 = uVar10 + 1;
								__this_00 = pSVar7;
							} while ((bool)(bVar3 & bVar4));
						}
					}
					iVar22 = 0;
					do {
						pSVar6 = func_0x02614ff8(float___TypeInfo,0x480);
						lVar11 = 0;
						do {
							lVar16 = 0;
							do {
								fVar25 = 0.0;
								fVar27 = 0.0;
								iVar12 = -1;
								do {
									uVar10 = iVar12 + (int)lVar11;
									iVar20 = -1;
									do {
										if (uVar10 < 0x18) {
											pSVar9 = *ppSVar18;
											fVar28 = 2.0;
											if (iVar20 != 0 || iVar12 != 0) {
												fVar28 = 1.0;
											}
											if (pSVar9 == null) goto LAB_029bab60;
											uVar15 = ((int)lVar16 + iVar20) % 0x30;
											uVar13 = uVar15 + 0x30;
											if (uVar15 < 0xffffffd0) {
												uVar13 = uVar15;
											}
											uVar13 = uVar13 + uVar10 * 0x30;
											if ((uint)pSVar9.Length <= uVar13) goto LAB_029bab5c;
											fVar27 = fVar27 + fVar28;
											fVar25 = fVar25 + fVar28 * pSVar9[(int)uVar13];
										}
										iVar20 = iVar20 + 1;
									} while (iVar20 != 2);
									iVar12 = iVar12 + 1;
								} while (iVar12 != 2);
								if (pSVar6 == null) goto LAB_029bab60;
								uVar23 = lVar16 + lVar11 * 0x30;
								if ((uint)pSVar6.Length <= uVar23) goto LAB_029bab5c;
								lVar16 = lVar16 + 1;
								pSVar6[uVar23] = fVar25 / fVar27;
							} while (lVar16 != 0x30);
							lVar11 = lVar11 + 1;
						} while (lVar11 != 0x18);
						*ppSVar18 = pSVar6;
						func_0x02614f88(ppSVar18);
						iVar22 = iVar22 + 1;
						if (iVar22 == 2) {
							return;
						}
					} while( true );
				}
			}
		}
		LAB_029bab60:
		ThrowNullReferenceException();
	}

	private static void Bin(Vector3 u, out float fe, out float fa)
	{
		float fVar1;
		float fVar2;

		fVar1 = u.y;
		fVar2 = -1.0;
		if ((-1.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
			fVar2 = 1.0;
		}
		fVar2 = (float)func_0x05c33ac0(fVar2);
		*fe = (fVar2 / 3.1415927 + 0.5) * 23.0;
		fVar2 = (float)func_0x05c33a40(u.x,u.z);
		*fa = (fVar2 / 6.2831855 + 0.5) * 48.0;
		return;
	}

	public float At(Vector3 u)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		MethodInfo *in_x2;
		uint uVar6;
		System_Single_array *pSVar7;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float afStack_28 [2];

		afStack_28[0] = 0.0;
		afStack_28[1] = 0.0;
		Courtwork_CourtworkPlayerSkin_Radial.Bin(u,afStack_28 + 1,afStack_28,in_x2);
		fVar9 = afStack_28[1];
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar6 = (uint)(float)(int)fVar9;
		if (0x15 < (int)uVar6) {
			uVar6 = 0x16;
		}
		uVar6 = uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU);
		fVar9 = fVar9 - (float)(int)uVar6;
		fVar11 = 0.0;
		if ((0.0 <= fVar9) && (fVar11 = fVar9, 1.0 < fVar9)) {
			fVar11 = 1.0;
		}
		fVar9 = afStack_28[0];
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar8 = (int)(float)(int)fVar9;
		uVar4 = iVar8 % 0x30;
		uVar2 = uVar4 + 0x30;
		if (uVar4 < 0xffffffd0) {
			uVar2 = uVar4;
		}
		pSVar7 = this.r;
		iVar5 = uVar2 - 0x2f;
		if (uVar2 < 0x2f) {
			iVar5 = uVar2 + 1;
		}
		uVar3 = (uint)pSVar7.Length;
		uVar4 = uVar2 + uVar6 * 0x30;
		if (uVar4 < uVar3) {
			uVar1 = iVar5 + uVar6 * 0x30;
			if (uVar1 < uVar3) {
				fVar9 = fVar9 - (float)iVar8;
				fVar10 = 0.0;
				if ((0.0 <= fVar9) && (fVar10 = fVar9, 1.0 < fVar9)) {
					fVar10 = 1.0;
				}
				iVar8 = uVar6 * 0x30 + 0x30;
				uVar2 = uVar2 + iVar8;
				if ((uVar2 < uVar3) && (uVar6 = iVar5 + iVar8, uVar6 < uVar3)) {
					fVar12 = 0.0;
					if ((0.0 <= fVar9) && (fVar12 = fVar9, 1.0 < fVar9)) {
						fVar12 = 1.0;
					}
					fVar9 = 0.0;
					if ((0.0 <= fVar11) && (fVar9 = fVar11, 1.0 < fVar11)) {
						fVar9 = 1.0;
					}
					fVar11 = pSVar7[uVar4] + (pSVar7[uVar1] - pSVar7[uVar4]) * fVar10;
					return fVar11 + ((pSVar7[uVar2] + (pSVar7[uVar6] - pSVar7[uVar2]) * fVar12) - fVar11) * fVar9;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

// Namespace: 
private sealed class CourtworkPlayerSkin.WearFit // TypeDefIndex: 2680
{
	// Fields
	private const float Thickness = 0.7;
	private const float StandOff = 0.035;
	private Vector3 cA; // 0x10
	private Vector3 eA; // 0x1C
	private Vector3 cM; // 0x28
	private Vector3 eM; // 0x34
	private CourtworkPlayerSkin.Radial A; // 0x40
	private CourtworkPlayerSkin.Radial M; // 0x48
	private Matrix4x4 key; // 0x50

	// Properties
	public Vector3 Ratio { get; }

	// Methods

	public Vector3 get_Ratio()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		UnityEngine_Vector3_o UVar5;

		uVar1 = (this.eM).x;
		uVar2 = (this.eM).y;
		uVar3 = (this.eA).x;
		uVar4 = (this.eA).y;
		UVar5.x = (float)uVar1 / (float)uVar3;
		UVar5.z = (this.eM).z / (this.eA).z;
		UVar5.y = (float)uVar2 / (float)uVar4;
		return UVar5;
	}

	public static CourtworkPlayerSkin.WearFit Build(Transform avatarModel, Transform gHead, Transform modelHead, Transform modelRoot, List<Renderer> turnedOff)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		System___Canon_array *pSVar6;
		UnityEngine_Object_o *x;
		System_String_o *pSVar7;
		UnityEngine_Transform_array *pUVar8;
		System_Collections_Generic_List_Vector3__o *p;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Vector3__o *collection;
		Courtwork_CourtworkPlayerSkin_WearFit_o *__this_00;
		Courtwork_CourtworkPlayerSkin_Radial_o *pCVar9;
		undefined8 uVar10;
		System_InvalidOperationException_o *__this_01;
		UnityEngine_Transform_o *method_00;
		uint uVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		method_00 = modelRoot;
		if ((avatarModel != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<__Canon>(avatarModel,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar6 != null)) {
			uVar2 = (uint)pSVar6.Length;
			if ((int)uVar2 < 1) {
				pUVar12 = 0x0;
			}
			else {
				bVar4 = false;
				uVar11 = 0;
				pUVar12 = 0x0;
				uVar1 = uVar2;
				do {
					if (uVar1 <= uVar11) goto LAB_029b4178;
					pUVar13 = pSVar6[(int)uVar11];
					if (pUVar13 == null) goto LAB_029b4174;
					x =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar13);
					if (!bVar4) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar4 = true;
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						pSVar7 = UnityEngine_Object.get_name(pUVar13);
						bVar3 = System_String.op_Inequality(pSVar7,"Head");
						if (bVar3) {
							pSVar7 = UnityEngine_Object.get_name(pUVar13);
							bVar3 = System_String.op_Inequality(pSVar7,"HeadF");
							if (bVar3) goto LAB_029b3eac;
						}
						pUVar8 = UnityEngine_SkinnedMeshRenderer.get_bones(pUVar13);
						iVar5 = System_Array.IndexOf<__Canon>(pUVar8,gHead, Method_System_Array_IndexOf<Transform>__);
						if (-1 < iVar5) {
							bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
							if (!bVar3) {
								if (turnedOff == null) goto LAB_029b4174;
								bVar3 = System_Collections_Generic_List<__Canon>.Contains(turnedOff, pUVar13,  Method_System_Collections_Generic_List<Renderer>_Contains__);
								if (!bVar3) goto LAB_029b3eac;
							}
							pUVar12 = pUVar13;
						}
					}
		LAB_029b3eac:
					uVar1 = (uint)pSVar6.Length;
					uVar11 = uVar11 + 1;
				} while ((int)uVar11 < (int)uVar1);
			}
			if (((int)uVar2 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar4) {
				func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
				__this_01 = func_0x02615454();
				pSVar7 = func_0x02614fe8(&"the avatar's head mesh was not found");
				System_InvalidOperationException.ctor(__this_01,pSVar7);
				uVar10 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_WearFit_Build__);
				FUN_02615078(__this_01,uVar10);
			}
			p = Courtwork_CourtworkPlayerSkin_WearFit.HeadPoints(pUVar12,gHead,gHead,method_00);
			this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(this,Method_System_Collections_Generic_List<Vector3>__ctor__);
			if ((modelRoot != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<__Canon>(modelRoot,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar6 != null)) {
				uVar2 = (uint)pSVar6.Length;
				if (0 < (int)uVar2) {
					uVar11 = 0;
					do {
						if (uVar2 <= uVar11) {
		LAB_029b4178:
							ThrowIndexOutOfRangeException();
						}
						pUVar12 = pSVar6[(int)uVar11];
						if (pUVar12 == null) goto LAB_029b4174;
						pUVar13 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar12);
						bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
						if (bVar4) {
							pSVar7 = UnityEngine_Object.get_name(pUVar12);
							bVar4 = System_String.op_Inequality(pSVar7,"MercerBeard");
							if (bVar4) {
								pSVar7 = UnityEngine_Object.get_name(pUVar12);
								bVar4 = System_String.op_Inequality(pSVar7,"MercerWear");
								if (bVar4) {
									pSVar7 = UnityEngine_Object.get_name(pUVar12);
									bVar4 = System_String.op_Inequality(pSVar7,"MercerHair");
									if (bVar4) {
										pUVar8 = UnityEngine_SkinnedMeshRenderer.get_bones(pUVar12);
										iVar5 = System_Array.IndexOf<__Canon>(pUVar8,modelHead, Method_System_Array_IndexOf<Transform>__);
										if (-1 < iVar5) {
											collection = Courtwork_CourtworkPlayerSkin_WearFit.HeadPoints(pUVar12,modelHead, gHead,method_00);
											if (this == null) goto LAB_029b4174;
											System_Collections_Generic_List<Vector3>.AddRange(this,collection,  Method_System_Collections_Generic_List<Vector3>_AddRange__);
										}
									}
								}
							}
						}
						uVar2 = (uint)pSVar6.Length;
						uVar11 = uVar11 + 1;
					} while ((int)uVar11 < (int)uVar2);
				}
				if (p != null) {
					if (p._size < 200) {
		LAB_029b417c:
						uVar10 = func_0x02614fe8(&string___TypeInfo);
						func_0x02614ff8(uVar10,5);
						FUN_022f21f4();
					}
					if (this != null) {
						if (this._size < 200) goto LAB_029b417c;
						__this_00 =  func_0x02615454(Courtwork_CourtworkPlayerSkin_WearFit_TypeInfo);
						System_Object.ctor(__this_00);
						if (__this_00 != null) {
							pCVar9 = Courtwork_CourtworkPlayerSkin_WearFit.Normalised(p,&__this_00.cA,&__this_00.eA,method_00);
							__this_00.A = pCVar9;
							func_0x02614f88();
							pCVar9 = Courtwork_CourtworkPlayerSkin_WearFit.Normalised(this,&__this_00.cM,&__this_00.eM,method_00);
							__this_00.M = pCVar9;
							func_0x02614f88();
							if ((gHead != null) && (UnityEngine_Transform.get_worldToLocalMatrix(&UStack_a0,gHead), modelHead != null)) {
								UnityEngine_Transform.get_localToWorldMatrix(&UStack_e0,modelHead);
								UStack_160.m20 = UStack_a0.m20;
								UStack_160.m30 = UStack_a0.m30;
								UStack_160.m00 = UStack_a0.m00;
								UStack_160.m10 = UStack_a0.m10;
								UStack_160.m21 = UStack_a0.m21;
								UStack_160.m31 = UStack_a0.m31;
								UStack_160.m01 = UStack_a0.m01;
								UStack_160.m11 = UStack_a0.m11;
								UStack_160.m22 = UStack_a0.m22;
								UStack_160.m32 = UStack_a0.m32;
								UStack_160.m02 = UStack_a0.m02;
								UStack_160.m12 = UStack_a0.m12;
								UStack_160.m23 = UStack_a0.m23;
								UStack_160.m33 = UStack_a0.m33;
								UStack_160.m03 = UStack_a0.m03;
								UStack_160.m13 = UStack_a0.m13;
								UStack_1a0.m20 = UStack_e0.m20;
								UStack_1a0.m30 = UStack_e0.m30;
								UStack_1a0.m00 = UStack_e0.m00;
								UStack_1a0.m10 = UStack_e0.m10;
								UStack_1a0.m21 = UStack_e0.m21;
								UStack_1a0.m31 = UStack_e0.m31;
								UStack_1a0.m01 = UStack_e0.m01;
								UStack_1a0.m11 = UStack_e0.m11;
								UStack_1a0.m22 = UStack_e0.m22;
								UStack_1a0.m32 = UStack_e0.m32;
								UStack_1a0.m02 = UStack_e0.m02;
								UStack_1a0.m12 = UStack_e0.m12;
								UStack_1a0.m23 = UStack_e0.m23;
								UStack_1a0.m33 = UStack_e0.m33;
								UStack_1a0.m03 = UStack_e0.m03;
								UStack_1a0.m13 = UStack_e0.m13;
								func_0x02793410(&uStack_120,&UStack_160,&UStack_1a0,0);
								(__this_00.key).m20 = (float)(undefined4)uStack_118;
								(__this_00.key).m30 = (float)uStack_118._4_4_;
								(__this_00.key).m00 = (float)(undefined4)uStack_120;
								(__this_00.key).m10 = (float)uStack_120._4_4_;
								(__this_00.key).m21 = (float)(undefined4)uStack_108;
								(__this_00.key).m31 = (float)uStack_108._4_4_;
								(__this_00.key).m01 = (float)(undefined4)uStack_110;
								(__this_00.key).m11 = (float)uStack_110._4_4_;
								(__this_00.key).m22 = (float)(undefined4)uStack_f8;
								(__this_00.key).m32 = (float)uStack_f8._4_4_;
								(__this_00.key).m02 = (float)(undefined4)uStack_100;
								(__this_00.key).m12 = (float)uStack_100._4_4_;
								(__this_00.key).m23 = (float)(undefined4)uStack_e8;
								(__this_00.key).m33 = (float)uStack_e8._4_4_;
								(__this_00.key).m03 = (float)(undefined4)uStack_f0;
								(__this_00.key).m13 = (float)uStack_f0._4_4_;
								return __this_00;
							}
						}
					}
				}
			}
		}
		LAB_029b4174:
		ThrowNullReferenceException();
	}

	private static List<Vector3> HeadPoints(SkinnedMeshRenderer smr, Transform bone, Transform space)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Mesh_o *this;
		UnityEngine_Transform_array *array;
		UnityEngine_BoneWeight_array *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Matrix4x4_array *pUVar7;
		System_Collections_Generic_List_Vector3__o *__this_00;
		ulong uVar8;
		UnityEngine_Vector3_array *pUVar9;
		ulong uVar10;
		int *piVar11;
		float *pfVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o item;
		undefined8 uStack_2e0;
		undefined8 uStack_2d8;
		undefined8 uStack_2d0;
		undefined8 uStack_2c8;
		undefined8 uStack_2c0;
		undefined8 uStack_2b8;
		undefined8 uStack_2b0;
		undefined8 uStack_2a8;
		undefined8 uStack_2a0;
		undefined8 uStack_298;
		undefined8 uStack_290;
		undefined8 uStack_288;
		undefined8 uStack_280;
		undefined8 uStack_278;
		undefined8 uStack_270;
		undefined8 uStack_268;
		undefined1 auStack_260 [8];
		float fStack_258;
		undefined8 uStack_250;
		float fStack_248;
		undefined8 uStack_240;
		float fStack_238;
		undefined8 uStack_230;
		float fStack_228;
		undefined8 uStack_220;
		undefined8 uStack_218;
		undefined8 uStack_210;
		undefined8 uStack_208;
		undefined8 uStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;

		if ((smr != null) && (this = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(smr), this != null)) {
			bVar3 = UnityEngine_Mesh.get_isReadable(this);
			if (!bVar3) {
				FUN_022f21f4(this);
			}
			array = UnityEngine_SkinnedMeshRenderer.get_bones(smr);
			uVar4 = System_Array.IndexOf<__Canon>(array,bone, Method_System_Array_IndexOf<Transform>__);
			pUVar5 = UnityEngine_Mesh.get_boneWeights(this);
			pUVar6 = UnityEngine_Mesh.get_vertices(this);
			if ((space != null) && (UnityEngine_Transform.get_worldToLocalMatrix(&UStack_e0,space), bone != null)) {
				UnityEngine_Transform.get_localToWorldMatrix(&UStack_120,bone);
				UStack_1a0.m20 = UStack_e0.m20;
				UStack_1a0.m30 = UStack_e0.m30;
				UStack_1a0.m00 = UStack_e0.m00;
				UStack_1a0.m10 = UStack_e0.m10;
				UStack_1a0.m21 = UStack_e0.m21;
				UStack_1a0.m31 = UStack_e0.m31;
				UStack_1a0.m01 = UStack_e0.m01;
				UStack_1a0.m11 = UStack_e0.m11;
				UStack_1a0.m22 = UStack_e0.m22;
				UStack_1a0.m32 = UStack_e0.m32;
				UStack_1a0.m02 = UStack_e0.m02;
				UStack_1a0.m12 = UStack_e0.m12;
				UStack_1a0.m23 = UStack_e0.m23;
				UStack_1a0.m33 = UStack_e0.m33;
				UStack_1a0.m03 = UStack_e0.m03;
				UStack_1a0.m13 = UStack_e0.m13;
				UStack_1e0.m20 = UStack_120.m20;
				UStack_1e0.m30 = UStack_120.m30;
				UStack_1e0.m00 = UStack_120.m00;
				UStack_1e0.m10 = UStack_120.m10;
				UStack_1e0.m21 = UStack_120.m21;
				UStack_1e0.m31 = UStack_120.m31;
				UStack_1e0.m01 = UStack_120.m01;
				UStack_1e0.m11 = UStack_120.m11;
				UStack_1e0.m22 = UStack_120.m22;
				UStack_1e0.m32 = UStack_120.m32;
				UStack_1e0.m02 = UStack_120.m02;
				UStack_1e0.m12 = UStack_120.m12;
				UStack_1e0.m23 = UStack_120.m23;
				UStack_1e0.m33 = UStack_120.m33;
				UStack_1e0.m03 = UStack_120.m03;
				UStack_1e0.m13 = UStack_120.m13;
				func_0x02793410(&uStack_160,&UStack_1a0,&UStack_1e0,0);
				pUVar7 = UnityEngine_Mesh.get_bindposes(this);
				if (pUVar7 != null) {
					if ((uint)pUVar7.Length <= uVar4) {
		LAB_029bb248:
						ThrowIndexOutOfRangeException();
					}
					uStack_2b8._0_4_ = pUVar7[(int)uVar4].m22;
					uStack_2b8._4_4_ = pUVar7[(int)uVar4].m32;
					uStack_2c0._0_4_ = pUVar7[(int)uVar4].m02;
					uStack_2c0._4_4_ = pUVar7[(int)uVar4].m12;
					uStack_2a8._0_4_ = pUVar7[(int)uVar4].m23;
					uStack_2a8._4_4_ = pUVar7[(int)uVar4].m33;
					uStack_2b0._0_4_ = pUVar7[(int)uVar4].m03;
					uStack_2b0._4_4_ = pUVar7[(int)uVar4].m13;
					uStack_2d8._0_4_ = pUVar7[(int)uVar4].m20;
					uStack_2d8._4_4_ = pUVar7[(int)uVar4].m30;
					uStack_2e0._0_4_ = pUVar7[(int)uVar4].m00;
					uStack_2e0._4_4_ = pUVar7[(int)uVar4].m10;
					uStack_2c8._0_4_ = pUVar7[(int)uVar4].m21;
					uStack_2c8._4_4_ = pUVar7[(int)uVar4].m31;
					uStack_2d0._0_4_ = pUVar7[(int)uVar4].m01;
					uStack_2d0._4_4_ = pUVar7[(int)uVar4].m11;
					uStack_298 = uStack_158;
					uStack_2a0 = uStack_160;
					uStack_288 = uStack_148;
					uStack_290 = uStack_150;
					uStack_278 = uStack_138;
					uStack_280 = uStack_140;
					uStack_268 = uStack_128;
					uStack_270 = uStack_130;
					uStack_220 = uStack_2e0;
					uStack_218 = uStack_2d8;
					uStack_210 = uStack_2d0;
					uStack_208 = uStack_2c8;
					uStack_200 = uStack_2c0;
					uStack_1f8 = uStack_2b8;
					uStack_1f0 = uStack_2b0;
					uStack_1e8 = uStack_2a8;
					func_0x02793410(auStack_260,&uStack_2a0,&uStack_2e0,0);
					__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
					if (pUVar6 != null) {
						if (0 < (int)pUVar6.Length) {
							uVar10 = 0;
							uVar8 = pUVar6.Length & 0xffffffff;
							piVar11 = &pUVar5[0].m_BoneIndex0;
							pfVar12 = &pUVar6[0].z;
							do {
								pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
								if (pUVar5 == null) goto LAB_029bb244;
								uVar1 = (uint)pUVar5.Length;
								if ((long)(int)uVar1 <= (long)uVar10) {
									return __this_00;
								}
								if (uVar1 <= uVar10) goto LAB_029bb248;
								if ((*piVar11 == uVar4) && (0.6 < ((piVar11 + -4)).m_Weight0)) {
									if (uVar8 <= uVar10) goto LAB_029bb248;
									if (__this_00 == null) goto LAB_029bb244;
									fVar13 = ((pfVar12 + -2)).x;
									fVar15 = pfVar12[-1];
									pUVar9 = __this_00._items;
									fVar16 = *pfVar12;
									__this_00._version = __this_00._version + 1;
									if (pUVar9 == null) goto LAB_029bb244;
									uVar1 = __this_00._size;
									item.x = (float)uStack_230 + auStack_260._0_4_ * fVar13 + (float)uStack_250 * fVar15 + (float)uStack_240 * fVar16;
									fVar14 = (float)((ulong)uStack_230 >> 0x20) + auStack_260._4_4_ * fVar13 + (float)((ulong)uStack_250 >> 0x20) * fVar15 + (float)((ulong)uStack_240 >> 0x20) * fVar16;
									item.z = fStack_228 + fStack_258 * fVar13 + fStack_248 * fVar15 + fStack_238 * fVar16;
									if (uVar1 < (uint)pUVar9.Length) {
										__this_00._size = uVar1 + 1;
										if ((uint)pUVar9.Length <= uVar1) goto LAB_029bb248;
										pUVar9[(int)uVar1].x = item.x;
										pUVar9[(int)uVar1].y = fVar14;
										pUVar9[(int)uVar1].z = item.z;
									}
									else {
										item.y = fVar14;
										System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35C4B08 **)(*(long *)(pMVar2 + 0x38) + 0x58));
									}
								}
								uVar1 = (uint)pUVar6.Length;
								uVar8 = (ulong)uVar1;
								uVar10 = uVar10 + 1;
								piVar11 = piVar11 + 8;
								pfVar12 = pfVar12 + 3;
							} while ((long)uVar10 < (long)(int)uVar1);
						}
						return __this_00;
					}
				}
			}
		}
		LAB_029bb244:
		ThrowNullReferenceException();
	}

	private static CourtworkPlayerSkin.Radial Normalised(List<Vector3> p, out Vector3 c, out Vector3 e)
	{
		int capacity;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *this;
		Courtwork_CourtworkPlayerSkin_Radial_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Vector3_array *pUVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		float fVar10;
		ulong uVar9;
		float fVar11;
		undefined4 uVar12;
		ulong uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		float fStack_d0;
		float fStack_cc;
		undefined8 uStack_c0;
		undefined1 auStack_b0 [8];
		void *pvStack_a8;
		char cStack_a0;
		undefined7 uStack_9f;
		undefined8 uStack_98;
		undefined1 auStack_90 [16];
		undefined4 uStack_80;
		float fStack_7c;
		float fStack_78;
		int iStack_74;

		auStack_90._8_8_ = (void *)0x0;
		auStack_90._0_8_ = 0x0;
		fStack_78 = 0.0;
		iStack_74 = 0;
		uStack_80 = 0.0;
		fStack_7c = 0.0;
		UVar18 = System_Collections_Generic_List<Vector3>.get_Item(p,0,null);
		fVar17 = UVar18.x;
		uVar6 = *(undefined8 *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar5 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType * 0.5;
		fStack_d0 = (float)uVar6 * 0.5;
		fStack_cc = (float)((ulong)uVar6 >> 0x20) * 0.5;
		System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_b0,p, 0x0);
		auStack_90._8_8_ = pvStack_a8;
		uVar6 = CONCAT71(uStack_9f,cStack_a0);
		pvStack_a8 = (void *)0x0;
		cStack_a0 = '\0';
		auStack_90._0_8_ = auStack_b0;
		fStack_78 = (float)uStack_98;
		iStack_74 = (int)((ulong)uStack_98 >> 0x20);
		uStack_80 = (float)uVar6;
		fStack_7c = (float)((uint7)uStack_9f >> 0x18);
		uStack_c0 = UVar18._4_8_;
		auStack_b0 = (undefined1  [8])auStack_90;
		while (bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_90, 0x0), bVar3) {
			fVar8 = (float)uStack_c0 - fStack_d0;
			fVar7 = (float)((ulong)uStack_c0 >> 0x20);
			fVar10 = fVar7 - fStack_cc;
			uVar9 = CONCAT44(fVar10,fVar8);
			fStack_d0 = fStack_d0 + (float)uStack_c0;
			fStack_cc = fStack_cc + fVar7;
			uVar13 = CONCAT44(fStack_cc,fStack_d0);
			fVar7 = fVar17 - fVar5;
			if (uStack_80 <= fVar17 - fVar5) {
				fVar7 = uStack_80;
			}
			uVar9 = uVar9 ^ (uVar9 ^ CONCAT44(fStack_78,fStack_7c)) & ~CONCAT44(-(uint)(fVar10 < fStack_78),-(uint)(fVar8 < fStack_7c));
			uVar13 = uVar13 ^ (uVar13 ^ CONCAT44(fStack_78,fStack_7c)) & ~CONCAT44(-(uint)(fStack_78 < fStack_cc),-(uint)(fStack_7c < fStack_d0));
			fVar8 = fVar5 + fVar17;
			if (fVar5 + fVar17 <= uStack_80) {
				fVar8 = uStack_80;
			}
			fVar10 = (float)uVar9;
			fVar11 = (float)(uVar9 >> 0x20);
			fVar5 = (fVar8 - fVar7) * 0.5;
			fStack_d0 = ((float)uVar13 - fVar10) * 0.5;
			fStack_cc = ((float)(uVar13 >> 0x20) - fVar11) * 0.5;
			fVar17 = fVar7 + fVar5;
			uStack_c0 = CONCAT44(fVar11 + fStack_cc,fVar10 + fStack_d0);
		}
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b0,null);
		if (cStack_a0 == '\0') {
			c.x = fVar17;
			c.y = (float)(undefined4)uStack_c0;
			c.z = (float)uStack_c0._4_4_;
			uVar6 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
			fVar17 = (float)uVar6 * 0.001;
			fVar7 = (float)((ulong)uVar6 >> 0x20) * 0.001;
			fVar8 = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].interfaceType + 4) * 0.001;
			uVar9 = CONCAT44(fStack_d0,fVar5) ^ (CONCAT44(fStack_d0,fVar5) ^ CONCAT44(fVar7,fVar17)) & ~CONCAT44(-(uint)(fVar7 < fStack_d0),-(uint)(fVar17 < fVar5));
			if (fStack_cc <= fVar8) {
				fStack_cc = fVar8;
			}
			e.x = (float)(int)uVar9;
			e.y = (float)(int)(uVar9 >> 0x20);
			e.z = fStack_cc;
			capacity = p._size;
			this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
			method_00 = Method_System_Collections_Generic_List<Vector3>__ctor__;
			System_Collections_Generic_List<Vector3>.ctor(this,capacity, Method_System_Collections_Generic_List<Vector3>__ctor__);
			System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_b0,p, 0x0);
			auStack_90._8_8_ = pvStack_a8;
			uVar6 = CONCAT71(uStack_9f,cStack_a0);
			pvStack_a8 = (void *)0x0;
			cStack_a0 = '\0';
			auStack_90._0_8_ = auStack_b0;
			fStack_78 = (float)uStack_98;
			iStack_74 = (int)((ulong)uStack_98 >> 0x20);
			uStack_80 = (float)uVar6;
			fStack_7c = (float)((uint7)uStack_9f >> 0x18);
			auStack_b0 = (undefined1  [8])auStack_90;
			while (bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_90, 0x0), pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__, bVar3) {
				if (this == null) {
		LAB_029bb614:
					ThrowNullReferenceException();
				}
				fVar5 = c.z;
				uVar12 = c.x;
				uVar14 = c.y;
				uVar15 = e.x;
				uVar16 = e.y;
				pUVar4 = this._items;
				fVar17 = e.z;
				this._version = this._version + 1;
				if (pUVar4 == null) goto LAB_029bb614;
				uVar1 = this._size;
				UVar18.x = (uStack_80 - (float)uVar12) / (float)uVar15;
				fVar7 = (fStack_7c - (float)uVar14) / (float)uVar16;
				UVar18.z = (fStack_78 - fVar5) / fVar17;
				if (uVar1 < (uint)pUVar4.Length) {
					this._size = uVar1 + 1;
					pUVar4[(int)uVar1].x = UVar18.x;
					pUVar4[(int)uVar1].y = fVar7;
					pUVar4[(int)uVar1].z = UVar18.z;
				}
				else {
					UVar18.y = fVar7;
					System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar18,*(MethodInfo_35C4B08 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b0, 0x0);
			if (cStack_a0 == '\0') {
				__this_00 =  func_0x02615454(Courtwork_CourtworkPlayerSkin_Radial_TypeInfo);
				Courtwork_CourtworkPlayerSkin_Radial.ctor(__this_00,this,method_00);
				return __this_00;
			}
		}
		FUN_0264fc44();
	}

	private static Vector3 Div(Vector3 a, Vector3 b)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = a.x / b.x;
		UVar1.y = a.y / b.y;
		UVar1.z = a.z / b.z;
		return UVar1;
	}

	public Vector3 Map(Vector3 p)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		float fVar1;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		UnityEngine_Vector3_o u;
		UnityEngine_Vector3_o u_00;
		UnityEngine_Vector3_o UVar16;

		uVar5 = (this.cA).x;
		uVar8 = (this.cA).y;
		uVar13 = (this.eA).x;
		uVar14 = (this.eA).y;
		fVar3 = (this.cA).z;
		fVar15 = (this.eA).z;
		fVar11 = (p.x - (float)uVar5) / (float)uVar13;
		fVar12 = (p.y - (float)uVar8) / (float)uVar14;
		fVar15 = (p.z - fVar3) / fVar15;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		fVar3 = SQRT(fVar11 * fVar11 + fVar12 * fVar12 + fVar15 * fVar15);
		if (fVar3 < 1e-05) {
			uVar2._0_4_ = (this.cM).x;
			uVar2._4_4_ = (this.cM).y;
			fVar3 = (this.cM).z;
		LAB_029b5fe8:
			UVar16.z = fVar3;
			UVar16.x = (float)(int)uVar2;
			UVar16.y = (float)(int)((ulong)uVar2 >> 0x20);
			return UVar16;
		}
		if (this.A != null) {
			u.x = fVar11 / fVar3;
			fVar12 = fVar12 / fVar3;
			fVar15 = fVar15 / fVar3;
			u.y = fVar12;
			u.z = fVar15;
			fVar11 = Courtwork_CourtworkPlayerSkin_Radial.At(this.A,u,method);
			if (this.M != null) {
				u_00.y = fVar12;
				u_00.x = u.x;
				u_00.z = fVar15;
				fVar1 = Courtwork_CourtworkPlayerSkin_Radial.At(this.M,u_00,method_00);
				fVar4 = (fVar3 - fVar11) * 0.7 + fVar1;
				if (fVar4 <= fVar1 * 0.05) {
					fVar4 = fVar1 * 0.05;
				}
				fVar11 = (fVar3 - fVar11) / 0.03 + 1.0;
				fVar3 = 0.0;
				if ((0.0 <= fVar11) && (fVar3 = fVar11, 1.0 < fVar11)) {
					fVar3 = 1.0;
				}
				uVar6 = (this.eM).x;
				uVar9 = (this.eM).y;
				fVar4 = fVar4 + fVar3 * 0.035;
				uVar7 = (this.cM).x;
				uVar10 = (this.cM).y;
				uVar2 = CONCAT44((float)uVar10 + fVar12 * fVar4 * (float)uVar9, (float)uVar7 + u.x * fVar4 * (float)uVar6);
				fVar3 = (this.cM).z + fVar15 * fVar4 * (this.eM).z;
				goto LAB_029b5fe8;
			}
		}
		ThrowNullReferenceException();
	}

	public bool Stale(Transform gHead, Transform modelHead)
	{
		bool bVar1;
		System_IndexOutOfRangeException_o *__this_00;
		System_String_o *message;
		undefined8 uVar2;
		UnityEngine_Matrix4x4_o *pUVar3;
		uint uVar4;
		float fVar5;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		UnityEngine_Matrix4x4_o UStack_a0;
		UnityEngine_Matrix4x4_o UStack_60;

		UnityEngine_Transform.get_localToWorldMatrix(&UStack_a0,modelHead);
		UStack_120.m20 = UStack_60.m20;
		UStack_120.m30 = UStack_60.m30;
		UStack_120.m00 = UStack_60.m00;
		UStack_120.m10 = UStack_60.m10;
		UStack_120.m21 = UStack_60.m21;
		UStack_120.m31 = UStack_60.m31;
		UStack_120.m01 = UStack_60.m01;
		UStack_120.m11 = UStack_60.m11;
		UStack_120.m22 = UStack_60.m22;
		UStack_120.m32 = UStack_60.m32;
		UStack_120.m02 = UStack_60.m02;
		UStack_120.m12 = UStack_60.m12;
		UStack_120.m23 = UStack_60.m23;
		UStack_120.m33 = UStack_60.m33;
		UStack_120.m03 = UStack_60.m03;
		UStack_120.m13 = UStack_60.m13;
		UStack_160.m20 = UStack_a0.m20;
		UStack_160.m30 = UStack_a0.m30;
		UStack_160.m00 = UStack_a0.m00;
		UStack_160.m10 = UStack_a0.m10;
		UStack_160.m21 = UStack_a0.m21;
		UStack_160.m31 = UStack_a0.m31;
		UStack_160.m01 = UStack_a0.m01;
		UStack_160.m11 = UStack_a0.m11;
		UStack_160.m22 = UStack_a0.m22;
		UStack_160.m32 = UStack_a0.m32;
		UStack_160.m02 = UStack_a0.m02;
		UStack_160.m12 = UStack_a0.m12;
		UStack_160.m23 = UStack_a0.m23;
		UStack_160.m33 = UStack_a0.m33;
		UStack_160.m03 = UStack_a0.m03;
		UStack_160.m13 = UStack_a0.m13;
		func_0x02793410(&fStack_e0,&UStack_120,&UStack_160,0);
		uVar4 = 0;
		bVar1 = true;
		do {
			if ((int)uVar4 < 6) {
				if ((int)uVar4 < 3) {
					pUVar3 = &this.key;
					fVar5 = fStack_e0;
					if (((uVar4 != 0) && (pUVar3 = &(this.key).m10, fVar5 = fStack_dc, uVar4 != 1)) && (pUVar3 = &(this.key).m20, fVar5 = fStack_d8, uVar4 != 2)) {
		LAB_029b3c40:
						func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
						__this_00 = func_0x02615454();
						message = func_0x02614fe8(&"Invalid matrix index!");
						System_IndexOutOfRangeException.ctor(__this_00,message);
						uVar2 = func_0x02614fe8(&Method_UnityEngine_Matrix4x4_get_Item__);
						FUN_02615078(__this_00,uVar2);
					}
				}
				else {
					pUVar3 = &(this.key).m30;
					fVar5 = fStack_d4;
					if (((uVar4 != 3) && (pUVar3 = &(this.key).m01, fVar5 = fStack_d0, uVar4 != 4)) && (pUVar3 = &(this.key).m11, fVar5 = fStack_cc, uVar4 != 5)) goto LAB_029b3c40;
				}
			}
			else if ((int)uVar4 < 9) {
				pUVar3 = &(this.key).m21;
				fVar5 = fStack_c8;
				if (((uVar4 != 6) && (pUVar3 = &(this.key).m31, fVar5 = fStack_c4, uVar4 != 7)) && (pUVar3 = &(this.key).m02, fVar5 = fStack_c0, uVar4 != 8)) goto LAB_029b3c40;
			}
			else {
				pUVar3 = &(this.key).m12;
				fVar5 = fStack_bc;
				if (((uVar4 != 9) && (pUVar3 = &(this.key).m22, fVar5 = fStack_b8, uVar4 != 10)) && (pUVar3 = &(this.key).m32, fVar5 = fStack_b4, uVar4 != 0xb)) goto LAB_029b3c40;
			}
			if (0.002 < ABS(fVar5 - pUVar3.m00)) {
				return bVar1;
			}
			bVar1 = uVar4 < 0xb;
			uVar4 = uVar4 + 1;
			if (uVar4 == 0xc) {
				return bVar1;
			}
		} while( true );
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class CourtworkPlayerSkin.<>c // TypeDefIndex: 2681
{
	// Fields
	public static readonly CourtworkPlayerSkin.<>c <>9; // 0x0
	public static Func<int, bool> <>9__31_0; // 0x8

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(Courtwork_CourtworkPlayerSkin_<>c_TypeInfo);
		System_Object.ctor(this);
		Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <LoadHair>b__31_0(int id)
	{
		byte extraout_var;
		Il2CppClass *pIVar1;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType;
		if (pIVar1 != null) {
			FUN_0412f9ac(pIVar1,id, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_ContainsKey__ + 0x38) + 0xd0));
			return (bool)((byte)~extraout_var >> 7);
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private struct CourtworkPlayerSkin.<>c__DisplayClass138_0 // TypeDefIndex: 2682
{
	// Fields
	public Animator anim; // 0x0
	public Quaternion inv; // 0x8
	public CourtworkPlayerSkin <>4__this; // 0x18
}

// Namespace: 
[CompilerGenerated]
private sealed class CourtworkPlayerSkin.<>c__DisplayClass165_0 // TypeDefIndex: 2683
{
	// Fields
	public Vector3 mq; // 0x10
	public Vector3 s; // 0x1C
	public Vector3 mp; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Vector3 <ReshapeWear>b__0(Vector3 p)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		UnityEngine_Vector3_o UVar7;

		uVar3 = (this.s).x;
		uVar5 = (this.s).y;
		uVar1 = (this.mp).x;
		uVar2 = (this.mp).y;
		uVar4 = (this.mq).x;
		uVar6 = (this.mq).y;
		UVar7.x = (float)uVar4 + (float)uVar3 * (p.x - (float)uVar1);
		UVar7.z = (this.mq).z + (this.s).z * (p.z - (this.mp).z);
		UVar7.y = (float)uVar6 + (float)uVar5 * (p.y - (float)uVar2);
		return UVar7;
	}
}

// Namespace: 
[CompilerGenerated]
private struct CourtworkPlayerSkin.<>c__DisplayClass182_0 // TypeDefIndex: 2684
{
	// Fields
	public Quaternion inv; // 0x0
	public Transform hand; // 0x10
}

// Namespace: 
[CompilerGenerated]
private struct CourtworkPlayerSkin.<>c__DisplayClass57_0 // TypeDefIndex: 2685
{
	// Fields
	public uint[] bits; // 0x0
}

// Namespace: Courtwork
[DefaultExecutionOrder(150)]
public class CourtworkPlayerSkin : MonoBehaviour // TypeDefIndex: 2686
{
	// Fields
	public static bool MercerWearOn; // 0x0
	private static Dictionary<int, CourtworkAvatar.SheetPiece> sWear; // 0x8
	private static bool sWearTried; // 0x10
	private static bool sHasBeards; // 0x11
	private static List<Vector4> sCoverUv; // 0x18
	private static Matrix4x4[] sWearBind; // 0x20
	private static Mesh sCoverMesh; // 0x28
	private static Mesh sCoverFrom; // 0x30
	private static readonly int CoverBitsId; // 0x38
	private const int ShortsBit = 32;
	private const int FeetBit = 33;
	private const int SkirtId = 6;
	private const int BeardKind = 2;
	private SkinnedMeshRenderer mercerBody; // 0x20
	private SkinnedMeshRenderer wearSmr; // 0x28
	private SkinnedMeshRenderer beardSmr; // 0x30
	private Mesh wearMesh; // 0x38
	private Mesh beardMesh; // 0x40
	private int wearTop; // 0x48
	private int wearBot; // 0x4C
	private int wearPal; // 0x50
	private int wearBeard; // 0x54
	private int beardPal; // 0x58
	private static Dictionary<int, CourtworkAvatar.SheetPiece> sHair; // 0x40
	private static bool sHairTried; // 0x48
	private SkinnedMeshRenderer hairSmr; // 0x60
	private Mesh hairMesh; // 0x68
	private int hairCut; // 0x70
	private int hairPal; // 0x74
	private const int AccSlots = 6;
	private readonly SkinnedMeshRenderer[,] accSmr; // 0x78
	private readonly Mesh[,] accMesh; // 0x80
	[TupleElementNames(new[] { "id", "col", "pal" })]
	private readonly ValueTuple<int, int, int>[] accOn; // 0x88
	private Transform[] accBones; // 0x90
	private bool accReady; // 0x98
	private int accHatHair; // 0x9C
	private static readonly Vector3 HeadC; // 0x4C
	private const int ShAz = 48;
	private const int ShEl = 24;
	private static readonly Dictionary<int, float[]> sShell; // 0x58
	public static bool Enabled; // 0x60
	private const string PrefabName = "MercerPlayer";
	private static readonly Vector3 HeadCentre; // 0x64
	private static readonly Vector3 HeadRadii; // 0x70
	private static readonly Vector3 EyePoint; // 0x7C
	private static GameObject sPrefab; // 0x88
	private static bool sPrefabMissing; // 0x90
	private static bool sHooked; // 0x91
	private static Mesh sDummy; // 0x98
	private static Camera sSelfEye; // 0xA0
	private static readonly int SelfViewId; // 0xA8
	private static readonly int HideOnId; // 0xAC
	private static readonly int HideMtxId; // 0xB0
	private static readonly int HairColorId; // 0xB4
	private static readonly int KindId; // 0xB8
	private static readonly List<Renderer> sScan; // 0xC0
	private Vector3 headCentreRest; // 0xA0
	private Vector3 headRadiiRest; // 0xAC
	private Vector3 eyePointRest; // 0xB8
	private bool keepGear; // 0xC4
	private Color skinBase; // 0xC8
	private Color skinCol; // 0xD8
	private readonly List<Material> ownMats; // 0xE8
	private static readonly int SkinTintId; // 0xC8
	private float wearScale; // 0xF0
	private Vector3 wearOffset; // 0xF4
	[TupleElementNames(new[] { "p", "s" })]
	private readonly Dictionary<Transform, ValueTuple<Vector3, Vector3>> wearRest; // 0x100
	private CourtworkPlayerSkin.WearFit wearFit; // 0x108
	private bool wearFitFailed; // 0x110
	private readonly Dictionary<MeshFilter, Mesh> wearOrig; // 0x118
	private readonly Dictionary<Mesh, Mesh> wearMade; // 0x120
	private readonly HashSet<Mesh> wearMadeSet; // 0x128
	private CourtworkAvatar avatar; // 0x130
	private Transform model; // 0x138
	private Transform root; // 0x140
	private NetPlayer net; // 0x148
	private bool netLooked; // 0x150
	private float s0; // 0x154
	private bool failed; // 0x158
	private CourtworkPlayerSkin.Link hips; // 0x160
	private CourtworkPlayerSkin.Link spine; // 0x188
	private CourtworkPlayerSkin.Link chest; // 0x1B0
	private CourtworkPlayerSkin.Link neck; // 0x1D8
	private CourtworkPlayerSkin.Link head; // 0x200
	private readonly CourtworkPlayerSkin.Link[,] arm; // 0x228
	private readonly CourtworkPlayerSkin.Link[,] leg; // 0x230
	private readonly CourtworkPlayerSkin.Link[,,] finger; // 0x238
	private readonly Vector3[,,] fingerAx; // 0x240
	private readonly Quaternion[,,] fingerRel; // 0x248
	private readonly Vector3[] oppAx; // 0x250
	private bool fingerHinges; // 0x258
	private readonly float[,] armLen; // 0x260
	private readonly float[,] legLen; // 0x268
	private Vector3 hipsOff; // 0x270
	private Vector3 neckToHead; // 0x27C
	private Vector3 headOff; // 0x288
	private Vector3 headCentreOff; // 0x294
	private float footDrop; // 0x2A0
	private readonly List<Renderer> turnedOff; // 0x2A8
	private SkinnedMeshRenderer dummyOn; // 0x2B0
	private Bounds dummyBounds; // 0x2B8
	private Material[] selfMats; // 0x2D0
	private readonly Dictionary<int, List<SkinnedMeshRenderer>> hairs; // 0x2D8
	private readonly Dictionary<Material, Material> hairMats; // 0x2E0
	private int hairOn; // 0x2E8
	private Color hairCol; // 0x2EC
	private static readonly Vector3 HairHideGrow; // 0xCC
	private int childCount; // 0x2FC
	private int tick; // 0x300
	private int seenBuild; // 0x304
	private readonly Dictionary<Material, Material> clothMats; // 0x308
	private readonly Dictionary<int, List<SkinnedMeshRenderer>> shirts; // 0x310
	private readonly List<SkinnedMeshRenderer> bodies; // 0x318
	private int shirtOn; // 0x320
	private Color shirtCol; // 0x324
	private static readonly int ClothColorId; // 0xD8
	private static readonly int CoverMaskId; // 0xDC
	private readonly Dictionary<Renderer, bool> keptGear; // 0x338
	private readonly List<Transform> wearKids; // 0x340
	private readonly List<bool> wearKidFace; // 0x348
	private readonly List<MeshFilter> wearKidMf; // 0x350
	private Transform wearKidsOf; // 0x358
	private int wearKidsCount; // 0x360
	private static readonly float[,] RestBend; // 0xE0
	private static readonly float[,] FistBend; // 0xE8
	private const float ThumbOppRest = 4;
	private const float ThumbOppFist = 38;
	private static readonly float[] ThumbRest; // 0xF0
	private static readonly float[] ThumbFist; // 0xF8

	// Methods

	private static int WearKey(int kind, int id)
	{
		return id + kind * 1000;
	}

	private static bool Coiled(int s)
	{
		return (bool)((uint)s < 0x27 & (byte)(0x6100700a0e >> ((ulong)(uint)s & 0x3f)));
	}

	private static void LoadHair()
	{
		uint uVar1;
		uint uVar2;
		SunsetCourt_CourtworkAvatar_c *pSVar3;
		Courtwork_CourtworkPlayerSkin_c *pCVar4;
		Courtwork_CourtworkPlayerSkin___c_c *pCVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		byte bVar8;
		short sVar9;
		int iVar10;
		uint uVar11;
		int iVar12;
		uint uVar13;
		uint item;
		uint item_00;
		UnityEngine_Object_o *x;
		Il2CppClass *pIVar14;
		System_Byte_array *pSVar15;
		System_IO_Stream_o *input;
		System_IO_BinaryReader_o *this;
		System_Char_array *val;
		System_String_o *pSVar16;
		UnityEngine_Vector3_array *pUVar17;
		UnityEngine_Vector3_array *pUVar18;
		System_Byte_array *pSVar19;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_BoneWeight_array *pUVar20;
		byte *pbVar21;
		System_String_o *str0;
		System_IO_IOException_o *pSVar22;
		undefined8 uVar23;
		System_Int32_array *pSVar24;
		System_IO_BinaryReader_c *pSVar25;
		int *piVar26;
		uint uVar27;
		ulong uVar28;
		System_Func_int__bool__o *__this_01;
		int iVar29;
		float *pfVar30;
		undefined8 *puVar31;
		float *pfVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_110;
		undefined4 uStack_c8;
		UnityEngine_Vector3_array *pUStack_c0;
		UnityEngine_Vector3_array *pUStack_b8;
		UnityEngine_Vector2_array *pUStack_b0;
		System_Byte_array *pSStack_a8;
		System_Byte_array *pSStack_a0;
		UnityEngine_BoneWeight_array *pUStack_98;
		System_Int32_array *pSStack_90;
		undefined8 uStack_88;
		uint uStack_74;

		uStack_74 = 0;
		uStack_c8 = 0;
		pUStack_b8 = 0x0;
		pUStack_c0 = 0x0;
		pSStack_a8 = 0x0;
		pUStack_b0 = 0x0;
		pUStack_98 = 0x0;
		pSStack_a0 = 0x0;
		uStack_88._0_1_ = false;
		uStack_88._1_1_ = false;
		uStack_88._2_2_ = 0;
		uStack_88._4_4_ = 0.0;
		pSStack_90 = 0x0;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if ((char)Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].offset == '\0') {
			*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].offset = 1;
			x =  UnityEngine_Resources.Load<__Canon>("MercerHair", Method_UnityEngine_Resources_Load<TextAsset>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar7 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar7) {
				pIVar14 =  func_0x02615454(System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TypeInfo);
				System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.ctor(pIVar14, Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>__ctor__);
				pSVar15 = UnityEngine_TextAsset.get_bytes(x);
				input = func_0x02615454(System_IO_MemoryStream_TypeInfo);
				System_IO_MemoryStream.ctor(input,pSVar15);
				this = func_0x02615454(System_IO_BinaryReader_TypeInfo);
				System_IO_BinaryReader.ctor(this,input);
				val =  (*(code *)(this.klass.vtable)._22_ReadString.method) (this,4,(this.klass.vtable)._23_ReadChars.methodPtr);
				pSVar16 = System_String.CreateString(0x0,val);
				bVar7 = System_String.op_Inequality(pSVar16,"CWHR");
				if ((bVar7) || (iVar10 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr), iVar10 != 1))
				{
					func_0x02614fe8(&System_IO_IOException_TypeInfo);
					pSVar22 = func_0x02615454();
					pSVar16 = func_0x02614fe8(&"not a hair file");
					System_IO_IOException.ctor(pSVar22,pSVar16);
					uVar23 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_LoadHair__);
					FUN_02615078(pSVar22,uVar23);
				}
				iVar10 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
				if (iVar10 < 1) {
					bVar7 = false;
				}
				else {
					bVar7 = false;
					iVar29 = 0;
					puVar31 = (undefined8 *)((ulong)&pUStack_c0 | 8);
					do {
						sVar9 = (*(code *)(this.klass.vtable)._12_ReadChar.method) (this,(this.klass.vtable)._13_ReadInt16.methodPtr);
						uStack_74 = (uint)sVar9;
						bVar8 = (*(code *)(this.klass.vtable)._9_ReadBoolean.method) (this,(this.klass.vtable)._10_ReadByte.methodPtr);
						if (!bVar7) {
							if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar7 = true;
						}
						uVar2 = bVar8 - 1;
						uVar11 = *(uint *)((long)&SunsetCourt_CourtworkAvatar_TypeInfo.interfaceOffsets[0x11]. interfaceType + 4);
						uVar27 = uVar11;
						if ((int)uVar2 <= (int)uVar11) {
							uVar27 = uVar2;
						}
						uVar2 = 0;
						if (-1 < (int)uVar11) {
							uVar2 = uVar27;
						}
						if (bVar8 != 0) {
							uVar27 = 0;
							do {
								uVar11 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
								pUVar17 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar11);
								pUVar18 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar11);
								if (0 < (int)uVar11) {
									uVar28 = 0;
									pfVar30 = &pUVar17[0].z;
									pfVar32 = &pUVar18[0].z;
									do {
										fVar33 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										fVar34 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										fVar35 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										((pfVar30 + -2)).x = fVar33;
										pfVar30[-1] = fVar34;
										*pfVar30 = fVar35;
										fVar33 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										fVar34 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										fVar35 = (float)(*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
										uVar28 = uVar28 + 1;
										pfVar30 = pfVar30 + 3;
										((pfVar32 + -2)).x = fVar33;
										pfVar32[-1] = fVar34;
										*pfVar32 = fVar35;
										pfVar32 = pfVar32 + 3;
									} while (uVar11 != uVar28);
								}
								pSVar15 =  (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar11,(this.klass.vtable)._25_ReadBytes.methodPtr);
								pSVar19 =  (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar11,(this.klass.vtable)._25_ReadBytes.methodPtr);
								iVar12 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
								__this_00 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
								System_Collections_Generic_List<int>.ctor(__this_00,iVar12 * 3, Method_System_Collections_Generic_List<int>__ctor__);
								if (0 < iVar12) {
									do {
										uVar13 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
										item = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
										item_00 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
										pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
										if (((((int)uVar11 <= (int)item_00) || ((int)uVar11 <= (int)item)) || ((int)uVar11 <= (int)uVar13)) || ((int)(item | uVar13 | item_00) < 0)) {
											pSVar16 = System_Int32.ToString((int)&uStack_74);
											str0 = func_0x02614fe8(&"bad triangle in style ");
											pSVar16 = System_String.Concat(str0,pSVar16);
											func_0x02614fe8(&System_IO_IOException_TypeInfo);
											pSVar22 = func_0x02615454();
											System_IO_IOException.ctor(pSVar22,pSVar16);
											uVar23 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_LoadHair__);
											FUN_02615078(pSVar22,uVar23);
										}
										uVar1 = (uint)pSVar15.Length;
										if (pSVar15[(int)uVar13] == 0) {
											if (pSVar15[(int)item] != 0) goto LAB_029a807c;
											if (pSVar15[item_00] != 0) goto LAB_029a807c;
										}
										else {
		LAB_029a807c:
											if (__this_00 == null) {
		LAB_029a84e4:
												ThrowNullReferenceException();
											}
											pSVar24 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											if (pSVar24 == null) goto LAB_029a84e4;
											uVar1 = __this_00._size;
											if (uVar1 < (uint)pSVar24.Length) {
												__this_00._size = uVar1 + 1;
												pSVar24[(int)uVar1] = uVar13;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar13, *(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar24 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											uVar13 = __this_00._size;
											if (uVar13 < (uint)pSVar24.Length) {
												__this_00._size = uVar13 + 1;
												pSVar24[(int)uVar13] = item;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar24 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											uVar13 = __this_00._size;
											if (uVar13 < (uint)pSVar24.Length) {
												__this_00._size = uVar13 + 1;
												pSVar24[(int)uVar13] = item_00;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
										}
										iVar12 = iVar12 + -1;
									} while (iVar12 != 0);
								}
								uVar13 = uStack_74;
								if (uVar27 == uVar2) {
									puVar31[6] = 0;
									puVar31[1] = 0;
									*puVar31 = 0;
									puVar31[3] = 0;
									puVar31[2] = 0;
									puVar31[5] = 0;
									puVar31[4] = 0;
									pUStack_c0 = pUVar17;
									func_0x02614f88(&pUStack_c0,pUVar17);
									pUStack_b8 = pUVar18;
									func_0x02614f88(puVar31,pUVar18);
									pUStack_b0 =  func_0x02614ff8(UnityEngine_Vector2___TypeInfo,uVar11);
									func_0x02614f88(&pUStack_b0);
									pSStack_a8 = pSVar15;
									func_0x02614f88(&pSStack_a8,pSVar15);
									pSStack_a0 = pSVar19;
									func_0x02614f88(&pSStack_a0);
									pSStack_90 = System_Collections_Generic_List<int>.ToArray(__this_00,  Method_System_Collections_Generic_List<int>_ToArray__);
									func_0x02614f88(&pSStack_90);
									uStack_88._0_2_ = CONCAT11((ulong)uStack_74 < 0x27 & (byte)(0x6100700a0e >> ((ulong)uStack_74 & 0x3f)),1);
									uStack_88._4_4_ = 12.0;
									pUVar20 =  func_0x02614ff8(UnityEngine_BoneWeight___TypeInfo,1);
									pUVar20[0].m_Weight1 = 0.0;
									pUVar20[0].m_Weight2 = 0.0;
									pUVar20[0].m_Weight0 = 1.0;
									pUVar20[0].m_Weight3 = 0.0;
									pUVar20[0].m_BoneIndex0 = 5;
									pUVar20[0].m_BoneIndex1 = 0;
									pUVar20[0].m_BoneIndex2 = 0;
									pUVar20[0].m_BoneIndex3 = 0;
									pUStack_98 = pUVar20;
									func_0x02614f88(&pUStack_98);
									SStack_110.n = pUStack_b8;
									SStack_110.v = pUStack_c0;
									SStack_110.s = pSStack_a8;
									SStack_110.uv = pUStack_b0;
									SStack_110.w = pUStack_98;
									SStack_110.tone = pSStack_a0;
									SStack_110.hair = uStack_88._0_1_;
									SStack_110.coiled = uStack_88._1_1_;
									SStack_110._58_2_ = uStack_88._2_2_;
									SStack_110.grain = uStack_88._4_4_;
									SStack_110.t = pSStack_90;
									System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.set_Item(pIVar14,uVar13,&SStack_110,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_set_Item__);
								}
								uVar27 = uVar27 + 1;
							} while (uVar27 != bVar8);
						}
						iVar29 = iVar29 + 1;
					} while (iVar29 != iVar10);
				}
				pSVar25 = this.klass;
				uVar28 = (ulong)*(ushort *)&pSVar25.field_0x126;
				if (uVar28 != 0) {
					piVar26 = (int *)(*(long *)&pSVar25.field_0x90 + 8);
					do {
						if (*(System_IDisposable_c **)(piVar26 + -2) == System_IDisposable_TypeInfo) {
							pbVar21 = &pSVar25.typeHierarchyDepth + (long)*piVar26 * 0x10;
							goto LAB_029a83c4;
						}
						uVar28 = uVar28 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar28 != 0);
				}
				pbVar21 = (byte *)func_0x0265150c(this,System_IDisposable_TypeInfo,0);
		LAB_029a83c4:
				(**(code **)pbVar21) (this,(((System_IO_BinaryReader_VTable *)(pbVar21 + 8))._0_Equals).methodPtr);
				pCVar4 = Courtwork_CourtworkPlayerSkin_TypeInfo;
				Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType = pIVar14;
				func_0x02614f88(pCVar4.interfaceOffsets + 4,pIVar14);
				UnityEngine_Resources.UnloadAsset(x);
				if (*(int *)&Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				__this_01 = *(System_Func_int__bool__o **) &Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets.offset;
				if (__this_01 == null) {
					pIVar14 = Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets.interfaceType;
					__this_01 = func_0x02615454(System_Func<int,_bool>_TypeInfo);
					System_Func<int,_bool>.ctor(__this_01,pIVar14, (longlong)Method_Courtwork_CourtworkPlayerSkin_<>c_<LoadHair>b__31_0__, 0x0);
					pCVar5 = Courtwork_CourtworkPlayerSkin_<>c_TypeInfo;
					*(System_Func_int__bool__o **) &Courtwork_CourtworkPlayerSkin_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
					func_0x02614f88(&pCVar5.interfaceOffsets.offset,__this_01);
				}
				if ((!bVar7) && (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				pSVar3 = SunsetCourt_CourtworkAvatar_TypeInfo;
				*(System_Func_int__bool__o **)&SunsetCourt_CourtworkAvatar_TypeInfo.interfaceOffsets.offset = __this_01;
				func_0x02614f88(&pSVar3.interfaceOffsets.offset,__this_01);
			}
		}
		return;
	}

	private void InitAcc(Transform[] bones)
	{
		long lVar1;
		ulong uVar2;
		System_ValueTuple_int__int__int__array *pSVar3;
		System_ValueTuple_int__int__int__o SStack_40;

		this.accBones = bones;
		func_0x02614f88();
		uVar2 = 0;
		lVar1 = 0;
		while( true ) {
			pSVar3 = this.accOn;
			SStack_40.Item3 = 0;
			SStack_40.Item1 = 0;
			SStack_40.Item2 = 0;
			System_ValueTuple<int,_int,_int>.ctor(&SStack_40,-99,0,-1,null);
			if ((uint)pSVar3.Length <= uVar2) break;
			uVar2 = uVar2 + 1;
			*(undefined8 *)((long)&pSVar3[0].Item1 + lVar1) = SStack_40._0_8_;
			*(int *)((long)&pSVar3[0].Item3 + lVar1) = SStack_40.Item3;
			lVar1 = lVar1 + 0xc;
			if (uVar2 == 6) {
				this.accReady = true;
				return;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void ApplyAcc(AvatarStyle st, int pal)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *method_00;
		int id;
		MethodInfo *in_stack_ffffffffffffffb8;

		if (this.accReady != false) {
			bVar2 = SunsetCourt_CourtworkAvatar.SheetSetOwnAcc(this.avatar,true);
			if (bVar2) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
			}
			iVar1 = 6;
			if (st.face != 7) {
				iVar1 = st.face;
			}
			if (st.shirtType == 10) {
				id = 0;
			}
			else {
				id = st.head;
			}
			Courtwork_CourtworkPlayerSkin.AccSlot(this,0,0,id,0,5,st.headCol,pal,true,in_stack_ffffffffffffffb8);
			Courtwork_CourtworkPlayerSkin.AccSlot(this,1,1,iVar1,0,5,st.faceCol,pal,true,in_stack_ffffffffffffffb8);
			iVar1 = st.neck;
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = SunsetCourt_AvatarStyle.get_Female(st);
			Courtwork_CourtworkPlayerSkin.AccSlot(this,2,2,iVar1,(uint)bVar2,3,st.neckCol,pal,false,in_stack_ffffffffffffffb8);
			Courtwork_CourtworkPlayerSkin.AccSlot(this,3,3,st.wrist,0,7,st.wristCol,pal,false,in_stack_ffffffffffffffb8);
			Courtwork_CourtworkPlayerSkin.AccSlot(this,4,3,st.wristR,1,10,st.wristColR,pal,false,in_stack_ffffffffffffffb8);
			Courtwork_CourtworkPlayerSkin.AccSlot(this,5,4,st.back,0,3,st.backCol,pal,false,in_stack_ffffffffffffffb8);
		}
		return;
	}

	private static int ShellBin(Vector3 u)
	{
		uint uVar1;
		float fVar2;
		float fVar3;

		fVar2 = u.y;
		fVar3 = -1.0;
		if ((-1.0 <= fVar2) && (fVar3 = fVar2, 1.0 < fVar2)) {
			fVar3 = 1.0;
		}
		fVar2 = (float)func_0x05c33a40(u.x,u.z);
		fVar3 = (float)func_0x05c33ac0(fVar3);
		uVar1 = (uint)(((fVar3 + 1.5707964) / 3.1415927) * 24.0);
		if (0x16 < (int)uVar1) {
			uVar1 = 0x17;
		}
		return (int)(((fVar2 + 3.1415927) / 6.2831855) * 48.0) % 0x30 + (uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU)) * 0x30;
	}

	private static float[] Dilate(float[] r, int passes)
	{
		ulong uVar1;
		uint uVar2;
		Il2CppClass *pIVar3;
		Il2CppObject *pIVar4;
		long lVar5;
		int iVar6;
		ulong uVar7;
		int iVar8;
		long lVar9;
		int iVar10;
		long lVar11;
		ulong uVar12;
		int iVar13;
		int iVar14;
		int iVar15;
		int iVar16;
		float fVar17;
		float fVar18;

		if (0 < passes) {
			if (r == null) {
		LAB_029a96b4:
				ThrowNullReferenceException();
			}
			iVar16 = 0;
			do {
				pIVar4 = System_Array.Clone(r);
				pIVar3 = float___TypeInfo;
				if (pIVar4 == null) goto LAB_029a96b4;
				lVar5 = func_0x0261508c(pIVar4,float___TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pIVar4,pIVar3);
				}
				lVar9 = 0;
				iVar10 = -1;
				do {
					lVar11 = 0;
					uVar12 = 0x2f;
					iVar13 = iVar10;
					do {
						uVar1 = lVar11 + lVar9 * 0x30;
						if ((*(ulong *)(lVar5 + 0x18) & 0xffffffff) <= uVar1) {
		LAB_029a96b0:
							ThrowIndexOutOfRangeException();
						}
						fVar17 = *(float *)(lVar5 + uVar1 * 4 + 0x20);
						iVar14 = -1;
						iVar15 = iVar13;
						do {
							if ((uint)(iVar14 + (int)lVar9) < 0x18) {
								iVar6 = 3;
								uVar7 = uVar12;
								iVar8 = iVar15;
								do {
									uVar2 = iVar8 + (int)(uVar7 / 0x30) * -0x30;
									if ((uint)*(ulong *)(lVar5 + 0x18) <= uVar2) goto LAB_029a96b0;
									iVar8 = iVar8 + 1;
									uVar7 = (ulong)((int)uVar7 + 1);
									fVar18 = *(float *)(lVar5 + (ulong)uVar2 * 4 + 0x20);
									if (fVar17 <= fVar18) {
										fVar17 = fVar18;
									}
									iVar6 = iVar6 + -1;
								} while (iVar6 != 0);
							}
							iVar14 = iVar14 + 1;
							iVar15 = iVar15 + 0x30;
						} while (iVar14 != 2);
						if ((uint)r.Length <= uVar1) goto LAB_029a96b0;
						lVar11 = lVar11 + 1;
						iVar13 = iVar13 + 1;
						uVar12 = (ulong)((int)uVar12 + 1);
						r[uVar1] = fVar17;
					} while (lVar11 != 0x30);
					lVar9 = lVar9 + 1;
					iVar10 = iVar10 + 0x30;
				} while (lVar9 != 0x18);
				iVar16 = iVar16 + 1;
			} while (iVar16 != passes);
		}
		return r;
	}

	private static float[] HairShell(int cut)
	{
		UnityEngine_Vector3_array *pUVar1;
		bool bVar2;
		uint uVar3;
		Il2CppClass *this;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar4;
		System_Single_array *pSVar5;
		System_Math_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		ulong uVar6;
		ulong uVar7;
		float *pfVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined8 uVar14;
		float fVar15;
		UnityEngine_Vector3_o u;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_c0;
		System_Single_array *pSStack_78;

		pSStack_78 = 0x0;
		SStack_c0.n = 0x0;
		SStack_c0.v = 0x0;
		SStack_c0.s = 0x0;
		SStack_c0.uv = 0x0;
		SStack_c0.w = 0x0;
		SStack_c0.tone = 0x0;
		SStack_c0.hair = false;
		SStack_c0.coiled = false;
		SStack_c0._58_2_ = 0;
		SStack_c0.grain = 0.0;
		SStack_c0.t = 0x0;
		if (-1 < cut) {
			if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
				func_0x02615088(Courtwork_CourtworkPlayerSkin_TypeInfo,method);
			}
			this = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType;
			if (((this != null) && (bVar2 = System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.TryGetValue(this,cut,&SStack_c0,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TryGetValue__), bVar2)) && (SStack_c0.v != null)) {
				pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5].offset;
				if (pSVar4 != null) {
					method_01 = &pSStack_78;
					bVar2 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(pSVar4,cut,(System___Canon_o **)method_01,  Method_System_Collections_Generic_Dictionary<int,_float[]>_TryGetValue__);
					if (bVar2) {
						return pSStack_78;
					}
					pSVar5 = func_0x02614ff8(float___TypeInfo,0x480);
					pUVar1 = SStack_c0.v;
					if (SStack_c0.v != null) {
						if (0 < (int)(SStack_c0.v).Length) {
							uVar7 = 0;
							uVar6 = (SStack_c0.v).Length & 0xffffffff;
							pfVar8 = &(SStack_c0.v)[0].z;
							do {
								if (uVar6 <= uVar7) {
		LAB_029a9974:
									ThrowIndexOutOfRangeException();
								}
								fVar11 = *pfVar8;
								uVar12 = ((pfVar8 + -2)).x;
								uVar13 = ((pfVar8 + -2)).y;
								uVar14 = *(undefined8 *) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].field_0xc;
								fVar15 = *(float *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5] .interfaceType + 4);
								method_00 = System_Math_TypeInfo;
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									method_00 = func_0x02615088();
								}
								fVar9 = (float)uVar12 - (float)uVar14;
								fVar10 = (float)uVar13 - (float)((ulong)uVar14 >> 0x20);
								fVar11 = fVar11 - fVar15;
								fVar15 = SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar11 * fVar11);
								if (0.0001 <= fVar15) {
									if (pSVar5 == null) goto LAB_029a9978;
									u.z = fVar11 / fVar15;
									u.y = fVar10 / fVar15;
									u.x = fVar9 / fVar15;
									uVar3 = Courtwork_CourtworkPlayerSkin.ShellBin(u,method_00);
									if ((uint)pSVar5.Length <= uVar3) goto LAB_029a9974;
									if (pSVar5[(int)uVar3] < fVar15) {
										pSVar5[(int)uVar3] = fVar15;
									}
								}
								uVar3 = (uint)pUVar1.Length;
								uVar6 = (ulong)uVar3;
								uVar7 = uVar7 + 1;
								pfVar8 = pfVar8 + 3;
							} while ((long)uVar7 < (long)(int)uVar3);
						}
						pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5].offset;
						Courtwork_CourtworkPlayerSkin.Dilate(pSVar5,1,method_01);
						if (pSVar4 != null) {
							System_Collections_Generic_Dictionary<int,___Canon>.set_Item(pSVar4,cut,pSVar5,  Method_System_Collections_Generic_Dictionary<int,_float[]>_set_Item__);
							pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5].offset;
							if (pSVar4 != null) {
								pSVar5 =  System_Collections_Generic_Dictionary<int,___Canon>.get_Item(pSVar4,cut,  Method_System_Collections_Generic_Dictionary<int,_float[]>_get_Item__);
								return pSVar5;
							}
						}
					}
				}
		LAB_029a9978:
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}

	private static void LiftOverHair(Mesh[] ms, float[] shell)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		long lVar5;
		long lVar6;
		UnityEngine_Mesh_o *pUVar7;
		UnityEngine_Vector3_array *pUVar8;
		System_Math_c *pSVar9;
		System_Single_array *r;
		ulong uVar10;
		ulong uVar11;
		float *pfVar12;
		ulong uVar13;
		long *plVar14;
		float *pfVar15;
		UnityEngine_Object_o *x;
		long lVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined8 uVar21;
		undefined4 uVar22;
		float fVar23;
		undefined8 uVar24;
		float fVar25;
		UnityEngine_Vector3_o u;
		UnityEngine_Vector3_o u_00;

		if (shell == null) {
			return;
		}
		lVar5 = func_0x02614ff8(float___TypeInfo,0x480);
		if (lVar5 != 0) {
			if (0 < (int)*(ulong *)(lVar5 + 0x18)) {
				uVar10 = 0;
				uVar13 = *(ulong *)(lVar5 + 0x18) & 0xffffffff;
				do {
					if (uVar13 <= uVar10) goto LAB_029a9f58;
					uVar4 = *(uint *)(lVar5 + 0x18);
					uVar13 = (ulong)uVar4;
					*(undefined4 *)(lVar5 + 0x20 + uVar10 * 4) = 0x7f7fffff;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar4);
			}
			if (ms != null) {
				lVar6 = func_0x02614ff8(UnityEngine_Vector3___.TypeInfo,(int)ms.Length);
				if ((int)ms.Length < 1) {
					bVar2 = false;
				}
				else {
					uVar10 = 0;
					bVar2 = false;
					bVar1 = false;
					uVar13 = ms.Length & 0xffffffff;
					do {
						if (uVar13 <= uVar10) goto LAB_029a9f58;
						x = ms[uVar10];
						if (!bVar1) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = true;
						}
						method = 0x0;
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar3) {
							if ((uint)ms.Length <= uVar10) goto LAB_029a9f58;
							pUVar7 = ms[uVar10];
							if ((pUVar7 == null) || (pUVar8 = UnityEngine_Mesh.get_vertices(pUVar7), lVar6 == 0)) goto LAB_029a9f5c;
							if (*(uint *)(lVar6 + 0x18) <= uVar10) goto LAB_029a9f58;
							plVar14 = (long *)(lVar6 + uVar10 * 8 + 0x20);
							*plVar14 = (long)pUVar8;
							func_0x02614f88(lVar6 + 0x20 + uVar10 * 8);
							if (*(uint *)(lVar6 + 0x18) <= uVar10) goto LAB_029a9f58;
							lVar16 = *plVar14;
							if (lVar16 == 0) goto LAB_029a9f5c;
							if (0 < (int)*(ulong *)(lVar16 + 0x18)) {
								uVar13 = 0;
								uVar11 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
								pfVar15 = (float *)(lVar16 + 0x28);
								do {
									if (uVar11 <= uVar13) goto LAB_029a9f58;
									uVar21 = *(undefined8 *)(pfVar15 + -2);
									fVar23 = *pfVar15;
									if (!bVar2) {
										if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar2 = true;
									}
									uVar24 = *(undefined8 *) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].field_0xc;
									fVar25 = *(float *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets [5].interfaceType + 4);
									pSVar9 = System_Math_TypeInfo;
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										pSVar9 = func_0x02615088();
									}
									fVar17 = (float)uVar21 - (float)uVar24;
									fVar18 = (float)((ulong)uVar21 >> 0x20) - (float)((ulong)uVar24 >> 0x20);
									fVar23 = fVar23 - fVar25;
									fVar25 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar23 * fVar23);
									if (0.0001 <= fVar25) {
										u.x = fVar17 / fVar25;
										u.y = fVar18 / fVar25;
										u.z = fVar23 / fVar25;
										uVar4 = Courtwork_CourtworkPlayerSkin.ShellBin(u,pSVar9);
										if (*(uint *)(lVar5 + 0x18) <= uVar4) goto LAB_029a9f58;
										pfVar12 = (float *)(lVar5 + (long)(int)uVar4 * 4 + 0x20);
										if (fVar25 < *pfVar12) {
											*pfVar12 = fVar25;
										}
									}
									uVar11 = (ulong)*(uint *)(lVar16 + 0x18);
									uVar13 = uVar13 + 1;
									pfVar15 = pfVar15 + 3;
								} while ((long)uVar13 < (long)(int)*(uint *)(lVar16 + 0x18));
							}
						}
						uVar10 = uVar10 + 1;
						uVar4 = (uint)ms.Length;
						uVar13 = (ulong)uVar4;
					} while ((long)uVar10 < (long)(int)uVar4);
				}
				r = func_0x02614ff8(float___TypeInfo,0x480);
				if (r != null) {
					if ((int)r.Length < 1) {
						return;
					}
					bVar1 = false;
					uVar10 = 0;
					uVar13 = r.Length & 0xffffffff;
					do {
						if (*(uint *)(lVar5 + 0x18) <= uVar10) goto LAB_029a9f58;
						fVar23 = *(float *)(lVar5 + 0x20 + uVar10 * 4);
						if (fVar23 < 3.4028235e+38) {
							if ((uint)shell.Length <= uVar10) goto LAB_029a9f58;
							if (0.0 < shell[uVar10]) {
								fVar23 = (shell[uVar10] + 0.003) - fVar23;
								fVar25 = 0.0;
								if (((fVar23 <= 0.03) && (0.0 <= fVar23)) && (fVar25 = fVar23, 0.025 < fVar23)) {
									fVar25 = 0.025;
								}
								if (uVar13 <= uVar10) goto LAB_029a9f58;
								uVar13 = (ulong)(uint)r.Length;
								r[uVar10] = fVar25;
								if (uVar13 <= uVar10) goto LAB_029a9f58;
								bVar1 = (bool)(bVar1 | 0.0 < fVar25);
							}
						}
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar13);
					if (!bVar1) {
						return;
					}
					if (!bVar2) {
						if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					Courtwork_CourtworkPlayerSkin.Dilate(r,1,method);
					if ((int)ms.Length < 1) {
						return;
					}
					if (lVar6 != 0) {
						uVar10 = 0;
						uVar13 = ms.Length & 0xffffffff;
						while (uVar10 < *(uint *)(lVar6 + 0x18)) {
							pUVar8 = *(UnityEngine_Vector3_array **)(lVar6 + uVar10 * 8 + 0x20);
							if (pUVar8 != null) {
								if (0 < (int)pUVar8.Length) {
									uVar13 = 0;
									uVar11 = pUVar8.Length & 0xffffffff;
									pfVar15 = &pUVar8[0].z;
									do {
										if (uVar11 <= uVar13) goto LAB_029a9f58;
										uVar20 = ((pfVar15 + -2)).x;
										uVar22 = ((pfVar15 + -2)).y;
										fVar23 = *pfVar15;
										if (!bVar2) {
											if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = true;
										}
										uVar21 = *(undefined8 *) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].field_0xc;
										fVar25 = *(float *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[5].interfaceType + 4);
										pSVar9 = System_Math_TypeInfo;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											pSVar9 = func_0x02615088();
										}
										fVar17 = (float)uVar20 - (float)uVar21;
										fVar18 = (float)uVar22 - (float)((ulong)uVar21 >> 0x20);
										fVar23 = fVar23 - fVar25;
										fVar25 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar23 * fVar23);
										if (0.0001 <= fVar25) {
											u_00.z = fVar23 / fVar25;
											u_00.x = fVar17 / fVar25;
											u_00.y = fVar18 / fVar25;
											uVar4 = Courtwork_CourtworkPlayerSkin.ShellBin(u_00,pSVar9);
											if ((uint)r.Length <= uVar4) goto LAB_029a9f58;
											if (0.0 < r[(int)uVar4]) {
												if ((uint)pUVar8.Length <= uVar13) goto LAB_029a9f58;
												fVar25 = (fVar25 + r[(int)uVar4]) / fVar25;
												uVar21 = *(undefined8 *) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4]. field_0xc;
												fVar19 = *(float *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[5].interfaceType + 4);
												((pfVar15 + -2)).x = fVar17 * fVar25 + (float)uVar21;
												((pfVar15 + -2)).y = fVar18 * fVar25 + (float)((ulong)uVar21 >> 0x20);
												*pfVar15 = fVar23 * fVar25 + fVar19;
											}
										}
										uVar4 = (uint)pUVar8.Length;
										uVar11 = (ulong)uVar4;
										uVar13 = uVar13 + 1;
										pfVar15 = pfVar15 + 3;
									} while ((long)uVar13 < (long)(int)uVar4);
									uVar13 = (ulong)(uint)ms.Length;
								}
								if (uVar13 <= uVar10) break;
								pUVar7 = ms[uVar10];
								if (pUVar7 == null) goto LAB_029a9f5c;
								UnityEngine_Mesh.set_vertices(pUVar7,pUVar8);
								if ((uint)ms.Length <= uVar10) break;
								pUVar7 = ms[uVar10];
								if (pUVar7 == null) goto LAB_029a9f5c;
								UnityEngine_Mesh.RecalculateBounds(pUVar7);
								uVar13 = (ulong)(uint)ms.Length;
							}
							uVar10 = uVar10 + 1;
							if ((long)(int)uVar13 <= (long)uVar10) {
								return;
							}
						}
		LAB_029a9f58:
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_029a9f5c:
		ThrowNullReferenceException();
	}

	private void AccSlot(int slot, int cat, int id, int var, int bone, int colour, int pal, bool onHead)
	{
		long lVar1;
		long lVar2;
		bool bVar3;
		uint uVar4;
		uint uVar5;
		bool bVar6;
		bool bVar7;
		int iVar8;
		UnityEngine_Mesh_array *ms;
		UnityEngine_Mesh_o *pUVar9;
		System_Single_array *shell;
		System_String_o *pSVar10;
		System_String_o *str3;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar12;
		System_ValueTuple_int__int__int__array *pSVar13;
		UnityEngine_Mesh_array *pUVar14;
		UnityEngine_SkinnedMeshRenderer_array *pUVar15;
		ulonglong uVar16;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		ulong uVar17;
		UnityEngine_Mesh_o **ppUVar18;
		System_ValueTuple_int__int__int__o SStack_78;
		uint uStack_68;
		uint uStack_64;

		pMVar12 = (ulong)(uint)var;
		uStack_64 = slot;
		if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = SunsetCourt_CourtworkAvatar.SheetAccHas(cat,id,var);
		pSVar13 = this.accOn;
		if (!bVar6) {
			id = 0;
		}
		if (pSVar13 == null) {
		LAB_029a946c:
			ThrowNullReferenceException();
		}
		if ((uint)pSVar13.Length <= (uint)slot) {
		LAB_029a9468:
			ThrowIndexOutOfRangeException();
		}
		if ((((slot == 0 && id != 0U) && (this.accHatHair != this.hairCut)) || (id != pSVar13[slot].Item1)) || ((id != 0 && ((pSVar13[slot].Item2 != colour || (pSVar13[slot].Item3 != pal)))))) {
			ms = func_0x02614ff8(UnityEngine_Mesh___TypeInfo,3);
			uVar17 = 0;
			ppUVar18 = ms.m_Items;
			do {
				if (id == 0) {
					pUVar9 = 0x0;
				}
				else {
					if (this.avatar == null) goto LAB_029a946c;
					pMVar12 = (ulong)(uint)id;
					pUVar9 = SunsetCourt_CourtworkAvatar.SheetAccMesh(this.avatar,cat,id,var,(int)uVar17,bone,colour);
				}
				if (ms == null) goto LAB_029a946c;
				if ((uint)ms.Length <= uVar17) goto LAB_029a9468;
				*ppUVar18 = pUVar9;
				func_0x02614f88(ppUVar18);
				uVar17 = uVar17 + 1;
				ppUVar18 = ppUVar18 + 1;
			} while (uVar17 != 3);
			if (slot == 0 && id != 0U) {
				iVar8 = this.hairCut;
				method_00 = extraout_x1;
				if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_00;
				}
				shell = Courtwork_CourtworkPlayerSkin.HairShell(iVar8,method_00);
				Courtwork_CourtworkPlayerSkin.LiftOverHair(ms,shell,pMVar12);
				this.accHatHair = this.hairCut;
				bVar6 = true;
			}
			else {
				bVar6 = false;
			}
			bVar3 = false;
			uStack_68 = 0;
			do {
				if ((uint)ms.Length <= uStack_68) goto LAB_029a9468;
				pUVar15 = this.accSmr;
				if (pUVar15 == null) goto LAB_029a946c;
				if ((uint)pUVar15.bounds.length <= uStack_64) goto LAB_029a9468;
				uVar16 = pUVar15.bounds[1].length;
				if ((uint)uVar16 <= uStack_68) goto LAB_029a9468;
				x = ms[(int)uStack_68];
				x_00 =  pUVar15[(long)(int)uStack_68 + uVar16 * (long)(int)uStack_64];
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar7 = UnityEngine_Object.op_Inequality(x,null);
				if ((bVar7) && (bVar7 = UnityEngine_Object.op_Equality(x_00,null), bVar7)) {
					if (onHead) {
						if (this.avatar == null) goto LAB_029a946c;
						if (this.avatar.remote != false) goto LAB_029a912c;
						iVar8 = UnityEngine_LayerMask.NameToLayer("LocalHidden");
					}
					else {
		LAB_029a912c:
						iVar8 = -1;
					}
					uVar5 = uStack_64;
					uVar4 = uStack_68;
					lVar1 = (long)(int)uStack_68;
					lVar2 = (long)(int)uStack_64;
					pUVar15 = this.accSmr;
					pSVar10 = System_Int32.ToString((int)&uStack_64);
					str3 = System_Int32.ToString((int)&uStack_68);
					pMVar12 = 0x0;
					pSVar10 = System_String.Concat("MercerAcc",pSVar10,"_",str3);
					if (iVar8 < 0) {
						if (this.avatar == null) goto LAB_029a946c;
						iVar8 = this.avatar.bodyLayer;
					}
					x_00 =  Courtwork_CourtworkPlayerSkin.NewWearRenderer(this,pSVar10,iVar8,this.accBones,pMVar12);
					if (pUVar15 == null) goto LAB_029a946c;
					if (((uint)pUVar15.bounds.length <= uVar5) || (uVar16 = pUVar15.bounds[1].length, (uint)uVar16 <= uVar4)) goto LAB_029a9468;
					pUVar15[lVar1 + uVar16 * lVar2] = x_00;
					func_0x02614f88(pUVar15.m_Items + lVar1 + uVar16 * lVar2,x_00);
				}
				pUVar14 = this.accMesh;
				if (pUVar14 == null) goto LAB_029a946c;
				if ((uint)pUVar14.bounds.length <= uStack_64) goto LAB_029a9468;
				uVar16 = pUVar14.bounds[1].length;
				if ((uint)uVar16 <= uStack_68) goto LAB_029a9468;
				bVar7 = UnityEngine_Object.op_Inequality( pUVar14[(long)(int)uStack_68 + uVar16 * (long)(int)uStack_64], 0x0);
				if (bVar7) {
					pUVar14 = this.accMesh;
					if (pUVar14 == null) goto LAB_029a946c;
					if ((uint)pUVar14.bounds.length <= uStack_64) goto LAB_029a9468;
					uVar16 = pUVar14.bounds[1].length;
					if ((uint)uVar16 <= uStack_68) goto LAB_029a9468;
					UnityEngine_Object.Destroy( pUVar14[(long)(int)uStack_68 + uVar16 * (long)(int)uStack_64]);
				}
				pUVar14 = this.accMesh;
				if (pUVar14 == null) goto LAB_029a946c;
				if ((uint)pUVar14.bounds.length <= uStack_64) goto LAB_029a9468;
				uVar16 = pUVar14.bounds[1].length;
				if ((uint)uVar16 <= uStack_68) goto LAB_029a9468;
				pUVar14[(long)(int)uStack_68 + uVar16 * (long)(int)uStack_64] = x;
				func_0x02614f88(pUVar14.m_Items + (long)(int)uStack_68 + uVar16 * (long)(int)uStack_64,x);
				bVar7 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar7) {
					bVar7 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar7) {
						if (!bVar6) {
							if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar6 = true;
						}
						if ((x == null) || (UnityEngine_Mesh.set_bindposes(x,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType), x_00 == null)) goto LAB_029a946c;
						UnityEngine_SkinnedMeshRenderer.set_sharedMesh(x_00,x);
						if (this.avatar == null) goto LAB_029a946c;
						pUVar11 = SunsetCourt_CourtworkAvatar.SheetAccMaterial(this.avatar,uStack_68);
						bVar7 = UnityEngine_Object.op_Inequality(pUVar11,null);
						if (bVar7) {
							UnityEngine_Renderer.set_sharedMaterial(x_00,pUVar11);
						}
					}
					else {
						if (x_00 == null) goto LAB_029a946c;
						UnityEngine_SkinnedMeshRenderer.set_sharedMesh(x_00,null);
					}
					bVar7 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar7) {
						pUVar11 = UnityEngine_Renderer.get_sharedMaterial(x_00);
						bVar7 = UnityEngine_Object.op_Inequality(pUVar11,null);
					}
					else {
						bVar7 = false;
					}
					UnityEngine_Renderer.set_enabled(x_00,bVar7);
				}
				uVar4 = uStack_64;
				uStack_68 = uStack_68 + 1;
			} while ((int)uStack_68 < 3);
			pSVar13 = this.accOn;
			SStack_78.Item3 = 0;
			SStack_78.Item1 = 0;
			SStack_78.Item2 = 0;
			System_ValueTuple<int,_int,_int>.ctor(&SStack_78,id,colour,pal,null);
			if (pSVar13 == null) goto LAB_029a946c;
			if ((uint)pSVar13.Length <= uVar4) goto LAB_029a9468;
			pSVar13[(int)uVar4].Item1 = SStack_78.Item1;
			pSVar13[(int)uVar4].Item2 = SStack_78.Item2;
			pSVar13[(int)uVar4].Item3 = SStack_78.Item3;
		}
		return;
	}

	private void AccOff()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_SkinnedMeshRenderer_array *pUVar2;
		UnityEngine_Mesh_array *pUVar3;
		ulong uVar4;
		SunsetCourt_CourtworkAvatar_o *x;
		ulong uVar5;
		ulong uVar6;
		System_ValueTuple_int__int__int__array *pSVar7;
		System_ValueTuple_int__int__int__o SStack_50;

		x = this.avatar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.avatar == null) goto LAB_029aa3d4;
			bVar1 = SunsetCourt_CourtworkAvatar.SheetSetOwnAcc(this.avatar,false);
			if (bVar1) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
			}
		}
		uVar5 = 0;
		while( true ) {
			pSVar7 = this.accOn;
			SStack_50.Item3 = 0;
			SStack_50.Item1 = 0;
			SStack_50.Item2 = 0;
			System_ValueTuple<int,_int,_int>.ctor(&SStack_50,-99,0,-1,null);
			if (pSVar7 == null) break;
			if ((uint)pSVar7.Length <= uVar5) {
		LAB_029aa3d0:
				ThrowIndexOutOfRangeException();
			}
			uVar6 = 0;
			pSVar7[uVar5].Item1 = SStack_50.Item1;
			pSVar7[uVar5].Item2 = SStack_50.Item2;
			pSVar7[uVar5].Item3 = SStack_50.Item3;
			this.accHatHair = -99;
			do {
				pUVar2 = this.accSmr;
				if (pUVar2 == null) goto LAB_029aa3d4;
				if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2[uVar6 + uVar5 * uVar4], 0x0);
				if (bVar1) {
					pUVar2 = this.accSmr;
					if (pUVar2 == null) goto LAB_029aa3d4;
					if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
					if (pUVar2[uVar6 + uVar5 * uVar4] == null) goto LAB_029aa3d4;
					UnityEngine_Renderer.set_enabled(pUVar2[uVar6 + uVar5 * uVar4],false);
					pUVar2 = this.accSmr;
					if (pUVar2 == null) goto LAB_029aa3d4;
					if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
					if (pUVar2[uVar6 + uVar5 * uVar4] == null) goto LAB_029aa3d4;
					UnityEngine_SkinnedMeshRenderer.set_sharedMesh(pUVar2[uVar6 + uVar5 * uVar4],null);
				}
				pUVar3 = this.accMesh;
				if (pUVar3 == null) goto LAB_029aa3d4;
				if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3[uVar6 + uVar5 * uVar4], 0x0);
				if (bVar1) {
					pUVar3 = this.accMesh;
					if (pUVar3 == null) goto LAB_029aa3d4;
					if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
					UnityEngine_Object.Destroy(pUVar3[uVar6 + uVar5 * uVar4]);
					pUVar3 = this.accMesh;
					if (pUVar3 == null) goto LAB_029aa3d4;
					if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar6)) goto LAB_029aa3d0;
					pUVar3[uVar6 + uVar5 * uVar4] = 0x0;
					func_0x02614f88(pUVar3.m_Items + uVar6 + uVar5 * uVar4,0);
				}
				uVar6 = uVar6 + 1;
			} while (uVar6 != 3);
			uVar5 = uVar5 + 1;
			if (uVar5 == 6) {
				return;
			}
		}
		LAB_029aa3d4:
		ThrowNullReferenceException();
	}

	private void ApplyMercerHair(AvatarStyle st, int pal)
	{
		uint uVar1;
		SunsetCourt_CourtworkAvatar_SheetPiece_o *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		Il2CppClass *pIVar6;
		System_Collections_Generic_List_CourtworkAvatar_SheetPiece__o *__this_00;
		UnityEngine_Material_o *value;
		UnityEngine_Material_o *x;
		MethodInfo *method_00;
		SunsetCourt_CourtworkAvatar_SheetPiece_array *pSVar7;
		int key;
		int iVar8;
		UnityEngine_Object_o *pUVar9;
		SunsetCourt_CourtworkAvatar_o *__this_01;
		UnityEngine_Mesh_o **ppUVar10;
		UnityEngine_Renderer_o *__this_02;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_d0;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_90;

		pUVar9 = this.hairSmr;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar4) {
			return;
		}
		if (this.avatar == null) goto LAB_029aa808;
		bVar4 = SunsetCourt_CourtworkAvatar.SheetSetOwnHair(this.avatar,true);
		if (bVar4) {
			Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
		}
		if (st.shirtType == 10) {
			if (st.hair == 0) {
				bVar4 = true;
				key = -1;
			}
			else {
				iVar8 = 2;
		LAB_029aa530:
				if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar6 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType;
				if (pIVar6 == null) goto LAB_029aa808;
				bVar5 = System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.ContainsKey(pIVar6,iVar8,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_ContainsKey__);
				bVar4 = false;
				key = iVar8;
				if (!bVar5) {
					key = -1;
				}
			}
		}
		else {
			iVar8 = st.head;
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = SunsetCourt_PlayerProfile.CoversHair(iVar8);
			bVar4 = true;
			iVar8 = 2;
			if (!bVar5) {
				iVar8 = st.hair;
			}
			key = -1;
			if ((st.hair != 0) && (-1 < iVar8)) goto LAB_029aa530;
		}
		if (key == this.hairCut) {
			if (key < 0) {
				return;
			}
			if (this.hairPal == pal) {
				return;
			}
		LAB_029aa5a8:
			__this_01 = this.avatar;
			__this_00 =  func_0x02615454(System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_TypeInfo);
			System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.ctor(__this_00,  Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>__ctor__);
			if ((bVar4) && (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			pIVar6 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType;
			if ((pIVar6 == null) || (System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.get_Item(&SStack_d0,  pIVar6,key,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_get_Item__), pMVar3 = Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__, __this_00 == null)) goto LAB_029aa808;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar7 == null) goto LAB_029aa808;
			uVar1 = __this_00._size;
			if (uVar1 < (uint)pSVar7.Length) {
				__this_00._size = uVar1 + 1;
				pSVar7[(int)uVar1].n = SStack_d0.n;
				pSVar7[(int)uVar1].v = SStack_d0.v;
				pSVar7[(int)uVar1].s = SStack_d0.s;
				pSVar7[(int)uVar1].uv = SStack_d0.uv;
				pSVar7[(int)uVar1].w = SStack_d0.w;
				pSVar7[(int)uVar1].tone = SStack_d0.tone;
				pSVar2 = pSVar7.m_Items + (int)uVar1;
				pSVar2.hair = SStack_d0.hair;
				pSVar2.coiled = SStack_d0.coiled;
				*(undefined2 *)&pSVar2.field_0x3a = SStack_d0._58_2_;
				pSVar2.grain = SStack_d0.grain;
				pSVar7[(int)uVar1].t = SStack_d0.t;
				func_0x02614f88(pSVar7.m_Items + (int)uVar1,0);
			}
			else {
				SStack_90.w = SStack_d0.w;
				SStack_90.tone = SStack_d0.tone;
				SStack_90.hair = SStack_d0.hair;
				SStack_90.coiled = SStack_d0.coiled;
				SStack_90._58_2_ = SStack_d0._58_2_;
				SStack_90.grain = SStack_d0.grain;
				SStack_90.t = SStack_d0.t;
				SStack_90.n = SStack_d0.n;
				SStack_90.v = SStack_d0.v;
				SStack_90.s = SStack_d0.s;
				SStack_90.uv = SStack_d0.uv;
				System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.AddWithResize(__this_00,&SStack_90,*(MethodInfo_35F29E4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			if (__this_01 == null) goto LAB_029aa808;
			pUVar9 =  SunsetCourt_CourtworkAvatar.SheetWearMesh(__this_01,__this_00,false,false);
			bVar4 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar4) {
				return;
			}
			if (pUVar9 == null) goto LAB_029aa808;
			UnityEngine_Mesh.set_bindposes(pUVar9,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType);
			UnityEngine_Object.set_name(pUVar9,"MercerHair");
		}
		else {
			if (-1 < key) goto LAB_029aa5a8;
			pUVar9 = 0x0;
		}
		ppUVar10 = &this.hairMesh;
		bVar4 = UnityEngine_Object.op_Inequality(*ppUVar10,null);
		if (bVar4) {
			UnityEngine_Object.Destroy(*ppUVar10);
		}
		this.hairMesh = pUVar9;
		func_0x02614f88(ppUVar10,pUVar9);
		if (this.hairSmr != null) {
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.hairSmr,pUVar9);
			if (this.avatar != null) {
				value = SunsetCourt_CourtworkAvatar.get_SheetBodyMaterial(this.avatar);
				bVar4 = UnityEngine_Object.op_Inequality(value,null);
				if (bVar4) {
					if (this.hairSmr == null) goto LAB_029aa808;
					x = UnityEngine_Renderer.get_sharedMaterial(this.hairSmr);
					bVar4 = UnityEngine_Object.op_Inequality(x,value);
					if (bVar4) {
						if (this.hairSmr == null) goto LAB_029aa808;
						UnityEngine_Renderer.set_sharedMaterial(this.hairSmr,value);
					}
				}
				__this_02 = this.hairSmr;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (__this_02 != null) {
					UnityEngine_Renderer.set_enabled(__this_02,bVar4);
					this.hairCut = key;
					this.hairPal = pal;
					return;
				}
			}
		}
		LAB_029aa808:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetWear()
	{
		int length;
		Courtwork_CourtworkPlayerSkin_c *pCVar1;
		SunsetCourt_CourtworkAvatar_c *pSVar2;
		long lVar3;
		System_Array_o *array;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined8 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset = 0;
		func_0x02614f88(&pCVar1.interfaceOffsets.offset,0);
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].interfaceType = 0;
		*(undefined1 *)((long)&pCVar1.interfaceOffsets[1].interfaceType + 1) = 0;
		*(undefined8 *)&pCVar1.interfaceOffsets[1].offset = 0;
		func_0x02614f88(&pCVar1.interfaceOffsets[1].offset,0);
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType = 0x0;
		func_0x02614f88(pCVar1.interfaceOffsets + 2,0);
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined8 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].offset = 0;
		func_0x02614f88(&pCVar1.interfaceOffsets[2].offset,0);
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[3].interfaceType = 0x0;
		func_0x02614f88(pCVar1.interfaceOffsets + 3,0);
		pCVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].interfaceType = 0x0;
		func_0x02614f88(pCVar1.interfaceOffsets + 4,0);
		pSVar2 = SunsetCourt_CourtworkAvatar_TypeInfo;
		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[4].offset = 0;
		if (*(int *)&pSVar2.field_0xdc == 0) {
			func_0x02615088();
			pSVar2 = SunsetCourt_CourtworkAvatar_TypeInfo;
		}
		*(undefined8 *)&pSVar2.interfaceOffsets.offset = 0;
		func_0x02614f88(&pSVar2.interfaceOffsets.offset,0);
		lVar3 = *(long *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5].offset;
		if (lVar3 != 0) {
			length = *(int *)(lVar3 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(lVar3 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0,0);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined4 *)(lVar3 + 0x28) = 0;
				*(undefined8 *)(lVar3 + 0x20) = 0xffffffff00000000;
				System_Array.Clear(*(System_Array_o **)(lVar3 + 0x18),0,length);
			}
			*(int *)(lVar3 + 0x2c) = *(int *)(lVar3 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	private static void ReadPieces(byte[] bytes, Dictionary<int, CourtworkAvatar.SheetPiece> all)
	{
		undefined4 *puVar1;
		uint uVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		byte bVar9;
		uint uVar10;
		UnityEngine_Vector3_array *pUVar11;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Vector2_array *pUVar13;
		bool bVar14;
		byte bVar15;
		char cVar16;
		short sVar17;
		int iVar18;
		uint uVar19;
		int iVar20;
		System_IO_Stream_o *input;
		System_IO_BinaryReader_o *this;
		System_Char_array *val;
		System_String_o *pSVar21;
		long lVar22;
		byte *pbVar23;
		System_String_o *pSVar24;
		System_IO_IOException_o *pSVar25;
		undefined8 uVar26;
		System_IO_BinaryReader_c *pSVar27;
		long lVar28;
		ulong uVar29;
		int *piVar30;
		uint uVar31;
		ulong uVar32;
		ulong uVar33;
		ulong uVar34;
		ulong uVar35;
		ulong uVar36;
		long lVar37;
		int iVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		float fVar45;
		undefined1 auVar43 [16];
		undefined1 auVar44 [16];
		float fVar46;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_140;
		UnityEngine_Vector3_array *pUStack_100;
		UnityEngine_Vector3_array *pUStack_f8;
		UnityEngine_Vector2_array *pUStack_f0;
		System_Byte_array *pSStack_e8;
		System_Byte_array *pSStack_e0;
		UnityEngine_BoneWeight_array *pUStack_d8;
		System_Int32_array *pSStack_d0;
		undefined1 uStack_c8;
		undefined7 uStack_c7;
		UnityEngine_Vector3_array *pUStack_c0;
		UnityEngine_Vector3_array *pUStack_b8;
		UnityEngine_Vector2_array *pUStack_b0;
		System_Byte_array *pSStack_a8;
		System_Byte_array *pSStack_a0;
		UnityEngine_BoneWeight_array *pUStack_98;
		System_Int32_array *pSStack_90;
		undefined8 uStack_88;
		int iStack_74;

		iStack_74 = 0;
		pUStack_b8 = 0x0;
		pUStack_c0 = 0x0;
		pSStack_a8 = 0x0;
		pUStack_b0 = 0x0;
		pUStack_98 = 0x0;
		pSStack_a0 = 0x0;
		uStack_88._0_1_ = false;
		uStack_88._1_1_ = false;
		uStack_88._2_2_ = 0;
		uStack_88._4_4_ = 0.0;
		pSStack_90 = 0x0;
		uStack_c8 = 0;
		uStack_c7 = 0;
		pSStack_d0 = 0x0;
		pSStack_e8 = 0x0;
		pUStack_f0 = 0x0;
		pUStack_d8 = 0x0;
		pSStack_e0 = 0x0;
		pUStack_f8 = 0x0;
		pUStack_100 = 0x0;
		input = func_0x02615454(System_IO_MemoryStream_TypeInfo);
		System_IO_MemoryStream.ctor(input,bytes);
		this = func_0x02615454(System_IO_BinaryReader_TypeInfo);
		System_IO_BinaryReader.ctor(this,input);
		val =  (*(code *)(this.klass.vtable)._22_ReadString.method) (this,4,(this.klass.vtable)._23_ReadChars.methodPtr);
		pSVar21 = System_String.CreateString(0x0,val);
		bVar14 = System_String.op_Inequality(pSVar21,"CWCL");
		if ((bVar14) || (iVar18 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr), iVar18 != 1)) {
			func_0x02614fe8(&System_IO_IOException_TypeInfo);
			pSVar25 = func_0x02615454();
			pSVar21 = func_0x02614fe8(&"not a clothes file");
			System_IO_IOException.ctor(pSVar25,pSVar21);
			uVar26 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_ReadPieces__);
			FUN_02615078(pSVar25,uVar26);
		}
		iVar18 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
		if (0 < iVar18) {
			iVar38 = 0;
			bVar14 = false;
			do {
				bVar15 = (*(code *)(this.klass.vtable)._9_ReadBoolean.method) (this,(this.klass.vtable)._10_ReadByte.methodPtr);
				sVar17 = (*(code *)(this.klass.vtable)._12_ReadChar.method) (this,(this.klass.vtable)._13_ReadInt16.methodPtr);
				iStack_74 = (int)sVar17;
				cVar16 = (*(code *)(this.klass.vtable)._9_ReadBoolean.method) (this,(this.klass.vtable)._10_ReadByte.methodPtr);
				uVar19 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
				uVar35 = (ulong)uVar19;
				pUStack_f8 = 0x0;
				pUStack_100 = 0x0;
				pSStack_e8 = 0x0;
				pUStack_f0 = 0x0;
				pUStack_d8 = 0x0;
				pSStack_e0 = 0x0;
				uStack_c8 = 0;
				uStack_c7 = 0;
				pSStack_d0 = 0x0;
				pUStack_100 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar35);
				func_0x02614f88(&pUStack_100);
				pUStack_f8 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar35);
				func_0x02614f88((ulong)&pUStack_100 | 8);
				pUStack_f0 =  func_0x02614ff8(UnityEngine_Vector2___TypeInfo,uVar35);
				func_0x02614f88(&pUStack_f0);
				pUStack_d8 =  func_0x02614ff8(UnityEngine_BoneWeight___TypeInfo,uVar35);
				func_0x02614f88(&pUStack_d8);
				uStack_c8 = bVar15 == 2;
				pUStack_b8 = pUStack_f8;
				pUStack_c0 = pUStack_100;
				pSStack_a8 = pSStack_e8;
				pUStack_b0 = pUStack_f0;
				auVar44[8] = uStack_c8;
				auVar44._0_8_ = pSStack_d0;
				auVar44._9_7_ = uStack_c7;
				pUStack_98 = pUStack_d8;
				pSStack_a0 = pSStack_e0;
				uStack_88 = auVar44._8_8_;
				pSStack_90 = pSStack_d0;
				if (0 < (int)uVar19) {
					uVar36 = 0;
					lVar37 = 0x20;
					do {
						pUVar11 = pUStack_c0;
						uVar39 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						uVar40 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						uVar41 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						pUVar12 = pUStack_b8;
						puVar1 = (undefined4 *)((long)pUVar11.m_Items + lVar37 + -0x20);
						*puVar1 = uVar39;
						puVar1[1] = uVar40;
						puVar1[2] = uVar41;
						uVar39 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						uVar40 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						uVar41 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
						uVar36 = uVar36 + 1;
						puVar1 = (undefined4 *)((long)pUVar12.m_Items + lVar37 + -0x20);
						lVar37 = lVar37 + 0xc;
						*puVar1 = uVar39;
						puVar1[1] = uVar40;
						puVar1[2] = uVar41;
					} while (uVar35 != uVar36);
					if (0 < (int)uVar19) {
						uVar36 = 0;
						lVar37 = 0x20;
						do {
							pUVar13 = pUStack_b0;
							uVar39 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
							uVar40 = (*(code *)(this.klass.vtable)._18_ReadUInt64.method) (this,(this.klass.vtable)._19_ReadSingle.methodPtr);
							uVar36 = uVar36 + 1;
							puVar1 = (undefined4 *) ((long)&(((pUVar13.m_Items + -4)).obj).klass + lVar37);
							lVar37 = lVar37 + 8;
							*puVar1 = uVar39;
							puVar1[1] = uVar40;
						} while (uVar35 != uVar36);
					}
				}
				pSStack_a8 =  (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar35,(this.klass.vtable)._25_ReadBytes.methodPtr);
				func_0x02614f88(&pSStack_a8);
				pSStack_a0 =  (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar35,(this.klass.vtable)._25_ReadBytes.methodPtr);
				func_0x02614f88(&pSStack_a0);
				lVar37 = (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar19 << 2,(this.klass.vtable)._25_ReadBytes.methodPtr);
				lVar22 = (*(code *)(this.klass.vtable)._24_Read.method) (this,uVar19 << 2,(this.klass.vtable)._25_ReadBytes.methodPtr);
				if (0 < (int)uVar19) {
					iVar20 = 0;
					uVar36 = 0;
					do {
						uVar10 = (int)uVar36 << 2;
						uVar2 = *(uint *)(lVar37 + 0x18);
						lVar28 = 0;
						do {
							uVar31 = iVar20 + (int)lVar28;
							if (0x11 < *(byte *)(lVar37 + (int)uVar31 + 0x20)) {
								pSVar21 = System_Int32.ToString((int)&iStack_74);
								pSVar24 = func_0x02614fe8(&"bad bone in piece ");
								pSVar21 = System_String.Concat(pSVar24,pSVar21);
								func_0x02614fe8(&System_IO_IOException_TypeInfo);
								pSVar25 = func_0x02615454();
								System_IO_IOException.ctor(pSVar25,pSVar21);
								uVar26 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_ReadPieces__);
								FUN_02615078(pSVar25,uVar26);
							}
							lVar28 = lVar28 + 1;
						} while (lVar28 != 4);
						uVar31 = *(uint *)(lVar22 + 0x18);
						uVar29 = (ulong)(int)uVar10;
						uVar32 = uVar29 | 1;
						uVar33 = uVar29 | 2;
						uVar34 = uVar29 | 3;
						bVar3 = *(byte *)(lVar22 + uVar29 + 0x20);
						bVar4 = *(byte *)(lVar22 + uVar32 + 0x20);
						bVar5 = *(byte *)(lVar22 + uVar33 + 0x20);
						bVar6 = *(byte *)(lVar22 + uVar34 + 0x20);
						uVar31 = (uint)bVar4 + (uint)bVar3 + (uint)bVar5 + (uint)bVar6;
						if (uVar31 < 2) {
							uVar31 = 1;
						}
						fVar46 = (float)uVar31;
						bVar7 = *(byte *)(lVar37 + uVar32 + 0x20);
						bVar8 = *(byte *)(lVar37 + uVar33 + 0x20);
						bVar9 = *(byte *)(lVar37 + uVar34 + 0x20);
						uVar32 = uVar36 + 1;
						iVar20 = iVar20 + 4;
						pUStack_98[uVar36].m_BoneIndex0 = (uint)*(byte *)(lVar37 + uVar29 + 0x20);
						pUStack_98[uVar36].m_BoneIndex1 = (uint)bVar7;
						pUStack_98[uVar36].m_BoneIndex2 = (uint)bVar8;
						pUStack_98[uVar36].m_BoneIndex3 = (uint)bVar9;
						auVar43._6_2_ = 0;
						auVar43._0_6_ = (uint6)CONCAT14(bVar4,(uint)CONCAT12(bVar4,(ushort)bVar3)) & 0xffff0000ffff;
						auVar43[8] = bVar5;
						auVar43._9_3_ = 0;
						auVar43[0xc] = bVar6;
						auVar43._13_3_ = 0;
						auVar44 = NEON_ucvtf(auVar43,4);
						fVar42 = auVar44._0_4_ / fVar46;
						fVar45 = auVar44._4_4_ / fVar46;
						uVar26 = SUB168(CONCAT412(auVar44._12_4_ / fVar46, CONCAT48(auVar44._8_4_ / fVar46,CONCAT44(fVar45,fVar42))),8);
						pUStack_98[uVar36].m_Weight2 = (float)(int)uVar26;
						pUStack_98[uVar36].m_Weight3 = (float)(int)((ulong)uVar26 >> 0x20);
						pUStack_98[uVar36].m_Weight0 = fVar42;
						pUStack_98[uVar36].m_Weight1 = fVar45;
						uVar36 = uVar32;
					} while (uVar32 != uVar35);
				}
				iVar20 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
				pSStack_90 = func_0x02614ff8(int___TypeInfo,iVar20 * 3);
				func_0x02614f88(&pSStack_90);
				if (pSStack_90 == null) {
		LAB_029ab188:
					ThrowNullReferenceException();
				}
				uVar35 = 0;
				while (iVar20 = iStack_74, (long)uVar35 < (long)(int)pSStack_90.Length) {
					iVar20 = (*(code *)(this.klass.vtable)._14_ReadUInt16.method) (this,(this.klass.vtable)._15_ReadInt32.methodPtr);
					if ((iVar20 < 0) || ((int)uVar19 <= iVar20)) {
						pSVar21 = System_Int32.ToString((int)&iStack_74);
						pSVar24 = func_0x02614fe8(&"bad triangle in piece ");
						pSVar21 = System_String.Concat(pSVar24,pSVar21);
						func_0x02614fe8(&System_IO_IOException_TypeInfo);
						pSVar25 = func_0x02615454();
						System_IO_IOException.ctor(pSVar25,pSVar21);
						uVar26 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_ReadPieces__);
						FUN_02615078(pSVar25,uVar26);
					}
					pSStack_90[uVar35] = iVar20;
					uVar35 = uVar35 + 1;
					if (pSStack_90 == null) goto LAB_029ab188;
				}
				if (cVar16 == '\0') {
					if (!bVar14) {
						if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar14 = true;
					}
					if (all == null)
					{
						ThrowNullReferenceException();
					}
					SStack_140.n = pUStack_b8;
					SStack_140.v = pUStack_c0;
					SStack_140.s = pSStack_a8;
					SStack_140.uv = pUStack_b0;
					SStack_140.w = pUStack_98;
					SStack_140.tone = pSStack_a0;
					SStack_140.hair = uStack_88._0_1_;
					SStack_140.coiled = uStack_88._1_1_;
					SStack_140._58_2_ = uStack_88._2_2_;
					SStack_140.grain = uStack_88._4_4_;
					SStack_140.t = pSStack_90;
					System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.set_Item(all,iVar20 + (uint)bVar15 * 1000,&SStack_140,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_set_Item__);
				}
				iVar38 = iVar38 + 1;
			} while (iVar38 != iVar18);
		}
		pSVar27 = this.klass;
		uVar35 = (ulong)*(ushort *)&pSVar27.field_0x126;
		if (uVar35 != 0) {
			piVar30 = (int *)(*(long *)&pSVar27.field_0x90 + 8);
			do {
				if (*(System_IDisposable_c **)(piVar30 + -2) == System_IDisposable_TypeInfo) {
					pbVar23 = &pSVar27.typeHierarchyDepth + (long)*piVar30 * 0x10;
					goto LAB_029ab0e0;
				}
				uVar35 = uVar35 - 1;
				piVar30 = piVar30 + 4;
			} while (uVar35 != 0);
		}
		pbVar23 = (byte *)func_0x0265150c(this,System_IDisposable_TypeInfo,0);
		LAB_029ab0e0:
		(**(code **)pbVar23) (this,(((System_IO_BinaryReader_VTable *)(pbVar23 + 8))._0_Equals).methodPtr);
		return;
	}

	private static void LoadWear()
	{
		ulong uVar1;
		Courtwork_CourtworkPlayerSkin_c *pCVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		uint uVar6;
		uint uVar7;
		uint uVar8;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o *this;
		System_Byte_array *pSVar9;
		Il2CppClass *pIVar10;
		System_IO_Stream_o *input;
		System_IO_BinaryReader_o *pSVar11;
		System_Char_array *val;
		System_String_o *pSVar12;
		System_Collections_Generic_List_Vector4__o *__this_00;
		byte *pbVar13;
		System_IndexOutOfRangeException_o *__this_01;
		System_IO_IOException_o *__this_02;
		undefined8 *puVar14;
		undefined8 uVar15;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *pMVar16;
		UnityEngine_Vector4_array *pUVar17;
		UnityEngine_Matrix4x4_o *pUVar18;
		System_IO_BinaryReader_c *pSVar19;
		long lVar20;
		ulong uVar21;
		int *piVar22;
		long *plVar23;
		float fVar24;
		UnityEngine_Vector4_o item;
		UnityEngine_Matrix4x4_o UStack_f0;
		System_IO_BinaryReader_o *pSStack_a8;
		void *apvStack_a0 [2];
		void *pvStack_90;
		float fStack_88;
		float fStack_84;
		Il2CppClass *pIStack_80;
		Il2CppClass *pIStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		pSStack_a8 = 0x0;
		UStack_f0.m20 = 0.0;
		UStack_f0.m30 = 0.0;
		UStack_f0.m00 = 0.0;
		UStack_f0.m10 = 0.0;
		UStack_f0.m21 = 0.0;
		UStack_f0.m31 = 0.0;
		UStack_f0.m01 = 0.0;
		UStack_f0.m11 = 0.0;
		UStack_f0.m22 = 0.0;
		UStack_f0.m32 = 0.0;
		UStack_f0.m02 = 0.0;
		UStack_f0.m12 = 0.0;
		UStack_f0.m23 = 0.0;
		UStack_f0.m33 = 0.0;
		UStack_f0.m03 = 0.0;
		UStack_f0.m13 = 0.0;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].interfaceType != '\0') {
			return;
		}
		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].interfaceType = 1;
		x =  UnityEngine_Resources.Load<__Canon>("MercerCloth", Method_UnityEngine_Resources_Load<TextAsset>__);
		x_00 =  UnityEngine_Resources.Load<__Canon>("MercerCover", Method_UnityEngine_Resources_Load<TextAsset>__);
		x_01 =  UnityEngine_Resources.Load<__Canon>("MercerBeard", Method_UnityEngine_Resources_Load<TextAsset>__);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			pMVar16 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar3) {
				this =  func_0x02615454(System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TypeInfo);
				System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>__ctor__);
				pSVar9 = UnityEngine_TextAsset.get_bytes(x);
				Courtwork_CourtworkPlayerSkin.ReadPieces(pSVar9,this,pMVar16);
				pMVar16 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
				if (bVar3) {
					pSVar9 = UnityEngine_TextAsset.get_bytes(x_01);
					Courtwork_CourtworkPlayerSkin.ReadPieces(pSVar9,this,pMVar16);
					*(undefined1 *) ((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].interfaceType + 1) = 1;
				}
				pIVar10 = func_0x02614ff8(UnityEngine_Matrix4x4___TypeInfo,0x12);
				pSVar9 = UnityEngine_TextAsset.get_bytes(x_00);
				input = func_0x02615454(System_IO_MemoryStream_TypeInfo);
				System_IO_MemoryStream.ctor(input,pSVar9);
				pSVar11 = func_0x02615454(System_IO_BinaryReader_TypeInfo);
				System_IO_BinaryReader.ctor(pSVar11,input);
				pSStack_a8 = pSVar11;
				val =  (*(code *)(pSVar11.klass.vtable)._22_ReadString.method) (pSVar11,4,(pSVar11.klass.vtable)._23_ReadChars.methodPtr);
				pSVar12 = System_String.CreateString(0x0,val);
				bVar3 = System_String.op_Inequality(pSVar12,"CWMC");
				if (!bVar3) {
					iVar4 = (*(code *)(pSStack_a8.klass.vtable)._14_ReadUInt16.method) (pSStack_a8,(pSStack_a8.klass.vtable)._15_ReadInt32.methodPtr);
					if (iVar4 == 1) {
						iVar4 = (*(code *)(pSStack_a8.klass.vtable)._14_ReadUInt16.method) (pSStack_a8,(pSStack_a8.klass.vtable)._15_ReadInt32.methodPtr);
						__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector4>_TypeInfo);
						System_Collections_Generic_List<Vector4>.ctor(__this_00,iVar4, Method_System_Collections_Generic_List<Vector4>__ctor__);
						if (0 < iVar4) {
							do {
								uVar5 = (*(code *)(pSStack_a8.klass.vtable)._15_ReadInt32.method) (pSStack_a8,(pSStack_a8.klass.vtable)._16_ReadUInt32.methodPtr);
								uVar6 = (*(code *)(pSStack_a8.klass.vtable)._15_ReadInt32.method) (pSStack_a8,(pSStack_a8.klass.vtable)._16_ReadUInt32.methodPtr);
								uVar7 = (*(code *)(pSStack_a8.klass.vtable)._15_ReadInt32.method) (pSStack_a8,(pSStack_a8.klass.vtable)._16_ReadUInt32.methodPtr);
								uVar8 = (*(code *)(pSStack_a8.klass.vtable)._15_ReadInt32.method) (pSStack_a8,(pSStack_a8.klass.vtable)._16_ReadUInt32.methodPtr);
								pMVar16 = Method_System_Collections_Generic_List<Vector4>_Add__;
								if (__this_00 == null) {
		LAB_029abc88:
									ThrowNullReferenceException();
								}
								pUVar17 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar17 == null) goto LAB_029abc88;
								item.x = (float)uVar5;
								item.y = (float)uVar6;
								uVar5 = __this_00._size;
								item.z = (float)uVar7;
								item.w = (float)uVar8;
								if (uVar5 < (uint)pUVar17.Length) {
									__this_00._size = uVar5 + 1;
									pUVar17[(int)uVar5].x = item.x;
									pUVar17[(int)uVar5].y = item.y;
									pUVar17[(int)uVar5].z = item.z;
									pUVar17[(int)uVar5].w = item.w;
								}
								else {
									System_Collections_Generic_List<Vector4>.AddWithResize(__this_00,item,*(MethodInfo_35C6DDC **)(*(long *)(pMVar16 + 0x38) + 0x58));
								}
								iVar4 = iVar4 + -1;
							} while (iVar4 != 0);
						}
						uVar21 = 0;
						do {
							uVar6 = 0;
							uVar5 = 0;
							UStack_f0.m20 = 0.0;
							UStack_f0.m30 = 0.0;
							UStack_f0.m00 = 0.0;
							UStack_f0.m10 = 0.0;
							UStack_f0.m21 = 0.0;
							UStack_f0.m31 = 0.0;
							UStack_f0.m01 = 0.0;
							UStack_f0.m11 = 0.0;
							UStack_f0.m22 = 0.0;
							UStack_f0.m32 = 0.0;
							UStack_f0.m02 = 0.0;
							UStack_f0.m12 = 0.0;
							UStack_f0.m23 = 0.0;
							UStack_f0.m33 = 0.0;
							UStack_f0.m03 = 0.0;
							UStack_f0.m13 = 0.0;
							do {
								fVar24 = (float)(*(code *)(pSStack_a8.klass.vtable)._18_ReadUInt64.method) (pSStack_a8, (pSStack_a8.klass.vtable)._19_ReadSingle.methodPtr);
								uVar7 = uVar6 & 0xc | uVar5 >> 2;
								if (0xf < uVar7) {
									func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
									__this_01 = func_0x02615454();
									pSVar12 = func_0x02614fe8(&"Invalid matrix index!");
									System_IndexOutOfRangeException.ctor(__this_01,pSVar12);
									uVar15 = func_0x02614fe8(&Method_UnityEngine_Matrix4x4_set_Item__);
									FUN_02615078(__this_01,uVar15);
								}
								pUVar18 = &UStack_f0;
								switch(uVar7) {
								case 1:
									pUVar18 = ((ulong)&UStack_f0 | 4);
									break;
								case 2:
									pUVar18 = ((ulong)&UStack_f0 | 8);
									break;
								case 3:
									pUVar18 = ((ulong)&UStack_f0 | 0xc);
									break;
								case 4:
									pUVar18 = &UStack_f0.m01;
									break;
								case 5:
									pUVar18 = &UStack_f0.m11;
									break;
								case 6:
									pUVar18 = &UStack_f0.m21;
									break;
								case 7:
									pUVar18 = &UStack_f0.m31;
									break;
								case 8:
									pUVar18 = &UStack_f0.m02;
									break;
								case 9:
									pUVar18 = &UStack_f0.m12;
									break;
								case 10:
									pUVar18 = &UStack_f0.m22;
									break;
								case 0xb:
									pUVar18 = &UStack_f0.m32;
									break;
								case 0xc:
									pUVar18 = &UStack_f0.m03;
									break;
								case 0xd:
									pUVar18 = &UStack_f0.m13;
									break;
								case 0xe:
									pUVar18 = &UStack_f0.m23;
									break;
								case 0xf:
									pUVar18 = &UStack_f0.m33;
								}
								uVar5 = uVar5 + 1;
								uVar6 = uVar6 + 4;
								pUVar18.m00 = fVar24;
							} while (uVar5 != 0x10);
							UnityEngine_Matrix4x4.Internal_Inverse(apvStack_a0,&UStack_f0);
							pSVar11 = pSStack_a8;
							uVar1 = uVar21 + 1;
							*(void **)&(&pIVar10.byval_arg)[uVar21 * 4].bits = apvStack_a0[1];
							(&pIVar10.byval_arg)[uVar21 * 4].data = apvStack_a0[0];
							(&pIVar10.this_arg)[uVar21 * 4].bits = (uint)fStack_88;
							*(float *)&(&pIVar10.this_arg)[uVar21 * 4].field_0xc = fStack_84;
							(&pIVar10.this_arg)[uVar21 * 4].data = pvStack_90;
							(&pIVar10.castClass)[uVar21 * 8] = pIStack_78;
							(&pIVar10.element_class)[uVar21 * 8] = pIStack_80;
							*(undefined8 *)(&pIVar10.field_0x58 + uVar21 * 0x40) = uStack_68;
							*(undefined8 *)(&pIVar10.field_0x50 + uVar21 * 0x40) = uStack_70;
							uVar21 = uVar1;
						} while (uVar1 != 0x12);
						if (pSStack_a8 != null) {
							pSVar19 = pSStack_a8.klass;
							uVar21 = (ulong)*(ushort *)&pSVar19.field_0x126;
							if (uVar21 != 0) {
								piVar22 = (int *)(*(long *)&pSVar19.field_0x90 + 8);
								do {
									if (*(System_IDisposable_c **)(piVar22 + -2) == System_IDisposable_TypeInfo) {
										pbVar13 = &pSVar19.typeHierarchyDepth + (long)*piVar22 * 0x10;
										goto code_r0x029abb84;
									}
									uVar21 = uVar21 - 1;
									piVar22 = piVar22 + 4;
								} while (uVar21 != 0);
							}
							pbVar13 = (byte *)func_0x0265150c(pSStack_a8,System_IDisposable_TypeInfo,0);
		code_r0x029abb84:
							(**(code **)pbVar13) (pSVar11,(((System_IO_BinaryReader_VTable *)(pbVar13 + 8))._0_Equals). methodPtr);
						}
						pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
						*(System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset = this;
						func_0x02614f88(&pCVar2.interfaceOffsets.offset,this);
						pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
						*(System_Collections_Generic_List_Vector4__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].offset = __this_00;
						func_0x02614f88(&pCVar2.interfaceOffsets[1].offset);
						pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
						Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType = pIVar10;
						func_0x02614f88(pCVar2.interfaceOffsets + 2,pIVar10);
						UnityEngine_Resources.UnloadAsset(x);
						UnityEngine_Resources.UnloadAsset(x_00);
						bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
						if (!bVar3) {
							return;
						}
						UnityEngine_Resources.UnloadAsset(x_01);
						return;
					}
				}
				func_0x02614fe8(&System_IO_IOException_TypeInfo);
				__this_02 = func_0x02615454();
				pSVar12 = func_0x02614fe8(&"not a cover file");
				System_IO_IOException.ctor(__this_02,pSVar12);
				uVar15 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_LoadWear__);
				FUN_02615078(__this_02,uVar15);
			}
		}
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar12 = "[CourtworkPlayerSkin] MercerCloth / MercerCover missing: Mercer wears no clothes";
		uVar15 = 0;
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar15 = extraout_x1_00;
		}
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		plVar23 = *(long **)&UnityEngine_Debug_TypeInfo.interfaceOffsets.offset;
		lVar20 = *plVar23;
		uVar21 = (ulong)*(ushort *)(lVar20 + 0x126);
		if (uVar21 != 0) {
			piVar22 = (int *)(*(long *)(lVar20 + 0x90) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar22 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar14 = (undefined8 *)(lVar20 + (long)(*piVar22 + 3) * 0x10 + 0x130);
					goto LAB_058cb8c4;
				}
				uVar21 = uVar21 - 1;
				piVar22 = piVar22 + 4;
			} while (uVar21 != 0);
		}
		puVar14 = (undefined8 *)func_0x0265150c(plVar23,UnityEngine_ILogger_TypeInfo,3);
		LAB_058cb8c4:
		(*(code *)*puVar14)(plVar23,2,pSVar12,puVar14[1]);
		return;
	}

	private SkinnedMeshRenderer NewWearRenderer(string name, int layer, Transform[] bones)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_SkinnedMeshRenderer_o *__this_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		float fVar3;
		Il2CppClass *pIVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		Il2CppClass *pIStack_78;
		float fStack_70;
		UnityEngine_Vector3_o UStack_6c;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,layer);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,this.root,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<SkinnedMeshRenderer>__);
				if (__this_01 != null) {
					UnityEngine_SkinnedMeshRenderer.set_bones(__this_01,bones);
					UnityEngine_SkinnedMeshRenderer.set_rootBone(__this_01,(this.hips).t);
					UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
					UnityEngine_Renderer.set_receiveShadows(__this_01,false);
					UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_01,false);
					pUVar1 = (this.hips).t;
					if (pUVar1 != null) {
						pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						pIVar4 = pIVar2.interfaceType;
						fVar5 = (float)pIVar2.offset;
						uVar6 = *(undefined8 *)&pIVar2.field_0xc;
						fVar7 = *(float *)((long)&pIVar2[1].interfaceType + 4);
						UVar8 = UnityEngine_Transform.get_lossyScale(pUVar1);
						if (this.model != null) {
							UVar9 = UnityEngine_Transform.get_lossyScale(this.model);
							fVar3 = UVar9.x;
							if (UVar9.x <= 0.0001) {
								fVar3 = 0.0001;
							}
							fVar3 = UVar8.x / fVar3;
							if (fVar3 <= 0.0001) {
								fVar3 = 0.0001;
							}
							fVar3 = 3.0 / fVar3;
							UStack_6c.x = (float)uVar6 * fVar3 * 0.5;
							UStack_6c.y = (float)((ulong)uVar6 >> 0x20) * fVar3 * 0.5;
							UStack_6c.z = fVar7 * fVar3 * 0.5;
							pIStack_78 = pIVar4;
							fStack_70 = fVar5;
							UnityEngine_Renderer.set_localBounds(__this_01,&pIStack_78);
							UnityEngine_Renderer.set_enabled(__this_01,false);
							return __this_01;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void InitWear(SkinnedMeshRenderer[] smrs)
	{
		uint uVar1;
		Courtwork_CourtworkPlayerSkin_c *pCVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_SkinnedMeshRenderer_o **ppUVar5;
		System_String_o *pSVar6;
		System___Canon_o *pSVar7;
		UnityEngine_Material_o *source;
		UnityEngine_Material_o *__this_00;
		long *plVar8;
		undefined8 uVar9;
		undefined8 *puVar10;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		uint uVar16;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.interfaceType == '\0') {
			return;
		}
		if (smrs != null) {
			uVar1 = (uint)smrs.Length;
			if (0 < (int)uVar1) {
				uVar16 = 0;
				do {
					if (uVar1 <= uVar16) goto LAB_029ac8ec;
					pUVar14 = smrs[(int)uVar16];
					if (pUVar14 == null) goto LAB_029ac8e8;
					pSVar6 = UnityEngine_Object.get_name(pUVar14);
					bVar3 = System_String.op_Equality(pSVar6,"Mercer_Body");
					if (bVar3) {
						ppUVar5 = &this.mercerBody;
						this.mercerBody = pUVar14;
						goto code_r0x02614f88;
					}
					uVar1 = (uint)smrs.Length;
					uVar16 = uVar16 + 1;
				} while ((int)uVar16 < (int)uVar1);
			}
			pUVar14 = this.mercerBody;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
			if (bVar3) {
				return;
			}
			Courtwork_CourtworkPlayerSkin.LoadWear();
			if (*(long *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset == 0) {
				return;
			}
			if (this.mercerBody != null) {
				pUVar14 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(this.mercerBody);
				bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
				if (bVar3) {
		LAB_029ac798:
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar6 = "[CourtworkPlayerSkin] MercerCover.bytes was made for another body (re-run Art/MercerWear): no clothes";
					uVar9 = 0;
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar9 = extraout_x1_00;
					}
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					plVar8 = *(long **)&UnityEngine_Debug_TypeInfo.interfaceOffsets.offset;
					lVar11 = *plVar8;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar10 = (undefined8 *)(lVar11 + (long)(*piVar13 + 3) * 0x10 + 0x130);
								goto LAB_058cb8c4;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar10 = (undefined8 *)func_0x0265150c(plVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_058cb8c4:
					(*(code *)*puVar10)(plVar8,2,pSVar6,puVar10[1]);
					return;
				}
				if (pUVar14 != null) {
					iVar4 = UnityEngine_Mesh.get_vertexCount(pUVar14);
					lVar11 = *(long *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[1].offset;
					if (lVar11 != 0) {
						if (iVar4 != *(int *)(lVar11 + 0x18)) goto LAB_029ac798;
						bVar3 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].offset, 0x0);
						if ((bVar3) || (bVar3 = UnityEngine_Object.op_Inequality( Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[3]. interfaceType,pUVar14), bVar3)) {
							pSVar7 = UnityEngine_Object.Instantiate<__Canon>(pUVar14, Method_UnityEngine_Object_Instantiate<Mesh>__);
							pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
							*(System___Canon_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].offset = pSVar7;
							ppUVar5 = (UnityEngine_SkinnedMeshRenderer_o **)&pCVar2.interfaceOffsets[2].offset;
		code_r0x02614f88:
							if (iRam00000000065d2fc8 != 0) {
								func_0x027089a0(1L << ((ulong)ppUVar5 >> 0xc & 0x3f), ((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
							}
							return;
						}
						if (this.mercerBody != null) {
							UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.mercerBody, *(UnityEngine_Mesh_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].offset);
							if (this.mercerBody != null) {
								source = UnityEngine_Renderer.get_sharedMaterial(this.mercerBody);
								bVar3 = UnityEngine_Object.op_Inequality(source,null);
								if (bVar3) {
									if (this.ownMats == null) goto LAB_029ac8e8;
									bVar3 = System_Collections_Generic_List<__Canon>.Contains(this.ownMats, source,  Method_System_Collections_Generic_List<Material>_Contains__);
									if (!bVar3) {
										__this_00 =  func_0x02615454(UnityEngine_Material_TypeInfo);
										UnityEngine_Material.ctor(__this_00,source);
										if (source == null) goto LAB_029ac8e8;
										pSVar6 = UnityEngine_Object.get_name(source);
										pSVar6 = System_String.Concat(pSVar6," (avatar)");
										if (__this_00 == null) goto LAB_029ac8e8;
										UnityEngine_Object.set_name(__this_00,pSVar6);
										if (this.ownMats == null) goto LAB_029ac8e8;
										func_0x022edf0c(this.ownMats,__this_00, Method_System_Collections_Generic_List<Material>_Add__);
										if (this.mercerBody == null) goto LAB_029ac8e8;
										UnityEngine_Renderer.set_sharedMaterial(this.mercerBody,__this_00);
									}
								}
								plVar8 = (long *)func_0x02614ff8(UnityEngine_Transform___TypeInfo,0x12);
								if (plVar8 != (long *)0x0) {
									pUVar15 = this.root;
									if ((pUVar15 != null) && (lVar11 = func_0x0261508c(pUVar15,*(undefined8 *)(*plVar8 + 0x40)), lVar11 == 0))
									{
										uVar9 = func_0x0261549c();
										FUN_02615078(uVar9,0);
									}
									if ((int)plVar8[3] == 0) {
		LAB_029ac8ec:
										ThrowIndexOutOfRangeException();
									}
									ppUVar5 = (UnityEngine_SkinnedMeshRenderer_o **)(plVar8 + 4);
									*ppUVar5 = pUVar15;
									goto code_r0x02614f88;
								}
							}
						}
					}
				}
			}
		}
		LAB_029ac8e8:
		ThrowNullReferenceException();
	}

	private void ApplyWear()
	{
		uint key;
		int iVar1;
		int beard;
		int pal;
		uint uVar2;
		MethodInfo *pMVar3;
		SunsetCourt_CourtworkAvatar_SheetPiece_o *pSVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		System_Collections_Generic_List_CourtworkAvatar_SheetPiece__o *__this_00;
		System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o *pSVar8;
		UnityEngine_Material_o *pUVar9;
		UnityEngine_Material_o *x;
		System___Canon_array *pSVar10;
		System_String_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		ulong uVar11;
		SunsetCourt_CourtworkAvatar_SheetPiece_array *pSVar12;
		UnityEngine_Object_o *pUVar13;
		SunsetCourt_CourtworkAvatar_o *pSVar14;
		UnityEngine_Mesh_o **ppUVar15;
		UnityEngine_Renderer_o *__this_02;
		ulong uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		UnityEngine_Vector4_o value;
		SunsetCourt_AvatarStyle_o SStack_380;
		SunsetCourt_AvatarStyle_o SStack_2c0;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_200;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_1c0;
		int iStack_180;
		int iStack_17c;
		int iStack_178;
		int iStack_174;
		int iStack_170;
		undefined1 auStack_168 [168];
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_c0;
		long lStack_78;

		pUVar13 = this.wearSmr;
		lStack_78 = 0;
		SStack_200.n = 0x0;
		SStack_200.v = 0x0;
		SStack_200.s = 0x0;
		SStack_200.uv = 0x0;
		SStack_200.w = 0x0;
		SStack_200.tone = 0x0;
		SStack_200.hair = false;
		SStack_200.coiled = false;
		SStack_200._58_2_ = 0;
		SStack_200.grain = 0.0;
		SStack_200.t = 0x0;
		SStack_1c0.n = 0x0;
		SStack_1c0.v = 0x0;
		SStack_1c0.s = 0x0;
		SStack_1c0.uv = 0x0;
		SStack_1c0.w = 0x0;
		SStack_1c0.tone = 0x0;
		SStack_1c0.hair = false;
		SStack_1c0.coiled = false;
		SStack_1c0._58_2_ = 0;
		SStack_1c0.grain = 0.0;
		SStack_1c0.t = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar5) {
			return;
		}
		pSVar14 = this.avatar;
		if (pSVar14 == null) goto LAB_029ad054;
		auStack_168._152_4_ = (pSVar14.style).wrist;
		auStack_168._156_4_ = (pSVar14.style).neck;
		key = (pSVar14.style).shirtType;
		auStack_168._128_4_ = (pSVar14.style).pants;
		auStack_168._132_4_ = (pSVar14.style).shoes;
		auStack_168._120_4_ = (pSVar14.style).skin;
		auStack_168._124_4_ = (pSVar14.style).shirt;
		auStack_168._144_4_ = (pSVar14.style).head;
		auStack_168._148_4_ = (pSVar14.style).face;
		auStack_168._136_4_ = (pSVar14.style).hair;
		auStack_168._140_4_ = (pSVar14.style).hairColor;
		iVar1 = (pSVar14.style).pantsType;
		func_0x05c33a00(auStack_168,&(pSVar14.style).shoeType,0x78);
		iStack_178 = (pSVar14.style).kitParts;
		iStack_174 = (pSVar14.style).outfit;
		iStack_180 = (pSVar14.style).ballOnline;
		iStack_17c = (pSVar14.style).kitRole;
		iStack_170 = (pSVar14.style).ballCol;
		beard = (pSVar14.style).beard;
		pal = pSVar14.sheetPalVersion;
		Courtwork_CourtworkPlayerSkin.ApplyBeard(this,beard,pal,in_x3);
		SStack_2c0.wrist = auStack_168._152_4_;
		SStack_2c0.neck = auStack_168._156_4_;
		SStack_2c0.pants = auStack_168._128_4_;
		SStack_2c0.shoes = auStack_168._132_4_;
		SStack_2c0.skin = auStack_168._120_4_;
		SStack_2c0.shirt = auStack_168._124_4_;
		SStack_2c0.head = auStack_168._144_4_;
		SStack_2c0.face = auStack_168._148_4_;
		SStack_2c0.hair = auStack_168._136_4_;
		SStack_2c0.hairColor = auStack_168._140_4_;
		SStack_2c0.shirtType = key;
		SStack_2c0.pantsType = iVar1;
		func_0x05c33a00(&SStack_2c0.shoeType,auStack_168,0x78);
		SStack_2c0.kitParts = iStack_178;
		SStack_2c0.outfit = iStack_174;
		SStack_2c0.ballOnline = iStack_180;
		SStack_2c0.kitRole = iStack_17c;
		SStack_2c0.ballCol = iStack_170;
		SStack_2c0.beard = beard;
		Courtwork_CourtworkPlayerSkin.ApplyMercerHair(this,&SStack_2c0,pal,in_x3);
		SStack_380.wrist = auStack_168._152_4_;
		SStack_380.neck = auStack_168._156_4_;
		SStack_380.pants = auStack_168._128_4_;
		SStack_380.shoes = auStack_168._132_4_;
		SStack_380.skin = auStack_168._120_4_;
		SStack_380.shirt = auStack_168._124_4_;
		SStack_380.head = auStack_168._144_4_;
		SStack_380.face = auStack_168._148_4_;
		SStack_380.hair = auStack_168._136_4_;
		SStack_380.hairColor = auStack_168._140_4_;
		SStack_380.shirtType = key;
		SStack_380.pantsType = iVar1;
		func_0x05c33a00(&SStack_380.shoeType,auStack_168,0x78);
		SStack_380.kitParts = iStack_178;
		SStack_380.outfit = iStack_174;
		SStack_380.ballOnline = iStack_180;
		SStack_380.kitRole = iStack_17c;
		SStack_380.ballCol = iStack_170;
		SStack_380.beard = beard;
		Courtwork_CourtworkPlayerSkin.ApplyAcc(this,&SStack_380,pal,in_x3);
		if (((key == this.wearTop) && (iVar1 == this.wearBot)) && (pal == this.wearPal)) {
			return;
		}
		__this_00 =  func_0x02615454(System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_TypeInfo);
		System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.ctor(__this_00,  Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>__ctor__);
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar8 = *(System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset;
		if (pSVar8 == null) goto LAB_029ad054;
		bVar5 = System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.TryGetValue(pSVar8,key,&SStack_1c0,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TryGetValue__);
		pSVar8 = *(System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset;
		if (pSVar8 == null) goto LAB_029ad054;
		bVar6 = System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.TryGetValue(pSVar8,iVar1 + 1000,&SStack_200,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TryGetValue__);
		pMVar3 = Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__;
		if (bVar5) {
			if (__this_00 == null) goto LAB_029ad054;
			pSVar12 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar12 == null) goto LAB_029ad054;
			uVar2 = __this_00._size;
			if (uVar2 < (uint)pSVar12.Length) {
				__this_00._size = uVar2 + 1;
				if ((uint)pSVar12.Length <= uVar2) goto LAB_029ad050;
				pSVar12[(int)uVar2].n = SStack_1c0.n;
				pSVar12[(int)uVar2].v = SStack_1c0.v;
				pSVar12[(int)uVar2].s = SStack_1c0.s;
				pSVar12[(int)uVar2].uv = SStack_1c0.uv;
				pSVar12[(int)uVar2].w = SStack_1c0.w;
				pSVar12[(int)uVar2].tone = SStack_1c0.tone;
				pSVar4 = pSVar12.m_Items + (int)uVar2;
				pSVar4.hair = SStack_1c0.hair;
				pSVar4.coiled = SStack_1c0.coiled;
				*(undefined2 *)&pSVar4.field_0x3a = SStack_1c0._58_2_;
				pSVar4.grain = SStack_1c0.grain;
				pSVar12[(int)uVar2].t = SStack_1c0.t;
				func_0x02614f88(pSVar12.m_Items + (int)uVar2,0);
				pMVar3 = Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__;
			}
			else {
				SStack_c0.w = SStack_1c0.w;
				SStack_c0.tone = SStack_1c0.tone;
				SStack_c0.hair = SStack_1c0.hair;
				SStack_c0.coiled = SStack_1c0.coiled;
				SStack_c0._58_2_ = SStack_1c0._58_2_;
				SStack_c0.grain = SStack_1c0.grain;
				SStack_c0.t = SStack_1c0.t;
				SStack_c0.n = SStack_1c0.n;
				SStack_c0.v = SStack_1c0.v;
				SStack_c0.s = SStack_1c0.s;
				SStack_c0.uv = SStack_1c0.uv;
				System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.AddWithResize(__this_00,&SStack_c0,*(MethodInfo_35F29E4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
				pMVar3 = Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__;
			}
		}
		Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__ = pMVar3;
		if (bVar6) {
			if (__this_00 == null) goto LAB_029ad054;
			pSVar12 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar12 == null) goto LAB_029ad054;
			uVar2 = __this_00._size;
			if (uVar2 < (uint)pSVar12.Length) {
				__this_00._size = uVar2 + 1;
				if ((uint)pSVar12.Length <= uVar2) goto LAB_029ad050;
				pSVar12[(int)uVar2].n = SStack_200.n;
				pSVar12[(int)uVar2].v = SStack_200.v;
				pSVar12[(int)uVar2].s = SStack_200.s;
				pSVar12[(int)uVar2].uv = SStack_200.uv;
				pSVar12[(int)uVar2].w = SStack_200.w;
				pSVar12[(int)uVar2].tone = SStack_200.tone;
				pSVar4 = pSVar12.m_Items + (int)uVar2;
				pSVar4.hair = SStack_200.hair;
				pSVar4.coiled = SStack_200.coiled;
				*(short *)&pSVar4.field_0x3a = SStack_200._58_2_;
				pSVar4.grain = SStack_200.grain;
				pSVar12[(int)uVar2].t = SStack_200.t;
				func_0x02614f88(pSVar12.m_Items + (int)uVar2,0);
			}
			else {
				SStack_c0.v = SStack_200.v;
				SStack_c0.n = SStack_200.n;
				SStack_c0.uv = SStack_200.uv;
				SStack_c0.s = SStack_200.s;
				SStack_c0.tone = SStack_200.tone;
				SStack_c0.w = SStack_200.w;
				SStack_c0.t = SStack_200.t;
				SStack_c0._56_8_ = SStack_200._56_8_;
				System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.AddWithResize(__this_00,&SStack_c0,*(MethodInfo_35F29E4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
		}
		if ((this.avatar != null) && (pUVar13 =  SunsetCourt_CourtworkAvatar.SheetWearMesh(this.avatar,__this_00, (bool)(key < 0xc & (byte)(0xb00 >> (ulong)(key & 0x1f))), iVar1 == 4 || (iVar1 == 8 || iVar1 == 0xb)), __this_00 != null)) {
			if ((0 < __this_00._size) && (bVar7 = UnityEngine_Object.op_Equality(pUVar13,null), bVar7)) {
				return;
			}
			ppUVar15 = &this.wearMesh;
			bVar7 = UnityEngine_Object.op_Inequality(*ppUVar15,null);
			if (bVar7) {
				UnityEngine_Object.Destroy(*ppUVar15);
			}
			*ppUVar15 = pUVar13;
			func_0x02614f88(ppUVar15,pUVar13);
			bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar7) {
				if (pUVar13 == null) goto LAB_029ad054;
				UnityEngine_Mesh.set_bindposes(pUVar13,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType);
			}
			if (this.wearSmr != null) {
				UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.wearSmr,pUVar13);
				if (this.avatar != null) {
					pUVar9 = SunsetCourt_CourtworkAvatar.get_SheetBodyMaterial(this.avatar);
					bVar7 = UnityEngine_Object.op_Inequality(pUVar9,null);
					if (bVar7) {
						if (this.wearSmr == null) goto LAB_029ad054;
						x = UnityEngine_Renderer.get_sharedMaterial(this.wearSmr);
						bVar7 = UnityEngine_Object.op_Inequality(x,pUVar9);
						if (bVar7) {
							if (this.wearSmr == null) goto LAB_029ad054;
							UnityEngine_Renderer.set_sharedMaterial(this.wearSmr,pUVar9);
						}
					}
					__this_02 = this.wearSmr;
					bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (__this_02 != null) {
						UnityEngine_Renderer.set_enabled(__this_02,bVar7);
						lStack_78 = func_0x02614ff8(uint___TypeInfo,3);
						func_0x02614f88(&lStack_78,lStack_78);
						if (bVar5) {
							Courtwork_CourtworkPlayerSkin.<ApplyWear>g__Bit_57_0(key,&lStack_78);
						}
						if ((bVar6) && (Courtwork_CourtworkPlayerSkin.<ApplyWear>g__Bit_57_0(iVar1 + 0x10,&lStack_78), iVar1 != 6)) {
							Courtwork_CourtworkPlayerSkin.<ApplyWear>g__Bit_57_0(0x20,&lStack_78);
						}
						Courtwork_CourtworkPlayerSkin.<ApplyWear>g__Bit_57_0(0x21,&lStack_78);
						if (lStack_78 != 0) {
							uVar2 = *(uint *)(lStack_78 + 0x18);
							if (((uVar2 == 0) || (uVar2 == 1)) || (uVar2 < 3)) {
		LAB_029ad050:
								ThrowIndexOutOfRangeException();
							}
							if (this.root != null) {
								uVar17 = *(undefined4 *)(lStack_78 + 0x20);
								uVar18 = *(undefined4 *)(lStack_78 + 0x24);
								uVar19 = *(undefined4 *)(lStack_78 + 0x28);
								pSVar10 = UnityEngine_Component.GetComponentsInChildren<__Canon>(this.root,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__);
								if (pSVar10 != null) {
									if (0 < (int)pSVar10.Length) {
										uVar17 = NEON_ucvtf(uVar17);
										uVar18 = NEON_ucvtf(uVar18);
										uVar19 = NEON_ucvtf(uVar19);
										uVar16 = 0;
										uVar11 = pSVar10.Length & 0xffffffff;
										do {
											if (uVar11 <= uVar16) goto LAB_029ad050;
											pUVar13 = pSVar10[uVar16];
											bVar5 = UnityEngine_Object.op_Inequality(pUVar13,this.wearSmr);
											if (((bVar5) && (bVar5 = UnityEngine_Object.op_Inequality(pUVar13,this.beardSmr), bVar5)) && (bVar5 = UnityEngine_Object.op_Inequality(pUVar13,this.hairSmr), bVar5)) {
												if ((pUVar13 == null) || (__this_01 = UnityEngine_Object.get_name(pUVar13), __this_01 == null)) goto LAB_029ad054;
												bVar5 = System_String.StartsWith(__this_01,"MercerAcc");
												if (!bVar5) {
													pUVar9 = UnityEngine_Renderer.get_sharedMaterial(pUVar13);
													bVar5 = UnityEngine_Object.op_Inequality(pUVar9, 0x0);
													if (bVar5) {
														pUVar9 = UnityEngine_Renderer.get_sharedMaterial(pUVar13);
														if (pUVar9 == null) goto LAB_029ad054;
														bVar5 = UnityEngine_Material.HasProperty(pUVar9,Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[3].offset);
														if (bVar5) {
															pUVar9 = UnityEngine_Renderer.get_sharedMaterial(pUVar13);
															if (pUVar9 == null) goto LAB_029ad054;
															value.y = (float)uVar18;
															value.x = (float)uVar17;
															value.z = (float)uVar19;
															value.w = 0.0;
															UnityEngine_Material.SetVector(pUVar9,Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[3].offset,value);
														}
													}
												}
											}
											uVar2 = (uint)pSVar10.Length;
											uVar11 = (ulong)uVar2;
											uVar16 = uVar16 + 1;
										} while ((long)uVar16 < (long)(int)uVar2);
									}
									this.wearTop = key;
									this.wearBot = iVar1;
									this.wearPal = pal;
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_029ad054:
		ThrowNullReferenceException();
	}

	private void ApplyBeard(int beard, int pal)
	{
		uint uVar1;
		SunsetCourt_CourtworkAvatar_SheetPiece_o *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o *__this_00;
		System_Collections_Generic_List_CourtworkAvatar_SheetPiece__o *__this_01;
		UnityEngine_Material_o *value;
		UnityEngine_Material_o *x;
		MethodInfo *method_00;
		SunsetCourt_CourtworkAvatar_SheetPiece_array *pSVar5;
		UnityEngine_Object_o *pUVar6;
		SunsetCourt_CourtworkAvatar_o *__this_02;
		UnityEngine_Mesh_o **ppUVar7;
		UnityEngine_Renderer_o *__this_03;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_c0;
		SunsetCourt_CourtworkAvatar_SheetPiece_o SStack_80;

		pUVar6 = this.beardSmr;
		SStack_c0.n = 0x0;
		SStack_c0.v = 0x0;
		SStack_c0.s = 0x0;
		SStack_c0.uv = 0x0;
		SStack_c0.w = 0x0;
		SStack_c0.tone = 0x0;
		SStack_c0.hair = false;
		SStack_c0.coiled = false;
		SStack_c0._58_2_ = 0;
		SStack_c0.grain = 0.0;
		SStack_c0.t = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar4) {
			return;
		}
		if (this.avatar != null) {
			bVar4 = SunsetCourt_CourtworkAvatar.SheetSetOwnBeard(this.avatar,true);
			if (bVar4) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
			}
			if ((this.wearBeard == beard) && (this.beardPal == pal)) {
				return;
			}
			if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_00 = *(System_Collections_Generic_Dictionary_int__CourtworkAvatar_SheetPiece__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.offset;
			if (__this_00 != null) {
				bVar4 = System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>.TryGetValue(__this_00,beard + 2000,&SStack_c0,  Method_System_Collections_Generic_Dictionary<int,_CourtworkAvatar_SheetPiece>_TryGetValue__);
				if (bVar4) {
					__this_02 = this.avatar;
					__this_01 =  func_0x02615454(System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_TypeInfo);
					System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.ctor(__this_01,  Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>__ctor__);
					pMVar3 = Method_System_Collections_Generic_List<CourtworkAvatar_SheetPiece>_Add__;
					if (__this_01 == null) goto LAB_029ad3b0;
					pSVar5 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pSVar5 == null) goto LAB_029ad3b0;
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_01._size = uVar1 + 1;
						pSVar5[(int)uVar1].n = SStack_c0.n;
						pSVar5[(int)uVar1].v = SStack_c0.v;
						pSVar5[(int)uVar1].s = SStack_c0.s;
						pSVar5[(int)uVar1].uv = SStack_c0.uv;
						pSVar5[(int)uVar1].w = SStack_c0.w;
						pSVar5[(int)uVar1].tone = SStack_c0.tone;
						pSVar2 = pSVar5.m_Items + (int)uVar1;
						pSVar2.hair = SStack_c0.hair;
						pSVar2.coiled = SStack_c0.coiled;
						*(undefined2 *)&pSVar2.field_0x3a = SStack_c0._58_2_;
						pSVar2.grain = SStack_c0.grain;
						pSVar5[(int)uVar1].t = SStack_c0.t;
						func_0x02614f88(pSVar5.m_Items + (int)uVar1,0);
					}
					else {
						SStack_80.w = SStack_c0.w;
						SStack_80.tone = SStack_c0.tone;
						SStack_80.hair = SStack_c0.hair;
						SStack_80.coiled = SStack_c0.coiled;
						SStack_80._58_2_ = SStack_c0._58_2_;
						SStack_80.grain = SStack_c0.grain;
						SStack_80.t = SStack_c0.t;
						SStack_80.n = SStack_c0.n;
						SStack_80.v = SStack_c0.v;
						SStack_80.s = SStack_c0.s;
						SStack_80.uv = SStack_c0.uv;
						System_Collections_Generic_List<CourtworkAvatar_SheetPiece>.AddWithResize(__this_01,&SStack_80,*(MethodInfo_35F29E4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					if (__this_02 == null) goto LAB_029ad3b0;
					pUVar6 =  SunsetCourt_CourtworkAvatar.SheetWearMesh(__this_02,__this_01,false,false);
					bVar4 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (bVar4) {
						return;
					}
					if (pUVar6 == null) goto LAB_029ad3b0;
					UnityEngine_Mesh.set_bindposes(pUVar6,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[2].interfaceType);
					UnityEngine_Object.set_name(pUVar6,"MercerBeard");
				}
				else {
					pUVar6 = 0x0;
				}
				ppUVar7 = &this.beardMesh;
				bVar4 = UnityEngine_Object.op_Inequality(*ppUVar7,null);
				if (bVar4) {
					UnityEngine_Object.Destroy(*ppUVar7);
				}
				this.beardMesh = pUVar6;
				func_0x02614f88(ppUVar7,pUVar6);
				if (this.beardSmr != null) {
					UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.beardSmr,pUVar6);
					if (this.avatar != null) {
						value = SunsetCourt_CourtworkAvatar.get_SheetBodyMaterial(this.avatar);
						bVar4 = UnityEngine_Object.op_Inequality(value,null);
						if (bVar4) {
							if (this.beardSmr == null) goto LAB_029ad3b0;
							x = UnityEngine_Renderer.get_sharedMaterial(this.beardSmr);
							bVar4 = UnityEngine_Object.op_Inequality(x,value);
							if (bVar4) {
								if (this.beardSmr == null) goto LAB_029ad3b0;
								UnityEngine_Renderer.set_sharedMaterial(this.beardSmr,value);
							}
						}
						__this_03 = this.beardSmr;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (__this_03 != null) {
							UnityEngine_Renderer.set_enabled(__this_03,bVar4);
							this.wearBeard = beard;
							this.beardPal = pal;
							return;
						}
					}
				}
			}
		}
		LAB_029ad3b0:
		ThrowNullReferenceException();
	}

	private void WearOff()
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_SkinnedMeshRenderer_array *pUVar2;
		UnityEngine_Mesh_array *pUVar3;
		ulong uVar4;
		ulong uVar5;
		SunsetCourt_CourtworkAvatar_o *pSVar6;
		ulong uVar7;
		System_ValueTuple_int__int__int__array *pSVar8;
		System_ValueTuple_int__int__int__o aSStack_50 [2];

		pSVar6 = this.avatar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar6,null);
		if (bVar1) {
			if (this.avatar == null) goto LAB_029ad4e0;
			bVar1 = SunsetCourt_CourtworkAvatar.SheetSetOwnBeard(this.avatar,false);
			if (bVar1) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_01);
			}
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.avatar,null);
		if (bVar1) {
			if (this.avatar == null) {
		LAB_029ad4e0:
				ThrowNullReferenceException();
			}
			bVar1 = SunsetCourt_CourtworkAvatar.SheetSetOwnHair(this.avatar,false);
			if (bVar1) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_02);
			}
		}
		this.wearBeard = -99;
		this.hairCut = -99;
		pSVar6 = this.avatar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar6,null);
		if (bVar1) {
			if (this.avatar == null) goto LAB_029aa3d4;
			bVar1 = SunsetCourt_CourtworkAvatar.SheetSetOwnAcc(this.avatar,false);
			if (bVar1) {
				Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
			}
		}
		uVar5 = 0;
		while( true ) {
			pSVar8 = this.accOn;
			aSStack_50[0].Item3 = 0;
			aSStack_50[0].Item1 = 0;
			aSStack_50[0].Item2 = 0;
			System_ValueTuple<int,_int,_int>.ctor(aSStack_50,-99,0,-1,null);
			if (pSVar8 == null) break;
			if ((uint)pSVar8.Length <= uVar5) {
		LAB_029aa3d0:
				ThrowIndexOutOfRangeException();
			}
			uVar7 = 0;
			pSVar8[uVar5].Item1 = aSStack_50[0].Item1;
			pSVar8[uVar5].Item2 = aSStack_50[0].Item2;
			pSVar8[uVar5].Item3 = aSStack_50[0].Item3;
			this.accHatHair = -99;
			do {
				pUVar2 = this.accSmr;
				if (pUVar2 == null) goto LAB_029aa3d4;
				if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2[uVar7 + uVar5 * uVar4], 0x0);
				if (bVar1) {
					pUVar2 = this.accSmr;
					if (pUVar2 == null) goto LAB_029aa3d4;
					if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
					if (pUVar2[uVar7 + uVar5 * uVar4] == null) goto LAB_029aa3d4;
					UnityEngine_Renderer.set_enabled(pUVar2[uVar7 + uVar5 * uVar4],false);
					pUVar2 = this.accSmr;
					if (pUVar2 == null) goto LAB_029aa3d4;
					if (((uint)pUVar2.bounds.length <= uVar5) || (uVar4 = pUVar2.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
					if (pUVar2[uVar7 + uVar5 * uVar4] == null) goto LAB_029aa3d4;
					UnityEngine_SkinnedMeshRenderer.set_sharedMesh(pUVar2[uVar7 + uVar5 * uVar4],null);
				}
				pUVar3 = this.accMesh;
				if (pUVar3 == null) goto LAB_029aa3d4;
				if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3[uVar7 + uVar5 * uVar4], 0x0);
				if (bVar1) {
					pUVar3 = this.accMesh;
					if (pUVar3 == null) goto LAB_029aa3d4;
					if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
					UnityEngine_Object.Destroy(pUVar3[uVar7 + uVar5 * uVar4]);
					pUVar3 = this.accMesh;
					if (pUVar3 == null) goto LAB_029aa3d4;
					if (((uint)pUVar3.bounds.length <= uVar5) || (uVar4 = pUVar3.bounds[1].length, (uVar4 & 0xffffffff) <= uVar7)) goto LAB_029aa3d0;
					pUVar3[uVar7 + uVar5 * uVar4] = 0x0;
					func_0x02614f88(pUVar3.m_Items + uVar7 + uVar5 * uVar4,0);
				}
				uVar7 = uVar7 + 1;
			} while (uVar7 != 3);
			uVar5 = uVar5 + 1;
			if (uVar5 == 6) {
				return;
			}
		}
		LAB_029aa3d4:
		ThrowNullReferenceException();
	}

	private void DropWear()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *x;

		Courtwork_CourtworkPlayerSkin.WearOff(this,method);
		x = this.wearMesh;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(this.wearMesh);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.beardMesh,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(this.beardMesh);
		}
		ppUVar2 = &this.hairMesh;
		bVar1 = UnityEngine_Object.op_Inequality(*ppUVar2,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(*ppUVar2);
		}
		*ppUVar2 = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar2 >> 0xc & 0x3f), ((ulong)ppUVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int iVar1;
		Courtwork_CourtworkPlayerSkin_c *pCVar2;
		System_Action_T1__T2__o *this;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined8 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset = 0;
		func_0x02614f88(&pCVar2.interfaceOffsets[8].offset,0);
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType = 0;
		pCVar2.interfaceOffsets[10].interfaceType = 0x0;
		func_0x02614f88(pCVar2.interfaceOffsets + 10,0);
		pIVar3 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets;
		if (*(char *)((long)&pIVar3[9].interfaceType + 1) != '\0') {
			this =  func_0x02615454(System_Action<ScriptableRenderContext,_Camera>_TypeInfo);
			System_Action<ScriptableRenderContext,___Canon>.ctor(this,0x0, (longlong)Method_Courtwork_CourtworkPlayerSkin_OnBeginCamera__, 0x0);
			UnityEngine_Rendering_RenderPipelineManager.remove_beginCameraRendering(this);
			pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
			*(undefined1 *) ((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType + 1) = 0;
			pIVar3 = pCVar2.interfaceOffsets;
		}
		iVar1 = pIVar3[10].offset;
		if (pcRam00000000063b8de0 == (code *)0x0) {
			pcRam00000000063b8de0 = (code *)func_0x02614fa0(&UNK_0112d306 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam00000000063b8de0)(0,iVar1);
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		Il2CppClass *pIVar1;
		System_Action_CourtworkAvatar__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		UnityEngine_Object_o *this;
		System_Action_CourtworkAvatar__o *value;
		System_Delegate_o *b;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"CourtworkPlayerSkins");
		if (this != null) {
			UnityEngine_Object.set_hideFlags(this,1);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Object.DontDestroyOnLoad(this);
			UnityEngine_GameObject.AddComponent<__Canon>(this,  Method_UnityEngine_GameObject_AddComponent<CourtworkPlayerSkin_Finder>__);
			value =  func_0x02615454(System_Action<CourtworkAvatar>_TypeInfo);
			System_Action<__Canon>.ctor(value,0x0, (longlong)Method_Courtwork_CourtworkPlayerSkin_SkinNow__,null);
			if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_CourtworkAvatar.remove_SheetBuilt(value);
			b = func_0x02615454(System_Action<CourtworkAvatar>_TypeInfo);
			System_Action<__Canon>.ctor(b,0x0, (longlong)Method_Courtwork_CourtworkPlayerSkin_SkinNow__,null);
			if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			a = SunsetCourt_CourtworkAvatar_TypeInfo.interfaceOffsets.interfaceType;
			do {
				pSVar4 = System_Delegate.Combine(a,b);
				pSVar2 = System_Action<CourtworkAvatar>_TypeInfo;
				if (pSVar4 == null) {
					lVar5 = 0;
				}
				else {
					lVar5 = func_0x0261508c(pSVar4,System_Action<CourtworkAvatar>_TypeInfo);
					if (lVar5 == 0) {
						FUN_026156ac(pSVar4,pSVar2);
					}
				}
				pIVar7 = SunsetCourt_CourtworkAvatar_TypeInfo.interfaceOffsets;
				pIVar6 = func_0x02708750(a,lVar5,pIVar7);
				DataMemoryBarrier(2,3);
				pIVar1 = a;
				if (pIVar6 != a) {
					pIVar1 = pIVar6;
				}
				func_0x026166d0(pIVar7);
				bVar3 = pIVar1 != a;
				a = pIVar1;
			} while (bVar3);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void SkinNow(CourtworkAvatar av)
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System___Canon_o *pSStack_28;

		pSStack_28 = 0x0;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_CourtworkPlayerSkin_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].interfaceType != '\0') && (*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType == '\0')) {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(av,null);
			if (!bVar1) {
				if (av == null) {
		LAB_029ad968:
					ThrowNullReferenceException();
				}
				bVar1 = SunsetCourt_CourtworkAvatar.get_SheetReady(av);
				if ((bVar1) && (bVar1 = UnityEngine_Component.TryGetComponent<__Canon>(av,&pSStack_28,  Method_UnityEngine_Component_TryGetComponent<CourtworkPlayerSkin>__), !bVar1)) {
					this = UnityEngine_Component.get_gameObject(av);
					if (this == null) goto LAB_029ad968;
					UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<CourtworkPlayerSkin>__);
				}
			}
		}
		return;
	}

	private static void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
		int iVar1;
		bool bVar2;
		Il2CppClass *x;
		undefined8 uVar3;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar1 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].offset;
		x = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		uVar3 = 0;
		if (bVar2) {
			bVar2 = UnityEngine_Object.op_Equality(cam,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].interfaceType);
			uVar3 = 0x3f800000;
			if (!bVar2) {
				uVar3 = 0;
			}
		}
		if (pcRam00000000063b8de0 == (code *)0x0) {
			pcRam00000000063b8de0 = (code *)func_0x02614fa0(&UNK_0112d306 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam00000000063b8de0)(uVar3,iVar1);
		return;
	}

	private void Awake()
	{
		SunsetCourt_CourtworkAvatar_o *pSVar1;
		MethodInfo *method_00;

		pSVar1 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<CourtworkAvatar>__);
		this.avatar = pSVar1;
		func_0x02614f88(&this.avatar,pSVar1);
		Courtwork_CourtworkPlayerSkin.Build(this,method_00);
		return;
	}

	private void Build()
	{
		undefined8 *puVar1;
		undefined1 auVar2 [16];
		undefined1 auVar3 [16];
		undefined4 uVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		undefined1 auVar7 [16];
		Courtwork_CourtworkPlayerSkin_c *pCVar8;
		UnityEngine_Debug_c *pUVar9;
		MethodInfo *pMVar10;
		float fVar11;
		float fVar12;
		bool bVar13;
		char cVar14;
		int iVar15;
		int i;
		System___Canon_o *pSVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Object_o *x;
		System_Math_c *pSVar19;
		System___Canon_array *pSVar20;
		UnityEngine_GameObject_o *pUVar21;
		UnityEngine_SkinnedMeshRenderer_array *smrs;
		System_String_o *pSVar22;
		UnityEngine_Material_o *pUVar23;
		UnityEngine_Material_o *pUVar24;
		System_Collections_Generic_List_T__o *pSVar25;
		System_String_o *s;
		System_Collections_Generic_List_SkinnedMeshRenderer__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		System_Collections_Generic_List_Material__o *__this_02;
		System_InvalidOperationException_o *__this_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *eye;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *pMVar26;
		MethodInfo *in_x4;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		uint uVar30;
		float *pfVar31;
		longlong *plVar32;
		Il2CppRuntimeInterfaceOffsetPair *pIVar33;
		ulonglong uVar34;
		long lVar35;
		ulong uVar36;
		System_Object_array *pSVar37;
		UnityEngine_SkinnedMeshRenderer_array *pUVar38;
		UnityEngine_Material_array *pUVar39;
		SunsetCourt_VRPlayerRig_o *pSVar40;
		long lVar41;
		Il2CppArrayBounds *pIVar42;
		long lVar43;
		SunsetCourt_CourtworkAvatar_o *pSVar44;
		UnityEngine_Transform_o *pUVar45;
		ulong uVar46;
		UnityEngine_Renderer_o *pUVar47;
		System_Collections_Generic_Dictionary_int__List_SkinnedMeshRenderer___o *pSVar48;
		Courtwork_CourtworkPlayerSkin_Link_array *pCVar49;
		System_Single_array *pSVar50;
		UnityEngine_Transform_o *__this_04;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar51;
		ulong uVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		undefined4 uVar59;
		undefined8 uVar60;
		float fVar63;
		undefined4 uVar64;
		undefined1 auVar65 [12];
		undefined1 auVar61 [16];
		undefined1 auVar62 [16];
		float fVar66;
		float fVar67;
		undefined4 uVar68;
		undefined4 uVar69;
		undefined4 uVar71;
		undefined4 uVar72;
		undefined1 auVar70 [16];
		undefined1 auVar73 [16];
		undefined4 uVar74;
		undefined4 uVar75;
		float fVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		Il2CppClass *pIVar80;
		float fVar81;
		float fVar82;
		UnityEngine_Vector3_o UVar83;
		UnityEngine_Vector3_o UVar84;
		UnityEngine_Vector3_o ownDir;
		UnityEngine_Vector3_o ownDir_00;
		UnityEngine_Vector3_o ownDir_01;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar85;
		UnityEngine_Vector3_o avatarDir;
		UnityEngine_Vector3_o avatarDir_00;
		UnityEngine_Vector3_o avatarDir_01;
		UnityEngine_Vector3_o avatarDir_02;
		int iStack_434;
		float fStack_400;
		float fStack_3fc;
		Il2CppClass *pIStack_3e8;
		float fStack_3e0;
		UnityEngine_Vector3_o UStack_3dc;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_3d0;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_3a8;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_380;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_358;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_330;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_308;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_2e0;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_2b0;
		UnityEngine_Transform_o *pUStack_288;
		undefined8 uStack_280;
		undefined8 uStack_278;
		undefined8 uStack_270;
		undefined8 uStack_268;
		UnityEngine_Transform_o *pUStack_260;
		undefined8 uStack_258;
		undefined8 uStack_250;
		undefined8 uStack_248;
		undefined8 uStack_240;
		UnityEngine_Transform_o *pUStack_238;
		undefined8 uStack_230;
		undefined8 uStack_228;
		undefined8 uStack_220;
		undefined8 uStack_218;
		UnityEngine_Transform_o *pUStack_210;
		undefined8 uStack_208;
		undefined8 uStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		UnityEngine_Quaternion_o UStack_1e8;
		float fStack_1d8;
		float fStack_1d4;
		float fStack_1d0;
		float fStack_1cc;
		float fStack_1c8;
		undefined4 uStack_1c4;
		UnityEngine_Material_o *pUStack_1c0;
		UnityEngine_Material_o *pUStack_1b8;
		UnityEngine_Material_o *pUStack_1b0;
		System_Collections_Generic_List_T__o *pSStack_1a8;
		int iStack_19c;
		UnityEngine_Material_o *pUStack_198;
		System_Collections_Generic_List_T__o *pSStack_190;
		int iStack_184;
		UnityEngine_Transform_o *pUStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		UnityEngine_Transform_o *pUStack_160;
		UnityEngine_Quaternion_o UStack_158;
		UnityEngine_Transform_o *pUStack_140;
		UnityEngine_Quaternion_o UStack_138;
		UnityEngine_Transform_o *pUStack_120;
		UnityEngine_Quaternion_o UStack_118;
		UnityEngine_Transform_o *pUStack_100;
		UnityEngine_Quaternion_o UStack_f8;
		UnityEngine_Object_o *pUStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		Courtwork_CourtworkPlayerSkin_o *pCStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		long lStack_a8;

		lVar41 = tpidr_el0;
		lStack_a8 = *(long *)(lVar41 + 0x28);
		uStack_d8 = 0;
		pUStack_e0 = 0x0;
		UStack_f8.z = 0.0;
		UStack_f8.w = 0.0;
		pUStack_100 = 0x0;
		UStack_f8.x = 0.0;
		UStack_f8.y = 0.0;
		UStack_118.z = 0.0;
		UStack_118.w = 0.0;
		pUStack_120 = 0x0;
		UStack_118.x = 0.0;
		UStack_118.y = 0.0;
		UStack_138.z = 0.0;
		UStack_138.w = 0.0;
		pUStack_140 = 0x0;
		UStack_138.x = 0.0;
		UStack_138.y = 0.0;
		UStack_158.z = 0.0;
		UStack_158.w = 0.0;
		pUStack_160 = 0x0;
		UStack_158.x = 0.0;
		UStack_158.y = 0.0;
		uStack_170 = 0;
		pUStack_180 = 0x0;
		uStack_178 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		iStack_184 = 0;
		pSStack_190 = 0x0;
		pUStack_198 = 0x0;
		iStack_19c = 0;
		pSStack_1a8 = 0x0;
		pUStack_1b0 = 0x0;
		pUStack_1b8 = 0x0;
		pUStack_1c0 = 0x0;
		uStack_d0 = 0;
		pCStack_c8 = this;
		func_0x02614f88(&pCStack_c8,this);
		pSVar44 = this.avatar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar13 = UnityEngine_Object.op_Equality(pSVar44,null);
		if (bVar13) goto LAB_029adea0;
		if (this.avatar == null) goto LAB_029afb28;
		bVar13 = SunsetCourt_CourtworkAvatar.get_SheetReady(this.avatar);
		if (bVar13) {
			if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar13 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset, 0x0);
			if ((bVar13) && (*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType == '\0')) {
				pSVar16 = UnityEngine_Resources.Load<__Canon>("MercerPlayer", Method_UnityEngine_Resources_Load<GameObject>__);
				pCVar8 = Courtwork_CourtworkPlayerSkin_TypeInfo;
				*(System___Canon_o **)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset = pSVar16;
				func_0x02614f88(&pCVar8.interfaceOffsets[8].offset,pSVar16);
				bVar13 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset, 0x0);
				pUVar9 = UnityEngine_Debug_TypeInfo;
				if (bVar13) {
					*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType = 1;
					if (*(int *)&pUVar9.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_Debug.LogWarning("[CourtworkPlayerSkin] Resources/MercerPlayer not found: the code-built avatar stays.");
				}
			}
			bVar13 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset, 0x0);
			if (bVar13) goto LAB_029adea0;
			if (this.avatar == null) {
		LAB_029afb28:
				lVar41 = *(long *)(lVar41 + 0x28);
		LAB_029afb18:
				goto LAB_029afb88;
			}
			this.model = this.avatar.model;
			func_0x02614f88(&this.model);
			pUVar17 =  UnityEngine_Object.Instantiate<__Canon>(*(System___Canon_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[8].offset, this.model, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (pUVar17 == null) goto LAB_029afb28;
			UnityEngine_Object.set_name(pUVar17,"SheetModel");
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar17);
			this.root = pUVar18;
			func_0x02614f88(&this.root,pUVar18);
			if (this.root == null) goto LAB_029afb28;
			UnityEngine_Transform.set_localPosition(this.root,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
			if (this.root == null) goto LAB_029afb28;
			UnityEngine_Transform.set_localRotation(this.root, *UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
			if (this.root == null) goto LAB_029afb28;
			auVar62 = ZEXT416(0) << 0x20;
			UnityEngine_Transform.set_localScale(this.root, *&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc);
			x =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar17,  Method_UnityEngine_GameObject_GetComponent<CourtworkPlayerModel>__);
			bVar13 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar13) {
				if (x == null) goto LAB_029afb28;
				pfVar31 = (float *)((long)&x[5].klass + 4);
				fVar63 = SUB84(x[5].monitor,0);
				fVar76 = (float)((ulong)x[5].monitor >> 0x20);
				if (1e-06 < *pfVar31 * *pfVar31 + fVar63 * fVar63 + fVar76 * fVar76) {
					uVar27 = *(undefined4 *)&x[4].m_CachedPtr;
					uVar28 = *(undefined4 *)((long)&x[4].m_CachedPtr + 4);
					(this.headCentreRest).z = *(float *)&x[5].klass;
					(this.headCentreRest).x = (float)uVar27;
					(this.headCentreRest).y = (float)uVar28;
					fVar63 = pfVar31[0];
					fVar76 = pfVar31[1];
					(this.headRadiiRest).z = *(float *)((long)&x[5].monitor + 4);
					(this.headRadiiRest).x = fVar63;
					(this.headRadiiRest).y = fVar76;
				}
				plVar32 = &x[5].m_CachedPtr;
				uVar60 = *(undefined8 *)((long)&x[5].m_CachedPtr + 4);
				fVar76 = (float)uVar60;
				fVar63 = (float)((ulong)uVar60 >> 0x20);
				fVar63 = fVar63 * fVar63;
				auVar62 = ZEXT416((uint)fVar63);
				if (1e-06 < *(float *)plVar32 * *(float *)plVar32 + fVar76 * fVar76 + fVar63) {
					uVar27 = *(undefined4 *)plVar32;
					uVar28 = *(undefined4 *)((long)plVar32 + 4);
					(this.eyePointRest).z = *(float *)&x[6].klass;
					(this.eyePointRest).x = (float)uVar27;
					(this.eyePointRest).y = (float)uVar28;
				}
				this.keepGear = *(bool *)((long)&x[6].klass + 4);
				uVar6 = *(undefined8 *)((long)&x[6].m_CachedPtr + 4);
				uVar60 = *(undefined8 *)((long)&x[6].monitor + 4);
				(this.skinBase).b = (float)(int)uVar6;
				(this.skinBase).a = (float)(int)((ulong)uVar6 >> 0x20);
				(this.skinBase).r = (float)(int)uVar60;
				(this.skinBase).g = (float)(int)((ulong)uVar60 >> 0x20);
				this.wearScale = *(float *)&x[6].monitor;
				uVar60 = *(undefined8 *)((long)&x[7].klass + 4);
				(this.wearOffset).z = *(float *)((long)&x[7].monitor + 4);
				(this.wearOffset).x = (float)(int)uVar60;
				(this.wearOffset).y = (float)(int)((ulong)uVar60 >> 0x20);
			}
			pUStack_e0 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar17,  Method_UnityEngine_GameObject_GetComponent<Animator>__);
			func_0x02614f88(&pUStack_e0,pUStack_e0);
			bVar13 = UnityEngine_Object.op_Equality(pUStack_e0,null);
			if (bVar13) {
		LAB_029afb30:
				func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
				__this_03 = func_0x02615454();
				pSVar22 = func_0x02614fe8(&"the prefab has no Humanoid animator");
				System_InvalidOperationException.ctor(__this_03,pSVar22);
				uVar60 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_Build__);
				if (*(long *)(lVar41 + 0x28) == lStack_a8) {
					FUN_02615078(__this_03,uVar60);
				}
				goto LAB_029afb88;
			}
			if (pUStack_e0 == null) goto LAB_029afb28;
			bVar13 = UnityEngine_Animator.get_isHuman(pUStack_e0);
			if (!bVar13) goto LAB_029afb30;
			pUVar45 = this.model;
			pUVar18 =  Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(bVar13,0xd,&pUStack_e0);
			if (pUVar18 == null) goto LAB_029afb28;
			UVar83 = UnityEngine_Transform.get_position(pUVar18);
			auVar65 = auVar62._4_12_;
			if (pUVar45 == null) goto LAB_029afb28;
			UVar83 = UnityEngine_Transform.InverseTransformPoint(pUVar45,UVar83);
			auVar62._0_4_ = UVar83.z;
			auVar62._4_12_ = auVar65;
			pSVar44 = this.avatar;
			if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UVar83.x,UVar83.y,auVar62);
			}
			iVar15 = SunsetCourt_CourtworkAvatar.SheetArm(true);
			if (pSVar44 == null) goto LAB_029afb28;
			UVar84 = SunsetCourt_CourtworkAvatar.SheetBindPos(pSVar44,iVar15);
			fVar63 = UVar84.y / UVar83.y;
			this.s0 = fVar63;
			if (this.root == null) goto LAB_029afb28;
			pIVar33 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			UVar83.z = fVar63 * *(float *)((long)&pIVar33[1].interfaceType + 4);
			UVar83.y = fVar63 * *(float *)&pIVar33[1].interfaceType;
			UVar83.x = fVar63 * *(float *)&pIVar33.field_0xc;
			UnityEngine_Transform.set_localScale(this.root,UVar83);
			if (this.model == null) {
		LAB_029afb10:
				lVar41 = *(long *)(lVar41 + 0x28);
				goto LAB_029afb18;
			}
			UVar85 = UnityEngine_Transform.get_rotation(this.model);
			UStack_1e8.w = UVar85.w;
			UStack_1e8.z = UVar85.z;
			UStack_1e8.y = UVar85.y;
			UStack_1e8.x = UVar85.x;
			UVar85 = UnityEngine_Quaternion.Internal_Inverse(&UStack_1e8);
			uStack_d8 = UVar85._0_8_;
			uStack_d0 = UVar85._8_8_;
			uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0();
			Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
			(this.hips).a.x = UStack_1e8.z;
			(this.hips).a.y = UStack_1e8.w;
			(this.hips).t = CONCAT44(UStack_1e8.y,UStack_1e8.x);
			(this.hips).rest.x = fStack_1d0;
			(this.hips).rest.y = fStack_1cc;
			(this.hips).a.z = fStack_1d8;
			(this.hips).a.w = fStack_1d4;
			*(ulong *)&(this.hips).rest.z = CONCAT44(uStack_1c4,fStack_1c8);
			uVar60 = func_0x02614f88(&this.hips,0);
			uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,7,&pUStack_e0);
			Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&pUStack_210,this,uVar60,&pUStack_e0);
			(this.spine).a.x = (float)(undefined4)uStack_208;
			(this.spine).a.y = (float)uStack_208._4_4_;
			(this.spine).t = pUStack_210;
			(this.spine).rest.x = (float)(undefined4)uStack_1f8;
			(this.spine).rest.y = (float)uStack_1f8._4_4_;
			(this.spine).a.z = (float)(undefined4)uStack_200;
			(this.spine).a.w = (float)uStack_200._4_4_;
			*(undefined8 *)&(this.spine).rest.z = uStack_1f0;
			uVar60 = func_0x02614f88(&this.spine,0);
			uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,8,&pUStack_e0);
			Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&pUStack_238,this,uVar60,&pUStack_e0);
			(this.chest).a.x = (float)(undefined4)uStack_230;
			(this.chest).a.y = (float)uStack_230._4_4_;
			(this.chest).t = pUStack_238;
			(this.chest).rest.x = (float)(undefined4)uStack_220;
			(this.chest).rest.y = (float)uStack_220._4_4_;
			(this.chest).a.z = (float)(undefined4)uStack_228;
			(this.chest).a.w = (float)uStack_228._4_4_;
			*(undefined8 *)&(this.chest).rest.z = uStack_218;
			uVar60 = func_0x02614f88(&this.chest,0);
			uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,9,&pUStack_e0);
			Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&pUStack_260,this,uVar60,&pUStack_e0);
			(this.neck).a.x = (float)(undefined4)uStack_258;
			(this.neck).a.y = (float)uStack_258._4_4_;
			(this.neck).t = pUStack_260;
			(this.neck).rest.x = (float)(undefined4)uStack_248;
			(this.neck).rest.y = (float)uStack_248._4_4_;
			(this.neck).a.z = (float)(undefined4)uStack_250;
			(this.neck).a.w = (float)uStack_250._4_4_;
			*(undefined8 *)&(this.neck).rest.z = uStack_240;
			uVar60 = func_0x02614f88(&this.neck,0);
			uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,10,&pUStack_e0);
			Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&pUStack_288,this,uVar60,&pUStack_e0);
			(this.head).a.x = (float)(undefined4)uStack_280;
			(this.head).a.y = (float)uStack_280._4_4_;
			(this.head).t = pUStack_288;
			(this.head).rest.x = (float)(undefined4)uStack_270;
			(this.head).rest.y = (float)uStack_270._4_4_;
			(this.head).a.z = (float)(undefined4)uStack_278;
			(this.head).a.w = (float)uStack_278._4_4_;
			*(undefined8 *)&(this.head).rest.z = uStack_268;
			func_0x02614f88(&this.head,0);
			uVar46 = 0;
			do {
				bVar13 = uVar46 == 0;
				uVar27 = 0xd;
				if (!bVar13) {
					uVar27 = 0xe;
				}
				uVar28 = 0xf;
				if (!bVar13) {
					uVar28 = 0x10;
				}
				uVar29 = 0x11;
				if (!bVar13) {
					uVar29 = 0x12;
				}
				iVar15 = SunsetCourt_CourtworkAvatar.SheetArm(bVar13);
				i = SunsetCourt_CourtworkAvatar.SheetLeg(bVar13);
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(i,uVar27,&pUStack_e0);
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar27 = uStack_1c4;
				fVar78 = fStack_1c8;
				fVar66 = fStack_1cc;
				fVar54 = fStack_1d0;
				UStack_f8.y = UStack_1e8.w;
				UStack_f8.x = UStack_1e8.z;
				pUStack_100 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				UStack_f8.w = fStack_1d4;
				UStack_f8.z = fStack_1d8;
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,uVar28,&pUStack_e0);
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar28 = uStack_1c4;
				fVar58 = fStack_1c8;
				fVar57 = fStack_1cc;
				fVar82 = fStack_1d0;
				UStack_118.y = UStack_1e8.w;
				UStack_118.x = UStack_1e8.z;
				pUStack_120 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				UStack_118.w = fStack_1d4;
				UStack_118.z = fStack_1d8;
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,uVar29,&pUStack_e0);
				Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar29 = uStack_1c4;
				fVar55 = fStack_1c8;
				fVar12 = fStack_1cc;
				fVar11 = fStack_1d0;
				fVar79 = fStack_1d4;
				fVar56 = fStack_1d8;
				fVar76 = UStack_1e8.w;
				fVar63 = UStack_1e8.z;
				if (this.avatar == null) goto LAB_029afb10;
				pUVar18 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				pCVar49 = this.arm;
				UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,iVar15 + 1);
				if (this.avatar == null) goto LAB_029afb10;
				fVar53 = fVar57 - fVar66;
				fVar81 = fVar82 - fVar54;
				fVar77 = fVar58 - fVar78;
				UVar84 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,iVar15);
				avatarDir.y = UVar83.y - UVar84.y;
				avatarDir.z = UVar83.z - UVar84.z;
				CStack_2e0.a.x = UStack_f8.x;
				CStack_2e0.a.y = UStack_f8.y;
				CStack_2e0.t = pUStack_100;
				avatarDir.x = UVar83.x - UVar84.x;
				CStack_2e0.a.z = UStack_f8.z;
				CStack_2e0.a.w = UStack_f8.w;
				CStack_2e0.rest.x = fVar54;
				CStack_2e0.rest.y = fVar66;
				CStack_2e0.rest.z = fVar78;
				CStack_2e0._36_4_ = uVar27;
				UVar84.y = fVar53;
				UVar84.x = fVar81;
				UVar84.z = fVar77;
				Courtwork_CourtworkPlayerSkin.<Build>g__Aim_138_2(&CStack_2b0,&CStack_2e0,UVar84,avatarDir,method_00);
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar34 = pCVar49.bounds[1].length, (int)uVar34 == 0)) goto LAB_029afaf8;
				lVar35 = uVar34 * uVar46;
				pCVar49[lVar35].a.x = CStack_2b0.a.x;
				pCVar49[lVar35].a.y = CStack_2b0.a.y;
				pCVar49[lVar35].t = CStack_2b0.t;
				pCVar49[lVar35].rest.x = CStack_2b0.rest.x;
				pCVar49[lVar35].rest.y = CStack_2b0.rest.y;
				pCVar49[lVar35].a.z = CStack_2b0.a.z;
				pCVar49[lVar35].a.w = CStack_2b0.a.w;
				*(undefined8 *)&pCVar49[lVar35].rest.z = CStack_2b0._32_8_;
				func_0x02614f88(pCVar49.m_Items + lVar35,0);
				if (this.avatar == null) goto LAB_029afb10;
				pCVar49 = this.arm;
				UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,iVar15 + 2);
				if (this.avatar == null) goto LAB_029afb10;
				fVar66 = fVar11 - fVar82;
				fVar54 = fVar12 - fVar57;
				fVar78 = fVar55 - fVar58;
				UVar84 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,iVar15 + 1);
				CStack_330.rest.x = fVar82;
				CStack_330.rest.y = fVar57;
				CStack_330.a.x = UStack_118.x;
				CStack_330.a.y = UStack_118.y;
				CStack_330.t = pUStack_120;
				avatarDir_00.x = UVar83.x - UVar84.x;
				avatarDir_00.y = UVar83.y - UVar84.y;
				avatarDir_00.z = UVar83.z - UVar84.z;
				CStack_330.a.z = UStack_118.z;
				CStack_330.a.w = UStack_118.w;
				CStack_330.rest.z = fVar58;
				CStack_330._36_4_ = uVar28;
				ownDir.y = fVar54;
				ownDir.x = fVar66;
				ownDir.z = fVar78;
				Courtwork_CourtworkPlayerSkin.<Build>g__Aim_138_2(&CStack_308,&CStack_330,ownDir,avatarDir_00,method_01);
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar36 = pCVar49.bounds[1].length, (uVar36 & 0xfffffffe) == 0)) goto LAB_029afaf8;
				lVar35 = uVar36 * uVar46;
				pCVar49[lVar35 + 1].a.x = CStack_308.a.x;
				pCVar49[lVar35 + 1].a.y = CStack_308.a.y;
				pCVar49[lVar35 + 1].t = CStack_308.t;
				pCVar49[lVar35 + 1].rest.x = CStack_308.rest.x;
				pCVar49[lVar35 + 1].rest.y = CStack_308.rest.y;
				pCVar49[lVar35 + 1].a.z = CStack_308.a.z;
				pCVar49[lVar35 + 1].a.w = CStack_308.a.w;
				*(undefined8 *)&pCVar49[lVar35 + 1].rest.z = CStack_308._32_8_;
				func_0x02614f88(pCVar49.m_Items + lVar35 + 1,0);
				UVar85 = SunsetCourt_CourtworkAvatar.SheetHandBind(uVar46 == 0);
				fVar67 = UVar85.w;
				fVar58 = UVar85.z;
				fVar57 = UVar85.y;
				fVar82 = UVar85.x;
				pCVar49 = this.arm;
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar34 = pCVar49.bounds[1].length, (uint)uVar34 < 3)) goto LAB_029afaf8;
				lVar35 = uVar34 * uVar46;
				pCVar49[lVar35 + 2].t = pUVar18;
				pCVar49[lVar35 + 2].rest.z = fVar55;
				*(undefined4 *)&pCVar49[lVar35 + 2].field_0x24 = uVar29;
				pCVar49[lVar35 + 2].rest.x = fVar11;
				pCVar49[lVar35 + 2].rest.y = fVar12;
				pCVar49[lVar35 + 2].a.x = (fVar56 * fVar57 + fVar63 * fVar67 + fVar79 * fVar82) - fVar76 * fVar58;
				pCVar49[lVar35 + 2].a.y = (fVar63 * fVar58 + fVar76 * fVar67 + fVar79 * fVar57) - fVar56 * fVar82;
				pCVar49[lVar35 + 2].a.z = (fVar76 * fVar82 + fVar56 * fVar67 + fVar79 * fVar58) - fVar63 * fVar57;
				pCVar49[lVar35 + 2].a.w = ((fVar79 * fVar67 - fVar63 * fVar82) - fVar76 * fVar57) - fVar56 * fVar58;
				func_0x02614f88(pCVar49.m_Items + lVar35 + 2,0);
				pSVar50 = this.armLen;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pSVar50 == null) goto LAB_029afb10;
				if (((uint)pSVar50.bounds.length <= uVar46) || (uVar34 = pSVar50.bounds[1].length, (int)uVar34 == 0)) goto LAB_029afaf8;
				pSVar50[uVar34 * uVar46] = SQRT(fVar81 * fVar81 + fVar53 * fVar53 + fVar77 * fVar77);
				pSVar50 = this.armLen;
				pSVar19 = System_Math_TypeInfo;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					pSVar19 = func_0x02615088();
				}
				if (pSVar50 == null) goto LAB_029afb10;
				if (((uint)pSVar50.bounds.length <= uVar46) || (uVar36 = pSVar50.bounds[1].length, (uVar36 & 0xfffffffe) == 0)) goto LAB_029afaf8;
				bVar13 = uVar46 != 0;
				pSVar50[uVar36 * uVar46 + 1] = SQRT(fVar66 * fVar66 + fVar54 * fVar54 + fVar78 * fVar78);
				uVar27 = 1;
				if (bVar13) {
					uVar27 = 2;
				}
				uVar28 = 3;
				if (bVar13) {
					uVar28 = 4;
				}
				uVar29 = 5;
				if (bVar13) {
					uVar29 = 6;
				}
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(pSVar19,uVar27,&pUStack_e0);
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar27 = uStack_1c4;
				fVar66 = fStack_1c8;
				fVar79 = fStack_1cc;
				fVar63 = fStack_1d0;
				UStack_138.y = UStack_1e8.w;
				UStack_138.x = UStack_1e8.z;
				pUStack_140 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				UStack_138.w = fStack_1d4;
				UStack_138.z = fStack_1d8;
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,uVar28,&pUStack_e0);
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar28 = uStack_1c4;
				fVar12 = fStack_1c8;
				fVar54 = fStack_1cc;
				fVar76 = fStack_1d0;
				UStack_158.y = UStack_1e8.w;
				UStack_158.x = UStack_1e8.z;
				pUStack_160 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				UStack_158.w = fStack_1d4;
				UStack_158.z = fStack_1d8;
				uVar60 = Courtwork_CourtworkPlayerSkin.<Build>g__B_138_0(uVar60,uVar29,&pUStack_e0);
				Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,uVar60,&pUStack_e0);
				uVar29 = uStack_1c4;
				fVar78 = fStack_1c8;
				fVar11 = fStack_1cc;
				fVar56 = fStack_1d0;
				uStack_178 = CONCAT44(UStack_1e8.w,UStack_1e8.z);
				pUStack_180 = CONCAT44(UStack_1e8.y,UStack_1e8.x);
				uStack_170 = CONCAT44(fStack_1d4,fStack_1d8);
				if (this.avatar == null) goto LAB_029afb10;
				pCVar49 = this.leg;
				UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,i + 1);
				if (this.avatar == null) goto LAB_029afb10;
				fVar55 = fVar54 - fVar79;
				fVar77 = fVar76 - fVar63;
				fVar53 = fVar12 - fVar66;
				UVar84 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,i);
				avatarDir_01.y = UVar83.y - UVar84.y;
				avatarDir_01.z = UVar83.z - UVar84.z;
				CStack_380.a.x = UStack_138.x;
				CStack_380.a.y = UStack_138.y;
				CStack_380.t = pUStack_140;
				avatarDir_01.x = UVar83.x - UVar84.x;
				CStack_380.a.z = UStack_138.z;
				CStack_380.a.w = UStack_138.w;
				CStack_380.rest.x = fVar63;
				CStack_380.rest.y = fVar79;
				CStack_380.rest.z = fVar66;
				CStack_380._36_4_ = uVar27;
				ownDir_00.y = fVar55;
				ownDir_00.x = fVar77;
				ownDir_00.z = fVar53;
				Courtwork_CourtworkPlayerSkin.<Build>g__Aim_138_2(&CStack_358,&CStack_380,ownDir_00,avatarDir_01,method_02);
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar34 = pCVar49.bounds[1].length, (int)uVar34 == 0)) goto LAB_029afaf8;
				lVar35 = uVar34 * uVar46;
				pCVar49[lVar35].a.x = CStack_358.a.x;
				pCVar49[lVar35].a.y = CStack_358.a.y;
				pCVar49[lVar35].t = CStack_358.t;
				pCVar49[lVar35].rest.x = CStack_358.rest.x;
				pCVar49[lVar35].rest.y = CStack_358.rest.y;
				pCVar49[lVar35].a.z = CStack_358.a.z;
				pCVar49[lVar35].a.w = CStack_358.a.w;
				*(undefined8 *)&pCVar49[lVar35].rest.z = CStack_358._32_8_;
				func_0x02614f88(pCVar49.m_Items + lVar35,0);
				if (this.avatar == null) goto LAB_029afb10;
				pCVar49 = this.leg;
				UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,i + 2);
				if (this.avatar == null) goto LAB_029afb10;
				fVar63 = fVar11 - fVar54;
				fVar66 = fVar56 - fVar76;
				fVar79 = fVar78 - fVar12;
				UVar84 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,i + 1);
				CStack_3d0.rest.y = fVar54;
				avatarDir_02.y = UVar83.y - UVar84.y;
				avatarDir_02.z = UVar83.z - UVar84.z;
				CStack_3d0.a.x = UStack_158.x;
				CStack_3d0.a.y = UStack_158.y;
				CStack_3d0.t = pUStack_160;
				avatarDir_02.x = UVar83.x - UVar84.x;
				CStack_3d0.rest.x = fVar76;
				CStack_3d0.a.z = UStack_158.z;
				CStack_3d0.a.w = UStack_158.w;
				CStack_3d0.rest.z = fVar12;
				CStack_3d0._36_4_ = uVar28;
				ownDir_01.y = fVar63;
				ownDir_01.x = fVar66;
				ownDir_01.z = fVar79;
				Courtwork_CourtworkPlayerSkin.<Build>g__Aim_138_2(&CStack_3a8,&CStack_3d0,ownDir_01,avatarDir_02,method_03);
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar36 = pCVar49.bounds[1].length, (uVar36 & 0xfffffffe) == 0)) goto LAB_029afaf8;
				lVar35 = uVar36 * uVar46;
				pCVar49[lVar35 + 1].a.x = CStack_3a8.a.x;
				pCVar49[lVar35 + 1].a.y = CStack_3a8.a.y;
				pCVar49[lVar35 + 1].t = CStack_3a8.t;
				pCVar49[lVar35 + 1].rest.x = CStack_3a8.rest.x;
				pCVar49[lVar35 + 1].rest.y = CStack_3a8.rest.y;
				pCVar49[lVar35 + 1].a.z = CStack_3a8.a.z;
				pCVar49[lVar35 + 1].a.w = CStack_3a8.a.w;
				*(undefined8 *)&pCVar49[lVar35 + 1].rest.z = CStack_3a8._32_8_;
				func_0x02614f88(pCVar49.m_Items + lVar35 + 1,0);
				pCVar49 = this.leg;
				if (pCVar49 == null) goto LAB_029afb10;
				if (((uint)pCVar49.bounds.length <= uVar46) || (uVar34 = pCVar49.bounds[1].length, (uint)uVar34 < 3)) goto LAB_029afaf8;
				lVar35 = uVar34 * uVar46;
				pCVar49[lVar35 + 2].a.x = (float)(undefined4)uStack_178;
				pCVar49[lVar35 + 2].a.y = (float)uStack_178._4_4_;
				pCVar49[lVar35 + 2].t = pUStack_180;
				pCVar49[lVar35 + 2].a.z = (float)(undefined4)uStack_170;
				pCVar49[lVar35 + 2].a.w = (float)uStack_170._4_4_;
				pCVar49[lVar35 + 2].rest.x = fVar56;
				pCVar49[lVar35 + 2].rest.y = fVar11;
				*(undefined4 *)&pCVar49[lVar35 + 2].field_0x24 = uVar29;
				pCVar49[lVar35 + 2].rest.z = fVar78;
				func_0x02614f88(pCVar49.m_Items + lVar35 + 2,0);
				pSVar50 = this.legLen;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pSVar50 == null) goto LAB_029afb10;
				if (((uint)pSVar50.bounds.length <= uVar46) || (uVar34 = pSVar50.bounds[1].length, (int)uVar34 == 0)) goto LAB_029afaf8;
				pSVar50[uVar34 * uVar46] = SQRT(fVar77 * fVar77 + fVar55 * fVar55 + fVar53 * fVar53);
				pSVar50 = this.legLen;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pSVar50 == null) goto LAB_029afb10;
				if (((uint)pSVar50.bounds.length <= uVar46) || (uVar36 = pSVar50.bounds[1].length, (uVar36 & 0xfffffffe) == 0)) goto LAB_029afaf8;
				pSVar50[uVar36 * uVar46 + 1] = SQRT(fVar66 * fVar66 + fVar63 * fVar63 + fVar79 * fVar79);
				if (uVar46 == 0) {
					if (this.avatar == null) goto LAB_029afb10;
					UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,i + 2);
					iStack_434 = 0x18;
					this.footDrop = fVar11 - UVar83.y;
				}
				else {
					iStack_434 = 0x27;
				}
				uVar36 = 0;
				do {
					uVar52 = 0;
					lVar35 = 0x20;
					iVar15 = 0;
					if (uVar36 != 4) {
						iVar15 = (int)uVar36 * 3 + 3;
					}
					do {
						if (pUStack_e0 == null) goto LAB_029afb10;
						pUVar45 = UnityEngine_Animator.GetBoneTransform(pUStack_e0, iVar15 + iStack_434 + (int)uVar52);
						bVar13 = UnityEngine_Object.op_Equality(pUVar45,null);
						if (bVar13) {
							pCVar49 = this.finger;
							if (pCVar49 == null) goto LAB_029afb10;
							pIVar42 = pCVar49.bounds;
							if ((((uint)pIVar42.length <= uVar46) || ((pIVar42[1].length & 0xffffffff) <= uVar36)) || ((pIVar42[2].length & 0xffffffff) <= uVar52)) goto LAB_029afaf8;
							puVar1 = (undefined8 *) ((long)pCVar49.m_Items + lVar35 + pIVar42[2].length * (uVar36 + uVar46 * pIVar42[1].length) * 0x28 + -0x20);
							puVar1[4] = 0;
							puVar1[1] = 0;
							*puVar1 = 0;
							puVar1[3] = 0;
							puVar1[2] = 0;
						}
						else {
							Courtwork_CourtworkPlayerSkin.<Build>g__Rest_138_1(&UStack_1e8,this,pUVar45,&pUStack_e0);
							uStack_b8 = CONCAT44(uStack_1c4,fStack_1c8);
							uStack_c0 = CONCAT44(fStack_1cc,fStack_1d0);
							pCVar49 = this.finger;
							if (pCVar49 == null) goto LAB_029afb10;
							pIVar42 = pCVar49.bounds;
							if ((((uint)pIVar42.length <= uVar46) || ((pIVar42[1].length & 0xffffffff) <= uVar36)) || ((pIVar42[2].length & 0xffffffff) <= uVar52)) goto LAB_029afaf8;
							auVar70._4_4_ = UStack_1e8.w;
							auVar70._0_4_ = UStack_1e8.z;
							auVar70._8_4_ = fStack_1d8;
							auVar61._4_4_ = fStack_1d4;
							auVar61._0_4_ = fStack_1d4;
							auVar61._8_4_ = fStack_1d4;
							auVar61._12_4_ = fStack_1d4;
							auVar70._12_4_ = fStack_1d4;
							auVar62 = NEON_ext(auVar61,auVar70,4,1);
							lVar43 = uVar52 + pIVar42[2].length * (uVar36 + uVar46 * pIVar42[1].length);
							fVar79 = fVar82 * UStack_1e8.w;
							fVar54 = fVar57 * UStack_1e8.w;
							fVar63 = fVar58 * UStack_1e8.w;
							fVar76 = fVar82 * fStack_1d8;
							fVar56 = fVar58 * fStack_1d8;
							auVar73._4_4_ = fVar79;
							auVar73._0_4_ = fVar58 * UStack_1e8.z;
							auVar73._8_4_ = fVar57 * fStack_1d8;
							auVar73._12_4_ = fVar54;
							auVar7._4_4_ = fVar79;
							auVar7._0_4_ = fVar58 * UStack_1e8.z;
							auVar7._8_4_ = fVar57 * fStack_1d8;
							auVar7._12_4_ = fVar54;
							auVar73 = NEON_ext(auVar73,auVar7,4,1);
							auVar2._4_4_ = fVar63;
							auVar2._0_4_ = fVar57 * UStack_1e8.z;
							auVar2._8_4_ = fVar76;
							auVar2._12_4_ = fVar56;
							auVar3._4_4_ = fVar63;
							auVar3._0_4_ = fVar57 * UStack_1e8.z;
							auVar3._8_4_ = fVar76;
							auVar3._12_4_ = fVar56;
							auVar70 = NEON_ext(auVar2,auVar3,0xc,1);
							pCVar49[lVar43].t = CONCAT44(UStack_1e8.y,UStack_1e8.x);
							*(undefined8 *)&pCVar49[lVar43].rest.z = uStack_b8;
							pCVar49[lVar43].rest.x = fStack_1d0;
							pCVar49[lVar43].rest.y = fStack_1cc;
							pCVar49[lVar43].a.z = (fStack_1d8 * fVar67 + fVar58 * auVar62._8_4_ + fVar79) - auVar70._4_4_;
							pCVar49[lVar43].a.w = ((fStack_1d4 * fVar67 - fVar82 * auVar62._12_4_) - fVar54) - fVar56;
							pCVar49[lVar43].a.x = (UStack_1e8.z * fVar67 + fVar82 * auVar62._0_4_ + auVar73._4_4_) - fVar63;
							pCVar49[lVar43].a.y = (UStack_1e8.w * fVar67 + fVar57 * auVar62._4_4_ + auVar73._12_4_) - fVar76;
							func_0x02614f88(pCVar49.m_Items + lVar43,0);
						}
						uVar52 = uVar52 + 1;
						lVar35 = lVar35 + 0x28;
					} while (uVar52 != 3);
					uVar36 = uVar36 + 1;
				} while (uVar36 != 5);
				cVar14 = Courtwork_CourtworkPlayerSkin.FingerHinges(this,(int)uVar46,uVar46 == 0,pUVar18,in_x4);
				if ((uVar46 != 0) && ((bool)cVar14)) {
					cVar14 = this.fingerHinges;
				}
				uVar46 = uVar46 + 1;
				this.fingerHinges = cVar14 != '\0';
			} while (uVar46 != 2);
			if (pUStack_e0 == null) goto LAB_029afb10;
			UnityEngine_Behaviour.set_enabled(pUStack_e0,false);
			if (this.avatar == null) goto LAB_029afb10;
			fVar76 = (this.hips).rest.x;
			uVar4 = (this.hips).rest.y;
			uVar5 = (this.hips).rest.z;
			UVar83 = SunsetCourt_CourtworkAvatar.SheetBindPos(this.avatar,1);
			uVar68 = (this.neck).rest.x;
			uVar71 = (this.neck).rest.y;
			uVar59 = (this.head).rest.x;
			uVar64 = (this.head).rest.y;
			fVar63 = (this.head).rest.z;
			(this.hipsOff).x = fVar76 - UVar83.x;
			(this.neckToHead).z = fVar63 - (this.neck).rest.z;
			(this.neckToHead).x = (float)uVar59 - (float)uVar68;
			(this.neckToHead).y = (float)uVar64 - (float)uVar71;
			(this.hipsOff).y = (float)uVar4 - UVar83.y;
			(this.hipsOff).z = (float)uVar5 - UVar83.z;
			if ((pUStack_e0 == null) || (pUVar18 = UnityEngine_Animator.GetBoneTransform(pUStack_e0,0x15), pUStack_e0 == null)) goto LAB_029afb10;
			pUVar45 = UnityEngine_Animator.GetBoneTransform(pUStack_e0,0x16);
			bVar13 = UnityEngine_Object.op_Inequality(pUVar18,null);
			if ((bVar13) && (bVar13 = UnityEngine_Object.op_Inequality(pUVar45,null), bVar13)) {
				if (pUVar18 != null) {
					__this_04 = this.model;
					UVar83 = UnityEngine_Transform.get_position(pUVar18);
					if (pUVar45 != null) {
						UVar84 = UnityEngine_Transform.get_position(pUVar45);
						if (__this_04 != null) {
							position.z = (UVar83.z + UVar84.z) * 0.5;
							position.y = (UVar83.y + UVar84.y) * 0.5;
							position.x = (UVar83.x + UVar84.x) * 0.5;
							UVar83 = UnityEngine_Transform.InverseTransformPoint(__this_04,position);
							fVar76 = UVar83.z;
							fVar56 = UVar83.y;
							fVar63 = UVar83.x;
							goto LAB_029af058;
						}
					}
				}
				goto LAB_029afb10;
			}
			fVar76 = this.s0;
			fVar63 = (this.eyePointRest).x * fVar76;
			fVar56 = (this.eyePointRest).y * fVar76;
			fVar76 = (this.eyePointRest).z * fVar76;
		LAB_029af058:
			UVar83 = SunsetCourt_CourtworkAvatar.get_SheetEyeFromHead();
			uVar69 = (this.head).rest.x;
			uVar72 = (this.head).rest.y;
			fVar54 = this.s0;
			uVar74 = (this.headCentreRest).x;
			uVar75 = (this.headCentreRest).y;
			fVar79 = (this.head).rest.z;
			fVar82 = (this.headCentreRest).z;
			(this.headCentreOff).x = (float)uVar74 * fVar54 - (float)uVar69;
			(this.headCentreOff).y = (float)uVar75 * fVar54 - (float)uVar72;
			pSVar44 = this.avatar;
			(this.headOff).z = UVar83.z - (fVar76 - fVar79);
			(this.headOff).x = UVar83.x - (fVar63 - (float)uVar69);
			(this.headCentreOff).z = fVar82 * fVar54 - fVar79;
			(this.headOff).y = UVar83.y - (fVar56 - (float)uVar72);
			if (pSVar44 == null) goto LAB_029afb10;
			iVar15 = pSVar44.bodyLayer;
			pSVar20 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar17,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
			if (pSVar20 == null) goto LAB_029afb10;
			uVar30 = (uint)pSVar20.Length;
			if (0 < (int)uVar30) {
				lVar35 = 0;
				do {
					if (uVar30 <= (uint)lVar35) goto LAB_029afaf8;
					if ((pSVar20[lVar35] == null) || (pUVar21 = UnityEngine_Component.get_gameObject(pSVar20[lVar35]), pUVar21 == null)) goto LAB_029afb10;
					UnityEngine_GameObject.set_layer(pUVar21,iVar15);
					uVar30 = (uint)pSVar20.Length;
					lVar35 = lVar35 + 1;
				} while ((int)lVar35 < (int)uVar30);
			}
			pMVar26 = Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__;
			smrs =  UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar17,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
			if (smrs == null) goto LAB_029afb10;
			uVar30 = (uint)smrs.Length;
			if (0 < (int)uVar30) {
				lVar35 = 0;
				do {
					if (uVar30 <= (uint)lVar35) goto LAB_029afaf8;
					pUVar47 = smrs[lVar35];
					if (pUVar47 == null) goto LAB_029afb10;
					UnityEngine_Renderer.set_shadowCastingMode(pUVar47,0);
					UnityEngine_Renderer.set_receiveShadows(pUVar47,false);
					UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(pUVar47,false);
					UnityEngine_SkinnedMeshRenderer.set_rootBone(pUVar47,(this.hips).t);
					pUVar18 = (this.hips).t;
					if (pUVar18 == null) goto LAB_029afb10;
					pIVar33 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					pIVar80 = pIVar33.interfaceType;
					fVar76 = (float)pIVar33.offset;
					uVar60 = *(undefined8 *)&pIVar33.field_0xc;
					fVar63 = *(float *)((long)&pIVar33[1].interfaceType + 4);
					UVar83 = UnityEngine_Transform.get_lossyScale(pUVar18);
					if (this.model == null) goto LAB_029afb10;
					UVar84 = UnityEngine_Transform.get_lossyScale(this.model);
					fVar56 = UVar84.x;
					if (UVar84.x <= 0.0001) {
						fVar56 = 0.0001;
					}
					pMVar26 = 0x0;
					fVar56 = UVar83.x / fVar56;
					if (fVar56 <= 0.0001) {
						fVar56 = 0.0001;
					}
					fVar56 = 3.0 / fVar56;
					UStack_3dc.z = fVar63 * fVar56 * 0.5;
					UStack_3dc.y = (float)((ulong)uVar60 >> 0x20) * fVar56 * 0.5;
					UStack_3dc.x = (float)uVar60 * fVar56 * 0.5;
					pIStack_3e8 = pIVar80;
					fStack_3e0 = fVar76;
					UnityEngine_Renderer.set_localBounds(pUVar47,&pIStack_3e8);
					uVar30 = (uint)smrs.Length;
					lVar35 = lVar35 + 1;
				} while ((int)lVar35 < (int)uVar30);
			}
			if (0 < (int)uVar30) {
				lVar35 = 0;
				do {
					if (uVar30 <= (uint)lVar35) goto LAB_029afaf8;
					pUVar17 = smrs[lVar35];
					if ((pUVar17 == null) || (pSVar22 = UnityEngine_Object.get_name(pUVar17), pSVar22 == null)) goto LAB_029afb10;
					pMVar26 = 0x0;
					bVar13 = System_String.StartsWith(pSVar22,"CP_Hair_");
					if (bVar13) {
						pSVar22 = UnityEngine_Object.get_name(pUVar17);
						if (pSVar22 == null) goto LAB_029afb10;
						if (9 < pSVar22._stringLength) {
							pSVar22 = UnityEngine_Object.get_name(pUVar17);
							if (pSVar22 == null) goto LAB_029afb10;
							pSVar22 = System_String.Substring(pSVar22,8,2);
							pMVar26 = 0x0;
							bVar13 = System_Int32.TryParse(pSVar22,&iStack_184);
							if (bVar13) {
								pUVar23 = UnityEngine_Renderer.get_sharedMaterial(pUVar17);
								bVar13 = UnityEngine_Object.op_Inequality(pUVar23,null);
								if (bVar13) {
									if (this.hairMats == null) goto LAB_029afb10;
									bVar13 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.hairMats,pUVar23, (System___Canon_o **)&pUStack_198,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
									if (!bVar13) {
										pSVar51 = this.hairMats;
										pUVar24 = func_0x02615454(UnityEngine_Material_TypeInfo);
										UnityEngine_Material.ctor(pUVar24,pUVar23);
										if (pUVar23 == null) goto LAB_029afb10;
										pSVar22 = UnityEngine_Object.get_name(pUVar23);
										pSVar22 = System_String.Concat(pSVar22," (avatar)");
										if ((pUVar24 == null) || (UnityEngine_Object.set_name(pUVar24,pSVar22), pUStack_198 = pUVar24, pSVar51 == null)) goto LAB_029afb10;
										System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar51, pUVar23,pUVar24,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
									}
									UnityEngine_Renderer.set_sharedMaterial(pUVar17,pUStack_198);
								}
								if (this.hairs == null) goto LAB_029afb10;
								bVar13 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue( this.hairs,iStack_184,(System___Canon_o **)&pSStack_190,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
								iVar15 = iStack_184;
								if (!bVar13) {
									pSVar48 = this.hairs;
									pSVar25 =  func_0x02615454(System_Collections_Generic_List<SkinnedMeshRenderer>_TypeInfo);
									System_Collections_Generic_List<__Canon>.ctor(pSVar25, Method_System_Collections_Generic_List<SkinnedMeshRenderer>__ctor__);
									pSStack_190 = pSVar25;
									if (pSVar48 == null) goto LAB_029afb10;
									System_Collections_Generic_Dictionary<int,___Canon>.set_Item(pSVar48,iVar15, pSVar25,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_set_Item__);
								}
								pMVar26 = Method_System_Collections_Generic_List<SkinnedMeshRenderer>_Add__;
								if (pSStack_190 == null) goto LAB_029afb10;
								pSVar37 = pSStack_190._items;
								pSStack_190._version = pSStack_190._version + 1;
								if (pSVar37 == null) goto LAB_029afb10;
								uVar30 = pSStack_190._size;
								if (uVar30 < (uint)pSVar37.Length) {
									pSStack_190._size = uVar30 + 1;
									if ((uint)pSVar37.Length <= uVar30) goto LAB_029afaf8;
									pSVar37[(int)uVar30] = pUVar17;
									func_0x02614f88(pSVar37.m_Items + (int)uVar30,pUVar17);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSStack_190,pUVar17, *(MethodInfo_35D41F4 **)(*(long *)(pMVar26 + 0x38) + 0x58));
								}
								pUVar21 = UnityEngine_Component.get_gameObject(pUVar17);
								if (pUVar21 == null) goto LAB_029afb10;
								pMVar26 = 0x0;
								UnityEngine_GameObject.SetActive(pUVar21,false);
							}
						}
					}
					uVar30 = (uint)smrs.Length;
					lVar35 = lVar35 + 1;
				} while ((int)lVar35 < (int)uVar30);
				if (0 < (int)uVar30) {
					lVar35 = 0;
					do {
						if (uVar30 <= (uint)lVar35) goto LAB_029afaf8;
						pUVar17 = smrs[lVar35];
						if ((pUVar17 == null) || (pSVar22 = UnityEngine_Object.get_name(pUVar17), pSVar22 == null)) goto LAB_029afb10;
						bVar13 = System_String.StartsWith(pSVar22,"CP_Shirt_");
						if ((bVar13) && (10 < pSVar22._stringLength)) {
							s = System_String.Substring(pSVar22,9,2);
							bVar13 = System_Int32.TryParse(s,&iStack_19c);
							if (!bVar13) goto LAB_029af6f0;
							pUVar23 = UnityEngine_Renderer.get_sharedMaterial(pUVar17);
							bVar13 = UnityEngine_Object.op_Inequality(pUVar23,null);
							if (bVar13) {
								if (this.clothMats == null) goto LAB_029afb10;
								bVar13 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.clothMats,pUVar23, (System___Canon_o **)&pUStack_1b0,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
								if (!bVar13) {
									pSVar51 = this.clothMats;
									pUVar24 = func_0x02615454(UnityEngine_Material_TypeInfo);
									UnityEngine_Material.ctor(pUVar24,pUVar23);
									if (pUVar23 == null) goto LAB_029afb10;
									pSVar22 = UnityEngine_Object.get_name(pUVar23);
									pSVar22 = System_String.Concat(pSVar22," (avatar)");
									if ((pUVar24 == null) || (UnityEngine_Object.set_name(pUVar24,pSVar22), pUStack_1b0 = pUVar24, pSVar51 == null)) goto LAB_029afb10;
									System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar51, pUVar23,pUVar24,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
								}
								UnityEngine_Renderer.set_sharedMaterial(pUVar17,pUStack_1b0);
							}
							if (this.shirts == null) goto LAB_029afb10;
							bVar13 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue( this.shirts,iStack_19c,(System___Canon_o **)&pSStack_1a8,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
							iVar15 = iStack_19c;
							if (!bVar13) {
								pSVar48 = this.shirts;
								pSVar25 =  func_0x02615454(System_Collections_Generic_List<SkinnedMeshRenderer>_TypeInfo);
								System_Collections_Generic_List<__Canon>.ctor(pSVar25, Method_System_Collections_Generic_List<SkinnedMeshRenderer>__ctor__);
								pSStack_1a8 = pSVar25;
								if (pSVar48 == null) goto LAB_029afb10;
								System_Collections_Generic_Dictionary<int,___Canon>.set_Item(pSVar48,iVar15, pSVar25,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_set_Item__);
							}
							pMVar26 = Method_System_Collections_Generic_List<SkinnedMeshRenderer>_Add__;
							if (pSStack_1a8 == null) goto LAB_029afb10;
							pSVar37 = pSStack_1a8._items;
							pSStack_1a8._version = pSStack_1a8._version + 1;
							if (pSVar37 == null) goto LAB_029afb10;
							uVar30 = pSStack_1a8._size;
							if (uVar30 < (uint)pSVar37.Length) {
								pSStack_1a8._size = uVar30 + 1;
								if ((uint)pSVar37.Length <= uVar30) goto LAB_029afaf8;
								pSVar37[(int)uVar30] = pUVar17;
								func_0x02614f88(pSVar37.m_Items + (int)uVar30,pUVar17);
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(pSStack_1a8,pUVar17, *(MethodInfo_35D41F4 **)(*(long *)(pMVar26 + 0x38) + 0x58));
							}
							pUVar21 = UnityEngine_Component.get_gameObject(pUVar17);
							if (pUVar21 == null) goto LAB_029afb10;
							pMVar26 = 0x0;
							UnityEngine_GameObject.SetActive(pUVar21,false);
						}
						else {
		LAB_029af6f0:
							pMVar26 = 0x0;
							bVar13 = System_String.StartsWith(pSVar22,"CP_Body");
							if (bVar13) {
								pUVar23 = UnityEngine_Renderer.get_sharedMaterial(pUVar17);
								pMVar26 = 0x0;
								bVar13 = UnityEngine_Object.op_Inequality(pUVar23,null);
								if (bVar13) {
									if (this.clothMats == null) goto LAB_029afb10;
									bVar13 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.clothMats,pUVar23, (System___Canon_o **)&pUStack_1b8,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
									if (!bVar13) {
										pSVar51 = this.clothMats;
										pUVar24 = func_0x02615454(UnityEngine_Material_TypeInfo);
										UnityEngine_Material.ctor(pUVar24,pUVar23);
										if (pUVar23 == null) goto LAB_029afb10;
										pSVar22 = UnityEngine_Object.get_name(pUVar23);
										pSVar22 = System_String.Concat(pSVar22," (avatar)");
										if ((pUVar24 == null) || (UnityEngine_Object.set_name(pUVar24,pSVar22), pUStack_1b8 = pUVar24, pSVar51 == null)) goto LAB_029afb10;
										System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pSVar51, pUVar23,pUVar24,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
									}
									pMVar26 = 0x0;
									UnityEngine_Renderer.set_sharedMaterial(pUVar17,pUStack_1b8);
								}
								pMVar10 = Method_System_Collections_Generic_List<SkinnedMeshRenderer>_Add__;
								__this_00 = this.bodies;
								if (__this_00 == null) goto LAB_029afb10;
								pUVar38 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar38 == null) goto LAB_029afb10;
								uVar30 = __this_00._size;
								if (uVar30 < (uint)pUVar38.Length) {
									__this_00._size = uVar30 + 1;
									if ((uint)pUVar38.Length <= uVar30) goto LAB_029afaf8;
									pUVar38[(int)uVar30] = pUVar17;
									func_0x02614f88(pUVar38.m_Items + (int)uVar30,pUVar17);
								}
								else {
									pMVar26 = *(MethodInfo **)(*(long *)(pMVar10 + 0x38) + 0x58);
									System_Collections_Generic_List<__Canon>.AddWithResize(__this_00, pUVar17,pMVar26);
								}
							}
						}
						uVar30 = (uint)smrs.Length;
						lVar35 = lVar35 + 1;
					} while ((int)lVar35 < (int)uVar30);
				}
			}
			if (0.0 < (this.skinBase).a) {
				__this_01 =  func_0x02615454(System_Collections_Generic_Dictionary<Material,_Material>_TypeInfo);
				System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Material,_Material>__ctor__);
				uVar30 = (uint)smrs.Length;
				if (0 < (int)uVar30) {
					lVar35 = 0;
					do {
						if (uVar30 <= (uint)lVar35) goto LAB_029afaf8;
						pUVar47 = smrs[lVar35];
						if (pUVar47 == null) goto LAB_029afb10;
						pUVar23 = UnityEngine_Renderer.get_sharedMaterial(pUVar47);
						pMVar26 = 0x0;
						bVar13 = UnityEngine_Object.op_Equality(pUVar23,null);
						if (!bVar13) {
							if (pUVar23 == null) goto LAB_029afb10;
							pMVar26 = 0x0;
							bVar13 = UnityEngine_Material.HasProperty(pUVar23,Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets [0xc].offset);
							if (bVar13) {
								if (__this_01 == null) goto LAB_029afb10;
								bVar13 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(__this_01,pUVar23, (System___Canon_o **)&pUStack_1c0,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
								if (!bVar13) {
									pUVar24 = func_0x02615454(UnityEngine_Material_TypeInfo);
									UnityEngine_Material.ctor(pUVar24,pUVar23);
									pSVar22 = UnityEngine_Object.get_name(pUVar23);
									pSVar22 = System_String.Concat(pSVar22," (avatar)");
									if (pUVar24 == null) goto LAB_029afb10;
									UnityEngine_Object.set_name(pUVar24,pSVar22);
									pUStack_1c0 = pUVar24;
									System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_01,pUVar23,pUVar24,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
									pMVar26 = Method_System_Collections_Generic_List<Material>_Add__;
									__this_02 = this.ownMats;
									if (__this_02 == null) goto LAB_029afb10;
									pUVar39 = __this_02._items;
									__this_02._version = __this_02._version + 1;
									if (pUVar39 == null) goto LAB_029afb10;
									uVar30 = __this_02._size;
									if (uVar30 < (uint)pUVar39.Length) {
										__this_02._size = uVar30 + 1;
										if ((uint)pUVar39.Length <= uVar30) goto LAB_029afaf8;
										pUVar39[(int)uVar30] = pUStack_1c0;
										func_0x02614f88();
									}
									else {
										System_Collections_Generic_List<__Canon>.AddWithResize(__this_02, pUStack_1c0, *(MethodInfo_35D41F4 **)(*(long *)(pMVar26 + 0x38) + 0x58));
									}
								}
								pMVar26 = 0x0;
								UnityEngine_Renderer.set_sharedMaterial(pUVar47,pUStack_1c0);
							}
						}
						uVar30 = (uint)smrs.Length;
						lVar35 = lVar35 + 1;
					} while ((int)lVar35 < (int)uVar30);
				}
			}
			Courtwork_CourtworkPlayerSkin.InitWear(this,smrs,pMVar26);
			pSVar44 = this.avatar;
			if (pSVar44 == null) goto LAB_029afb10;
			pMVar26 = extraout_x1;
			if (pSVar44.remote == false) {
				pMVar26 = 0x0;
				bVar13 = UnityEngine_Object.op_Inequality(pSVar44.rig,null);
				eye = 0x0;
				if (bVar13) {
					if ((this.avatar == null) || (pSVar40 = this.avatar.rig, pSVar40 == null)) goto LAB_029afb28;
					pMVar26 = 0x0;
					bVar13 = UnityEngine_Object.op_Inequality(pSVar40.head,null);
					eye = 0x0;
					if (bVar13) {
						if (((this.avatar == null) || (pSVar40 = this.avatar.rig, pSVar40 == null)) || (pUVar18 = pSVar40.head, pUVar18 == null)) goto LAB_029afb28;
						eye =  UnityEngine_Component.GetComponent<__Canon>(pUVar18, Method_UnityEngine_Component_GetComponent<Camera>__);
					}
				}
				Courtwork_CourtworkPlayerSkin.SetSelfView(this,eye,pMVar26);
				pMVar26 = extraout_x1_00;
			}
			Courtwork_CourtworkPlayerSkin.ApplyHair(this,pMVar26);
			Courtwork_CourtworkPlayerSkin.ApplyShirt(this,method_04);
			Courtwork_CourtworkPlayerSkin.ApplySkin(this,method_05);
			Courtwork_CourtworkPlayerSkin.HideAvatar(this,method_06);
		}
		else {
		LAB_029adea0:
			this.failed = true;
		}
		if (*(long *)(lVar41 + 0x28) == lStack_a8) {
			return;
		}
		LAB_029afb88:
		FUN_05c33a60();
		LAB_029afaf8:
		goto LAB_029afb88;
	}

	private void ApplySkin()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		Courtwork_CourtworkPlayerSkin_c *method_00;
		System___Canon_array *pSVar4;
		UnityEngine_Material_o *__this_00;
		uint uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Color_o tone;
		UnityEngine_Color_o UVar10;
		UnityEngine_Color_o value;
		SunsetCourt_AvatarStyle_o SStack_150;

		if (0.0 < (this.skinBase).a) {
			if (this.avatar == null) {
		LAB_029b23d4:
				ThrowNullReferenceException();
			}
			func_0x05c33a00(&SStack_150,&this.avatar.style,0xc0);
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			tone = SunsetCourt_AvatarStyle.get_SkinColor(&SStack_150);
			fVar7 = tone.g - (this.skinCol).g;
			fVar6 = tone.r - (this.skinCol).r;
			fVar8 = tone.b - (this.skinCol).b;
			fVar9 = tone.a - (this.skinCol).a;
			if (9.9999994e-11 <= fVar9 * fVar9 + fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7) {
				UVar10 = this.skinBase;
				method_00 = Courtwork_CourtworkPlayerSkin_TypeInfo;
				if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				UVar10 = Courtwork_CourtworkPlayerSkin.ToneTint(tone,UVar10,method_00);
				value.b = UVar10.b;
				if ((this.root == null) || (pSVar4 = UnityEngine_Component.GetComponentsInChildren<__Canon>(this.root,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar4 == null)) goto LAB_029b23d4;
				uVar1 = (uint)pSVar4.Length;
				if (0 < (int)uVar1) {
					bVar2 = false;
					uVar5 = 0;
					do {
						if (pSVar4[(int)uVar5] == null) goto LAB_029b23d4;
						__this_00 = UnityEngine_Renderer.get_sharedMaterial(pSVar4[(int)uVar5]);
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar3) {
							if (__this_00 == null) goto LAB_029b23d4;
							bVar3 = UnityEngine_Material.HasProperty(__this_00, Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].offset);
							if (bVar3) {
								value.a = 1.0;
								value.r = (float)(int)UVar10._0_8_;
								value.g = (float)(int)((ulong)UVar10._0_8_ >> 0x20);
								UnityEngine_Material.SetColor(__this_00, Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].offset,value);
							}
						}
						uVar1 = (uint)pSVar4.Length;
						uVar5 = uVar5 + 1;
					} while ((int)uVar5 < (int)uVar1);
				}
				(this.skinCol).r = tone.r;
				(this.skinCol).g = tone.g;
				(this.skinCol).b = tone.b;
				(this.skinCol).a = tone.a;
			}
		}
		return;
	}

	private static Color ToneTint(Color tone, Color paint)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float value;
		UnityEngine_Color_o UVar8;

		fVar1 = UnityEngine_Mathf.GammaToLinearSpace(tone.r);
		fVar2 = UnityEngine_Mathf.GammaToLinearSpace(tone.g);
		fVar3 = UnityEngine_Mathf.GammaToLinearSpace(tone.b);
		fVar4 = UnityEngine_Mathf.GammaToLinearSpace(paint.r);
		fVar5 = UnityEngine_Mathf.GammaToLinearSpace(paint.g);
		fVar6 = UnityEngine_Mathf.GammaToLinearSpace(paint.b);
		fVar7 = 0.004;
		value = 0.05;
		if (fVar4 <= 0.004) {
			fVar4 = fVar7;
		}
		fVar1 = fVar1 / fVar4;
		fVar4 = value;
		if ((0.05 <= fVar1) && (fVar4 = fVar1, 6.0 < fVar1)) {
			fVar4 = 6.0;
		}
		if (fVar5 <= 0.004) {
			fVar5 = fVar7;
		}
		fVar2 = fVar2 / fVar5;
		fVar5 = value;
		if ((0.05 <= fVar2) && (fVar5 = fVar2, 6.0 < fVar2)) {
			fVar5 = 6.0;
		}
		if (fVar6 <= 0.004) {
			fVar6 = fVar7;
		}
		fVar3 = fVar3 / fVar6;
		if ((0.05 <= fVar3) && (value = fVar3, 6.0 < fVar3)) {
			value = 6.0;
		}
		UVar8.r = UnityEngine_Mathf.LinearToGammaSpace(fVar4);
		fVar4 = UnityEngine_Mathf.LinearToGammaSpace(fVar5);
		fVar6 = UnityEngine_Mathf.LinearToGammaSpace(value);
		UVar8.g = fVar4;
		UVar8.a = 1.0;
		UVar8.b = fVar6;
		return UVar8;
	}

	internal void SetSelfView(Camera eye)
	{
		UnityEngine_Material_array **ppUVar1;
		uint uVar2;
		Courtwork_CourtworkPlayerSkin_c *pCVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		System___Canon_array *pSVar7;
		UnityEngine_Material_o *source;
		UnityEngine_Material_o *__this_01;
		System_String_o *pSVar8;
		UnityEngine_Material_array *pUVar9;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		System_Action_T1__T2__o *__this_03;
		UnityEngine_Transform_o *x;
		UnityEngine_Renderer_o *__this_04;
		uint uVar10;
		UnityEngine_Material_o *pUStack_68;

		x = this.root;
		pUStack_68 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (bVar4) {
			return;
		}
		if (this.selfMats == null) {
			__this_00 =  func_0x02615454(System_Collections_Generic_Dictionary<Material,_Material>_TypeInfo);
			System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Material,_Material>__ctor__);
			if ((this.root == null) || (pSVar7 = UnityEngine_Component.GetComponentsInChildren<__Canon>(this.root,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar7 == null)) {
		LAB_029b1110:
				ThrowNullReferenceException();
			}
			uVar2 = (uint)pSVar7.Length;
			if ((int)uVar2 < 1) {
				bVar4 = true;
			}
			else {
				bVar4 = false;
				uVar10 = 0;
				do {
					__this_04 = pSVar7[(int)uVar10];
					if (__this_04 == null) goto LAB_029b1110;
					source = UnityEngine_Renderer.get_sharedMaterial(__this_04);
					bVar5 = UnityEngine_Object.op_Equality(source,null);
					if (!bVar5) {
						if (__this_00 == null) goto LAB_029b1110;
						bVar5 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(__this_00,source,(System___Canon_o **)&pUStack_68,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
						if (!bVar5) {
							__this_01 = func_0x02615454(UnityEngine_Material_TypeInfo);
							UnityEngine_Material.ctor(__this_01,source);
							if (source == null) goto LAB_029b1110;
							pSVar8 = UnityEngine_Object.get_name(source);
							pSVar8 = System_String.Concat(pSVar8," (self)");
							if (__this_01 == null) goto LAB_029b1110;
							UnityEngine_Object.set_name(__this_01,pSVar8);
							pUStack_68 = __this_01;
							if (!bVar4) {
								if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar4 = true;
							}
							UnityEngine_Material.SetFloat(__this_01, *(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10]. field_0xc,1.0);
							System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_00,source,pUStack_68,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
						}
						UnityEngine_Renderer.set_sharedMaterial(__this_04,pUStack_68);
					}
					uVar2 = (uint)pSVar7.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar2);
				bVar4 = !bVar4;
			}
			if (__this_00 == null) goto LAB_029b1110;
			ppUVar1 = &this.selfMats;
			iVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(__this_00,null);
			pUVar9 = func_0x02614ff8(UnityEngine_Material___TypeInfo,iVar6);
			*ppUVar1 = pUVar9;
			func_0x02614f88(ppUVar1,pUVar9);
			__this_02 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values(__this_00,  Method_System_Collections_Generic_Dictionary<Material,_Material>_get_Values__);
			if (__this_02 == null) goto LAB_029b1110;
			System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.CopyTo(__this_02,*ppUVar1,0,null);
			if (!bVar4) goto LAB_029b1074;
		}
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		LAB_029b1074:
		pCVar3 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].interfaceType = eye;
		func_0x02614f88(pCVar3.interfaceOffsets + 10,eye);
		if (*(char *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType + 1) == '\0') {
			__this_03 =  func_0x02615454(System_Action<ScriptableRenderContext,_Camera>_TypeInfo);
			System_Action<ScriptableRenderContext,___Canon>.ctor(__this_03,0x0, (longlong)Method_Courtwork_CourtworkPlayerSkin_OnBeginCamera__, 0x0);
			UnityEngine_Rendering_RenderPipelineManager.add_beginCameraRendering(__this_03);
			*(undefined1 *) ((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].interfaceType + 1) = 1;
		}
		return;
	}

	private void ApplyHair()
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		UnityEngine_Material_o *pUVar5;
		undefined8 uVar6;
		long *plVar7;
		void *pvVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Color_o value;
		undefined1 auVar14 [12];
		undefined1 auStack_1b0 [8];
		void *pvStack_1a8;
		char cStack_1a0;
		undefined7 uStack_19f;
		undefined1 auStack_198 [8];
		void *pvStack_190;
		char cStack_188;
		undefined7 uStack_187;
		undefined1 auStack_180 [32];
		undefined1 auStack_160 [48];
		int iStack_130;
		System_Collections_Generic_List_T__o *pSStack_58;

		pSStack_58 = 0x0;
		auStack_160._16_8_ = 0x0;
		auStack_160._24_8_ = 0x0;
		auStack_160._0_8_ = 0x0;
		auStack_160._8_8_ = (void *)0x0;
		auStack_180._0_8_ = 0x0;
		auStack_180._8_8_ = (void *)0x0;
		auStack_180._16_8_ = 0x0;
		if (this.avatar != null) {
			func_0x05c33a00(auStack_160 + 0x20,&this.avatar.style,0xc0);
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			value = SunsetCourt_AvatarStyle.get_HairColor((auStack_160 + 0x20));
			if (iStack_130 == this.hairOn) {
				bVar1 = false;
			}
			else {
				if (this.hairs == null) goto LAB_029b169c;
				bVar1 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(this.hairs, this.hairOn,(System___Canon_o **)&pSStack_58,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
				if (bVar1) {
					if (pSStack_58 == null) goto LAB_029b169c;
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_198,pSStack_58, 0x0);
					auStack_160._8_8_ = pvStack_190;
					auStack_160._16_8_ = CONCAT71(uStack_187,cStack_188);
					pvStack_190 = (void *)0x0;
					bVar1 = false;
					auStack_160._0_8_ = auStack_198;
					cStack_188 = '\0';
					auStack_198 = (undefined1  [8])auStack_160;
					while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar6 = auStack_160._16_8_, bVar2) {
						if (!bVar1) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = true;
						}
						bVar2 = UnityEngine_Object.op_Inequality(uVar6,null);
						if (bVar2) {
							pUVar4 = UnityEngine_Component.get_gameObject(uVar6);
							UnityEngine_GameObject.SetActive(pUVar4,false);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_198, 0x0);
					if (cStack_188 != '\0') goto LAB_029b16a0;
				}
				else {
					bVar1 = false;
				}
				if (this.hairs == null) goto LAB_029b169c;
				bVar2 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(this.hairs, iStack_130,(System___Canon_o **)(auStack_160 + 0x18),  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
				if (bVar2) {
					if (auStack_160._24_8_ == null) goto LAB_029b169c;
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_198, auStack_160._24_8_, 0x0);
					auStack_160._8_8_ = pvStack_190;
					auStack_160._16_8_ = CONCAT71(uStack_187,cStack_188);
					pvStack_190 = (void *)0x0;
					auStack_160._0_8_ = auStack_198;
					cStack_188 = '\0';
					auStack_198 = (undefined1  [8])auStack_160;
					while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar6 = auStack_160._16_8_, bVar2) {
						if (!bVar1) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = true;
						}
						bVar2 = UnityEngine_Object.op_Inequality(uVar6,null);
						if (bVar2) {
							pUVar4 = UnityEngine_Component.get_gameObject(uVar6);
							UnityEngine_GameObject.SetActive(pUVar4,true);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_198, 0x0);
					if (cStack_188 != '\0') goto LAB_029b16a0;
				}
				this.hairOn = iStack_130;
			}
			fVar11 = value.g - (this.hairCol).g;
			fVar10 = value.r - (this.hairCol).r;
			fVar12 = value.b - (this.hairCol).b;
			fVar13 = value.a - (this.hairCol).a;
			if (9.9999994e-11 <= fVar13 * fVar13 + fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11) {
				if ((this.hairs == null) || (__this_00 = System_Collections_Generic_Dictionary<int,___Canon>.get_Values( this.hairs,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_get_Values__), __this_00 == null)) goto LAB_029b169c;
				System_Collections_Generic_Dictionary_ValueCollection<int,___Canon>.GetEnumerator(auStack_198,__this_00,null);
				auStack_180._16_8_ = CONCAT71(uStack_187,cStack_188);
				bVar2 = false;
				auStack_180._8_8_ = pvStack_190;
				auStack_180._0_8_ = auStack_198;
				pvStack_190 = (void *)0x0;
				cStack_188 = '\0';
				auStack_198 = (undefined1  [8])auStack_180;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,___Canon>.MoveNext(auStack_180,null), bVar3) {
					if (auStack_180._16_8_ == null) {
		LAB_029b1684:
						ThrowNullReferenceException();
					}
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_1b0, auStack_180._16_8_, 0x0);
					auStack_160._8_8_ = pvStack_1a8;
					auStack_160._16_8_ = CONCAT71(uStack_19f,cStack_1a0);
					pvStack_1a8 = (void *)0x0;
					cStack_1a0 = '\0';
					auStack_160._0_8_ = auStack_1b0;
					auStack_1b0 = (undefined1  [8])auStack_160;
					while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar6 = auStack_160._16_8_, bVar3) {
						if (!bVar1) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = true;
						}
						bVar3 = UnityEngine_Object.op_Inequality(uVar6,null);
						if (bVar3) {
							pUVar5 = UnityEngine_Renderer.get_sharedMaterial(uVar6);
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (bVar3) {
								pUVar5 = UnityEngine_Renderer.get_sharedMaterial(uVar6);
								if (!bVar2) {
									if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar2 = true;
								}
								UnityEngine_Material.SetColor(pUVar5,*(int *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[0xb].interfaceType + 4),value);
							}
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_1b0, 0x0);
					if (pvStack_1a8 != (void *)0x0) {
						func_0x0261545c();
						goto LAB_029b1684;
					}
					if (cStack_1a0 != '\0') {
						FUN_0264fc44();
					}
				}
				iVar9 = 0xe;
				pvVar8 = pvStack_190;
				while (System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_198,null), pvVar8 != (void *)0x0) {
					auVar14 = func_0x0261545c(pvVar8);
					uVar6 = auVar14._0_8_;
					func_0x022edd70(auStack_1b0);
					if (auVar14._8_4_ == 2) {
						func_0x05c339b0(uVar6);
						cStack_188 = '\x01';
						func_0x05c339c0();
						iVar9 = 0;
						pvVar8 = pvStack_190;
					}
					else {
						if (auVar14._8_4_ != 1) {
							func_0x022efe88(auStack_198);
							FUN_02708c2c(uVar6);
						}
						plVar7 = (long *)func_0x05c339b0(uVar6);
						pvVar8 = (void *)*plVar7;
						pvStack_190 = pvVar8;
						func_0x05c339c0();
						iVar9 = 0;
					}
				}
				if (cStack_188 != '\0') {
		LAB_029b16a0:
					FUN_0264fc44();
				}
				if ((iVar9 == 0xe) || (iVar9 == 0)) {
					(this.hairCol).r = value.r;
					(this.hairCol).g = value.g;
					(this.hairCol).b = value.b;
					(this.hairCol).a = value.a;
				}
			}
			return;
		}
		LAB_029b169c:
		ThrowNullReferenceException();
	}

	private static int ShirtMesh(int type)
	{
		if ((uint)type < 0xf) {
			return *(int *)(&UNK_011b3698 /* constant table: int[] {0, 1, 2, 4} */ + (ulong)(uint)type * 4);
		}
		return 1;
	}

	private static Vector4 CoverOf(int mesh)
	{
		if (mesh < 2) {
			if (mesh == 0) goto LAB_029b2a4c;
			if (mesh == 1) {
				return (UnityEngine_Vector4_o)(ZEXT816(0x3f800000) << 0x40);
			}
		}
		else {
			if (mesh == 2) {
		LAB_029b2a4c:
				return (UnityEngine_Vector4_o)ZEXT816(0x3f80000000000000);
			}
			if ((mesh == 4) || (mesh == 0xe)) {
				return (UnityEngine_Vector4_o)(ZEXT816(0x3f80000000000000) << 0x40);
			}
		}
		return *UnityEngine_Vector4_TypeInfo.interfaceOffsets;
	}

	private void ApplyShirt()
	{
		void *pvVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		UnityEngine_Material_o *pUVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar8;
		System_Collections_Generic_Dictionary_int__List_SkinnedMeshRenderer___o *__this_01;
		System_Collections_Generic_List_SkinnedMeshRenderer__o *__this_02;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector4_o value;
		UnityEngine_Color_o value_00;
		undefined1 auStack_1b0 [8];
		void *pvStack_1a8;
		char cStack_1a0;
		undefined7 uStack_19f;
		undefined1 auStack_198 [8];
		void *pvStack_190;
		char cStack_188;
		undefined7 uStack_187;
		undefined1 auStack_180 [32];
		undefined1 auStack_160 [40];
		Il2CppClass *pIStack_138;
		SunsetCourt_AvatarStyle_o SStack_130;

		auStack_160._32_8_ = 0x0;
		pIStack_138 = 0x0;
		auStack_160._0_8_ = 0x0;
		auStack_160._8_8_ = (void *)0x0;
		auStack_160._16_8_ = 0x0;
		auStack_180._0_8_ = 0x0;
		auStack_180._8_8_ = (void *)0x0;
		auStack_180._16_8_ = 0x0;
		if (this.shirts == null) goto LAB_029b1efc;
		iVar4 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.shirts, 0x0);
		if (iVar4 != 0) {
			if (this.avatar == null) goto LAB_029b1efc;
			func_0x05c33a00(&SStack_130,&this.avatar.style,0xc0);
			pMVar8 = extraout_x1;
			if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar8 = extraout_x1_00;
			}
			__this_01 = this.shirts;
			if (__this_01 == null) goto LAB_029b1efc;
			iVar4 = Courtwork_CourtworkPlayerSkin.ShirtMesh(SStack_130.shirtType,pMVar8);
			bVar2 = System_Collections_Generic_Dictionary<int,___Canon>.ContainsKey(__this_01,iVar4,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_ContainsKey__);
			if (!bVar2) {
				iVar4 = -1;
			}
			if (iVar4 == this.shirtOn) {
				bVar2 = false;
			}
			else {
				if (this.shirts == null) goto LAB_029b1efc;
				bVar2 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(this.shirts, this.shirtOn,(System___Canon_o **)&pIStack_138,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
				if (bVar2) {
					if (pIStack_138 == null) goto LAB_029b1efc;
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_198, pIStack_138,null);
					auStack_160._8_8_ = pvStack_190;
					auStack_160._16_8_ = CONCAT71(uStack_187,cStack_188);
					pvStack_190 = (void *)0x0;
					bVar2 = false;
					auStack_160._0_8_ = auStack_198;
					cStack_188 = '\0';
					auStack_198 = (undefined1  [8])auStack_160;
					while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar7 = auStack_160._16_8_, bVar3) {
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Inequality(uVar7,null);
						if (bVar3) {
							pUVar5 = UnityEngine_Component.get_gameObject(uVar7);
							UnityEngine_GameObject.SetActive(pUVar5,false);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_198, 0x0);
					if (cStack_188 != '\0') goto LAB_029b1f14;
				}
				else {
					bVar2 = false;
				}
				if (this.shirts == null) goto LAB_029b1efc;
				bVar3 = System_Collections_Generic_Dictionary<int,___Canon>.TryGetValue(this.shirts, iVar4,(System___Canon_o **)(auStack_160 + 0x20),  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TryGetValue__);
				pMVar8 = extraout_x1_01;
				if (bVar3) {
					if (auStack_160._32_8_ == null) goto LAB_029b1efc;
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_198, auStack_160._32_8_, 0x0);
					auStack_160._8_8_ = pvStack_190;
					auStack_160._16_8_ = CONCAT71(uStack_187,cStack_188);
					pvStack_190 = (void *)0x0;
					auStack_160._0_8_ = auStack_198;
					cStack_188 = '\0';
					auStack_198 = (undefined1  [8])auStack_160;
					while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar7 = auStack_160._16_8_, bVar3) {
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Inequality(uVar7,null);
						if (bVar3) {
							pUVar5 = UnityEngine_Component.get_gameObject(uVar7);
							UnityEngine_GameObject.SetActive(pUVar5,true);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_198, 0x0);
					pMVar8 = extraout_x1_02;
					if (cStack_188 != '\0') goto LAB_029b1f14;
				}
				__this_02 = this.bodies;
				this.shirtOn = iVar4;
				if (__this_02 == null) goto LAB_029b1efc;
				value = Courtwork_CourtworkPlayerSkin.CoverOf(iVar4,pMVar8);
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_198, __this_02,null);
				auStack_160._8_8_ = pvStack_190;
				auStack_160._16_8_ = CONCAT71(uStack_187,cStack_188);
				pvStack_190 = (void *)0x0;
				auStack_160._0_8_ = auStack_198;
				cStack_188 = '\0';
				auStack_198 = (undefined1  [8])auStack_160;
				while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar7 = auStack_160._16_8_, bVar3) {
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(uVar7,null);
					if (bVar3) {
						pUVar6 = UnityEngine_Renderer.get_sharedMaterial(uVar7);
						bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar3) {
							pUVar6 = UnityEngine_Renderer.get_sharedMaterial(uVar7);
							UnityEngine_Material.SetVector(pUVar6,*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xd] .field_0xc,value);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_198, 0x0);
				if (cStack_188 != '\0') goto LAB_029b1f14;
			}
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			value_00 = SunsetCourt_AvatarStyle.get_ShirtColor(&SStack_130);
			fVar10 = value_00.g - (this.shirtCol).g;
			fVar9 = value_00.r - (this.shirtCol).r;
			fVar11 = value_00.b - (this.shirtCol).b;
			fVar12 = value_00.a - (this.shirtCol).a;
			if (9.9999994e-11 <= fVar12 * fVar12 + fVar11 * fVar11 + fVar9 * fVar9 + fVar10 * fVar10) {
				if ((this.shirts == null) || (__this_00 = System_Collections_Generic_Dictionary<int,___Canon>.get_Values( this.shirts,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_get_Values__), __this_00 == null))
				{
		LAB_029b1efc:
					ThrowNullReferenceException();
				}
				System_Collections_Generic_Dictionary_ValueCollection<int,___Canon>.GetEnumerator(auStack_198,__this_00,null);
				auStack_180._8_8_ = pvStack_190;
				auStack_180._16_8_ = CONCAT71(uStack_187,cStack_188);
				pvStack_190 = (void *)0x0;
				auStack_180._0_8_ = auStack_198;
				cStack_188 = '\0';
				auStack_198 = (undefined1  [8])auStack_180;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,___Canon>.MoveNext(auStack_180,null), pvVar1 = pvStack_190, bVar3) {
					if (auStack_180._16_8_ == null) {
		LAB_029b1ef0:
						ThrowNullReferenceException();
					}
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_1b0, auStack_180._16_8_, 0x0);
					auStack_160._8_8_ = pvStack_1a8;
					auStack_160._16_8_ = CONCAT71(uStack_19f,cStack_1a0);
					pvStack_1a8 = (void *)0x0;
					cStack_1a0 = '\0';
					auStack_160._0_8_ = auStack_1b0;
					auStack_1b0 = (undefined1  [8])auStack_160;
					while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_160, 0x0), uVar7 = auStack_160._16_8_, bVar3) {
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Inequality(uVar7,null);
						if (bVar3) {
							pUVar6 = UnityEngine_Renderer.get_sharedMaterial(uVar7);
							bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
							if (bVar3) {
								pUVar6 = UnityEngine_Renderer.get_sharedMaterial(uVar7);
								UnityEngine_Material.SetColor(pUVar6,Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xd].offset,value_00);
							}
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_1b0, 0x0);
					if (pvStack_1a8 != (void *)0x0) {
						func_0x0261545c();
						goto LAB_029b1ef0;
					}
					if (cStack_1a0 != '\0') {
						FUN_0264fc44();
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_198,null);
				if (pvVar1 != (void *)0x0) {
					uVar7 = func_0x0261545c(pvVar1);
					func_0x022edd70(auStack_198);
					FUN_02708c2c(uVar7);
				}
				if (cStack_188 != '\0') {
		LAB_029b1f14:
					FUN_0264fc44();
				}
				(this.shirtCol).r = value_00.r;
				(this.shirtCol).g = value_00.g;
				(this.shirtCol).b = value_00.b;
				(this.shirtCol).a = value_00.a;
			}
		}
		return;
	}

	private void HideAvatar()
	{
		UnityEngine_SkinnedMeshRenderer_o **ppUVar1;
		UnityEngine_Bounds_o *pUVar2;
		int iVar3;
		uint uVar4;
		bool bVar5;
		System_Object_array *x;
		bool bVar6;
		int iVar7;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_array *pUVar8;
		UnityEngine_Mesh_o *value;
		System_Collections_Generic_List_Renderer__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		Il2CppClass *pIVar10;
		UnityEngine_Renderer_array *pUVar11;
		UnityEngine_Object_o *y;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b8;
		UnityEngine_Vector3_o aUStack_a0 [2];
		undefined1 auStack_88 [8];
		void *pvStack_80;
		char cStack_78;
		undefined7 uStack_77;
		System_Collections_Generic_List_T__c *pSStack_70;
		void *pvStack_68;
		System_Object_array *pSStack_60;

		pSStack_70 = 0x0;
		pvStack_68 = (void *)0x0;
		pSStack_60 = 0x0;
		if ((this.avatar != null) && (this.model != null)) {
			y = this.avatar.bodySmr;
			iVar7 = UnityEngine_Transform.get_childCount(this.model);
			if (iVar7 != this.childCount) {
				if (this.keptGear == null) goto LAB_029b279c;
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.keptGear, 0x0);
			}
			if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar10 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].interfaceType;
			if (pIVar10 != null) {
				iVar7 = *(int *)&pIVar10.namespaze;
				iVar3 = *(int *)((long)&pIVar10.namespaze + 4);
				*(undefined4 *)&pIVar10.namespaze = 0;
				*(int *)((long)&pIVar10.namespaze + 4) = iVar3 + 1;
				if (0 < iVar7) {
					System_Array.Clear(pIVar10.name,0,iVar7);
				}
				if (this.model != null) {
					UnityEngine_Component.GetComponentsInChildren<__Canon>(this.model,true,  Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].interfaceType,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
					pIVar10 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].interfaceType;
					if (pIVar10 != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_88, pIVar10,null);
						pvStack_68 = pvStack_80;
						pSStack_60 = CONCAT71(uStack_77,cStack_78);
						bVar5 = false;
						pvStack_80 = (void *)0x0;
						ppUVar1 = &this.dummyOn;
						pSStack_70 = auStack_88;
						pUVar2 = &this.dummyBounds;
						cStack_78 = '\0';
						auStack_88 = (undefined1  [8])&stack0xffffffffffffff90;
		LAB_029b2544:
						bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffff90,null);
						x = pSStack_60;
						if (bVar6) {
							if (!bVar5) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar5 = true;
							}
							bVar6 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar6) {
								__this_00 = UnityEngine_Component.get_transform(x);
								bVar6 = UnityEngine_Transform.IsChildOf(__this_00,this.root);
								if (!bVar6) {
									pMVar9 = 0x0;
									bVar6 = UnityEngine_Object.op_Equality(x,y);
									if (bVar6) {
										bVar6 = UnityEngine_Object.op_Inequality(*ppUVar1,y);
										if (bVar6) {
											UnityEngine_Renderer.get_localBounds(&UStack_b8,y);
											aUStack_a0[0].z = UStack_b8.m_Center.z;
											aUStack_a0[1].x = UStack_b8.m_Extents.x;
											aUStack_a0[0].x = UStack_b8.m_Center.x;
											aUStack_a0[0].y = UStack_b8.m_Center.y;
											aUStack_a0[1].y = UStack_b8.m_Extents.y;
											aUStack_a0[1].z = UStack_b8.m_Extents.z;
											*(undefined8 *)&(this.dummyBounds).m_Center.z = UStack_b8._8_8_;
											(pUVar2.m_Center).x = UStack_b8.m_Center.x;
											(pUVar2.m_Center).y = UStack_b8.m_Center.y;
											(this.dummyBounds).m_Extents.y = UStack_b8.m_Extents.y;
											(this.dummyBounds).m_Extents.z = UStack_b8.m_Extents.z;
											pUVar8 = UnityEngine_SkinnedMeshRenderer.get_bones(y);
											iVar7 = 0;
											pMVar9 = extraout_x1;
											if (pUVar8 != null) {
												pUVar8 = UnityEngine_SkinnedMeshRenderer.get_bones(y);
												iVar7 = (int)pUVar8.Length;
												pMVar9 = extraout_x1_00;
											}
											value = Courtwork_CourtworkPlayerSkin.Dummy(iVar7,pMVar9);
											UnityEngine_SkinnedMeshRenderer.set_sharedMesh(y,value);
											UStack_d0._8_8_ = *(undefined8 *)&(this.dummyBounds).m_Center.z;
											UStack_d0.m_Center.x = (pUVar2.m_Center).x;
											UStack_d0.m_Center.y = (pUVar2.m_Center).y;
											UStack_d0.m_Extents.y = (this.dummyBounds).m_Extents.y;
											UStack_d0.m_Extents.z = (this.dummyBounds).m_Extents.z;
											UnityEngine_Renderer.set_localBounds(y,&UStack_d0);
											*ppUVar1 = y;
											func_0x02614f88(ppUVar1,y);
										}
									}
									else if (((this.keepGear == false) || (bVar6 = Courtwork_CourtworkPlayerSkin.IsKeptGear(this,x,pMVar9), !bVar6)) && (bVar6 = UnityEngine_Renderer.get_enabled(x), bVar6))
									{
										UnityEngine_Renderer.set_enabled(x,false);
										pMVar9 = Method_System_Collections_Generic_List<Renderer>_Add__;
										__this_01 = this.turnedOff;
										if (__this_01 != null) {
											pUVar11 = __this_01._items;
											__this_01._version = __this_01._version + 1;
											if (pUVar11 != null) {
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pUVar11.Length) {
													__this_01._size = uVar4 + 1;
													pUVar11[(int)uVar4] = x;
													func_0x02614f88(pUVar11.m_Items + (int)uVar4,x);
												}
												else {
													System_Collections_Generic_List<__Canon>.AddWithResize(__this_01, x, *(MethodInfo_35D41F4 **)(*(long *)(pMVar9 + 0x38) + 0x58));
												}
												goto LAB_029b2544;
											}
										}
										ThrowNullReferenceException();
									}
								}
							}
							goto LAB_029b2544;
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_88, 0x0);
						if (cStack_78 != '\0') {
							FUN_0264fc44();
						}
						pIVar10 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].interfaceType;
						if (pIVar10 != null) {
							iVar7 = *(int *)&pIVar10.namespaze;
							iVar3 = *(int *)((long)&pIVar10.namespaze + 4);
							*(undefined4 *)&pIVar10.namespaze = 0;
							*(int *)((long)&pIVar10.namespaze + 4) = iVar3 + 1;
							if (0 < iVar7) {
								System_Array.Clear(pIVar10.name,0,iVar7);
							}
							if (this.model != null) {
								iVar7 = UnityEngine_Transform.get_childCount(this.model);
								this.childCount = iVar7;
								return;
							}
						}
					}
				}
			}
		}
		LAB_029b279c:
		ThrowNullReferenceException();
	}

	private bool IsKeptGear(Renderer r)
	{
		bool bVar1;
		System_String_o *__this_00;
		System_Collections_Generic_Dictionary_Renderer__bool__o *__this_01;
		bool abStack_24 [4];

		abStack_24[0] = false;
		if (this.keptGear != null) {
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(this.keptGear, r,abStack_24,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_TryGetValue__);
			if (bVar1) {
				return abStack_24[0] != false;
			}
			if ((r != null) && (__this_00 = UnityEngine_Object.get_name(r), __this_00 != null)) {
				__this_01 = this.keptGear;
				bVar1 = System_String.StartsWith(__this_00,"HeadWear");
				if ((bVar1) || (bVar1 = System_String.StartsWith(__this_00,"FaceWear"), bVar1)) {
					bVar1 = true;
				}
				else {
					bVar1 = System_String.op_Equality(__this_00,"Feet");
				}
				if (__this_01 != null) {
					System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(__this_01, r,bVar1,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_set_Item__);
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void FitWear()
	{
		uint uVar1;
		UnityEngine_Vector3_o value;
		System_ValueTuple___Canon____Canon__o item;
		UnityEngine_Vector3_c *pUVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar10;
		undefined4 uVar11;
		bool bVar12;
		bool bVar13;
		bool bVar14;
		bool bVar15;
		UnityEngine_Transform_o *pUVar16;
		Courtwork_CourtworkPlayerSkin_WearFit_o *pCVar17;
		System_Collections_IEnumerator_o *pSVar18;
		MethodInfo **ppMVar19;
		System_String_o *__this_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSVar20;
		System_Collections_Generic_List_Transform__o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *pUVar21;
		System_Func_Vector3__Vector3__o *pSVar22;
		Il2CppObject *__this_02;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_Vector3__o *__this_04;
		UnityEngine_Vector3_array *pUVar23;
		UnityEngine_Mesh_o *value_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Transform_o *modelHead;
		MethodInfo *in_x3;
		MethodInfo *pMVar24;
		MethodInfo *in_x5;
		System_Collections_IEnumerator_c *pSVar25;
		Il2CppImage *pIVar26;
		System_Object_array *pSVar27;
		ulong uVar28;
		UnityEngine_Vector3_array *pUVar29;
		Il2CppRuntimeInterfaceOffsetPair *pIVar30;
		ulong uVar31;
		int *piVar32;
		System_Collections_Generic_List_T__o *pSVar33;
		int iVar34;
		System_Collections_Generic_Dictionary_Transform__ValueTuple_Vector3__Vector3___o *__this_05;
		System_Collections_Generic_List_MeshFilter__o *__this_06;
		System_Collections_Generic_HashSet_Mesh__o *__this_07;
		ulong uVar35;
		float *pfVar36;
		float fVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 extraout_var;
		float fVar42;
		undefined8 extraout_var_00;
		float fVar43;
		float fVar44;
		float fVar45;
		Il2CppClass *pIVar46;
		float fVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		float fVar52;
		UnityEngine_Quaternion_o UVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o vector;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o scale;
		UnityEngine_Vector3_o point;
		System_Collections_Generic_List_T__o *pSStack_338;
		Il2CppClass *pIStack_2f0;
		System_Int32_array *pSStack_2d0;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_2c8;
		UnityEngine_Transform_o *pUStack_2c0;
		System_Int32_array *pSStack_2b8;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_2b0;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_2a8;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_2a0;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSStack_298;
		undefined1 auStack_290 [8];
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_288;
		UnityEngine_Transform_o *pUStack_280;
		System_Int32_array *pSStack_278;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_270;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_268;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_260;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSStack_258;
		System_Collections_Generic_List_Enumerator_T__o *pSStack_248;
		undefined8 uStack_240;
		char cStack_238;
		System_Int32_array *pSStack_230;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_228;
		UnityEngine_Transform_o *pUStack_220;
		System_Int32_array *pSStack_218;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_210;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_208;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_200;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSStack_1f8;
		undefined1 auStack_1e8 [24];
		undefined1 auStack_1d0 [32];
		undefined1 auStack_1b0 [32];
		UnityEngine_Mesh_o *pUStack_190;
		System_ValueTuple_Vector3__Vector3__o SStack_188;
		undefined1 auStack_170 [24];
		undefined8 uStack_158;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_150;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_148;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSStack_140;
		undefined1 auStack_138 [8];
		undefined1 auStack_130 [8];
		undefined1 auStack_128 [8];
		float fStack_120;
		float fStack_11c;
		undefined1 auStack_118 [4];
		undefined1 auStack_114 [4];
		void *pvStack_110;
		undefined1 auStack_108 [8];
		undefined1 auStack_100 [32];
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined1 auStack_c8 [8];
		undefined1 auStack_c0 [8];
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_b8;
		undefined1 auStack_b0 [8];
		float fStack_a8;
		float fStack_a4;
		System_Collections_IEnumerator_o *pSStack_58;

		pSStack_58 = 0x0;
		uStack_e0 = 0x0;
		uStack_d8 = 0x0;
		uStack_d0 = 0x0;
		auStack_100._16_8_ = 0x0;
		auStack_100._24_8_ = 0x0;
		auStack_100._0_8_ = 0x0;
		auStack_100._8_8_ = 0x0;
		_auStack_118 = 0x0;
		pvStack_110 = (void *)0x0;
		auStack_108 = (undefined1  [8])0x0;
		if (this.keepGear == false) {
			return;
		}
		if (this.avatar == null) goto LAB_029b38cc;
		pUVar16 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,5);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		modelHead = 0x0;
		bVar12 = UnityEngine_Object.op_Equality(pUVar16,null);
		if (bVar12) {
			return;
		}
		if (this.wearFitFailed == false) {
			if (this.wearFit == null) {
		LAB_029b3220:
				modelHead = (this.head).t;
				pCVar17 = Courtwork_CourtworkPlayerSkin_WearFit.Build(this.avatar.model,pUVar16,modelHead,this.root,this.turnedOff, in_x5);
				this.wearFit = pCVar17;
				func_0x02614f88(&this.wearFit);
				if (this.wearFit == null) goto LAB_029b3090;
			}
			else {
				if ((this.tick & 0x1f) == 0) {
					modelHead = (this.head).t;
					bVar12 = Courtwork_CourtworkPlayerSkin_WearFit.Stale(this.wearFit,pUVar16,modelHead,in_x3);
					if (bVar12) {
						Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
					}
				}
				if (this.wearFit == null) goto LAB_029b3220;
			}
			SStack_188.Item1.x = 0.0;
			SStack_188.Item1.y = 0.0;
			SStack_188.Item1.z = 0.0;
			SStack_188.Item2.x = 0.0;
			SStack_188.Item2.y = 0.0;
			SStack_188.Item2.z = 0.0;
			pUStack_190 = 0x0;
			auStack_1b0._8_8_ = 0x0;
			auStack_1b0._0_8_ = 0x0;
			auStack_1b0._24_8_ = 0x0;
			auStack_1b0._16_8_ = 0x0;
			auStack_1d0._0_8_ = 0x0;
			auStack_1d0._8_8_ = 0x0;
			auStack_1d0._16_8_ = 0x0;
			auStack_1e8._0_8_ = 0x0;
			auStack_1e8._8_8_ = (void *)0x0;
			auStack_1e8._16_8_ = 0x0;
			Courtwork_CourtworkPlayerSkin.RefreshWearKids(this,pUVar16,modelHead);
			__this_01 = this.wearKids;
			if (__this_01 != null) {
				pSStack_338 = 0x0;
				bVar15 = false;
				iVar34 = 0;
				bVar12 = false;
				do {
					if (__this_01._size <= iVar34) {
						if (pSStack_338 != null) {
							__this_02 =  func_0x02615454(Courtwork_CourtworkPlayerSkin_<>c__DisplayClass165_0_TypeInfo);
							System_Object.ctor(__this_02);
							pIVar46 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
							fVar43 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
							__this_03 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_03, Method_System_Collections_Generic_List<Vector3>__ctor__);
							__this_04 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_04, Method_System_Collections_Generic_List<Vector3>__ctor__);
							System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_108,pSStack_338, 0x0);
							auStack_1b0._8_8_ = auStack_100._0_8_;
							auStack_100._0_8_ = 0x0;
							auStack_1b0._0_8_ = auStack_108;
							auStack_1b0._24_8_ = auStack_100._16_8_;
							auStack_1b0._16_8_ = auStack_100._8_8_;
							auStack_100._8_8_ = auStack_100._8_8_ & 0xffffffffffffff00;
							uVar31 = (ulong)pIVar46 >> 0x20;
							fVar37 = fVar43;
							pIStack_2f0 = pIVar46;
							auStack_108 = (undefined1  [8])auStack_1b0;
							do {
								do {
									bVar13 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_1b0, 0x0);
									uVar6 = auStack_1b0._24_8_;
									uVar5 = auStack_1b0._16_8_;
									if (!bVar13) {
										System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
										if (auStack_100[8] != '\0') goto LAB_029b52cc;
										if (__this_03 == null) goto LAB_029b52d0;
										if (__this_03._size == 0) {
											return;
										}
										if (__this_02 == null) goto LAB_029b52d0;
										fVar40 = (float)__this_03._size;
										*(float *)&__this_02[3].klass = fVar37 / fVar40;
										__this_02[2].monitor = (void *)CONCAT44((float)((ulong)pIVar46 >> 0x20) / fVar40, SUB84(pIVar46,0) / fVar40);
										fVar37 = (float)__this_03._size;
										*(float *)&__this_02[1].klass = SUB84(pIStack_2f0,0) / fVar37;
										*(float *)((long)&__this_02[1].klass + 4) = (float)uVar31 / fVar37;
										pUVar2 = UnityEngine_Vector3_TypeInfo;
										*(float *)&__this_02[1].monitor = fVar43 / fVar37;
										pIVar30 = pUVar2.interfaceOffsets;
										fVar42 = *(float *)&pIVar30.interfaceType;
										fVar39 = *(float *)((long)&pIVar30.interfaceType + 4);
										fVar45 = (float)pIVar30.offset;
										fVar37 = fVar45;
										fVar43 = fVar39;
										fVar40 = fVar42;
										if (__this_03._size < 1) goto LAB_029b4e00;
										iVar34 = 0;
										goto LAB_029b4d5c;
									}
									if (auStack_1b0._16_8_ == null)
									{
										ThrowNullReferenceException();
									}
									UVar54 = UnityEngine_Transform.get_localPosition(auStack_1b0._16_8_);
									UVar53 = UnityEngine_Transform.get_localRotation(uVar5);
									UVar55 = UnityEngine_Transform.get_localScale(uVar5);
									pvStack_110 = UVar54._4_8_;
									_auStack_118 = CONCAT44(UVar54.x,UVar53.w);
									auStack_130 = UVar55._0_8_;
									auStack_128._4_4_ = UVar53.x;
									auStack_128._0_4_ = UVar55.z;
									fStack_120 = UVar53.y;
									fStack_11c = UVar53.z;
									UnityEngine_Matrix4x4.Internal_TRS(auStack_170, (auStack_118 + 4), (auStack_128 + 4), auStack_130);
									pSVar10 = pSStack_140;
									pSVar20 = pSStack_150;
									uVar5 = auStack_170._16_8_;
									uVar9 = auStack_170._8_4_;
									uVar8 = auStack_170._4_4_;
									uVar7 = auStack_170._0_4_;
									fVar40 = (float)uStack_158;
									fVar45 = pSStack_148._0_4_;
									uVar11 = auStack_138._0_4_;
									pUVar21 = UnityEngine_MeshFilter.get_sharedMesh(uVar6);
									pUVar23 = UnityEngine_Mesh.get_vertices(pUVar21);
								} while ((int)pUVar23.Length < 1);
								pIStack_2f0 = ((ulong)pIStack_2f0 & 0xffffffff);
								uVar35 = 0;
								uVar28 = pUVar23.Length & 0xffffffff;
								pfVar36 = &pUVar23[0].z;
								pMVar24 = extraout_x1;
								do {
									fVar39 = ((pfVar36 + -2)).x;
									fVar44 = pfVar36[-1];
									fVar47 = *pfVar36;
									UVar54.x = SUB84(pSVar10,0) + (float)uVar7 * fVar39 + (float)uVar5 * fVar44 + SUB84(pSVar20,0) * fVar47;
									fVar42 = (float)((ulong)pSVar10 >> 0x20) + (float)uVar8 * fVar39 + SUB84(uVar5,4) * fVar44 + (float)((ulong)pSVar20 >> 0x20) * fVar47;
									fVar39 = (float)uVar11 + (float)uVar9 * fVar39 + fVar40 * fVar44 + fVar45 * fVar47;
									UVar54.y = fVar42;
									UVar54.z = fVar39;
									UVar55 = Courtwork_CourtworkPlayerSkin_WearFit.Map(this.wearFit,UVar54,pMVar24);
									pMVar24 = Method_System_Collections_Generic_List<Vector3>_Add__;
									pUVar29 = __this_03._items;
									__this_03._version = __this_03._version + 1;
									uVar1 = __this_03._size;
									if (uVar1 < (uint)pUVar29.Length) {
										__this_03._size = uVar1 + 1;
										pUVar29[(int)uVar1].x = UVar54.x;
										pUVar29[(int)uVar1].y = fVar42;
										pUVar29[(int)uVar1].z = fVar39;
										pMVar24 = extraout_x1_00;
									}
									else {
										UVar56.y = fVar42;
										UVar56.x = UVar54.x;
										UVar56.z = fVar39;
										System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,UVar56, *(MethodInfo_35C4B08 **)(*(long *)(pMVar24 + 0x38) + 0x58));
										pMVar24 = extraout_x1_01;
									}
									pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
									pUVar29 = __this_04._items;
									__this_04._version = __this_04._version + 1;
									uVar1 = __this_04._size;
									if (uVar1 < (uint)pUVar29.Length) {
										__this_04._size = uVar1 + 1;
										pUVar29[(int)uVar1].x = UVar55.x;
										pUVar29[(int)uVar1].y = UVar55.y;
										pUVar29[(int)uVar1].z = UVar55.z;
									}
									else {
										System_Collections_Generic_List<Vector3>.AddWithResize(__this_04,UVar55, *(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
										pMVar24 = extraout_x1_02;
									}
									fVar37 = fVar37 + fVar39;
									uVar35 = uVar35 + 1;
									uVar1 = (uint)pUVar23.Length;
									uVar28 = (ulong)uVar1;
									pfVar36 = pfVar36 + 3;
									pIVar46 =  CONCAT44((float)((ulong)pIVar46 >> 0x20) + fVar42, SUB84(pIVar46,0) + UVar54.x);
									pIStack_2f0 = (ulong)(uint)(SUB84(pIStack_2f0,0) + UVar55.x);
									uVar31 = (ulong)(uint)((float)uVar31 + UVar55.y);
									fVar43 = fVar43 + UVar55.z;
								} while ((long)uVar35 < (long)(int)uVar1);
							} while( true );
						}
						goto LAB_029b50d4;
					}
					pUVar16 =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,iVar34, 0x0);
					if (!bVar12) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar12 = true;
					}
					bVar13 = UnityEngine_Object.op_Equality(pUVar16,null);
					if (!bVar13) {
						if (this.wearKidFace == null) break;
						bVar13 = System_Collections_Generic_List<bool>.get_Item(this.wearKidFace,iVar34,null);
						if (this.wearRest ==  0x0) break;
						bVar14 = System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.TryGetValue( this.wearRest,pUVar16,&SStack_188,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_TryGetValue__);
						if (bVar14) {
							if (pUVar16 == null) break;
							UVar55.z = SStack_188.Item1.z;
							UVar55.x = SStack_188.Item1.x;
							UVar55.y = SStack_188.Item1.y;
							UnityEngine_Transform.set_localPosition(pUVar16,UVar55);
							value.y = SStack_188.Item2.y;
							value.z = SStack_188.Item2.z;
							value.x = SStack_188.Item2.x;
							UnityEngine_Transform.set_localScale(pUVar16,value);
							if (this.wearRest ==  0x0) break;
							System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.Remove(this.wearRest, pUVar16,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_Remove__);
						}
						if (this.wearKidMf == null) break;
						x =  System_Collections_Generic_List<__Canon>.get_Item(this.wearKidMf,iVar34, 0x0);
						bVar14 = UnityEngine_Object.op_Equality(x,null);
						if (bVar14) {
							if (pUVar16 == null) break;
							__this_06 = this.wearKidMf;
							x =  UnityEngine_Component.GetComponent<__Canon>(pUVar16,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
							if (__this_06 == null) break;
							System_Collections_Generic_List<__Canon>.set_Item(__this_06,iVar34, x,null);
						}
						bVar14 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar14) {
							if (x == null) break;
							x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
							bVar14 = UnityEngine_Object.op_Equality(x_00,null);
							if (!bVar14) {
								__this_07 = this.wearMadeSet;
								pUVar21 = UnityEngine_MeshFilter.get_sharedMesh(x);
								if (__this_07 == null) break;
								bVar14 = System_Collections_Generic_HashSet<__Canon>.Contains(__this_07, pUVar21,  Method_System_Collections_Generic_HashSet<Mesh>_Contains__);
								if (!bVar14) {
									pUVar21 = UnityEngine_MeshFilter.get_sharedMesh(x);
									if (this.wearMade == null) break;
									bVar14 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.wearMade,pUVar21, (System___Canon_o **)&pUStack_190,  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_TryGetValue__);
									if (bVar14) {
										if (this.wearOrig == null) break;
										System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item( this.wearOrig,x,pUVar21,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
									}
									else {
										if (bVar13) {
											if (pSStack_338 == null) {
												pSStack_338 =  func_0x02615454(System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>_TypeInfo);
												System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.ctor(pSStack_338,  Method_System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>__ctor__);
											}
											auStack_100._0_8_ = 0x0;
											auStack_108 = (undefined1  [8])0x0;
											System_ValueTuple<__Canon,___Canon>.ctor(auStack_108, pUVar16,x, 0x0);
											pMVar24 = Method_System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>_Add__;
											if (pSStack_338 != null) {
												pSVar27 = pSStack_338._items;
												item.Item2 = auStack_100._0_8_;
												item.Item1 = auStack_108;
												pSStack_338._version = pSStack_338._version + 1;
												if (pSVar27 != null) {
													uVar1 = pSStack_338._size;
													if (uVar1 < (uint)pSVar27.Length) {
														pSStack_338._size = uVar1 + 1;
														pSVar27[(long)(int)uVar1 * 2] = auStack_108;
														pSVar27[(long)(int)uVar1 * 2 + 1] = auStack_100._0_8_;
														func_0x02614f88(pSVar27.m_Items + (long)(int)uVar1 * 2,0);
													}
													else {
														System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.AddWithResize(pSStack_338,item, *(MethodInfo_345EC5C **)(*(long *)(pMVar24 + 0x38) + 0x58));
													}
													goto LAB_029b48e0;
												}
											}
											break;
										}
										if (pUVar16 == null) break;
										UVar54 = UnityEngine_Transform.get_localPosition(pUVar16);
										UVar53 = UnityEngine_Transform.get_localRotation(pUVar16);
										UVar55 = UnityEngine_Transform.get_localScale(pUVar16);
										auStack_290 = UVar54._0_8_;
										pSStack_288 =  CONCAT44(pSStack_288._4_4_,UVar54.z);
										pSStack_248 = UVar55._0_8_;
										uStack_240 = CONCAT44(uStack_240._4_4_,UVar55.z);
										auStack_170._0_4_ = UVar53.x;
										auStack_170._4_4_ = UVar53.y;
										auStack_170._8_4_ = UVar53.z;
										auStack_170._12_4_ = UVar53.w;
										UnityEngine_Matrix4x4.Internal_TRS(auStack_108, auStack_290, auStack_170, &pSStack_248);
										pCVar17 = this.wearFit;
										pSVar22 =  func_0x02615454(System_Func<Vector3,_Vector3>_TypeInfo);
										pMVar24 = 0x0;
										System_Func<Vector3,_Vector3>.ctor(pSVar22,pCVar17, (longlong)Method_Courtwork_CourtworkPlayerSkin_WearFit_Map__, 0x0);
										pCVar17 = this.wearFit;
										if (pCVar17 == null) break;
										uVar48 = (pCVar17.eM).x;
										uVar49 = (pCVar17.eM).y;
										uVar50 = (pCVar17.eA).x;
										uVar51 = (pCVar17.eA).y;
										fVar37 = (pCVar17.eM).z;
										fVar43 = (pCVar17.eA).z;
										if (!bVar15) {
											if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar15 = true;
										}
										scale.x = (float)uVar48 / (float)uVar50;
										pSStack_228 =  auStack_100._0_8_;
										pSStack_230 = auStack_108;
										pSStack_218 = auStack_100._16_8_;
										pUStack_220 = auStack_100._8_8_;
										pSStack_208 = uStack_e0;
										pSStack_210 =  auStack_100._24_8_;
										pSStack_1f8 = uStack_d0;
										pSStack_200 = uStack_d8;
										scale.z = fVar37 / fVar43;
										scale.y = (float)uVar49 / (float)uVar51;
										pUStack_190 = Courtwork_CourtworkPlayerSkin.MakeFit(pUVar21,&pSStack_230,pSVar22, scale,pMVar24);
										if (this.wearOrig == null) break;
										System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item( this.wearOrig,x,pUVar21,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
										if (this.wearMade == null) break;
										System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item( this.wearMade,pUVar21, pUStack_190,  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_set_Item__);
										if (this.wearMadeSet == null) break;
										System_Collections_Generic_HashSet<__Canon>.Add(this.wearMadeSet, pUStack_190,  Method_System_Collections_Generic_HashSet<Mesh>_Add__);
									}
									UnityEngine_MeshFilter.set_sharedMesh(x,pUStack_190);
								}
							}
						}
					}
		LAB_029b48e0:
					__this_01 = this.wearKids;
					iVar34 = iVar34 + 1;
				} while (__this_01 != null);
			}
		LAB_029b52d0:
			ThrowNullReferenceException();
		}
		LAB_029b3090:
		fVar37 = this.wearScale;
		if (0.0 < fVar37) {
			fVar43 = ABS(fVar37);
			if (fVar43 <= 1.0) {
				fVar43 = 1.0;
			}
			fVar45 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
			fVar40 = fVar43 * 1e-06;
			if (fVar43 * 1e-06 <= fVar45) {
				fVar40 = fVar45;
			}
			if (fVar40 <= ABS(1.0 - fVar37)) {
				if (pUVar16 != null) {
					UVar54 = UnityEngine_Transform.get_position(pUVar16);
					auStack_170._12_4_ = UVar54.y;
					auStack_170._16_4_ = UVar54.x;
					UVar53 = UnityEngine_Transform.get_rotation(pUVar16);
					if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UVar55 = SunsetCourt_CourtworkAvatar.get_SheetEyeFromHead();
					if (this.model != null) {
						UVar56 = UnityEngine_Transform.get_lossyScale(this.model);
						fVar37 = UVar56.y;
						point.x = UVar55.x * fVar37;
						point.y = UVar55.y * fVar37;
						point.z = UVar55.z * fVar37;
						UVar55 = UnityEngine_Quaternion.op_Multiply(UVar53,point);
						position.z = UVar54.z + UVar55.z;
						position.x = (float)auStack_170._16_4_ + UVar55.x;
						position.y = (float)auStack_170._12_4_ + UVar55.y;
						UVar54 = UnityEngine_Transform.InverseTransformPoint(pUVar16,position);
						uVar38 = (this.wearOffset).x;
						uVar41 = (this.wearOffset).y;
						pIVar46 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
						fVar45 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
						fVar37 = (float)uVar38 - SUB84(pIVar46,0);
						fVar40 = (float)((ulong)pIVar46 >> 0x20);
						fVar43 = (this.wearOffset).z - fVar45;
						if (9.9999994e-11 <= fVar43 * fVar43 + fVar37 * fVar37 + ((float)uVar41 - fVar40) * ((float)uVar41 - fVar40)) {
							UVar53 = UnityEngine_Transform.get_rotation(pUVar16);
							UVar55 = UnityEngine_Quaternion.op_Multiply(UVar53,this.wearOffset);
							if (this.model == null) goto LAB_029b38cc;
							UVar56 = UnityEngine_Transform.get_lossyScale(this.model);
							fVar37 = UVar56.y;
							vector.x = UVar55.x * fVar37;
							vector.z = UVar55.z * fVar37;
							vector.y = UVar55.y * fVar37;
							UVar55 = UnityEngine_Transform.InverseTransformVector(pUVar16,vector);
							fVar45 = UVar55.z;
							fVar40 = UVar55.y;
							auStack_170._16_8_ = CONCAT44(extraout_var,UVar55.x);
							uStack_158 = extraout_var_00;
						}
						else {
							uStack_158._0_4_ = 0.0;
							uStack_158._4_4_ = 0.0;
							auStack_170._16_8_ = pIVar46;
						}
						pSVar18 = UnityEngine_Transform.GetEnumerator(pUVar16);
						auStack_138 = (undefined1  [8])&stack0xffffffffffffffa8;
						auStack_130 = (undefined1  [8])(auStack_100 + 0x18);
						auStack_128 = (undefined1  [8])0x0;
						fStack_120 = (float)((uint)fStack_120 & 0xffffff00);
						do {
							pSStack_58 = pSVar18;
							pSVar25 = pSVar18.klass;
							uVar31 = (ulong)*(ushort *)&pSVar25.field_0x126;
							if (uVar31 != 0) {
								piVar32 = (int *)(*(long *)&pSVar25.field_0x90 + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar32 + -2) == System_Collections_IEnumerator_TypeInfo) {
										ppMVar19 = &pSVar25.vtable[(long)*piVar32 + -1].method;
										goto LAB_029b339c;
									}
									uVar31 = uVar31 - 1;
									piVar32 = piVar32 + 4;
								} while (uVar31 != 0);
							}
							ppMVar19 = (MethodInfo **) func_0x0265150c(pSVar18,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029b339c:
							uVar31 = (*(code *)*ppMVar19)(pSVar18,ppMVar19[1]);
							pSVar18 = pSStack_58;
							if ((uVar31 & 1) == 0) {
								pIVar46 =  func_0x0261508c((auStack_138).klass, System_IDisposable_TypeInfo);
								*(Il2CppClass **)auStack_130 = pIVar46;
								if (pIVar46 == null) goto LAB_029b37a4;
								pIVar26 = pIVar46.image;
								uVar31 = (ulong)*(ushort *)(pIVar26 + 0x126);
								if (uVar31 == 0) goto LAB_029b377c;
								piVar32 = (int *)(*(long *)(pIVar26 + 0x90) + 8);
								goto LAB_029b3764;
							}
							pSVar25 = pSStack_58.klass;
							uVar31 = (ulong)*(ushort *)&pSVar25.field_0x126;
							if (uVar31 != 0) {
								piVar32 = (int *)(*(long *)&pSVar25.field_0x90 + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar32 + -2) == System_Collections_IEnumerator_TypeInfo) {
										ppMVar19 = &pSVar25.vtable[(long)(*piVar32 + 1) + -1].method;
										goto LAB_029b3404;
									}
									uVar31 = uVar31 - 1;
									piVar32 = piVar32 + 4;
								} while (uVar31 != 0);
							}
							ppMVar19 = (MethodInfo **) func_0x0265150c(pSStack_58,System_Collections_IEnumerator_TypeInfo,1);
		LAB_029b3404:
							pUVar16 = (*(code *)*ppMVar19)(pSVar18,ppMVar19[1]);
							if (((byte)pUVar16.klass.field_0x128 < (byte)UnityEngine_Transform_TypeInfo.field_0x128) || (*(UnityEngine_Transform_c **) ((long)pUVar16.klass.rgctx_data + (ulong)(byte)UnityEngine_Transform_TypeInfo.field_0x128 * 8 + -8) != UnityEngine_Transform_TypeInfo)) {
								FUN_026156ac(pUVar16);
							}
							__this_00 = UnityEngine_Object.get_name(pUVar16);
							bVar12 = System_String.StartsWith(__this_00,"HeadWear");
							if ((bVar12) || (bVar12 = System_String.StartsWith(__this_00,"FaceWear"), pSVar18 = pSStack_58, bVar12)) {
								bVar12 = System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.TryGetValue( this.wearRest,pUVar16, &uStack_e0,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_TryGetValue__);
								if (!bVar12) {
									__this_05 = this.wearRest;
									UVar55 = UnityEngine_Transform.get_localPosition(pUVar16);
									UVar56 = UnityEngine_Transform.get_localScale(pUVar16);
									pSStack_150 = 0x0;
									pSStack_148 = 0x0;
									pSStack_140 = 0x0;
									System_ValueTuple<Vector3,_Vector3>.ctor(&pSStack_150,UVar55,UVar56, 0x0);
									uStack_d8 = pSStack_148;
									uStack_e0 = pSStack_150;
									uStack_d0 = pSStack_140;
									pSStack_b8 = pSStack_148;
									auStack_c0 = (undefined1  [8])pSStack_150;
									auStack_b0 = (undefined1  [8])pSStack_140;
									System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_05, pUVar16, auStack_c0,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_set_Item__);
								}
								fVar37 = this.wearScale;
								value_01.x = uStack_d8._4_4_ * fVar37;
								value_01.y = (float)uStack_d0 * fVar37;
								value_01.z = uStack_d0._4_4_ * fVar37;
								UnityEngine_Transform.set_localScale(pUVar16,value_01);
								fVar37 = this.wearScale;
								fVar43 = 1.0 - fVar37;
								value_02.x = (float)auStack_170._16_8_ + UVar54.x * fVar43 + fVar37 * (float)uStack_e0;
								value_02.y = fVar40 + UVar54.y * fVar43 + fVar37 * uStack_e0._4_4_;
								value_02.z = fVar45 + UVar54.z * fVar43 + fVar37 * (float)uStack_d8;
								UnityEngine_Transform.set_localPosition(pUVar16,value_02);
								pSVar18 = pSStack_58;
							}
						} while( true );
					}
				}
		LAB_029b38cc:
				ThrowNullReferenceException();
			}
		}
		return;
		while( true ) {
			fVar47 = UVar54.z - *(float *)&__this_02[3].klass;
			fVar52 = UVar54.y - *(float *)((long)&__this_02[2].monitor + 4);
			fVar44 = UVar54.x - *(float *)&__this_02[2].monitor;
			UVar54 = System_Collections_Generic_List<Vector3>.get_Item(__this_04,iVar34,null);
			iVar34 = iVar34 + 1;
			fVar42 = fVar42 + fVar44 * fVar44;
			fVar39 = fVar39 + fVar52 * fVar52;
			fVar45 = fVar45 + fVar47 * fVar47;
			fVar40 = fVar40 + fVar44 * (UVar54.x - *(float *)&__this_02[1].klass);
			fVar43 = fVar43 + fVar52 * (UVar54.y - *(float *)((long)&__this_02[1].klass + 4));
			fVar37 = fVar37 + fVar47 * (UVar54.z - *(float *)&__this_02[1].monitor);
			if (__this_03._size <= iVar34) break;
		LAB_029b4d5c:
			UVar54 = System_Collections_Generic_List<Vector3>.get_Item(__this_03,iVar34,null);
			if (__this_04 == null) goto LAB_029b52d0;
		}
		LAB_029b4e00:
		pCVar17 = this.wearFit;
		if (pCVar17 != null) {
			if (fVar42 <= 1e-08) {
				fVar42 = (pCVar17.eM).x / (pCVar17.eA).x;
			}
			else {
				fVar40 = fVar40 / fVar42;
				fVar42 = 0.3;
				if ((0.3 <= fVar40) && (fVar42 = fVar40, 1.6 < fVar40)) {
					fVar42 = 1.6;
				}
			}
			fVar40 = (pCVar17.eM).y;
			fVar44 = (pCVar17.eM).z;
			fVar52 = (pCVar17.eA).y;
			fVar47 = (pCVar17.eA).z;
			*(float *)((long)&__this_02[1].monitor + 4) = fVar42;
			if (fVar39 <= 1e-08) {
				fVar40 = fVar40 / fVar52;
			}
			else {
				fVar43 = fVar43 / fVar39;
				fVar40 = 0.3;
				if ((0.3 <= fVar43) && (fVar40 = fVar43, 1.6 < fVar43)) {
					fVar40 = 1.6;
				}
			}
			*(float *)&__this_02[2].klass = fVar40;
			if (fVar45 <= 1e-08) {
				fVar44 = fVar44 / fVar47;
			}
			else {
				fVar37 = fVar37 / fVar45;
				fVar44 = 0.3;
				if ((0.3 <= fVar37) && (fVar44 = fVar37, 1.6 < fVar37)) {
					fVar44 = 1.6;
				}
			}
			*(float *)((long)&__this_02[2].klass + 4) = fVar44;
			pSVar22 =  func_0x02615454(System_Func<Vector3,_Vector3>_TypeInfo);
			System_Func<Vector3,_Vector3>.ctor(pSVar22,__this_02, (longlong) Method_Courtwork_CourtworkPlayerSkin_<>c__DisplayClass165_0_<ReshapeWear>b__0__, 0x0);
			System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_108,pSStack_338, 0x0);
			pSStack_248 = auStack_1b0;
			uStack_240 = 0;
			cStack_238 = '\0';
			auStack_1b0._8_8_ = auStack_100._0_8_;
			auStack_1b0._0_8_ = auStack_108;
			auStack_1b0._24_8_ = auStack_100._16_8_;
			auStack_1b0._16_8_ = auStack_100._8_8_;
			while (bVar13 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_1b0, 0x0), uVar6 = auStack_1b0._24_8_, uVar5 = auStack_1b0._16_8_, bVar13) {
				pUVar21 = UnityEngine_MeshFilter.get_sharedMesh(auStack_1b0._24_8_);
				UVar54 = UnityEngine_Transform.get_localPosition(uVar5);
				UVar53 = UnityEngine_Transform.get_localRotation(uVar5);
				UVar55 = UnityEngine_Transform.get_localScale(uVar5);
				auStack_c8._4_4_ = UVar55.y;
				auStack_c8._0_4_ = UVar55.x;
				pSStack_b8 = UVar53._4_8_;
				auStack_b0._4_4_ = UVar54.x;
				auStack_b0._0_4_ = UVar53.w;
				auStack_c0._4_4_ = UVar53.x;
				auStack_c0._0_4_ = UVar55.z;
				pMVar24 = 0x0;
				fStack_a8 = UVar54.y;
				fStack_a4 = UVar54.z;
				UnityEngine_Matrix4x4.Internal_TRS(auStack_108,(auStack_b0 + 4), (auStack_c0 + 4),auStack_c8);
				pSStack_258 = uStack_d0;
				pSStack_260 = uStack_d8;
				pSStack_278 = auStack_100._16_8_;
				pUStack_280 = auStack_100._8_8_;
				pSStack_268 = uStack_e0;
				pSStack_270 =  auStack_100._24_8_;
				UVar54 = *((long)&__this_02[1].monitor + 4);
				pSStack_288 =  auStack_100._0_8_;
				auStack_290 = auStack_108;
				if (!bVar15) {
					if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar15 = true;
				}
				pSStack_2c8 = pSStack_288;
				pSStack_2d0 = auStack_290;
				pSStack_2b8 = pSStack_278;
				pUStack_2c0 = pUStack_280;
				pSStack_2a8 = pSStack_268;
				pSStack_2b0 = pSStack_270;
				pSStack_298 = pSStack_258;
				pSStack_2a0 = pSStack_260;
				value_00 = Courtwork_CourtworkPlayerSkin.MakeFit(pUVar21,&pSStack_2d0,pSVar22,UVar54,pMVar24);
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearOrig, uVar6,pUVar21,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearMade, pUVar21,value_00,  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_set_Item__);
				System_Collections_Generic_HashSet<__Canon>.Add(this.wearMadeSet, value_00, Method_System_Collections_Generic_HashSet<Mesh>_Add__);
				UnityEngine_MeshFilter.set_sharedMesh(uVar6,value_00);
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(pSStack_248,null);
			if (cStack_238 == '\0') {
		LAB_029b50d4:
				if ((this.tick & 0x3f) != 0) {
					return;
				}
				if ((this.wearOrig == null) || (pSVar20 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Keys( this.wearOrig,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_get_Keys__), pSVar20 == null)) goto LAB_029b52d0;
				System_Collections_Generic_Dictionary_KeyCollection<__Canon,___Canon>.GetEnumerator( auStack_290,pSVar20,null);
				auStack_1d0._8_8_ = pSStack_288;
				auStack_1d0._0_8_ = auStack_290;
				pSVar33 = 0x0;
				auStack_1d0._16_8_ = pUStack_280;
				pSStack_288 = 0x0;
				pUStack_280 = ((ulong)pUStack_280 & 0xffffffffffffff00);
				auStack_290 = (undefined1  [8])auStack_1d0;
				while (bVar15 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_1d0,null), uVar5 = auStack_1d0._16_8_, pSVar4 = pSStack_288, bVar15) {
					if (!bVar12) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar12 = true;
					}
					bVar15 = UnityEngine_Object.op_Equality(uVar5,null);
					if (bVar15) {
						if (pSVar33 == null) {
							pSVar33 =  func_0x02615454(System_Collections_Generic_List<MeshFilter>_TypeInfo);
							System_Collections_Generic_List<__Canon>.ctor(pSVar33, Method_System_Collections_Generic_List<MeshFilter>__ctor__);
						}
						pMVar24 = Method_System_Collections_Generic_List<MeshFilter>_Add__;
						pSVar27 = pSVar33._items;
						pSVar33._version = pSVar33._version + 1;
						if (pSVar27 == null) goto LAB_029b538c;
						uVar1 = pSVar33._size;
						if (uVar1 < (uint)pSVar27.Length) {
							pSVar33._size = uVar1 + 1;
							pSVar27[(int)uVar1] = uVar5;
							func_0x02614f88(pSVar27.m_Items + (int)uVar1,uVar5);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pSVar33,uVar5, *(MethodInfo_35D41F4 **)(*(long *)(pMVar24 + 0x38) + 0x58));
						}
					}
				}
				System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_290,null);
				if (pSVar4 != null) {
					func_0x0261545c(pSVar4);
		LAB_029b538c:
					ThrowNullReferenceException();
				}
				if ((char)pUStack_280 == '\0') {
					if (pSVar33 != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_1e8,pSVar33, 0x0);
						pSStack_288 = 0x0;
						pUStack_280 = ((ulong)pUStack_280 & 0xffffffffffffff00);
						auStack_290 = (undefined1  [8])auStack_1e8;
						while (bVar12 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_1e8, 0x0), bVar12) {
							System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.wearOrig, auStack_1e8._16_8_,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_Remove__);
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_290, 0x0);
						if ((char)pUStack_280 != '\0') goto LAB_029b52cc;
					}
					return;
				}
			}
		LAB_029b52cc:
			FUN_0264fc44();
		}
		goto LAB_029b52d0;
		while( true ) {
			uVar31 = uVar31 - 1;
			piVar32 = piVar32 + 4;
			if (uVar31 == 0) break;
		LAB_029b3764:
			if (*(System_IDisposable_c **)(piVar32 + -2) == System_IDisposable_TypeInfo) {
				pIVar26 = pIVar26 + (long)*piVar32 * 0x10 + 0x130;
				goto LAB_029b3798;
			}
		}
		LAB_029b377c:
		pIVar26 = (Il2CppImage *)func_0x0265150c(pIVar46,System_IDisposable_TypeInfo,0);
		LAB_029b3798:
		(**(code **)pIVar26)(pIVar46,*(undefined8 *)(pIVar26 + 8));
		LAB_029b37a4:
		if (auStack_128 == (undefined1  [8])0x0) {
			if (fStack_120._0_1_ == '\0') {
				if ((this.tick & 0x3f) != 0) {
					return;
				}
				if ((this.wearRest != null) && (pSVar20 = System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.get_Keys( this.wearRest,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_get_Keys__), pSVar20 != null))
				{
					System_Collections_Generic_Dictionary_KeyCollection<__Canon,_ValueTuple<Vector3,_Vector3>>.GetEnumerator(auStack_138,pSVar20,null);
					auStack_100._8_8_ = auStack_130;
					auStack_100._0_8_ = auStack_138;
					pSVar33 = 0x0;
					auStack_100._16_8_ = auStack_128;
					auStack_130._0_4_ = 0.0;
					auStack_130._4_4_ = 0.0;
					auStack_128 = (undefined1  [8])((ulong)auStack_128 & 0xffffffffffffff00);
					auStack_138 = (undefined1  [8])auStack_100;
					while( true ) {
						do {
							bVar12 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,_ValueTuple<Vector3,_Vector3>>.MoveNext(auStack_100,null);
							uVar5 = auStack_100._16_8_;
							if (!bVar12) {
								func_0x022edfd4(auStack_138);
								if (pSVar33 == null) {
									return;
								}
								System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_118,pSVar33, 0x0);
								auStack_130._0_4_ = 0.0;
								auStack_130._4_4_ = 0.0;
								auStack_128 = (undefined1  [8])((ulong)auStack_128 & 0xffffffffffffff00);
								auStack_138 = (undefined1  [8])auStack_118;
								while( true ) {
									bVar12 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_118, 0x0);
									if (!bVar12) {
										func_0x022edd70(auStack_138);
										return;
									}
									if (this.wearRest == null) break;
									System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.Remove(this.wearRest,auStack_108,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_Remove__);
								}
								ThrowNullReferenceException();
							}
							bVar12 = UnityEngine_Object.op_Equality(auStack_100._16_8_, 0x0);
						} while (!bVar12);
						if (pSVar33 == null) {
							pSVar33 =  func_0x02615454(System_Collections_Generic_List<Transform>_TypeInfo);
							System_Collections_Generic_List<__Canon>.ctor(pSVar33, Method_System_Collections_Generic_List<Transform>__ctor__);
						}
						pMVar24 = Method_System_Collections_Generic_List<Transform>_Add__;
						pSVar27 = pSVar33._items;
						pSVar33._version = pSVar33._version + 1;
						if (pSVar27 == null) break;
						uVar1 = pSVar33._size;
						if (uVar1 < (uint)pSVar27.Length) {
							pSVar33._size = uVar1 + 1;
							pSVar27[(int)uVar1] = uVar5;
							func_0x02614f88(pSVar27.m_Items + (int)uVar1,uVar5);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pSVar33,uVar5, *(MethodInfo_35D41F4 **)(*(long *)(pMVar24 + 0x38) + 0x58));
						}
					}
					ThrowNullReferenceException();
				}
				goto LAB_029b38cc;
			}
		}
		else {
			func_0x0261545c();
		}
		FUN_0264fc44();
	}

	private void RefreshWearKids(Transform gHead)
	{
		UnityEngine_Transform_o **ppUVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		System_String_o *__this_00;
		UnityEngine_MeshFilter_o *item;
		System_Collections_Generic_List_Transform__o *pSVar8;
		System_Collections_Generic_List_bool__o *pSVar9;
		System_Collections_Generic_List_MeshFilter__o *pSVar10;
		UnityEngine_Transform_array *pUVar11;
		System_Boolean_array *pSVar12;
		UnityEngine_MeshFilter_array *pUVar13;
		UnityEngine_Transform_o *pUVar14;

		pUVar14 = this.wearKidsOf;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		ppUVar1 = &this.wearKidsOf;
		bVar4 = UnityEngine_Object.op_Equality(pUVar14,gHead);
		if (bVar4) {
			if (gHead == null) goto LAB_029b59d0;
			iVar7 = this.wearKidsCount;
			iVar6 = UnityEngine_Transform.get_childCount(gHead);
			if ((iVar7 == iVar6) && ((this.tick & 0x3f) != 0)) {
				return;
			}
			*ppUVar1 = gHead;
			func_0x02614f88(ppUVar1,gHead);
		}
		else {
			*ppUVar1 = gHead;
			func_0x02614f88(ppUVar1,gHead);
			if (gHead == null) goto LAB_029b59d0;
		}
		iVar7 = UnityEngine_Transform.get_childCount(gHead);
		pSVar8 = this.wearKids;
		this.wearKidsCount = iVar7;
		if (pSVar8 != null) {
			iVar7 = pSVar8._size;
			pSVar8._size = 0;
			pSVar8._version = pSVar8._version + 1;
			if (0 < iVar7) {
				System_Array.Clear(pSVar8._items,0,iVar7);
			}
			pSVar9 = this.wearKidFace;
			if (pSVar9 != null) {
				pSVar9._size = 0;
				pSVar9._version = pSVar9._version + 1;
				pSVar10 = this.wearKidMf;
				if (pSVar10 != null) {
					iVar7 = pSVar10._size;
					pSVar10._size = 0;
					pSVar10._version = pSVar10._version + 1;
					if (0 < iVar7) {
						System_Array.Clear(pSVar10._items,0,iVar7);
					}
					if (0 < this.wearKidsCount) {
						iVar7 = 0;
						do {
							pUVar14 = UnityEngine_Transform.GetChild(gHead,iVar7);
							if ((pUVar14 == null) || (__this_00 = UnityEngine_Object.get_name(pUVar14), __this_00 == null)) goto LAB_029b59d0;
							bVar4 = System_String.StartsWith(__this_00,"FaceWear");
							bVar5 = System_String.StartsWith(__this_00,"HeadWear");
							pMVar3 = Method_System_Collections_Generic_List<Transform>_Add__;
							if ((bVar5) || (bVar4)) {
								pSVar8 = this.wearKids;
								if (pSVar8 == null) goto LAB_029b59d0;
								pUVar11 = pSVar8._items;
								pSVar8._version = pSVar8._version + 1;
								if (pUVar11 == null) goto LAB_029b59d0;
								uVar2 = pSVar8._size;
								if (uVar2 < (uint)pUVar11.Length) {
									pSVar8._size = uVar2 + 1;
									if ((uint)pUVar11.Length <= uVar2) goto LAB_029b59d4;
									pUVar11[(int)uVar2] = pUVar14;
									func_0x02614f88(pUVar11.m_Items + (int)uVar2,pUVar14);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8, pUVar14, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pMVar3 = Method_System_Collections_Generic_List<bool>_Add__;
								pSVar9 = this.wearKidFace;
								if (pSVar9 == null) goto LAB_029b59d0;
								pSVar12 = pSVar9._items;
								pSVar9._version = pSVar9._version + 1;
								if (pSVar12 == null) goto LAB_029b59d0;
								uVar2 = pSVar9._size;
								if (uVar2 < (uint)pSVar12.Length) {
									pSVar9._size = uVar2 + 1;
									if ((uint)pSVar12.Length <= uVar2) goto LAB_029b59d4;
									pSVar12[(int)uVar2] = bVar4;
								}
								else {
									System_Collections_Generic_List<bool>.AddWithResize(pSVar9,bVar4,*(MethodInfo_3493734 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pSVar10 = this.wearKidMf;
								item =  UnityEngine_Component.GetComponent<__Canon>(pUVar14,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
								pMVar3 = Method_System_Collections_Generic_List<MeshFilter>_Add__;
								if (pSVar10 == null) goto LAB_029b59d0;
								pUVar13 = pSVar10._items;
								pSVar10._version = pSVar10._version + 1;
								if (pUVar13 == null) goto LAB_029b59d0;
								uVar2 = pSVar10._size;
								if (uVar2 < (uint)pUVar13.Length) {
									pSVar10._size = uVar2 + 1;
									if ((uint)pUVar13.Length <= uVar2) {
		LAB_029b59d4:
										ThrowIndexOutOfRangeException();
									}
									pUVar13[(int)uVar2] = item;
									func_0x02614f88();
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar10,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
							}
							iVar7 = iVar7 + 1;
						} while (iVar7 < this.wearKidsCount);
					}
					return;
				}
			}
		}
		LAB_029b59d0:
		ThrowNullReferenceException();
	}

	private void ReshapeWear(Transform gHead)
	{
		uint uVar1;
		UnityEngine_Vector3_o value;
		System_ValueTuple___Canon____Canon__o item;
		UnityEngine_Vector3_c *pUVar2;
		MethodInfo *pMVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		System_Collections_Generic_List_Transform__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *pUVar12;
		System_Func_Vector3__Vector3__o *pSVar13;
		Il2CppObject *__this_02;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_Vector3__o *__this_04;
		UnityEngine_Vector3_array *pUVar14;
		UnityEngine_Mesh_o *value_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *__this_05;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar15;
		System_Object_array *pSVar16;
		ulong uVar17;
		UnityEngine_Vector3_array *pUVar18;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		System_Collections_Generic_List_T__o *__this_06;
		int iVar20;
		Courtwork_CourtworkPlayerSkin_WearFit_o *pCVar21;
		System_Collections_Generic_List_MeshFilter__o *__this_07;
		System_Collections_Generic_HashSet_Mesh__o *__this_08;
		ulong uVar22;
		float *pfVar23;
		float fVar24;
		float fVar25;
		Il2CppClass *pIVar26;
		float fVar27;
		float fVar28;
		ulong uVar29;
		float fVar30;
		float fVar31;
		undefined4 uVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o scale;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Quaternion_o UVar44;
		System_Collections_Generic_List_T__o *pSStack_338;
		Il2CppClass *pIStack_2f0;
		System_Collections_Generic_List_T__c *pSStack_2d0;
		Il2CppClass *pIStack_2c8;
		UnityEngine_Object_o *pUStack_2c0;
		UnityEngine_MeshFilter_o *pUStack_2b8;
		float fStack_2b0;
		float fStack_2ac;
		float fStack_2a8;
		float fStack_2a4;
		float fStack_2a0;
		float fStack_29c;
		float fStack_298;
		float fStack_294;
		undefined1 auStack_290 [8];
		Il2CppClass *pIStack_288;
		UnityEngine_Object_o *pUStack_280;
		UnityEngine_MeshFilter_o *pUStack_278;
		float fStack_270;
		float fStack_26c;
		float fStack_268;
		float fStack_264;
		float fStack_260;
		float fStack_25c;
		float fStack_258;
		float fStack_254;
		System_Collections_Generic_List_Enumerator_T__o *pSStack_248;
		undefined8 uStack_240;
		char cStack_238;
		System_Collections_Generic_List_T__c *pSStack_230;
		Il2CppClass *pIStack_228;
		UnityEngine_MeshFilter_o *pUStack_218;
		float fStack_210;
		float fStack_20c;
		float fStack_208;
		float fStack_204;
		float fStack_200;
		float fStack_1fc;
		float fStack_1f8;
		float fStack_1f4;
		undefined1 auStack_1e8 [24];
		undefined1 auStack_1d0 [32];
		undefined1 auStack_1b0 [40];
		Il2CppClass *pIStack_188;
		float fStack_180;
		float fStack_17c;
		undefined8 uStack_178;
		UnityEngine_Matrix4x4_o UStack_170;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Quaternion_o UStack_124;
		UnityEngine_Vector3_o UStack_114;
		undefined1 auStack_108 [8];
		Il2CppClass *pIStack_100;
		char cStack_f8;
		undefined7 uStack_f7;
		UnityEngine_MeshFilter_o *pUStack_f0;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		UnityEngine_Vector3_o UStack_c8;
		UnityEngine_Quaternion_o UStack_bc;
		UnityEngine_Vector3_o UStack_ac;

		pIStack_188 = 0x0;
		fStack_180 = 0.0;
		fStack_17c = 0.0;
		uStack_178._0_4_ = 0.0;
		uStack_178._4_4_ = 0.0;
		auStack_1b0._32_8_ = 0x0;
		auStack_1b0._8_8_ = 0x0;
		auStack_1b0._0_8_ = 0x0;
		auStack_1b0._24_8_ = 0x0;
		auStack_1b0._16_8_ = 0x0;
		auStack_1d0._0_8_ = 0x0;
		auStack_1d0._8_8_ = 0x0;
		auStack_1d0._16_8_ = 0x0;
		auStack_1e8._0_8_ = 0x0;
		auStack_1e8._8_8_ = (void *)0x0;
		auStack_1e8._16_8_ = 0x0;
		Courtwork_CourtworkPlayerSkin.RefreshWearKids(this,gHead,method);
		__this_00 = this.wearKids;
		if (__this_00 != null) {
			pSStack_338 = 0x0;
			bVar10 = false;
			iVar20 = 0;
			bVar11 = false;
			do {
				if (__this_00._size <= iVar20) {
					if (pSStack_338 != null) {
						__this_02 =  func_0x02615454(Courtwork_CourtworkPlayerSkin_<>c__DisplayClass165_0_TypeInfo);
						System_Object.ctor(__this_02);
						pIVar26 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
						fVar38 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
						__this_03 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
						System_Collections_Generic_List<Vector3>.ctor(__this_03, Method_System_Collections_Generic_List<Vector3>__ctor__);
						__this_04 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
						System_Collections_Generic_List<Vector3>.ctor(__this_04, Method_System_Collections_Generic_List<Vector3>__ctor__);
						System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_108,pSStack_338, 0x0);
						auStack_1b0._8_8_ = pIStack_100;
						auStack_1b0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
						pIStack_100 = 0x0;
						auStack_1b0._0_8_ = auStack_108;
						auStack_1b0._24_8_ = pUStack_f0;
						cStack_f8 = '\0';
						uVar29 = (ulong)pIVar26 >> 0x20;
						fVar37 = fVar38;
						pIStack_2f0 = pIVar26;
						auStack_108 = (undefined1  [8])auStack_1b0;
						do {
							do {
								bVar8 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_1b0, 0x0);
								uVar5 = auStack_1b0._24_8_;
								uVar4 = auStack_1b0._16_8_;
								if (!bVar8) {
									System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
									if (cStack_f8 != '\0') goto LAB_029b52cc;
									if (__this_03 == null) goto LAB_029b52d0;
									if (__this_03._size == 0) {
										return;
									}
									if (__this_02 == null) goto LAB_029b52d0;
									fVar25 = (float)__this_03._size;
									*(float *)&__this_02[3].klass = fVar37 / fVar25;
									__this_02[2].monitor = (void *)CONCAT44((float)((ulong)pIVar26 >> 0x20) / fVar25, SUB84(pIVar26,0) / fVar25);
									fVar37 = (float)__this_03._size;
									*(float *)&__this_02[1].klass = SUB84(pIStack_2f0,0) / fVar37;
									*(float *)((long)&__this_02[1].klass + 4) = (float)uVar29 / fVar37;
									pUVar2 = UnityEngine_Vector3_TypeInfo;
									*(float *)&__this_02[1].monitor = fVar38 / fVar37;
									pIVar19 = pUVar2.interfaceOffsets;
									fVar40 = *(float *)&pIVar19.interfaceType;
									fVar39 = *(float *)((long)&pIVar19.interfaceType + 4);
									fVar31 = (float)pIVar19.offset;
									fVar37 = fVar31;
									fVar38 = fVar39;
									fVar25 = fVar40;
									if (__this_03._size < 1) goto LAB_029b4e00;
									iVar20 = 0;
									goto LAB_029b4d5c;
								}
								UVar42 = UnityEngine_Transform.get_localPosition(auStack_1b0._16_8_);
								UVar44 = UnityEngine_Transform.get_localRotation(uVar4);
								UVar43 = UnityEngine_Transform.get_localScale(uVar4);
								UStack_130.z = UVar43.z;
								UStack_130.y = UVar43.y;
								UStack_130.x = UVar43.x;
								UStack_124.x = UVar44.x;
								UStack_124.y = UVar44.y;
								UStack_124.z = UVar44.z;
								UStack_124.w = UVar44.w;
								UStack_114.x = UVar42.x;
								UStack_114.y = UVar42.y;
								UStack_114.z = UVar42.z;
								UnityEngine_Matrix4x4.Internal_TRS(&UStack_170,&UStack_114,&UStack_124,&UStack_130);
								fVar41 = UStack_170.m23;
								uVar7 = UStack_170._48_8_;
								fVar33 = UStack_170.m22;
								uVar6 = UStack_170._32_8_;
								fVar40 = UStack_170.m21;
								uVar4 = UStack_170._16_8_;
								fVar39 = UStack_170.m20;
								fVar31 = UStack_170.m10;
								fVar25 = UStack_170.m00;
								pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(uVar5);
								pUVar14 = UnityEngine_Mesh.get_vertices(pUVar12);
							} while ((int)pUVar14.Length < 1);
							pIStack_2f0 = ((ulong)pIStack_2f0 & 0xffffffff);
							uVar22 = 0;
							uVar17 = pUVar14.Length & 0xffffffff;
							pfVar23 = &pUVar14[0].z;
							pMVar15 = extraout_x1;
							do {
								fVar24 = ((pfVar23 + -2)).x;
								fVar28 = pfVar23[-1];
								fVar30 = *pfVar23;
								UVar43.x = (float)uVar7 + fVar25 * fVar24 + (float)uVar4 * fVar28 + (float)uVar6 * fVar30;
								fVar27 = SUB84(uVar7,4) + fVar31 * fVar24 + SUB84(uVar4,4) * fVar28 + SUB84(uVar6,4) * fVar30;
								fVar24 = fVar41 + fVar39 * fVar24 + fVar40 * fVar28 + fVar33 * fVar30;
								UVar43.y = fVar27;
								UVar43.z = fVar24;
								UVar42 = Courtwork_CourtworkPlayerSkin_WearFit.Map(this.wearFit,UVar43,pMVar15);
								pMVar15 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pUVar18 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								uVar1 = __this_03._size;
								if (uVar1 < (uint)pUVar18.Length) {
									__this_03._size = uVar1 + 1;
									pUVar18[(int)uVar1].x = UVar43.x;
									pUVar18[(int)uVar1].y = fVar27;
									pUVar18[(int)uVar1].z = fVar24;
									pMVar15 = extraout_x1_00;
								}
								else {
									item_00.y = fVar27;
									item_00.x = UVar43.x;
									item_00.z = fVar24;
									System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,item_00, *(MethodInfo_35C4B08 **)(*(long *)(pMVar15 + 0x38) + 0x58));
									pMVar15 = extraout_x1_01;
								}
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pUVar18 = __this_04._items;
								__this_04._version = __this_04._version + 1;
								uVar1 = __this_04._size;
								if (uVar1 < (uint)pUVar18.Length) {
									__this_04._size = uVar1 + 1;
									pUVar18[(int)uVar1].x = UVar42.x;
									pUVar18[(int)uVar1].y = UVar42.y;
									pUVar18[(int)uVar1].z = UVar42.z;
								}
								else {
									System_Collections_Generic_List<Vector3>.AddWithResize(__this_04,UVar42, *(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
									pMVar15 = extraout_x1_02;
								}
								fVar37 = fVar37 + fVar24;
								uVar22 = uVar22 + 1;
								uVar1 = (uint)pUVar14.Length;
								uVar17 = (ulong)uVar1;
								pfVar23 = pfVar23 + 3;
								pIVar26 =  CONCAT44((float)((ulong)pIVar26 >> 0x20) + fVar27, SUB84(pIVar26,0) + UVar43.x);
								pIStack_2f0 = (ulong)(uint)(SUB84(pIStack_2f0,0) + UVar42.x);
								uVar29 = (ulong)(uint)((float)uVar29 + UVar42.y);
								fVar38 = fVar38 + UVar42.z;
							} while ((long)uVar22 < (long)(int)uVar1);
						} while( true );
					}
					goto LAB_029b50d4;
				}
				__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar20, 0x0);
				if (!bVar11) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar11 = true;
				}
				bVar8 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar8) {
					if (this.wearKidFace == null) break;
					bVar8 = System_Collections_Generic_List<bool>.get_Item(this.wearKidFace,iVar20,null);
					if (this.wearRest == null) break;
					bVar9 = System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.TryGetValue(this.wearRest,__this_01, &pIStack_188,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_TryGetValue__);
					if (bVar9) {
						if (__this_01 == null) break;
						UVar42.z = fStack_180;
						UVar42._0_8_ = pIStack_188;
						UnityEngine_Transform.set_localPosition(__this_01,UVar42);
						value.y = (float)uStack_178;
						value.z = uStack_178._4_4_;
						value.x = fStack_17c;
						UnityEngine_Transform.set_localScale(__this_01,value);
						if (this.wearRest ==  0x0) break;
						System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.Remove(this.wearRest, __this_01,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_Remove__);
					}
					if (this.wearKidMf == null) break;
					x =  System_Collections_Generic_List<__Canon>.get_Item(this.wearKidMf,iVar20, 0x0);
					bVar9 = UnityEngine_Object.op_Equality(x,null);
					if (bVar9) {
						if (__this_01 == null) break;
						__this_07 = this.wearKidMf;
						x =  UnityEngine_Component.GetComponent<__Canon>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
						if (__this_07 == null) break;
						System_Collections_Generic_List<__Canon>.set_Item(__this_07,iVar20,x, 0x0);
					}
					bVar9 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar9) {
						if (x == null) break;
						x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
						bVar9 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar9) {
							__this_08 = this.wearMadeSet;
							pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
							if (__this_08 == null) break;
							bVar9 = System_Collections_Generic_HashSet<__Canon>.Contains(__this_08, pUVar12,  Method_System_Collections_Generic_HashSet<Mesh>_Contains__);
							if (!bVar9) {
								pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
								if (this.wearMade == null) break;
								bVar9 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue( this.wearMade,pUVar12, (System___Canon_o **)(auStack_1b0 + 0x20),  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_TryGetValue__);
								if (bVar9) {
									if (this.wearOrig == null) break;
									System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearOrig,x,pUVar12,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
								}
								else {
									if (bVar8) {
										if (pSStack_338 == null) {
											pSStack_338 =  func_0x02615454(System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>_TypeInfo);
											System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.ctor(pSStack_338,  Method_System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>__ctor__);
										}
										pIStack_100 = 0x0;
										auStack_108 = (undefined1  [8])0x0;
										System_ValueTuple<__Canon,___Canon>.ctor(auStack_108, __this_01,x, 0x0);
										pMVar15 = Method_System_Collections_Generic_List<ValueTuple<Transform,_MeshFilter>>_Add__;
										if (pSStack_338 != null) {
											pSVar16 = pSStack_338._items;
											item.Item2 = pIStack_100;
											item.Item1 = auStack_108;
											pSStack_338._version = pSStack_338._version + 1;
											if (pSVar16 != null) {
												uVar1 = pSStack_338._size;
												if (uVar1 < (uint)pSVar16.Length) {
													pSStack_338._size = uVar1 + 1;
													pSVar16[(long)(int)uVar1 * 2] = auStack_108;
													pSVar16[(long)(int)uVar1 * 2 + 1] = pIStack_100;
													func_0x02614f88(pSVar16.m_Items + (long)(int)uVar1 * 2,0);
												}
												else {
													System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.AddWithResize(pSStack_338,item, *(MethodInfo_345EC5C **)(*(long *)(pMVar15 + 0x38) + 0x58));
												}
												goto LAB_029b48e0;
											}
										}
										break;
									}
									if (__this_01 == null) break;
									UVar42 = UnityEngine_Transform.get_localPosition(__this_01);
									UVar44 = UnityEngine_Transform.get_localRotation(__this_01);
									UVar43 = UnityEngine_Transform.get_localScale(__this_01);
									auStack_290 = UVar42._0_8_;
									pIStack_288 = CONCAT44(pIStack_288._4_4_,UVar42.z);
									pSStack_248 = UVar43._0_8_;
									uStack_240 = CONCAT44(uStack_240._4_4_,UVar43.z);
									UStack_170.m00 = UVar44.x;
									UStack_170.m10 = UVar44.y;
									UStack_170.m20 = UVar44.z;
									UStack_170.m30 = UVar44.w;
									UnityEngine_Matrix4x4.Internal_TRS(auStack_108, auStack_290, &UStack_170, &pSStack_248);
									pCVar21 = this.wearFit;
									pSVar13 =  func_0x02615454(System_Func<Vector3,_Vector3>_TypeInfo);
									pMVar15 = 0x0;
									System_Func<Vector3,_Vector3>.ctor(pSVar13,pCVar21, (longlong)Method_Courtwork_CourtworkPlayerSkin_WearFit_Map__, 0x0);
									pCVar21 = this.wearFit;
									if (pCVar21 == null) break;
									uVar32 = (pCVar21.eM).x;
									uVar34 = (pCVar21.eM).y;
									uVar35 = (pCVar21.eA).x;
									uVar36 = (pCVar21.eA).y;
									fVar37 = (pCVar21.eM).z;
									fVar38 = (pCVar21.eA).z;
									if (!bVar10) {
										if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar10 = true;
									}
									scale.x = (float)uVar32 / (float)uVar35;
									pIStack_228 = pIStack_100;
									pSStack_230 = auStack_108;
									pUStack_218 = pUStack_f0;
									fStack_208 = fStack_e0;
									fStack_204 = fStack_dc;
									fStack_210 = fStack_e8;
									fStack_20c = fStack_e4;
									fStack_1f8 = fStack_d0;
									fStack_1f4 = fStack_cc;
									fStack_200 = fStack_d8;
									fStack_1fc = fStack_d4;
									scale.z = fVar37 / fVar38;
									scale.y = (float)uVar34 / (float)uVar36;
									auStack_1b0._32_8_ = Courtwork_CourtworkPlayerSkin.MakeFit(pUVar12,&pSStack_230,pSVar13,scale, pMVar15);
									if (this.wearOrig == null) break;
									System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearOrig,x,pUVar12,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
									if (this.wearMade == null) break;
									System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearMade,pUVar12,auStack_1b0._32_8_,  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_set_Item__);
									if (this.wearMadeSet == null) break;
									System_Collections_Generic_HashSet<__Canon>.Add(this.wearMadeSet, auStack_1b0._32_8_,  Method_System_Collections_Generic_HashSet<Mesh>_Add__);
								}
								UnityEngine_MeshFilter.set_sharedMesh(x,auStack_1b0._32_8_);
							}
						}
					}
				}
		LAB_029b48e0:
				__this_00 = this.wearKids;
				iVar20 = iVar20 + 1;
			} while (__this_00 != null);
		}
		goto LAB_029b52d0;
		while( true ) {
			fVar41 = UVar42.z - *(float *)&__this_02[3].klass;
			fVar24 = UVar42.y - *(float *)((long)&__this_02[2].monitor + 4);
			fVar33 = UVar42.x - *(float *)&__this_02[2].monitor;
			UVar42 = System_Collections_Generic_List<Vector3>.get_Item(__this_04,iVar20,null);
			iVar20 = iVar20 + 1;
			fVar40 = fVar40 + fVar33 * fVar33;
			fVar39 = fVar39 + fVar24 * fVar24;
			fVar31 = fVar31 + fVar41 * fVar41;
			fVar25 = fVar25 + fVar33 * (UVar42.x - *(float *)&__this_02[1].klass);
			fVar38 = fVar38 + fVar24 * (UVar42.y - *(float *)((long)&__this_02[1].klass + 4));
			fVar37 = fVar37 + fVar41 * (UVar42.z - *(float *)&__this_02[1].monitor);
			if (__this_03._size <= iVar20) break;
		LAB_029b4d5c:
			UVar42 = System_Collections_Generic_List<Vector3>.get_Item(__this_03,iVar20,null);
			if (__this_04 == null) goto LAB_029b52d0;
		}
		LAB_029b4e00:
		pCVar21 = this.wearFit;
		if (pCVar21 != null) {
			if (fVar40 <= 1e-08) {
				fVar40 = (pCVar21.eM).x / (pCVar21.eA).x;
			}
			else {
				fVar25 = fVar25 / fVar40;
				fVar40 = 0.3;
				if ((0.3 <= fVar25) && (fVar40 = fVar25, 1.6 < fVar25)) {
					fVar40 = 1.6;
				}
			}
			fVar25 = (pCVar21.eM).y;
			fVar33 = (pCVar21.eM).z;
			fVar24 = (pCVar21.eA).y;
			fVar41 = (pCVar21.eA).z;
			*(float *)((long)&__this_02[1].monitor + 4) = fVar40;
			if (fVar39 <= 1e-08) {
				fVar25 = fVar25 / fVar24;
			}
			else {
				fVar38 = fVar38 / fVar39;
				fVar25 = 0.3;
				if ((0.3 <= fVar38) && (fVar25 = fVar38, 1.6 < fVar38)) {
					fVar25 = 1.6;
				}
			}
			*(float *)&__this_02[2].klass = fVar25;
			if (fVar31 <= 1e-08) {
				fVar33 = fVar33 / fVar41;
			}
			else {
				fVar37 = fVar37 / fVar31;
				fVar33 = 0.3;
				if ((0.3 <= fVar37) && (fVar33 = fVar37, 1.6 < fVar37)) {
					fVar33 = 1.6;
				}
			}
			*(float *)((long)&__this_02[2].klass + 4) = fVar33;
			pSVar13 =  func_0x02615454(System_Func<Vector3,_Vector3>_TypeInfo);
			System_Func<Vector3,_Vector3>.ctor(pSVar13,__this_02, (longlong) Method_Courtwork_CourtworkPlayerSkin_<>c__DisplayClass165_0_<ReshapeWear>b__0__, 0x0);
			System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_108,pSStack_338, 0x0);
			auStack_1b0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
			pSStack_248 = auStack_1b0;
			uStack_240 = 0;
			cStack_238 = '\0';
			auStack_1b0._8_8_ = pIStack_100;
			auStack_1b0._0_8_ = auStack_108;
			auStack_1b0._24_8_ = pUStack_f0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_1b0, 0x0), uVar5 = auStack_1b0._24_8_, uVar4 = auStack_1b0._16_8_, bVar8) {
				pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(auStack_1b0._24_8_);
				UVar42 = UnityEngine_Transform.get_localPosition(uVar4);
				UVar44 = UnityEngine_Transform.get_localRotation(uVar4);
				UVar43 = UnityEngine_Transform.get_localScale(uVar4);
				UStack_c8.z = UVar43.z;
				UStack_c8.y = UVar43.y;
				UStack_c8.x = UVar43.x;
				pMVar15 = 0x0;
				UStack_bc.x = UVar44.x;
				UStack_bc.y = UVar44.y;
				UStack_bc.z = UVar44.z;
				UStack_bc.w = UVar44.w;
				UStack_ac.x = UVar42.x;
				UStack_ac.y = UVar42.y;
				UStack_ac.z = UVar42.z;
				UnityEngine_Matrix4x4.Internal_TRS(auStack_108,&UStack_ac,&UStack_bc,&UStack_c8);
				pUStack_280 = CONCAT71(uStack_f7,cStack_f8);
				fStack_258 = fStack_d0;
				fStack_254 = fStack_cc;
				fStack_260 = fStack_d8;
				fStack_25c = fStack_d4;
				pUStack_278 = pUStack_f0;
				fStack_268 = fStack_e0;
				fStack_264 = fStack_dc;
				fStack_270 = fStack_e8;
				fStack_26c = fStack_e4;
				UVar42 = *((long)&__this_02[1].monitor + 4);
				pIStack_288 = pIStack_100;
				auStack_290 = auStack_108;
				if (!bVar10) {
					if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar10 = true;
				}
				pIStack_2c8 = pIStack_288;
				pSStack_2d0 = auStack_290;
				pUStack_2b8 = pUStack_278;
				pUStack_2c0 = pUStack_280;
				fStack_2a8 = fStack_268;
				fStack_2a4 = fStack_264;
				fStack_2b0 = fStack_270;
				fStack_2ac = fStack_26c;
				fStack_298 = fStack_258;
				fStack_294 = fStack_254;
				fStack_2a0 = fStack_260;
				fStack_29c = fStack_25c;
				value_00 = Courtwork_CourtworkPlayerSkin.MakeFit(pUVar12,&pSStack_2d0,pSVar13,UVar42,pMVar15);
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearOrig, uVar5,pUVar12,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(this.wearMade, pUVar12,value_00,  Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>_set_Item__);
				System_Collections_Generic_HashSet<__Canon>.Add(this.wearMadeSet, value_00, Method_System_Collections_Generic_HashSet<Mesh>_Add__);
				UnityEngine_MeshFilter.set_sharedMesh(uVar5,value_00);
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(pSStack_248,null);
			if (cStack_238 == '\0') {
		LAB_029b50d4:
				if ((this.tick & 0x3f) != 0) {
					return;
				}
				if ((this.wearOrig == null) || (__this_05 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Keys( this.wearOrig,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_get_Keys__), __this_05 == null)) goto LAB_029b52d0;
				System_Collections_Generic_Dictionary_KeyCollection<__Canon,___Canon>.GetEnumerator( auStack_290,__this_05,null);
				auStack_1d0._8_8_ = pIStack_288;
				auStack_1d0._0_8_ = auStack_290;
				__this_06 = 0x0;
				auStack_1d0._16_8_ = pUStack_280;
				pIStack_288 = 0x0;
				pUStack_280 = ((ulong)pUStack_280 & 0xffffffffffffff00);
				auStack_290 = (undefined1  [8])auStack_1d0;
				while (bVar10 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_1d0,null), uVar4 = auStack_1d0._16_8_, pIVar26 = pIStack_288, bVar10) {
					if (!bVar11) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar11 = true;
					}
					bVar10 = UnityEngine_Object.op_Equality(uVar4,null);
					if (bVar10) {
						if (__this_06 == null) {
							__this_06 =  func_0x02615454(System_Collections_Generic_List<MeshFilter>_TypeInfo);
							System_Collections_Generic_List<__Canon>.ctor(__this_06,  Method_System_Collections_Generic_List<MeshFilter>__ctor__);
						}
						pMVar15 = Method_System_Collections_Generic_List<MeshFilter>_Add__;
						pSVar16 = __this_06._items;
						__this_06._version = __this_06._version + 1;
						if (pSVar16 == null) goto LAB_029b538c;
						uVar1 = __this_06._size;
						if (uVar1 < (uint)pSVar16.Length) {
							__this_06._size = uVar1 + 1;
							pSVar16[(int)uVar1] = uVar4;
							func_0x02614f88(pSVar16.m_Items + (int)uVar1,uVar4);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(__this_06,uVar4, *(MethodInfo_35D41F4 **)(*(long *)(pMVar15 + 0x38) + 0x58));
						}
					}
				}
				System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_290,null);
				if (pIVar26 != null) {
					func_0x0261545c(pIVar26);
		LAB_029b538c:
					ThrowNullReferenceException();
				}
				if ((char)pUStack_280 == '\0') {
					if (__this_06 != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_1e8,__this_06, 0x0);
						pIStack_288 = 0x0;
						pUStack_280 = ((ulong)pUStack_280 & 0xffffffffffffff00);
						auStack_290 = (undefined1  [8])auStack_1e8;
						while (bVar11 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_1e8, 0x0), bVar11) {
							System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.wearOrig, auStack_1e8._16_8_,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_Remove__);
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_290, 0x0);
						if ((char)pUStack_280 != '\0') goto LAB_029b52cc;
					}
					return;
				}
			}
		LAB_029b52cc:
			FUN_0264fc44();
		}
		LAB_029b52d0:
		ThrowNullReferenceException();
	}

	private static Mesh MakeFit(Mesh src, Matrix4x4 toHead, Func<Vector3, Vector3> map, Vector3 scale)
	{
		uint uVar1;
		UnityEngine_Object_o *this;
		System_String_o *pSVar2;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector3_array *value_00;
		int iVar3;
		ulong uVar4;
		ulong uVar5;
		float *pfVar6;
		float fVar7;
		float fVar9;
		Il2CppClass *pIVar8;
		float fVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Matrix4x4_o UStack_e0;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this =  UnityEngine_Object.Instantiate<__Canon>(src, Method_UnityEngine_Object_Instantiate<Mesh>__);
		if (src != null) {
			pSVar2 = UnityEngine_Object.get_name(src);
			pSVar2 = System_String.Concat(pSVar2," (fit)");
			if (this != null) {
				UnityEngine_Object.set_name(this,pSVar2);
				UnityEngine_Object.set_hideFlags(this,0x34);
				UnityEngine_Matrix4x4.Internal_Inverse(&UStack_e0,toHead);
				value = UnityEngine_Mesh.get_vertices(src);
				value_00 = UnityEngine_Mesh.get_normals(src);
				if (value != null) {
					if (0 < (int)value.Length) {
						uVar5 = 0;
						uVar4 = value.Length & 0xffffffff;
						pfVar6 = &value[0].z;
						do {
							if (uVar4 <= uVar5) goto LAB_029b5e58;
							if (map == null) goto LAB_029b5e5c;
							uVar11 = toHead.m10;
							uVar13 = toHead.m11;
							uVar19 = toHead.m12;
							uVar14 = toHead.m13;
							fVar9 = (float)uVar14 + (float)uVar11 * ((pfVar6 + -2)).x + (float)uVar13 * pfVar6[-1] + (float)uVar19 * *pfVar6;
							fVar10 = toHead.m23 + ((pfVar6 + -2)).x * toHead.m20 + pfVar6[-1] * toHead.m21 + *pfVar6 * toHead.m22;
							fVar7 = (float)(*(code *)map.invoke_impl)(map.method_code,map.method);
							if ((uint)value.Length <= uVar5) goto LAB_029b5e58;
							uVar5 = uVar5 + 1;
							((pfVar6 + -2)).x = UStack_e0.m03 + UStack_e0.m02 * fVar10 + UStack_e0.m00 * fVar7 + UStack_e0.m01 * fVar9;
							((pfVar6 + -2)).y = UStack_e0.m13 + UStack_e0.m12 * fVar10 + UStack_e0.m10 * fVar7 + UStack_e0.m11 * fVar9;
							*pfVar6 = UStack_e0.m23 + UStack_e0.m22 * fVar10 + UStack_e0.m20 * fVar7 + UStack_e0.m21 * fVar9;
							uVar1 = (uint)value.Length;
							uVar4 = (ulong)uVar1;
							pfVar6 = pfVar6 + 3;
						} while ((long)uVar5 < (long)(int)uVar1);
					}
					UnityEngine_Mesh.set_vertices(this,value);
					if (value_00 != null) {
						iVar3 = (int)value_00.Length;
						if (iVar3 == (int)value.Length) {
							if (0 < iVar3) {
								uVar5 = 0;
								uVar4 = value_00.Length & 0xffffffff;
								pfVar6 = &value_00[0].z;
								do {
									if (uVar4 <= uVar5) {
		LAB_029b5e58:
										ThrowIndexOutOfRangeException();
									}
									fVar20 = ((pfVar6 + -2)).x;
									fVar22 = pfVar6[-1];
									fVar7 = toHead.m00;
									fVar12 = toHead.m10;
									fVar21 = *pfVar6;
									fVar9 = toHead.m01;
									fVar23 = toHead.m11;
									fVar17 = toHead.m20;
									fVar18 = toHead.m21;
									fVar16 = toHead.m22;
									fVar10 = toHead.m02;
									fVar15 = toHead.m12;
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									fVar7 = (fVar20 * fVar7 + fVar22 * fVar9 + fVar21 * fVar10) / scale.x;
									fVar12 = (fVar20 * fVar12 + fVar22 * fVar23 + fVar21 * fVar15) / scale.y;
									fVar15 = (fVar20 * fVar17 + fVar22 * fVar18 + fVar21 * fVar16) / scale.z;
									fVar9 = UStack_e0.m00 * fVar7 + UStack_e0.m01 * fVar12 + UStack_e0.m02 * fVar15;
									fVar10 = UStack_e0.m10 * fVar7 + UStack_e0.m11 * fVar12 + UStack_e0.m12 * fVar15;
									fVar7 = UStack_e0.m20 * fVar7 + UStack_e0.m21 * fVar12 + UStack_e0.m22 * fVar15;
									fVar12 = SQRT(fVar7 * fVar7 + fVar9 * fVar9 + fVar10 * fVar10);
									if (fVar12 <= 1e-05) {
										pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
										fVar7 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
									}
									else {
										fVar7 = fVar7 / fVar12;
										pIVar8 = CONCAT44(fVar10 / fVar12,fVar9 / fVar12);
									}
									if ((uint)value_00.Length <= uVar5) goto LAB_029b5e58;
									*(Il2CppClass **)(pfVar6 + -2) = pIVar8;
									uVar5 = uVar5 + 1;
									*pfVar6 = fVar7;
									uVar1 = (uint)value_00.Length;
									uVar4 = (ulong)uVar1;
									pfVar6 = pfVar6 + 3;
								} while ((long)uVar5 < (long)(int)uVar1);
							}
							UnityEngine_Mesh.set_normals(this,value_00);
						}
					}
					UnityEngine_Mesh.RecalculateBounds(this);
					return this;
				}
			}
		}
		LAB_029b5e5c:
		ThrowNullReferenceException();
	}

	private void RestoreWear()
	{
		bool bVar1;
		System_Int32_array *x;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *value;
		bool bVar2;
		UnityEngine_Mesh_o *item;
		System_Collections_Generic_HashSet_Mesh__o *__this_00;
		undefined1 auStack_98 [8];
		void *pvStack_90;
		char cStack_88;
		undefined7 uStack_87;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_80;
		int iStack_78;
		int iStack_74;
		undefined1 auStack_70 [8];
		void *pvStack_68;
		System_Int32_array *pSStack_60;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_58;
		undefined8 uStack_50;

		uStack_50._0_4_ = 0;
		uStack_50._4_4_ = 0;
		pvStack_68 = (void *)0x0;
		auStack_70 = (undefined1  [8])0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if (this.wearOrig != null) {
			System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_98, this.wearOrig, 0x0);
			pSStack_60 = CONCAT71(uStack_87,cStack_88);
			bVar1 = false;
			cStack_88 = '\0';
			pvStack_68 = pvStack_90;
			auStack_70 = auStack_98;
			pSStack_58 = pSStack_80;
			uStack_50._0_4_ = iStack_78;
			uStack_50._4_4_ = iStack_74;
			pvStack_90 = (void *)0x0;
			auStack_98 = (undefined1  [8])auStack_70;
			while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_70,null), value = pSStack_58, x = pSStack_60, bVar2) {
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					__this_00 = this.wearMadeSet;
					item = UnityEngine_MeshFilter.get_sharedMesh(x);
					bVar2 = System_Collections_Generic_HashSet<__Canon>.Contains(__this_00, item,  Method_System_Collections_Generic_HashSet<Mesh>_Contains__);
					if (bVar2) {
						UnityEngine_MeshFilter.set_sharedMesh(x,value);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_98, 0x0);
			if (cStack_88 != '\0') {
				FUN_0264fc44();
			}
			if (this.wearOrig != null) {
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.wearOrig, 0x0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void DropWearFit()
	{
		bool bVar1;
		Il2CppObject *x;
		bool bVar2;
		MethodInfo *extraout_x1;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_68;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_50;

		Courtwork_CourtworkPlayerSkin.RestoreWear(this,method);
		if (this.wearMadeSet != null) {
			System_Collections_Generic_HashSet<__Canon>.GetEnumerator(&SStack_68,this.wearMadeSet, 0x0);
			SStack_50._current = CONCAT71(SStack_68._current._1_7_,(char)SStack_68._current);
			bVar1 = false;
			SStack_68._current._0_1_ = '\0';
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._set = SStack_68._set;
			SStack_68._index = 0;
			SStack_68._version = 0;
			SStack_68._set = &SStack_50;
			while (bVar2 = System_Collections_Generic_HashSet_Enumerator<__Canon>.MoveNext(&SStack_50,  Method_System_Collections_Generic_HashSet_Enumerator<Mesh>_MoveNext__), x = SStack_50._current, bVar2) {
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					UnityEngine_Object.Destroy(x);
				}
			}
			System_Collections_Generic_HashSet_Enumerator<__Il2CppFullySharedGenericType>.Dispose(SStack_68._set, 0x0);
			if ((char)SStack_68._current != '\0') {
				FUN_0264fc44();
			}
			if (this.wearMade != null) {
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.wearMade, 0x0);
				if (this.wearMadeSet != null) {
					System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(this.wearMadeSet, 0x0);
					this.wearFit = 0x0;
					func_0x02614f88(&this.wearFit,0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Mesh Dummy(int boneCount)
	{
		undefined8 *puVar1;
		uint uVar2;
		undefined4 uVar3;
		Courtwork_CourtworkPlayerSkin_c *pCVar4;
		bool bVar5;
		UnityEngine_Mesh_o *this;
		UnityEngine_Matrix4x4_array *pUVar6;
		UnityEngine_Vector3_array *value;
		System_Int32_array *value_00;
		UnityEngine_BoneWeight_array *value_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		ulong uVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		long lVar9;
		UnityEngine_Object_o *pUVar10;
		Il2CppClass *pIVar11;
		undefined8 uVar12;
		float fVar13;
		Il2CppClass *pIVar14;
		Il2CppClass *pIVar15;
		undefined8 uVar16;
		Il2CppClass *pIVar17;
		undefined8 uVar18;

		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_CourtworkPlayerSkin_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar10 = *(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar5) {
			this = *(UnityEngine_Mesh_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].offset;
			if ((this == null) || (pUVar6 = UnityEngine_Mesh.get_bindposes(this), pUVar6 == null)) goto LAB_029b2de4;
			if ((int)pUVar6.Length == boneCount) {
				return *(UnityEngine_Mesh_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].offset;
			}
		}
		pUVar10 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pUVar10);
		if (pUVar10 != null) {
			UnityEngine_Object.set_name(pUVar10,"SheetModelStandIn");
			value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,3);
			if (value != null) {
				uVar2 = (uint)value.Length;
				if (uVar2 != 0) {
					pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					uVar3 = *(undefined4 *)&pIVar8[1].field_0xc;
					fVar13 = *(float *)&pIVar8[2].interfaceType;
					value[0].x = (float)pIVar8[1].offset;
					value[0].y = (float)uVar3;
					value[0].z = fVar13;
					if (uVar2 != 1) {
						pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						uVar3 = *(undefined4 *)&pIVar8[1].field_0xc;
						fVar13 = *(float *)&pIVar8[2].interfaceType;
						value[1].x = (float)pIVar8[1].offset;
						value[1].y = (float)uVar3;
						value[1].z = fVar13;
						if (2 < uVar2) {
							pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							uVar3 = *(undefined4 *)&pIVar8[1].field_0xc;
							fVar13 = *(float *)&pIVar8[2].interfaceType;
							value[2].x = (float)pIVar8[1].offset;
							value[2].y = (float)uVar3;
							value[2].z = fVar13;
							UnityEngine_Mesh.set_vertices(pUVar10,value);
							value_00 = func_0x02614ff8(int___TypeInfo,3);
							if (value_00 == null) goto LAB_029b2de4;
							uVar2 = (uint)value_00.Length;
							if ((1 < uVar2) && (value_00[1] = 1, uVar2 != 2)) {
								value_00[2] = 2;
								UnityEngine_Mesh.set_triangles(pUVar10,value_00);
								if (boneCount < 1) {
		LAB_029b2da0:
									UnityEngine_Object.set_hideFlags(pUVar10,0x34);
									pCVar4 = Courtwork_CourtworkPlayerSkin_TypeInfo;
									*(UnityEngine_Object_o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[9].offset = pUVar10;
									func_0x02614f88(&pCVar4.interfaceOffsets[9].offset,pUVar10);
									return pUVar10;
								}
								value_01 =  func_0x02614ff8(UnityEngine_BoneWeight___TypeInfo,3);
								if (value_01 == null) goto LAB_029b2de4;
								uVar2 = (uint)value_01.Length;
								if (uVar2 != 0) {
									value_01[0].m_Weight1 = 0.0;
									value_01[0].m_Weight2 = 0.0;
									value_01[0].m_Weight0 = 1.0;
									value_01[0].m_BoneIndex1 = 0;
									value_01[0].m_BoneIndex2 = 0;
									value_01[0].m_Weight3 = 0.0;
									value_01[0].m_BoneIndex0 = 0;
									value_01[0].m_BoneIndex3 = 0;
									if (uVar2 != 1) {
										value_01[1].m_Weight0 = 1.0;
										value_01[1].m_Weight1 = 0.0;
										value_01[1].m_Weight2 = 0.0;
										value_01[1].m_BoneIndex1 = 0;
										value_01[1].m_BoneIndex2 = 0;
										value_01[1].m_Weight3 = 0.0;
										value_01[1].m_BoneIndex0 = 0;
										value_01[1].m_BoneIndex3 = 0;
										if (2 < uVar2) {
											value_01[2].m_Weight1 = 0.0;
											value_01[2].m_Weight2 = 0.0;
											value_01[2].m_Weight0 = 1.0;
											value_01[2].m_BoneIndex1 = 0;
											value_01[2].m_BoneIndex2 = 0;
											value_01[2].m_Weight3 = 0.0;
											value_01[2].m_BoneIndex0 = 0;
											value_01[2].m_BoneIndex3 = 0;
											UnityEngine_Mesh.set_boneWeights(pUVar10,value_01);
											pUVar6 =  func_0x02614ff8(UnityEngine_Matrix4x4___TypeInfo,boneCount);
											uVar7 = 0;
											lVar9 = 0x20;
											do {
												if (pUVar6 == null) goto LAB_029b2de4;
												if ((uint)pUVar6.Length <= uVar7) goto LAB_029b2de0;
												uVar7 = uVar7 + 1;
												puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar9 + -0x20);
												lVar9 = lVar9 + 0x40;
												pIVar8 = UnityEngine_Matrix4x4_TypeInfo.interfaceOffsets;
												pIVar14 = pIVar8[6].interfaceType;
												uVar12 = *(undefined8 *)&pIVar8[7].offset;
												pIVar11 = pIVar8[7].interfaceType;
												uVar16 = *(undefined8 *)&pIVar8[4].offset;
												pIVar15 = pIVar8[4].interfaceType;
												uVar18 = *(undefined8 *)&pIVar8[5].offset;
												pIVar17 = pIVar8[5].interfaceType;
												puVar1[5] = *(undefined8 *)&pIVar8[6].offset;
												puVar1[4] = pIVar14;
												puVar1[7] = uVar12;
												puVar1[6] = pIVar11;
												puVar1[1] = uVar16;
												*puVar1 = pIVar15;
												puVar1[3] = uVar18;
												puVar1[2] = pIVar17;
											} while ((uint)boneCount != uVar7);
											UnityEngine_Mesh.set_bindposes(pUVar10,pUVar6);
											goto LAB_029b2da0;
										}
									}
								}
							}
						}
					}
				}
		LAB_029b2de0:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029b2de4:
		ThrowNullReferenceException();
	}

	private bool WantsOldModel()
	{
		bool bVar1;
		SunsetCourt_CourtworkAvatar_o *__this_00;
		SunsetCourt_NetPlayer_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		__this_00 = this.avatar;
		if (__this_00 == null) {
		LAB_029b6300:
			ThrowNullReferenceException();
		}
		if (__this_00.remote != false) {
			if (this.netLooked == false) {
				pSVar2 =  UnityEngine_Component.GetComponent<__Canon>(__this_00,  Method_UnityEngine_Component_GetComponent<NetPlayer>__);
				this.net = pSVar2;
				func_0x02614f88(&this.net,pSVar2);
				this.netLooked = true;
				method = extraout_x1_00;
			}
			pSVar2 = this.net;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pSVar2,null);
			if (bVar1) {
				if (this.net != null) {
					return true;
				}
				goto LAB_029b6300;
			}
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PlayerProfile.get_WearsNewModel();
		return !bVar1;
	}

	private void ShowAvatar()
	{
		UnityEngine_SkinnedMeshRenderer_o **ppUVar1;
		int length;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		undefined8 __this_00;
		System_Object_array *x;
		bool bVar2;
		bool bVar3;
		MethodInfo *method_00;
		System_Collections_Generic_List_Renderer__o *pSVar4;
		UnityEngine_Object_o *x_00;
		UnityEngine_Bounds_o UStack_120;
		undefined1 auStack_108 [8];
		Il2CppClass *pIStack_100;
		char cStack_f8;
		undefined7 uStack_f7;
		Il2CppObject *pIStack_f0;
		undefined8 uStack_e8;
		uint uStack_e0;
		undefined4 uStack_dc;
		void *pvStack_d8;
		undefined1 auStack_d0 [32];
		float fStack_b0;
		float fStack_ac;
		undefined8 uStack_a8;
		void *pvStack_a0;
		System_Collections_Generic_List_T__c *pSStack_90;
		Il2CppClass *pIStack_88;
		System_Object_array *pSStack_80;

		pSStack_90 = 0x0;
		pIStack_88 = 0x0;
		pSStack_80 = 0x0;
		pvStack_a0 = (void *)0x0;
		auStack_d0._24_8_ = 0x0;
		auStack_d0._16_8_ = 0x0;
		uStack_a8._0_4_ = 0;
		uStack_a8._4_4_ = 0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		auStack_d0._8_8_ = 0x0;
		auStack_d0._0_8_ = 0x0;
		if (this.turnedOff != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_108, this.turnedOff,null);
			pIStack_88 = pIStack_100;
			pSStack_80 = CONCAT71(uStack_f7,cStack_f8);
			bVar3 = false;
			pIStack_100 = 0x0;
			pSStack_90 = auStack_108;
			cStack_f8 = '\0';
			auStack_108 = (undefined1  [8])&stack0xffffffffffffff70;
			while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffff70,null), x = pSStack_80, bVar2) {
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					UnityEngine_Renderer.set_enabled(x,true);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
			if (cStack_f8 != '\0') {
		LAB_029b6630:
				FUN_0264fc44();
			}
			pSVar4 = this.turnedOff;
			if (pSVar4 != null) {
				length = pSVar4._size;
				pSVar4._size = 0;
				pSVar4._version = pSVar4._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar4._items,0,length);
				}
				if (this.wearRest != null) {
					System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.GetEnumerator(auStack_108, this.wearRest, 0x0);
					auStack_d0._8_8_ = pIStack_100;
					auStack_d0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
					pIStack_100 = 0x0;
					auStack_d0._0_8_ = auStack_108;
					auStack_d0._24_8_ = pIStack_f0;
					uStack_a8._0_4_ = uStack_e0;
					uStack_a8._4_4_ = uStack_dc;
					fStack_b0 = (float)uStack_e8;
					fStack_ac = SUB84(uStack_e8,4);
					pvStack_a0 = pvStack_d8;
					cStack_f8 = '\0';
					auStack_108 = (undefined1  [8])auStack_d0;
					while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_ValueTuple<Vector3,_Vector3>>.MoveNext(auStack_d0,null), __this_00 = auStack_d0._16_8_, bVar2) {
						value.z = fStack_b0;
						value.x = (float)auStack_d0._24_4_;
						value.y = (float)auStack_d0._28_4_;
						value_00.y = (float)(uint)uStack_a8;
						value_00.z = (float)uStack_a8._4_4_;
						value_00.x = fStack_ac;
						if (!bVar3) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar3 = true;
						}
						bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar2) {
							UnityEngine_Transform.set_localPosition(__this_00,value);
							UnityEngine_Transform.set_localScale(__this_00,value_00);
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
					if (cStack_f8 != '\0') goto LAB_029b6630;
					if (this.wearRest != null)
					{
						System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.wearRest, 0x0);
						Courtwork_CourtworkPlayerSkin.RestoreWear(this,method_00);
						x_00 = this.dummyOn;
						if ((!bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						ppUVar1 = &this.dummyOn;
						bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
						if ((!bVar3) || (bVar3 = UnityEngine_Object.op_Inequality(this.avatar,null), !bVar3)) {
		LAB_029b65f0:
							*ppUVar1 = 0x0;
							func_0x02614f88(ppUVar1,0);
							return;
						}
						if (this.avatar != null) {
							bVar3 = UnityEngine_Object.op_Equality(this.avatar.bodySmr, *ppUVar1);
							if (!bVar3) goto LAB_029b65f0;
							if (this.avatar != null) {
								bVar3 = UnityEngine_Object.op_Inequality(this.avatar.bodyMesh, 0x0);
								if (!bVar3) goto LAB_029b65f0;
								if ((this.avatar != null) && (this.dummyOn != null)) {
									UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.dummyOn,this.avatar.bodyMesh);
									if (*ppUVar1 != null) {
										UStack_120.m_Extents.y = (this.dummyBounds).m_Extents.y;
										UStack_120.m_Extents.z = (this.dummyBounds).m_Extents.z;
										UStack_120._8_8_ = *(undefined8 *)&(this.dummyBounds).m_Center.z;
										UStack_120.m_Center.x = (this.dummyBounds).m_Center.x;
										UStack_120.m_Center.y = (this.dummyBounds).m_Center.y;
										UnityEngine_Renderer.set_localBounds(*ppUVar1,&UStack_120);
										goto LAB_029b65f0;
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

	private void Fail(string what, Exception e)
	{
		System_String_o *str0;
		bool bVar1;
		System_String_o *str3;
		System_String_o *pSVar2;
		UnityEngine_Object_o *obj;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *x;

		str0 = "[CourtworkPlayerSkin] ";
		pSVar2 = ": the code-built avatar is shown instead. ";
		this.failed = true;
		if (e == null) {
			str3 = 0x0;
		}
		else {
			str3 =  (*(code *)(e.klass.vtable)._2_GetHashCode.method) (e,(e.klass.vtable)._3_ToString.methodPtr);
		}
		pSVar2 = System_String.Concat(str0,what,pSVar2,str3);
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogError(pSVar2);
		Courtwork_CourtworkPlayerSkin.ShowAvatar(this,method_00);
		Courtwork_CourtworkPlayerSkin.WearOff(this,method_01);
		x = this.root;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			obj =  UnityEngine_Component.get_gameObject(this.root);
			UnityEngine_Object.Destroy(obj);
		}
		return;
	}

	private void OnDestroy()
	{
		uint uVar1;
		System_Int32_array *pSVar2;
		bool bVar3;
		bool bVar4;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		UnityEngine_Object_o *obj;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar5;
		UnityEngine_Material_o *x;
		UnityEngine_Transform_o *x_00;
		UnityEngine_Material_array *pUVar6;
		ulong uVar7;
		undefined1 auStack_98 [8];
		void *pvStack_90;
		char cStack_88;
		undefined7 uStack_87;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		System_Int32_array *pSStack_70;
		undefined1 auStack_60 [8];
		void *pvStack_58;
		System_Int32_array *pSStack_50;

		auStack_60 = (undefined1  [8])0x0;
		pvStack_58 = (void *)0x0;
		pUVar6 = this.selfMats;
		pSStack_50 = 0x0;
		pvStack_78 = (void *)0x0;
		auStack_80 = (undefined1  [8])0x0;
		pSStack_70 = 0x0;
		if ((pUVar6 == null) || ((int)pUVar6.Length < 1)) {
			bVar4 = false;
		}
		else {
			uVar7 = 0;
			bVar4 = false;
			uVar5 = pUVar6.Length & 0xffffffff;
			do {
				x = pUVar6[uVar7];
				if (!bVar4) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar4 = true;
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					UnityEngine_Object.Destroy(x);
				}
				uVar1 = (uint)pUVar6.Length;
				uVar5 = (ulong)uVar1;
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)uVar1);
		}
		if ((this.hairMats != null) && (__this_00 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.hairMats,  Method_System_Collections_Generic_Dictionary<Material,_Material>_get_Values__), __this_00 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator( auStack_98,__this_00,null);
			pvStack_58 = pvStack_90;
			pSStack_50 = CONCAT71(uStack_87,cStack_88);
			pvStack_90 = (void *)0x0;
			auStack_60 = auStack_98;
			cStack_88 = '\0';
			auStack_98 = (undefined1  [8])auStack_60;
			while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_60,null), pSVar2 = pSStack_50, bVar3)
			{
				if (!bVar4) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar4 = true;
				}
				bVar3 = UnityEngine_Object.op_Inequality(pSVar2,null);
				if (bVar3) {
					UnityEngine_Object.Destroy(pSVar2);
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_98,null);
			if (cStack_88 == '\0') {
				if (this.ownMats == null) goto LAB_029b69ec;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_98, this.ownMats,null);
				pvStack_78 = pvStack_90;
				pSStack_70 = CONCAT71(uStack_87,cStack_88);
				pvStack_90 = (void *)0x0;
				auStack_80 = auStack_98;
				cStack_88 = '\0';
				auStack_98 = (undefined1  [8])auStack_80;
				while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_80, 0x0), pSVar2 = pSStack_70, bVar3) {
					if (!bVar4) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar4 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pSVar2,null);
					if (bVar3) {
						UnityEngine_Object.Destroy(pSVar2);
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_98, 0x0);
				if (cStack_88 == '\0') {
					Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
					Courtwork_CourtworkPlayerSkin.DropWear(this,method_01);
					x_00 = this.root;
					if ((!bVar4) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar4) {
						if (this.root == null) goto LAB_029b69ec;
						obj =  UnityEngine_Component.get_gameObject(this.root);
						UnityEngine_Object.Destroy(obj);
					}
					return;
				}
			}
			FUN_0264fc44();
		}
		LAB_029b69ec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		UnityEngine_SkinnedMeshRenderer_array *pUVar6;
		UnityEngine_Mesh_array *pUVar7;
		ulong uVar8;
		ulong uVar9;
		SunsetCourt_CourtworkAvatar_o *pSVar10;
		ulong uVar11;
		System_ValueTuple_int__int__int__array *pSVar12;
		System_ValueTuple_int__int__int__o aSStack_50 [2];

		if (this.failed != false) {
			return;
		}
		pSVar10 = this.avatar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pSVar10,null);
		if (((bVar2) || (bVar2 = UnityEngine_Object.op_Equality(this.model,null), bVar2)) || (bVar2 = UnityEngine_Object.op_Equality(this.root,null), bVar2)) {
			this.failed = true;
			return;
		}
		if (this.avatar == null) goto LAB_029b6d48;
		bVar2 = SunsetCourt_CourtworkAvatar.get_SheetReady(this.avatar);
		if (!bVar2) {
			return;
		}
		pMVar5 = extraout_x1_00;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar5 = extraout_x1_01;
		}
		if ((*(char *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].interfaceType == '\0') || (bVar2 = Courtwork_CourtworkPlayerSkin.WantsOldModel(this,pMVar5), bVar2)) {
			if ((this.root == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.root), pUVar4 == null)) {
		LAB_029b6d48:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
			if (!bVar2) {
				return;
			}
			if ((this.root == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.root), pUVar4 == null)) goto LAB_029b6d48;
			UnityEngine_GameObject.SetActive(pUVar4,false);
			Courtwork_CourtworkPlayerSkin.ShowAvatar(this,method_03);
			pSVar10 = this.avatar;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pSVar10,null);
			if (bVar2) {
				if (this.avatar == null) goto LAB_029ad4e0;
				bVar2 = SunsetCourt_CourtworkAvatar.SheetSetOwnBeard(this.avatar,false);
				if (bVar2) {
					Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_01);
				}
			}
			bVar2 = UnityEngine_Object.op_Inequality(this.avatar,null);
			if (bVar2) {
				if (this.avatar == null) {
		LAB_029ad4e0:
					ThrowNullReferenceException();
				}
				bVar2 = SunsetCourt_CourtworkAvatar.SheetSetOwnHair(this.avatar,false);
				if (bVar2) {
					Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_02);
				}
			}
			this.wearBeard = -99;
			this.hairCut = -99;
			pSVar10 = this.avatar;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pSVar10,null);
			if (bVar2) {
				if (this.avatar == null) goto LAB_029aa3d4;
				bVar2 = SunsetCourt_CourtworkAvatar.SheetSetOwnAcc(this.avatar,false);
				if (bVar2) {
					Courtwork_CourtworkPlayerSkin.DropWearFit(this,method_00);
				}
			}
			uVar9 = 0;
			while( true ) {
				pSVar12 = this.accOn;
				aSStack_50[0].Item3 = 0;
				aSStack_50[0].Item1 = 0;
				aSStack_50[0].Item2 = 0;
				System_ValueTuple<int,_int,_int>.ctor(aSStack_50,-99,0,-1,null);
				if (pSVar12 == null) break;
				if ((uint)pSVar12.Length <= uVar9) {
		LAB_029aa3d0:
					ThrowIndexOutOfRangeException();
				}
				uVar11 = 0;
				pSVar12[uVar9].Item1 = aSStack_50[0].Item1;
				pSVar12[uVar9].Item2 = aSStack_50[0].Item2;
				pSVar12[uVar9].Item3 = aSStack_50[0].Item3;
				this.accHatHair = -99;
				do {
					pUVar6 = this.accSmr;
					if (pUVar6 == null) goto LAB_029aa3d4;
					if (((uint)pUVar6.bounds.length <= uVar9) || (uVar8 = pUVar6.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar6[uVar11 + uVar9 * uVar8], 0x0);
					if (bVar2) {
						pUVar6 = this.accSmr;
						if (pUVar6 == null) goto LAB_029aa3d4;
						if (((uint)pUVar6.bounds.length <= uVar9) || (uVar8 = pUVar6.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
						if (pUVar6[uVar11 + uVar9 * uVar8] == null) goto LAB_029aa3d4;
						UnityEngine_Renderer.set_enabled(pUVar6[uVar11 + uVar9 * uVar8],false);
						pUVar6 = this.accSmr;
						if (pUVar6 == null) goto LAB_029aa3d4;
						if (((uint)pUVar6.bounds.length <= uVar9) || (uVar8 = pUVar6.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
						if (pUVar6[uVar11 + uVar9 * uVar8] == null) goto LAB_029aa3d4;
						UnityEngine_SkinnedMeshRenderer.set_sharedMesh(pUVar6[uVar11 + uVar9 * uVar8],null);
					}
					pUVar7 = this.accMesh;
					if (pUVar7 == null) goto LAB_029aa3d4;
					if (((uint)pUVar7.bounds.length <= uVar9) || (uVar8 = pUVar7.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7[uVar11 + uVar9 * uVar8], 0x0);
					if (bVar2) {
						pUVar7 = this.accMesh;
						if (pUVar7 == null) goto LAB_029aa3d4;
						if (((uint)pUVar7.bounds.length <= uVar9) || (uVar8 = pUVar7.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
						UnityEngine_Object.Destroy(pUVar7[uVar11 + uVar9 * uVar8]);
						pUVar7 = this.accMesh;
						if (pUVar7 == null) goto LAB_029aa3d4;
						if (((uint)pUVar7.bounds.length <= uVar9) || (uVar8 = pUVar7.bounds[1].length, (uVar8 & 0xffffffff) <= uVar11)) goto LAB_029aa3d0;
						pUVar7[uVar11 + uVar9 * uVar8] = 0x0;
						func_0x02614f88(pUVar7.m_Items + uVar11 + uVar9 * uVar8,0);
					}
					uVar11 = uVar11 + 1;
				} while (uVar11 != 3);
				uVar9 = uVar9 + 1;
				if (uVar9 == 6) {
					return;
				}
			}
		LAB_029aa3d4:
			ThrowNullReferenceException();
		}
		pUVar4 = UnityEngine_Component.get_gameObject(this.root);
		bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
		if (!bVar2) {
			pUVar4 = UnityEngine_Component.get_gameObject(this.root);
			UnityEngine_GameObject.SetActive(pUVar4,true);
			this.childCount = -1;
		}
		iVar3 = UnityEngine_Transform.get_childCount(this.model);
		pSVar10 = this.avatar;
		pMVar5 = extraout_x1_02;
		if (iVar3 == this.childCount) {
			bVar2 = UnityEngine_Object.op_Inequality(pSVar10.bodySmr, this.dummyOn);
			pSVar10 = this.avatar;
			pMVar5 = extraout_x1_03;
			if (bVar2) goto LAB_029b6cd4;
			if ((pSVar10.sheetBuildVersion == this.seenBuild) && (uVar1 = this.tick + 1, this.tick = uVar1, (uVar1 & 0xf) != 0)) goto LAB_029b6ce8;
		}
		else {
		LAB_029b6cd4:
		}
		this.seenBuild = pSVar10.sheetBuildVersion;
		Courtwork_CourtworkPlayerSkin.HideAvatar(this,pMVar5);
		pMVar5 = extraout_x1_04;
		LAB_029b6ce8:
		Courtwork_CourtworkPlayerSkin.ApplyHair(this,pMVar5);
		Courtwork_CourtworkPlayerSkin.ApplyShirt(this,method_04);
		Courtwork_CourtworkPlayerSkin.ApplyWear(this,method_05);
		Courtwork_CourtworkPlayerSkin.ApplySkin(this,method_06);
		Courtwork_CourtworkPlayerSkin.Pose(this,method_07);
		Courtwork_CourtworkPlayerSkin.FitWear(this,method_08);
		return;
	}

	private void Pose()
	{
		UnityEngine_Matrix4x4_o *pUVar1;
		undefined8 uVar2;
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined1 auVar5 [16];
		undefined1 auVar8 [12];
		UnityEngine_Quaternion_o endRot;
		UnityEngine_Quaternion_o endRot_00;
		bool bVar9;
		Courtwork_CourtworkPlayerSkin_c *pCVar10;
		bool bVar11;
		bool bVar12;
		bool bVar13;
		int iVar14;
		int i;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *in_x6;
		Courtwork_CourtworkPlayerSkin_Link_array *pCVar17;
		System_Single_array *pSVar18;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		ulong uVar20;
		SunsetCourt_VRPlayerRig_o *pSVar21;
		long lVar22;
		Il2CppArrayBounds *pIVar23;
		uint uVar24;
		ulonglong uVar25;
		UnityEngine_Material_o *__this_01;
		Il2CppClass *pIVar26;
		ulong uVar27;
		UnityEngine_Transform_o *pUVar28;
		UnityEngine_Material_array *pUVar29;
		float fVar30;
		float fVar31;
		undefined1 auVar32 [16];
		undefined1 auVar33 [16];
		float fVar34;
		undefined1 auVar35 [16];
		float fVar36;
		undefined1 auVar37 [16];
		undefined1 auVar38 [16];
		float fVar39;
		float fVar40;
		undefined1 auVar41 [16];
		undefined1 auVar42 [16];
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined1 auVar46 [16];
		undefined1 auVar47 [16];
		undefined1 auVar48 [16];
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		undefined1 auVar56 [16];
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		undefined1 auVar61 [16];
		float fVar62;
		UnityEngine_Vector3_o UVar63;
		UnityEngine_Vector3_o UVar64;
		UnityEngine_Vector3_o UVar65;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar66;
		UnityEngine_Quaternion_o UVar67;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o UVar68;
		UnityEngine_Quaternion_o value_02;
		UnityEngine_Quaternion_o value_03;
		UnityEngine_Quaternion_o value_04;
		UnityEngine_Quaternion_o value_05;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o target;
		float fStack_460;
		float fStack_45c;
		UnityEngine_Transform_o *apUStack_450 [8];
		undefined1 auStack_410 [24];
		UnityEngine_Vector3_o aUStack_3f8 [3];
		float fStack_3d4;
		undefined1 auStack_3d0 [12];
		float fStack_3c4;
		float fStack_3c0;
		float fStack_3bc;
		UnityEngine_Vector3_o aUStack_3b8 [3];
		float fStack_394;
		undefined1 auStack_390 [24];
		UnityEngine_Vector3_o aUStack_378 [3];
		float fStack_354;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_350;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_320;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_2f0;
		UnityEngine_Transform_o *pUStack_2c0;
		UnityEngine_Quaternion_o UStack_2b8;
		UnityEngine_Vector3_o aUStack_2a8 [2];
		undefined8 uStack_290;
		UnityEngine_Quaternion_o UStack_288;
		UnityEngine_Vector3_o aUStack_278 [2];
		undefined1 auStack_260 [24];
		UnityEngine_Vector3_o aUStack_248 [2];
		Courtwork_CourtworkPlayerSkin_Link_o CStack_230;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_200;
		Courtwork_CourtworkPlayerSkin_Link_o CStack_1d0;
		UnityEngine_Transform_o *pUStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		Il2CppClass *pIStack_160;
		UnityEngine_Quaternion_o UStack_158;
		undefined1 auStack_148 [16];
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Transform_o *pUStack_e0;
		UnityEngine_Quaternion_o UStack_d8;
		undefined1 auStack_c8 [16];
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined4 uVar6;
		undefined4 uVar7;

		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		uStack_b0._0_4_ = 0.0;
		uStack_b0._4_4_ = 0.0;
		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0.0;
		auStack_c8._8_4_ = 0.0;
		auStack_c8._12_4_ = 0.0;
		auStack_c8._0_4_ = 0.0;
		auStack_c8._4_4_ = 0.0;
		UStack_d8.z = 0.0;
		UStack_d8.w = 0.0;
		uStack_188._0_4_ = 0.0;
		uStack_188._4_4_ = 0.0;
		uStack_190._0_4_ = 0.0;
		uStack_190._4_4_ = 0.0;
		uStack_178._0_4_ = 0.0;
		uStack_178._4_4_ = 0.0;
		uStack_180._0_4_ = 0.0;
		uStack_180._4_4_ = 0.0;
		uStack_168._0_4_ = 0.0;
		uStack_168._4_4_ = 0.0;
		uStack_170._0_4_ = 0.0;
		uStack_170._4_4_ = 0.0;
		UStack_158.x = 0.0;
		UStack_158.y = 0.0;
		pIStack_160 = 0x0;
		auStack_148._0_4_ = 0.0;
		auStack_148._4_4_ = 0.0;
		UStack_158.z = 0.0;
		UStack_158.w = 0.0;
		uStack_138._0_4_ = 0.0;
		uStack_138._4_4_ = 0.0;
		auStack_148._8_4_ = 0.0;
		auStack_148._12_4_ = 0.0;
		uStack_128._0_4_ = 0.0;
		uStack_128._4_4_ = 0.0;
		uStack_130._0_4_ = 0.0;
		uStack_130._4_4_ = 0.0;
		UStack_120.m20 = 0.0;
		UStack_120.m30 = 0.0;
		UStack_120.m00 = 0.0;
		UStack_120.m10 = 0.0;
		UStack_120.m21 = 0.0;
		UStack_120.m31 = 0.0;
		UStack_120.m01 = 0.0;
		UStack_120.m11 = 0.0;
		UStack_120.m22 = 0.0;
		UStack_120.m32 = 0.0;
		UStack_120.m02 = 0.0;
		UStack_120.m12 = 0.0;
		UStack_120.m23 = 0.0;
		UStack_120.m33 = 0.0;
		UStack_120.m03 = 0.0;
		UStack_120.m13 = 0.0;
		UStack_d8.x = 0.0;
		UStack_d8.y = 0.0;
		pUStack_e0 = 0x0;
		uStack_198._0_4_ = 0.0;
		uStack_198._4_4_ = 0.0;
		pUStack_1a0 = 0x0;
		if (this.model != null) {
			UVar63 = UnityEngine_Transform.get_lossyScale(this.model);
			fVar40 = UVar63.y;
			if (this.model != null) {
				UVar66 = UnityEngine_Transform.get_rotation(this.model);
				if (this.avatar != null) {
					pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,1);
					if (this.avatar != null) {
						pUVar16 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,4);
						if ((this.avatar != null) && (__this_00 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,5), pUVar15 != null)) {
							pUVar28 = (this.hips).t;
							UVar63 = UnityEngine_Transform.get_position(pUVar15);
							UVar64 = UnityEngine_Quaternion.op_Multiply(UVar66,this.hipsOff);
							UVar67 = UnityEngine_Transform.get_rotation(pUVar15);
							fVar62 = UVar67.w;
							fVar52 = UVar67.z;
							fVar53 = UVar67.y;
							fVar54 = UVar67.x;
							if (pUVar28 != null) {
								fVar39 = (this.hips).a.w;
								fVar43 = (this.hips).a.x;
								fVar51 = (this.hips).a.z;
								fVar55 = (this.hips).a.y;
								UVar67.w = ((fVar62 * fVar39 - fVar54 * fVar43) - fVar53 * fVar55) - fVar52 * fVar51;
								UVar67.z = (fVar54 * fVar55 + fVar52 * fVar39 + fVar62 * fVar51) - fVar53 * fVar43;
								UVar65.y = UVar63.y + fVar40 * UVar64.y;
								UVar67.y = (fVar52 * fVar43 + fVar53 * fVar39 + fVar62 * fVar55) - fVar54 * fVar51;
								UVar65.x = UVar63.x + fVar40 * UVar64.x;
								UVar67.x = (fVar54 * fVar39 + fVar62 * fVar43 + fVar53 * fVar51) - fVar52 * fVar55;
								UVar65.z = UVar63.z + fVar40 * UVar64.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar28,UVar65,UVar67);
								if (this.avatar != null) {
									pUVar28 = (this.spine).t;
									pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,2);
									if (pUVar15 != null) {
										UVar67 = UnityEngine_Transform.get_rotation(pUVar15);
										fVar62 = UVar67.w;
										fVar52 = UVar67.z;
										fVar53 = UVar67.y;
										fVar54 = UVar67.x;
										if (pUVar28 != null) {
											fVar39 = (this.spine).a.w;
											fVar43 = (this.spine).a.x;
											fVar51 = (this.spine).a.z;
											fVar55 = (this.spine).a.y;
											UVar68.w = ((fVar62 * fVar39 - fVar54 * fVar43) - fVar53 * fVar55) - fVar52 * fVar51;
											UVar68.z = (fVar54 * fVar55 + fVar52 * fVar39 + fVar62 * fVar51) - fVar53 * fVar43;
											UVar68.y = (fVar52 * fVar43 + fVar53 * fVar39 + fVar62 * fVar55) - fVar54 * fVar51;
											UVar68.x = (fVar54 * fVar39 + fVar62 * fVar43 + fVar53 * fVar51) - fVar52 * fVar55;
											UnityEngine_Transform.set_rotation(pUVar28,UVar68);
											if (this.avatar != null) {
												pUVar28 = (this.chest).t;
												pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,3);
												if (pUVar15 != null) {
													UVar67 = UnityEngine_Transform.get_rotation(pUVar15);
													fVar62 = UVar67.w;
													fVar52 = UVar67.z;
													fVar53 = UVar67.y;
													fVar54 = UVar67.x;
													if (pUVar28 != null) {
														fVar39 = (this.chest).a.w;
														fVar43 = (this.chest).a.x;
														fVar51 = (this.chest).a.z;
														fVar55 = (this.chest).a.y;
														value_01.w = ((fVar62 * fVar39 - fVar54 * fVar43) - fVar53 * fVar55) - fVar52 * fVar51;
														value_01.z = (fVar54 * fVar55 + fVar52 * fVar39 + fVar62 * fVar51) - fVar53 * fVar43;
														value_01.y = (fVar52 * fVar43 + fVar53 * fVar39 + fVar62 * fVar55) - fVar54 * fVar51;
														value_01.x = (fVar54 * fVar39 + fVar62 * fVar43 + fVar53 * fVar51) - fVar52 * fVar55;
														UnityEngine_Transform.set_rotation(pUVar28,value_01);
														if (__this_00 != null) {
															UVar63 = UnityEngine_Transform.get_position(__this_00);
															UVar67 = UnityEngine_Transform.get_rotation(__this_00);
															UVar64 = UnityEngine_Quaternion.op_Multiply(UVar67,this.headOff);
															if (pUVar16 != null) {
																UVar67 = UnityEngine_Transform.get_rotation(pUVar16);
																UVar68 = UnityEngine_Transform.get_rotation(__this_00);
																auStack_390._0_8_ = UVar67._0_8_;
																auStack_390._8_8_ = UVar67._8_8_;
																auStack_3d0._0_8_ = UVar68._0_8_;
																stack0xfffffffffffffc38 = UVar68._8_8_;
																UVar67 = UnityEngine_Quaternion.Internal_Slerp(auStack_390, auStack_3d0,0.55);
																fVar62 = UVar67.w;
																fVar52 = UVar67.z;
																fVar53 = UVar67.y;
																fVar54 = UVar67.x;
																UVar65 = UnityEngine_Quaternion.op_Multiply(UVar67,this.neckToHead);
																pUVar15 = (this.neck).t;
																if (pUVar15 != null) {
																	fVar43 = UVar63.y + fVar40 * UVar64.y;
																	fVar39 = UVar63.z + fVar40 * UVar64.z;
																	fVar51 = UVar63.x + fVar40 * UVar64.x;
																	UVar63 = UnityEngine_Transform.get_position(pUVar15);
																	fVar55 = (fVar51 - fVar40 * UVar65.x) - UVar63.x;
																	fVar57 = (fVar43 - fVar40 * UVar65.y) - UVar63.y;
																	fVar58 = (fVar39 - fVar40 * UVar65.z) - UVar63.z;
																	fVar60 = fVar40 * 0.3;
																	fVar59 = fVar58 * fVar58 + fVar55 * fVar55 + fVar57 * fVar57;
																	if (fVar60 * fVar60 < fVar59) {
																		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
																			func_0x02615088();
																		}
																		fVar59 = SQRT(fVar59);
																		fVar55 = fVar60 * (fVar55 / fVar59);
																		fVar57 = fVar60 * (fVar57 / fVar59);
																		fVar58 = fVar60 * (fVar58 / fVar59);
																	}
																	pUVar15 = (this.spine).t;
																	if (pUVar15 != null) {
																		fVar55 = fVar55 / 3.0;
																		fVar57 = fVar57 / 3.0;
																		fVar58 = fVar58 / 3.0;
																		UVar63 = UnityEngine_Transform.get_position(pUVar15);
																		UVar64.x = fVar55 + UVar63.x;
																		UVar64.y = fVar57 + UVar63.y;
																		UVar64.z = fVar58 + UVar63.z;
																		UnityEngine_Transform.set_position(pUVar15,UVar64);
																		pUVar15 = (this.chest).t;
																		if (pUVar15 != null) {
																			UVar63 = UnityEngine_Transform.get_position(pUVar15);
																			value.x = fVar55 + UVar63.x;
																			value.y = fVar57 + UVar63.y;
																			value.z = fVar58 + UVar63.z;
																			UnityEngine_Transform.set_position(pUVar15,value);
																			pUVar15 = (this.neck).t;
																			if (pUVar15 != null) {
																				UVar63 = UnityEngine_Transform.get_position(pUVar15);
																				value_00.x = fVar55 + UVar63.x;
																				value_00.y = fVar57 + UVar63.y;
																				value_00.z = fVar58 + UVar63.z;
																				UnityEngine_Transform.set_position(pUVar15,value_00);
																				pUVar15 = (this.neck).t;
																				if (pUVar15 != null) {
																					fVar55 = (this.neck).a.w;
																					fVar57 = (this.neck).a.x;
																					fVar58 = (this.neck).a.z;
																					fVar60 = (this.neck).a.y;
																					value_02.w = ((fVar62 * fVar55 - fVar54 * fVar57) - fVar53 * fVar60) - fVar52 * fVar58;
																					value_02.z = (fVar54 * fVar60 + fVar52 * fVar55 + fVar62 * fVar58) - fVar53 * fVar57;
																					value_02.y = (fVar52 * fVar57 + fVar53 * fVar55 + fVar62 * fVar60) - fVar54 * fVar58;
																					value_02.x = (fVar54 * fVar55 + fVar62 * fVar57 + fVar53 * fVar58) - fVar52 * fVar60;
																					UnityEngine_Transform.set_rotation(pUVar15,value_02);
																					pUVar15 = (this.head).t;
																					UVar67 = UnityEngine_Transform.get_rotation(__this_00);
																					fVar62 = UVar67.w;
																					fVar52 = UVar67.z;
																					fVar53 = UVar67.y;
																					fVar54 = UVar67.x;
																					if (pUVar15 != null) {
																						fVar55 = (this.head).a.w;
																						fVar57 = (this.head).a.x;
																						fVar58 = (this.head).a.z;
																						fVar60 = (this.head).a.y;
																						rotation.w = ((fVar62 * fVar55 - fVar54 * fVar57) - fVar53 * fVar60) - fVar52 * fVar58;
																						rotation.z = (fVar54 * fVar60 + fVar52 * fVar55 + fVar62 * fVar58) - fVar53 * fVar57;
																						rotation.y = (fVar52 * fVar57 + fVar53 * fVar55 + fVar62 * fVar60) - fVar54 * fVar58;
																						rotation.x = (fVar54 * fVar55 + fVar62 * fVar57 + fVar53 * fVar58) - fVar52 * fVar60;
																						UVar63.y = fVar43;
																						UVar63.x = fVar51;
																						UVar63.z = fVar39;
																						UnityEngine_Transform.SetPositionAndRotation(pUVar15,UVar63,rotation);
																						bVar12 = false;
																						bVar9 = false;
																						uVar27 = 0;
																						bVar13 = false;
																						do {
																							if (!bVar12) {
																								if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo. field_0xdc == 0) {
																									func_0x02615088();
																								}
																								bVar12 = true;
																							}
																							iVar14 = SunsetCourt_CourtworkAvatar.SheetArm(uVar27 == 0);
																							i = SunsetCourt_CourtworkAvatar.SheetLeg(uVar27 == 0);
																							if (this.avatar == null) goto LAB_029b8440;
																							pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,iVar14);
																							if (this.avatar == null) goto LAB_029b8440;
																							pUVar16 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,iVar14 + 1);
																							if ((this.avatar == null) || (pUVar28 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,iVar14 + 2), pUVar15 == null)) goto LAB_029b8440;
																							UVar63 = UnityEngine_Transform.get_localScale(pUVar15);
																							pCVar17 = this.arm;
																							if (pCVar17 == null) goto LAB_029b8440;
																							if ((uint)pCVar17.bounds.length <= uVar27) goto LAB_029b843c;
																							uVar25 = pCVar17.bounds[1].length;
																							uVar24 = (uint)uVar25;
																							if (uVar24 == 0) goto LAB_029b843c;
																							lVar22 = uVar25 * uVar27;
																							auStack_390._0_8_ = pCVar17[lVar22].t;
																							auStack_390._8_4_ = pCVar17[lVar22].a.x;
																							auStack_390._12_4_ = pCVar17[lVar22].a.y;
																							auStack_390._16_4_ = pCVar17[lVar22].a.z;
																							auStack_390._20_4_ = pCVar17[lVar22].a.w;
																							aUStack_378[0].x = pCVar17[lVar22].rest.x;
																							aUStack_378[0].y = pCVar17[lVar22].rest.y;
																							aUStack_378._8_8_ = *(undefined8 *)&pCVar17[lVar22].rest.z;
																							if (uVar24 == 1) goto LAB_029b843c;
																							auStack_3d0._0_8_ = pCVar17[lVar22 + 1].t;
																							auStack_3d0._8_4_ = pCVar17[lVar22 + 1].a.x;
																							fStack_3c4 = pCVar17[lVar22 + 1].a.y;
																							fStack_3c0 = pCVar17[lVar22 + 1].a.z;
																							fStack_3bc = pCVar17[lVar22 + 1].a.w;
																							aUStack_3b8[0].x = pCVar17[lVar22 + 1].rest.x;
																							aUStack_3b8[0].y = pCVar17[lVar22 + 1].rest.y;
																							aUStack_3b8._8_8_ = *(undefined8 *)&pCVar17[lVar22 + 1].rest.z;
																							if (uVar24 < 3) goto LAB_029b843c;
																							auStack_410._0_8_ = pCVar17[lVar22 + 2].t;
																							auStack_410._8_4_ = pCVar17[lVar22 + 2].a.x;
																							auStack_410._12_4_ = pCVar17[lVar22 + 2].a.y;
																							auStack_410._16_4_ = pCVar17[lVar22 + 2].a.z;
																							auStack_410._20_4_ = pCVar17[lVar22 + 2].a.w;
																							aUStack_3f8[0].x = pCVar17[lVar22 + 2].rest.x;
																							aUStack_3f8[0].y = pCVar17[lVar22 + 2].rest.y;
																							aUStack_3f8._8_8_ = *(undefined8 *)&pCVar17[lVar22 + 2].rest.z;
																							pSVar18 = this.armLen;
																							if (pSVar18 == null) goto LAB_029b8440;
																							if ((uint)pSVar18.bounds.length <= uVar27) goto LAB_029b843c;
																							uVar25 = pSVar18.bounds[1].length;
																							iVar14 = (int)uVar25;
																							if ((iVar14 == 0) || (iVar14 == 1)) goto LAB_029b843c;
																							if (pUVar28 == null) goto LAB_029b8440;
																							lVar22 = uVar25 * uVar27;
																							fVar43 = pSVar18[lVar22];
																							fVar39 = pSVar18[lVar22 + 1];
																							UVar64 = UnityEngine_Transform.get_position(pUVar28);
																							UVar67 = UnityEngine_Transform.get_rotation(pUVar28);
																							fVar62 = UVar67.w;
																							fVar52 = UVar67.z;
																							fVar53 = UVar67.y;
																							fVar54 = UVar67.x;
																							pCVar17 = this.arm;
																							if (pCVar17 == null) goto LAB_029b8440;
																							if (((uint)pCVar17.bounds.length <= uVar27) || (uVar25 = pCVar17.bounds[1].length, (uint)uVar25 < 3)) goto LAB_029b843c;
																							UVar67 = pCVar17[uVar25 * uVar27 + 2].a;
																							fStack_460 = UVar67.x;
																							fStack_45c = UVar67.y;
																							if (!bVar9) {
																								if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo. field_0xdc == 0) {
																									func_0x02615088();
																								}
																								bVar9 = true;
																							}
																							auVar61._0_4_ = fStack_460 * fVar62;
																							auVar61._4_4_ = fStack_45c * fVar62;
																							fVar51 = UVar67.z;
																							auVar61._8_4_ = fVar51 * fVar62;
																							fVar55 = UVar67.w;
																							auVar61._12_4_ = fVar55 * fVar62;
																							auVar37._4_4_ = fVar55;
																							auVar37._0_4_ = fVar55;
																							auVar37._8_4_ = fVar55;
																							auVar37._12_4_ = fVar55;
																							CStack_1d0.rest.z = aUStack_378[0].z;
																							CStack_1d0._36_4_ = aUStack_378[1].x;
																							CStack_200.rest.z = aUStack_3b8[0].z;
																							CStack_200._36_4_ = aUStack_3b8[1].x;
																							CStack_230.rest.z = aUStack_3f8[0].z;
																							CStack_230._36_4_ = aUStack_3f8[1].x;
																							auVar32 = NEON_ext(auVar37,(undefined1  [16])UVar67,4,1);
																							fVar62 = fVar54 * fStack_45c;
																							fVar55 = fVar53 * fVar51;
																							fVar57 = fVar53 * fStack_45c;
																							auVar41 = NEON_ext(auVar61,auVar61,4,1);
																							auVar3._4_4_ = fVar62;
																							auVar3._0_4_ = fVar52 * fStack_460;
																							auVar3._8_4_ = fVar55;
																							auVar3._12_4_ = fVar57;
																							auVar4._4_4_ = fVar62;
																							auVar4._0_4_ = fVar52 * fStack_460;
																							auVar4._8_4_ = fVar55;
																							auVar4._12_4_ = fVar57;
																							auVar46 = NEON_ext(auVar3,auVar4,0xc,1);
																							auVar47._4_4_ = fVar53;
																							auVar47._0_4_ = fVar52;
																							auVar47._8_4_ = fVar52;
																							auVar47._12_4_ = fVar54;
																							auVar42 = NEON_rev64(auVar47,4);
																							CStack_1d0.a.x = (float)auStack_390._8_4_;
																							CStack_1d0.a.y = (float)auStack_390._12_4_;
																							CStack_1d0.t =  auStack_390._0_8_;
																							CStack_1d0.rest.x = aUStack_378[0].x;
																							CStack_1d0.rest.y = aUStack_378[0].y;
																							CStack_1d0.a.z = (float)auStack_390._16_4_;
																							CStack_1d0.a.w = (float)auStack_390._20_4_;
																							CStack_200.a.x = (float)auStack_3d0._8_4_;
																							CStack_200.a.y = fStack_3c4;
																							CStack_200.t =  auStack_3d0._0_8_;
																							CStack_200.rest.x = aUStack_3b8[0].x;
																							CStack_200.rest.y = aUStack_3b8[0].y;
																							CStack_200.a.z = fStack_3c0;
																							CStack_200.a.w = fStack_3bc;
																							fVar52 = (auVar41._4_4_ + fVar52 * auVar32._0_4_ + fVar62) - auVar42._0_4_ * fStack_460;
																							fVar62 = (auVar41._12_4_ + fVar54 * auVar32._4_4_ + fVar55) - auVar42._4_4_ * fStack_45c;
																							fVar53 = (auVar61._4_4_ + fVar53 * auVar32._8_4_ + auVar46._4_4_) - auVar42._8_4_ * fVar51;
																							fVar54 = ((auVar61._12_4_ - fVar54 * auVar32._12_4_) - fVar57) - auVar42._12_4_ * fVar51;
																							CStack_230.a.x = (float)auStack_410._8_4_;
																							CStack_230.a.y = (float)auStack_410._12_4_;
																							CStack_230.t =  auStack_410._0_8_;
																							CStack_230.rest.x = aUStack_3f8[0].x;
																							CStack_230.rest.y = aUStack_3f8[0].y;
																							CStack_230.a.z = (float)auStack_410._16_4_;
																							CStack_230.a.w = (float)auStack_410._20_4_;
																							auVar32._4_4_ = fVar62;
																							auVar32._0_4_ = fVar52;
																							auVar32._8_4_ = fVar53;
																							auVar32._12_4_ = fVar54;
																							auVar41._4_4_ = fVar62;
																							auVar41._0_4_ = fVar52;
																							auVar41._8_4_ = fVar53;
																							auVar41._12_4_ = fVar54;
																							auVar32 = NEON_ext(auVar32,auVar41,8,1);
																							auVar42._4_4_ = fVar62;
																							auVar42._0_4_ = fVar52;
																							auVar42._8_4_ = fVar53;
																							auVar42._12_4_ = fVar54;
																							auVar46._4_4_ = fVar62;
																							auVar46._0_4_ = fVar52;
																							auVar46._8_4_ = fVar53;
																							auVar46._12_4_ = fVar54;
																							auVar41 = NEON_ext(auVar42,auVar46,4,1);
																							endRot.w = (float)auVar32._4_4_;
																							endRot.z = fVar52;
																							endRot.x = (float)(int)auVar41._0_8_;
																							endRot.y = (float)(int)((ulong)auVar41._0_8_ >> 0x20);
																							Courtwork_CourtworkPlayerSkin.Limb(&CStack_1d0,&CStack_200,&CStack_230,pUVar15, pUVar16,pUVar28,UVar63.x * fVar40 * fVar43, UVar63.x * fVar40 * fVar39,UVar64,endRot, in_x6);
																							if (this.avatar == null) goto LAB_029b8440;
																							pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,i);
																							if (this.avatar == null) goto LAB_029b8440;
																							pUVar16 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,i + 1);
																							if (this.avatar == null) goto LAB_029b8440;
																							pUVar28 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,i + 2);
																							pCVar17 = this.leg;
																							if (pCVar17 == null) goto LAB_029b8440;
																							if ((uint)pCVar17.bounds.length <= uVar27) goto LAB_029b843c;
																							uVar25 = pCVar17.bounds[1].length;
																							uVar24 = (uint)uVar25;
																							if (uVar24 == 0) goto LAB_029b843c;
																							lVar22 = uVar25 * uVar27;
																							auStack_260._0_8_ = pCVar17[lVar22].t;
																							auStack_260._8_4_ = pCVar17[lVar22].a.x;
																							auStack_260._12_4_ = pCVar17[lVar22].a.y;
																							auStack_260._16_4_ = pCVar17[lVar22].a.z;
																							auStack_260._20_4_ = pCVar17[lVar22].a.w;
																							aUStack_248[0].x = pCVar17[lVar22].rest.x;
																							aUStack_248[0].y = pCVar17[lVar22].rest.y;
																							aUStack_248._8_8_ = *(undefined8 *)&pCVar17[lVar22].rest.z;
																							if (uVar24 == 1) goto LAB_029b843c;
																							uStack_290 = pCVar17[lVar22 + 1].t;
																							UStack_288.x = pCVar17[lVar22 + 1].a.x;
																							UStack_288.y = pCVar17[lVar22 + 1].a.y;
																							UStack_288.z = pCVar17[lVar22 + 1].a.z;
																							UStack_288.w = pCVar17[lVar22 + 1].a.w;
																							aUStack_278[0].x = pCVar17[lVar22 + 1].rest.x;
																							aUStack_278[0].y = pCVar17[lVar22 + 1].rest.y;
																							aUStack_278._8_8_ = *(undefined8 *)&pCVar17[lVar22 + 1].rest.z;
																							if (uVar24 < 3) goto LAB_029b843c;
																							pUStack_2c0 = pCVar17[lVar22 + 2].t;
																							UStack_2b8.x = pCVar17[lVar22 + 2].a.x;
																							UStack_2b8.y = pCVar17[lVar22 + 2].a.y;
																							UStack_2b8.z = pCVar17[lVar22 + 2].a.z;
																							UStack_2b8.w = pCVar17[lVar22 + 2].a.w;
																							aUStack_2a8[0].x = pCVar17[lVar22 + 2].rest.x;
																							aUStack_2a8[0].y = pCVar17[lVar22 + 2].rest.y;
																							aUStack_2a8._8_8_ = *(undefined8 *)&pCVar17[lVar22 + 2].rest.z;
																							pSVar18 = this.legLen;
																							if (pSVar18 == null) goto LAB_029b8440;
																							if ((uint)pSVar18.bounds.length <= uVar27) goto LAB_029b843c;
																							uVar25 = pSVar18.bounds[1].length;
																							iVar14 = (int)uVar25;
																							if ((iVar14 == 0) || (iVar14 == 1)) goto LAB_029b843c;
																							if (pUVar28 == null) goto LAB_029b8440;
																							lVar22 = uVar25 * uVar27;
																							fVar62 = pSVar18[lVar22];
																							fVar39 = pSVar18[lVar22 + 1];
																							UVar63 = UnityEngine_Transform.get_position(pUVar28);
																							auVar8._4_8_ = 0;
																							auVar8._0_4_ = this.footDrop;
																							UVar64 = UnityEngine_Quaternion.op_Multiply(UVar66,(UnityEngine_Vector3_o) (auVar8 << 0x20));
																							UVar67 = UnityEngine_Transform.get_rotation(pUVar28);
																							fVar52 = UVar67.w;
																							auVar35._0_4_ = UVar67.z;
																							fVar53 = UVar67.y;
																							fVar54 = UVar67.x;
																							pCVar17 = this.leg;
																							if (pCVar17 == null) goto LAB_029b8440;
																							if (((uint)pCVar17.bounds.length <= uVar27) || (uVar25 = pCVar17.bounds[1].length, (uint)uVar25 < 3)) goto LAB_029b843c;
																							UVar67 = pCVar17[uVar25 * uVar27 + 2].a;
																							fVar57 = UVar67.z;
																							fVar51 = UVar67.x;
																							fVar55 = UVar67.y;
																							auVar33._0_4_ = fVar51 * fVar52;
																							auVar33._4_4_ = fVar55 * fVar52;
																							auVar33._8_4_ = fVar57 * fVar52;
																							fVar43 = UVar67.w;
																							auVar33._12_4_ = fVar43 * fVar52;
																							CStack_2f0.rest.z = aUStack_248[0].z;
																							CStack_2f0._36_4_ = aUStack_248[1].x;
																							CStack_320.rest.z = aUStack_278[0].z;
																							CStack_320._36_4_ = aUStack_278[1].x;
																							CStack_350.rest.z = aUStack_2a8[0].z;
																							CStack_350._36_4_ = aUStack_2a8[1].x;
																							auVar38._0_4_ = auVar35._0_4_ * fVar51;
																							auVar38._4_4_ = fVar54 * fVar55;
																							auVar38._8_4_ = fVar53 * fVar57;
																							auVar38._12_4_ = fVar53 * fVar55;
																							auVar48._4_4_ = fVar43;
																							auVar48._0_4_ = fVar43;
																							auVar48._8_4_ = fVar43;
																							auVar48._12_4_ = fVar43;
																							auVar32 = NEON_ext(auVar48,(undefined1  [16])UVar67,4,1);
																							auVar42 = NEON_ext(auVar33,auVar33,4,1);
																							auVar46 = NEON_ext(auVar38,auVar38,0xc,1);
																							auVar35._4_4_ = fVar53;
																							auVar35._8_4_ = auVar35._0_4_;
																							auVar35._12_4_ = fVar54;
																							auVar41 = NEON_rev64(auVar35,4);
																							CStack_2f0.a.x = (float)auStack_260._8_4_;
																							CStack_2f0.a.y = (float)auStack_260._12_4_;
																							CStack_2f0.t =  auStack_260._0_8_;
																							CStack_2f0.rest.x = aUStack_248[0].x;
																							CStack_2f0.rest.y = aUStack_248[0].y;
																							CStack_2f0.a.z = (float)auStack_260._16_4_;
																							CStack_2f0.a.w = (float)auStack_260._20_4_;
																							auVar56._0_4_ = (auVar42._4_4_ + auVar35._0_4_ * auVar32._0_4_ + auVar38._4_4_) - auVar41._0_4_ * fVar51;
																							auVar56._4_4_ = (auVar42._12_4_ + fVar54 * auVar32._4_4_ + auVar38._8_4_) - auVar41._4_4_ * fVar55;
																							auVar56._8_4_ = (auVar33._4_4_ + fVar53 * auVar32._8_4_ + auVar46._4_4_) - auVar41._8_4_ * fVar57;
																							auVar56._12_4_ = ((auVar33._12_4_ - fVar54 * auVar32._12_4_) - auVar38._12_4_) - auVar41._12_4_ * fVar57;
																							target.x = UVar63.x + fVar40 * UVar64.x;
																							target.y = UVar63.y + fVar40 * UVar64.y;
																							target.z = UVar63.z + fVar40 * UVar64.z;
																							CStack_320.a.x = UStack_288.x;
																							CStack_320.a.y = UStack_288.y;
																							CStack_320.t = uStack_290;
																							CStack_320.rest.x = aUStack_278[0].x;
																							CStack_320.rest.y = aUStack_278[0].y;
																							CStack_320.a.z = UStack_288.z;
																							CStack_320.a.w = UStack_288.w;
																							auVar41 = NEON_ext(auVar56,auVar56,4,1);
																							CStack_350.a.x = UStack_2b8.x;
																							CStack_350.a.y = UStack_2b8.y;
																							CStack_350.t = pUStack_2c0;
																							CStack_350.rest.x = aUStack_2a8[0].x;
																							CStack_350.rest.y = aUStack_2a8[0].y;
																							CStack_350.a.z = UStack_2b8.z;
																							CStack_350.a.w = UStack_2b8.w;
																							auVar32 = NEON_ext(auVar56,auVar56,8,1);
																							endRot_00.w = (float)auVar32._4_4_;
																							endRot_00.z = auVar56._0_4_;
																							endRot_00.x = (float)(int)auVar41._0_8_;
																							endRot_00.y = (float)(int)((ulong)auVar41._0_8_ >> 0x20);
																							Courtwork_CourtworkPlayerSkin.Limb(&CStack_2f0,&CStack_320,&CStack_350,pUVar15, pUVar16,pUVar28,fVar40 * fVar62, fVar40 * fVar39,target,endRot_00,in_x6);
																							if (this.fingerHinges == false) {
																								uVar20 = 0;
																								do {
																									iVar14 = SunsetCourt_CourtworkAvatar.SheetFinger(uVar27 == 0,(int)uVar20,0);
																									if (this.avatar == null) goto LAB_029b8440;
																									pUVar15 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,iVar14);
																									iVar14 = SunsetCourt_CourtworkAvatar.SheetFinger(uVar27 == 0,(int)uVar20,1);
																									if ((this.avatar == null) || (pUVar16 = SunsetCourt_CourtworkAvatar.SheetBone(this.avatar,iVar14), pUVar15 == null)) goto LAB_029b8440;
																									UVar67 = UnityEngine_Transform.get_rotation(pUVar15);
																									fVar62 = UVar67.w;
																									fVar52 = UVar67.z;
																									fVar53 = UVar67.y;
																									fVar54 = UVar67.x;
																									if (pUVar16 == null) goto LAB_029b8440;
																									UVar68 = UnityEngine_Transform.get_rotation(pUVar16);
																									fVar60 = UVar68.w;
																									fVar57 = UVar68.z;
																									fVar51 = UVar68.y;
																									fVar39 = UVar68.x;
																									pIVar19 = UnityEngine_Quaternion_TypeInfo. interfaceOffsets;
																									pIVar26 = pIVar19.interfaceType;
																									uVar2._0_4_ = (float)pIVar19.offset;
																									uVar2._4_4_ = *(float *)&pIVar19.field_0xc;
																									auStack_390._0_8_ = UVar67._0_8_;
																									auStack_390._8_8_ = UVar67._8_8_;
																									UVar67 = UnityEngine_Quaternion.Internal_Inverse( auStack_390);
																									fVar59 = UVar67.w;
																									fVar58 = UVar67.z;
																									fVar55 = UVar67.y;
																									fVar43 = UVar67.x;
																									auStack_3d0._4_4_ = (fVar39 * fVar58 + fVar51 * fVar59 + fVar60 * fVar55) - fVar57 * fVar43;
																									auStack_3d0._0_4_ = (fVar57 * fVar55 + fVar39 * fVar59 + fVar60 * fVar43) - fVar51 * fVar58;
																									fStack_3c4 = ((fVar60 * fVar59 - fVar39 * fVar43) - fVar51 * fVar55) - fVar57 * fVar58;
																									auStack_3d0._8_4_ = (fVar51 * fVar43 + fVar57 * fVar59 + fVar60 * fVar58) - fVar39 * fVar55;
																									auStack_390._0_8_ = pIVar26;
																									auStack_390._8_8_ = uVar2;
																									UVar67 = UnityEngine_Quaternion.Internal_Slerp( auStack_390,  auStack_3d0,0.7);
																									fVar59 = UVar67.w;
																									fVar58 = UVar67.z;
																									fVar55 = UVar67.y;
																									fVar43 = UVar67.x;
																									pCVar17 = this.finger;
																									if (pCVar17 == null) goto LAB_029b8440;
																									pIVar23 = pCVar17.bounds;
																									if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((int)pIVar23[2].length == 0)) goto LAB_029b843c;
																									pUVar15 = pCVar17.m_Items [pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1].length)].t;
																									if (!bVar13) {
																										if (*(int *)&UnityEngine_Object_TypeInfo. field_0xdc == 0) {
																											func_0x02615088();
																										}
																										bVar13 = true;
																									}
																									bVar11 = UnityEngine_Object.op_Inequality(pUVar15, 0x0);
																									if (bVar11) {
																										pCVar17 = this.finger;
																										if (pCVar17 ==  0x0) goto LAB_029b8440;
																										pIVar23 = pCVar17.bounds;
																										if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((int)pIVar23[2].length == 0)) goto LAB_029b843c;
																										lVar22 = pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1].length);
																										pUVar15 = pCVar17[lVar22].t;
																										if (pUVar15 == null) goto LAB_029b8440;
																										fVar30 = pCVar17[lVar22].a.x;
																										fVar36 = pCVar17[lVar22].a.y;
																										fVar34 = pCVar17[lVar22].a.z;
																										fVar31 = pCVar17[lVar22].a.w;
																										value_03.w = ((fVar62 * fVar31 - fVar54 * fVar30) - fVar53 * fVar36) - fVar52 * fVar34;
																										value_03.z = (fVar54 * fVar36 + fVar52 * fVar31 + fVar62 * fVar34) - fVar53 * fVar30;
																										value_03.y = (fVar52 * fVar30 + fVar53 * fVar31 + fVar62 * fVar36) - fVar54 * fVar34;
																										value_03.x = (fVar54 * fVar31 + fVar62 * fVar30 + fVar53 * fVar34) - fVar52 * fVar36;
																										UnityEngine_Transform.set_rotation(pUVar15,value_03);
																									}
																									pCVar17 = this.finger;
																									if (pCVar17 == null) goto LAB_029b8440;
																									pIVar23 = pCVar17.bounds;
																									if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((pIVar23[2].length & 0xfffffffe) == 0)) goto LAB_029b843c;
																									bVar11 = UnityEngine_Object.op_Inequality( pCVar17.m_Items [pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1]. length) + 1] .t,null);
																									if (bVar11) {
																										pCVar17 = this.finger;
																										if (pCVar17 ==  0x0) goto LAB_029b8440;
																										pIVar23 = pCVar17.bounds;
																										if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((pIVar23[2].length & 0xfffffffe) == 0)) goto LAB_029b843c;
																										lVar22 = pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1].length);
																										pUVar15 = pCVar17[lVar22 + 1].t;
																										if (pUVar15 == null) goto LAB_029b8440;
																										fVar54 = pCVar17[lVar22 + 1].a.x;
																										fVar62 = pCVar17[lVar22 + 1].a.y;
																										fVar52 = pCVar17[lVar22 + 1].a.z;
																										fVar53 = pCVar17[lVar22 + 1].a.w;
																										value_04.w = ((fVar60 * fVar53 - fVar39 * fVar54) - fVar51 * fVar62) - fVar57 * fVar52;
																										value_04.z = (fVar39 * fVar62 + fVar57 * fVar53 + fVar60 * fVar52) - fVar51 * fVar54;
																										value_04.y = (fVar57 * fVar54 + fVar51 * fVar53 + fVar60 * fVar62) - fVar39 * fVar52;
																										value_04.x = (fVar39 * fVar53 + fVar60 * fVar54 + fVar51 * fVar52) - fVar57 * fVar62;
																										UnityEngine_Transform.set_rotation(pUVar15,value_04);
																									}
																									pCVar17 = this.finger;
																									if (pCVar17 == null) goto LAB_029b8440;
																									pIVar23 = pCVar17.bounds;
																									if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((uint)pIVar23[2].length < 3)) goto LAB_029b843c;
																									bVar11 = UnityEngine_Object.op_Inequality( pCVar17.m_Items [pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1]. length) + 2] .t,null);
																									if (bVar11) {
																										pCVar17 = this.finger;
																										if (pCVar17 ==  0x0) goto LAB_029b8440;
																										pIVar23 = pCVar17.bounds;
																										if ((((uint)pIVar23.length <= uVar27) || ((pIVar23[1].length & 0xffffffff) <= uVar20)) || ((uint)pIVar23[2].length < 3)) goto LAB_029b843c;
																										lVar22 = pIVar23[2].length * (uVar20 + uVar27 * pIVar23[1].length);
																										pUVar15 = pCVar17[lVar22 + 2].t;
																										if (pUVar15 == null) goto LAB_029b8440;
																										fVar54 = (fVar51 * fVar58 + fVar60 * fVar43 + fVar39 * fVar59) - fVar57 * fVar55;
																										fVar53 = ((fVar60 * fVar59 - fVar39 * fVar43) - fVar51 * fVar55) - fVar57 * fVar58;
																										fVar52 = (fVar39 * fVar55 + fVar60 * fVar58 + fVar57 * fVar59) - fVar51 * fVar43;
																										fVar62 = pCVar17[lVar22 + 2].a.x;
																										fVar30 = pCVar17[lVar22 + 2].a.y;
																										fVar39 = (fVar57 * fVar43 + fVar60 * fVar55 + fVar51 * fVar59) - fVar39 * fVar58;
																										fVar51 = pCVar17[lVar22 + 2].a.z;
																										fVar43 = pCVar17[lVar22 + 2].a.w;
																										value_05.w = ((fVar53 * fVar43 - fVar54 * fVar62) - fVar39 * fVar30) - fVar52 * fVar51;
																										value_05.z = (fVar54 * fVar30 + fVar52 * fVar43 + fVar53 * fVar51) - fVar39 * fVar62;
																										value_05.y = (fVar52 * fVar62 + fVar39 * fVar43 + fVar53 * fVar30) - fVar54 * fVar51;
																										value_05.x = (fVar54 * fVar43 + fVar53 * fVar62 + fVar39 * fVar51) - fVar52 * fVar30;
																										UnityEngine_Transform.set_rotation(pUVar15,value_05);
																									}
																									uVar20 = uVar20 + 1;
																								} while (uVar20 != 5);
																							}
																							else {
																								Courtwork_CourtworkPlayerSkin.PoseFingers(this,(int)uVar27,uVar27 == 0, pUVar15);
																							}
																							uVar27 = uVar27 + 1;
																						} while (uVar27 != 2);
																						if (this.selfMats == null)
																						{
																							return;
																						}
																						pUVar15 = (this.head).t;
																						if (pUVar15 != null) {
																							UVar63 = UnityEngine_Transform.get_position(pUVar15);
																							UVar66 = UnityEngine_Transform.get_rotation(__this_00);
																							UVar64 = UnityEngine_Quaternion.op_Multiply(UVar66,this.headCentreOff);
																							fVar53 = UVar63.x + fVar40 * UVar64.x;
																							fVar52 = UVar63.y + fVar40 * UVar64.y;
																							fVar62 = UVar63.z + fVar40 * UVar64.z;
																							UVar66 = UnityEngine_Transform.get_rotation(__this_00);
																							uVar44 = (this.headRadiiRest).x;
																							uVar49 = (this.headRadiiRest).y;
																							fVar54 = fVar40 * this.s0;
																							auStack_410._4_4_ = fVar52;
																							auStack_410._0_4_ = fVar53;
																							auStack_410._8_4_ = fVar62;
																							auStack_3d0._0_8_ = UVar66._0_8_;
																							auStack_260._0_4_ = (float)uVar44 * fVar54;
																							auStack_260._4_4_ = (float)uVar49 * fVar54;
																							stack0xfffffffffffffc38 = UVar66._8_8_;
																							auStack_260._8_4_ = (this.headRadiiRest).z * fVar54;
																							UnityEngine_Matrix4x4.Internal_TRS(auStack_390, auStack_410, auStack_3d0, auStack_260);
																							UStack_158.x = (float)auStack_390._8_4_;
																							UStack_158.y = (float)auStack_390._12_4_;
																							pIStack_160 = auStack_390._0_8_;
																							auStack_148._0_4_ = aUStack_378[0].x;
																							auStack_148._4_4_ = aUStack_378[0].y;
																							UStack_158.z = (float)auStack_390._16_4_;
																							UStack_158.w = (float)auStack_390._20_4_;
																							uStack_138._0_4_ = aUStack_378[1].y;
																							uStack_138._4_4_ = aUStack_378[1].z;
																							auStack_148._8_4_ = aUStack_378[0].z;
																							auStack_148._12_4_ = aUStack_378[1].x;
																							uStack_128._0_4_ = aUStack_378[2].z;
																							uStack_128._4_4_ = fStack_354;
																							uStack_130._0_4_ = aUStack_378[2].x;
																							uStack_130._4_4_ = aUStack_378[2].y;
																							UnityEngine_Matrix4x4.Internal_Inverse(auStack_3d0, &pIStack_160);
																							UStack_d8.x = (float)auStack_3d0._8_4_;
																							UStack_d8.y = fStack_3c4;
																							pUStack_e0 =  auStack_3d0._0_8_;
																							auStack_c8._0_4_ = aUStack_3b8[0].x;
																							auStack_c8._4_4_ = aUStack_3b8[0].y;
																							UStack_d8.z = fStack_3c0;
																							UStack_d8.w = fStack_3bc;
																							uStack_b8._0_4_ = aUStack_3b8[1].y;
																							uStack_b8._4_4_ = aUStack_3b8[1].z;
																							auStack_c8._8_4_ = aUStack_3b8[0].z;
																							auStack_c8._12_4_ = aUStack_3b8[1].x;
																							uStack_a8._0_4_ = aUStack_3b8[2].z;
																							uStack_a8._4_4_ = fStack_394;
																							uStack_b0._0_4_ = aUStack_3b8[2].x;
																							uStack_b0._4_4_ = aUStack_3b8[2].y;
																							UVar66 = UnityEngine_Transform.get_rotation(__this_00);
																							uVar45 = (this.headRadiiRest).x;
																							uVar50 = (this.headRadiiRest).y;
																							fVar40 = fVar40 * this.s0;
																							uStack_290 =  CONCAT44(fVar52,fVar53);
																							UStack_288.x = fVar62;
																							uVar2 = *(undefined8 *) &Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[0xc].field_0xc;
																							auStack_260._0_8_ = UVar66._0_8_;
																							auStack_260._8_8_ = UVar66._8_8_;
																							pUStack_2c0 =  CONCAT44((float)uVar50 * (float)((ulong)uVar2 >> 0x20) * fVar40,(float)uVar45 * (float)uVar2 * fVar40);
																							UStack_2b8.x = (this.headRadiiRest).z * *(float *)((long)& Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[0xd].interfaceType + 4) * fVar40;
																							UnityEngine_Matrix4x4.Internal_TRS(auStack_410, &uStack_290, auStack_260, &pUStack_2c0);
																							UStack_158.x = (float)auStack_410._8_4_;
																							UStack_158.y = (float)auStack_410._12_4_;
																							pIStack_160 = auStack_410._0_8_;
																							auStack_148._0_4_ = aUStack_3f8[0].x;
																							auStack_148._4_4_ = aUStack_3f8[0].y;
																							UStack_158.z = (float)auStack_410._16_4_;
																							UStack_158.w = (float)auStack_410._20_4_;
																							uStack_138._0_4_ = aUStack_3f8[1].y;
																							uStack_138._4_4_ = aUStack_3f8[1].z;
																							auStack_148._8_4_ = aUStack_3f8[0].z;
																							auStack_148._12_4_ = aUStack_3f8[1].x;
																							uStack_128._0_4_ = aUStack_3f8[2].z;
																							uStack_128._4_4_ = fStack_3d4;
																							uStack_130._0_4_ = aUStack_3f8[2].x;
																							uStack_130._4_4_ = aUStack_3f8[2].y;
																							UnityEngine_Matrix4x4.Internal_Inverse(&UStack_120, &pIStack_160);
																							pUVar29 = this.selfMats;
																							if (pUVar29 != null) {
																								if ((int)pUVar29.Length < 1) {
																									bVar9 = false;
																								}
																								else {
																									uVar27 = 0;
																									uVar20 = pUVar29.Length & 0xffffffff;
																									do {
																										if (uVar20 <= uVar27) {
		LAB_029b843c:
																											ThrowIndexOutOfRangeException();
																										}
																										__this_01 = pUVar29[uVar27];
																										if (!bVar13) {
																											if (*(int *)&UnityEngine_Object_TypeInfo. field_0xdc == 0) {
																												func_0x02615088();
																											}
																											bVar13 = true;
																										}
																										bVar12 = UnityEngine_Object.op_Inequality( __this_01, 0x0);
																										if (bVar12) {
																											if (!bVar9) {
																												if (*(int *)& Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
																											func_0x02615088();
																										}
																										bVar9 = true;
																										}
																										if (__this_01 == null) goto LAB_029b8440;
																										iVar14 = *(int *)& Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[0xb].interfaceType;
																										fVar40 = UnityEngine_Material.GetFloat(__this_01,

																										Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[0xb].offset);
																										pUVar1 = &UStack_120;
																										if (fVar40 <= 1.5) {
																											pUVar1 = &pUStack_e0;
																										}
																										apUStack_450[0] = *(UnityEngine_Transform_o **)pUVar1;
																										apUStack_450[1]._0_4_ = pUVar1.m20;
																										apUStack_450[1]._4_4_ = pUVar1.m30;
																										apUStack_450[2]._0_4_ = pUVar1.m01;
																										apUStack_450[2]._4_4_ = pUVar1.m11;
																										apUStack_450[3]._0_4_ = pUVar1.m21;
																										apUStack_450[3]._4_4_ = pUVar1.m31;
																										apUStack_450[4]._0_4_ = pUVar1.m02;
																										apUStack_450[4]._4_4_ = pUVar1.m12;
																										apUStack_450[5]._0_4_ = pUVar1.m22;
																										apUStack_450[5]._4_4_ = pUVar1.m32;
																										auVar5._0_4_ = pUVar1.m03;
																										auVar5._4_4_ = pUVar1.m13;
																										uVar6 = pUVar1.m23;
																										uVar7 = pUVar1.m33;
																										auVar5._8_8_ = CONCAT44(uVar7,uVar6);
																										apUStack_450[6] = auVar5._0_8_;
																										apUStack_450[7] = auVar5._8_8_;
																										pUStack_1a0 = apUStack_450[0];
																										uStack_198 = apUStack_450[1];
																										uStack_190 = apUStack_450[2];
																										uStack_188 = apUStack_450[3];
																										uStack_180 = apUStack_450[4];
																										uStack_178 = apUStack_450[5];
																										uStack_170 = apUStack_450[6];
																										uStack_168 = auVar5._8_8_;
																										UnityEngine_Material.SetMatrix(__this_01,iVar14, apUStack_450);
																										}
																										uVar24 = (uint)pUVar29.Length;
																										uVar20 = (ulong)uVar24;
																										uVar27 = uVar27 + 1;
																									} while ((long)uVar27 < (long)(int)uVar24);
																									bVar13 = true;
																									bVar9 = !bVar9;
																								}
																								if ((bVar9) && (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo. field_0xdc == 0)) {
																									func_0x02615088();
																								}
																								pIVar26 = Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[10].interfaceType;
																								if ((!bVar13) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
																									func_0x02615088();
																								}
																								bVar13 = UnityEngine_Object.op_Equality(pIVar26, 0x0);
																								if (bVar13) {
																									if (this.avatar == null) goto LAB_029b8440;
																									bVar13 = UnityEngine_Object.op_Inequality( this.avatar.rig, 0x0);
																									if (bVar13) {
																										if ((this.avatar == null) || (pSVar21 = this.avatar.rig, pSVar21 == null)) goto LAB_029b8440;
																										bVar13 = UnityEngine_Object.op_Inequality( pSVar21.head, 0x0);
																										if (bVar13) {
																											if (((this.avatar == null) || (pSVar21 = this.avatar.rig, pSVar21 == null)) || (pUVar15 = pSVar21.head, pUVar15 == null)) goto LAB_029b8440;
																											pIVar26 = 

																										UnityEngine_Component.GetComponent<__Canon>(pUVar15, 

																										Method_UnityEngine_Component_GetComponent<Camera>__);
																										pCVar10 = Courtwork_CourtworkPlayerSkin_TypeInfo;
																										Courtwork_CourtworkPlayerSkin_TypeInfo. interfaceOffsets[10].interfaceType = pIVar26;
																										func_0x02614f88(pCVar10.interfaceOffsets + 10, pIVar26);
																										}
																									}
																								}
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
		}
		LAB_029b8440:
		ThrowNullReferenceException();
	}

	private bool FingerHinges(int k, bool left, Transform hand)
	{
		uint uVar1;
		undefined1 (*pauVar2) [12];
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined1 auVar5 [16];
		bool bVar6;
		bool bVar7;
		int iVar8;
		Courtwork_CourtworkPlayerSkin_Link_array *pCVar9;
		long lVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		Il2CppArrayBounds *pIVar12;
		ulonglong uVar13;
		Il2CppArrayBounds *pIVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Object_o *x;
		long lVar16;
		float *pfVar17;
		ulong uVar18;
		uint uVar19;
		UnityEngine_Quaternion_array *pUVar20;
		UnityEngine_Vector3_array *pUVar21;
		ulong uVar22;
		long lVar23;
		long lVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined1 auVar32 [16];
		float fVar33;
		undefined1 auVar34 [16];
		undefined1 auVar35 [16];
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		undefined1 auVar42 [16];
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Quaternion_o UVar53;
		UnityEngine_Quaternion_o UVar54;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		UnityEngine_Transform_o *pUStack_b8;
		UnityEngine_Quaternion_o UStack_b0;
		undefined1 auVar36 [12];

		uStack_c8 = 0;
		uStack_c0 = 0;
		pUStack_b8 = hand;
		func_0x02614f88(&pUStack_b8,hand);
		if (pUStack_b8 != null) {
			UVar53 = UnityEngine_Transform.get_rotation(pUStack_b8);
			UStack_b0._0_8_ = UVar53._0_8_;
			UStack_b0._8_8_ = UVar53._8_8_;
			UVar53 = UnityEngine_Quaternion.Internal_Inverse(&UStack_b0);
			uVar18 = 0;
			bVar7 = false;
			uStack_c8 = UVar53._0_8_;
			lVar16 = (long)k;
			uStack_c0 = UVar53._8_8_;
			do {
				uVar22 = 0;
				lVar23 = 0x20;
				do {
					pCVar9 = this.finger;
					if (pCVar9 == null) goto LAB_029b0d44;
					pIVar12 = pCVar9.bounds;
					if ((((uint)pIVar12.length <= (uint)k) || ((pIVar12[1].length & 0xffffffff) <= uVar18)) || ((pIVar12[2].length & 0xffffffff) <= uVar22)) goto LAB_029b0d40;
					x = *(UnityEngine_Object_o **) ((long)pCVar9.m_Items + lVar23 + pIVar12[2].length * (uVar18 + pIVar12[1].length * lVar16) * 0x28 + -0x20);
					if (!bVar7) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar7 = true;
					}
					bVar6 = UnityEngine_Object.op_Equality(x,null);
					if (bVar6) {
						return false;
					}
					uVar22 = uVar22 + 1;
					lVar23 = lVar23 + 0x28;
				} while (uVar22 != 3);
				uVar18 = uVar18 + 1;
			} while (uVar18 != 5);
			pCVar9 = this.arm;
			if (pCVar9 != null) {
				if (((uint)pCVar9.bounds.length <= (uint)k) || (uVar13 = pCVar9.bounds[1].length, (uint)uVar13 < 3)) {
		LAB_029b0d40:
					ThrowIndexOutOfRangeException();
				}
				lVar23 = uVar13 * lVar16;
				UStack_b0.x = pCVar9[lVar23 + 2].a.x;
				UStack_b0.y = pCVar9[lVar23 + 2].a.y;
				UStack_b0.z = pCVar9[lVar23 + 2].a.z;
				UStack_b0.w = pCVar9[lVar23 + 2].a.w;
				UVar53 = UnityEngine_Quaternion.Internal_Inverse(&UStack_b0);
				UVar52 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
				if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UVar52 = SunsetCourt_CourtworkAvatar.SheetHandDir(left,UVar52);
				auVar36 = ZEXT412(0);
				UVar52 = UnityEngine_Quaternion.op_Multiply(UVar53,UVar52);
				fVar50 = UVar52.z;
				auVar34._0_4_ = UVar52.y;
				auVar34._4_12_ = auVar36;
				fVar47 = UVar52.x;
				pCVar9 = this.finger;
				if (pCVar9 != null) {
					pIVar12 = pCVar9.bounds;
					if ((((uint)pIVar12.length <= (uint)k) || ((pIVar12[1].length & 0xfffffffe) == 0)) || (uVar13 = pIVar12[2].length, (int)uVar13 == 0)) goto LAB_029b0d40;
					pUVar15 = pCVar9[uVar13 + uVar13 * pIVar12[1].length * lVar16].t;
					auVar32 = auVar34;
					fVar49 = fVar50;
					if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar25 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pUVar15,&uStack_c8);
					fVar48 = auVar32._0_4_;
					fVar37 = fVar49;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar26 = SQRT(fVar49 * fVar49 + fVar25 * fVar25 + fVar48 * fVar48);
					if (fVar26 <= 1e-05) {
						pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar25 = *(float *)&pIVar11.interfaceType;
						fVar48 = *(float *)((long)&pIVar11.interfaceType + 4);
						fVar49 = (float)pIVar11.offset;
					}
					else {
						fVar25 = fVar25 / fVar26;
						fVar48 = fVar48 / fVar26;
						fVar49 = fVar49 / fVar26;
					}
					fVar26 = fVar49 * fVar49 + fVar25 * fVar25 + fVar48 * fVar48;
					if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar26) {
						fVar26 = (fVar50 * fVar49 + fVar47 * fVar25 + auVar34._0_4_ * fVar48) / fVar26;
						fVar37 = fVar48 * fVar26;
						fVar47 = fVar47 - fVar25 * fVar26;
						auVar34._0_4_ = auVar34._0_4_ - fVar37;
						fVar50 = fVar50 - fVar49 * fVar26;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar26 = SQRT(fVar47 * fVar47 + auVar34._0_4_ * auVar34._0_4_ + fVar50 * fVar50);
					if (fVar26 <= 1e-05) {
						pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar47 = *(float *)&pIVar11.interfaceType;
						auVar34._0_4_ = *(float *)((long)&pIVar11.interfaceType + 4);
						fVar50 = (float)pIVar11.offset;
					}
					else {
						fVar47 = fVar47 / fVar26;
						auVar34._0_4_ = auVar34._0_4_ / fVar26;
						fVar50 = fVar50 / fVar26;
					}
					auVar32 = ZEXT416((uint)(fVar50 * fVar50));
					fVar26 = fVar47 * fVar47 + auVar34._0_4_ * auVar34._0_4_ + fVar50 * fVar50;
					if (fVar26 < 0.5) {
						return false;
					}
					pCVar9 = this.finger;
					if (pCVar9 != null) {
						pIVar12 = pCVar9.bounds;
						if ((((uint)pIVar12.length <= (uint)k) || ((pIVar12[1].length & 0xfffffffc) == 0)) || ((int)pIVar12[2].length == 0)) goto LAB_029b0d40;
						fVar27 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pCVar9.m_Items [pIVar12[2].length * (pIVar12[1].length * lVar16 + 3)].t, &uStack_c8);
						pCVar9 = this.finger;
						if (pCVar9 != null) {
							pIVar12 = pCVar9.bounds;
							if ((((uint)pIVar12.length <= (uint)k) || ((int)pIVar12[1].length == 0)) || ((int)pIVar12[2].length == 0)) goto LAB_029b0d40;
							fVar51 = auVar32._0_4_;
							fVar33 = fVar37;
							fVar28 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pCVar9.m_Items [pIVar12[1].length * lVar16 * pIVar12[2].length].t,&uStack_c8);
							fVar27 = fVar27 - fVar28;
							fVar51 = fVar51 - auVar32._0_4_;
							fVar37 = fVar37 - fVar33;
							if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar26) {
								fVar26 = (fVar50 * fVar37 + fVar47 * fVar27 + auVar34._0_4_ * fVar51) / fVar26;
								fVar27 = fVar27 - fVar47 * fVar26;
								fVar51 = fVar51 - auVar34._0_4_ * fVar26;
								fVar37 = fVar37 - fVar50 * fVar26;
							}
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar26 = SQRT(fVar27 * fVar27 + fVar51 * fVar51 + fVar37 * fVar37);
							if (fVar26 <= 1e-05) {
								pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar27 = *(float *)&pIVar11.interfaceType;
								fVar51 = *(float *)((long)&pIVar11.interfaceType + 4);
								fVar37 = (float)pIVar11.offset;
							}
							else {
								fVar27 = fVar27 / fVar26;
								fVar51 = fVar51 / fVar26;
								fVar37 = fVar37 / fVar26;
							}
							pCVar9 = this.arm;
							if (pCVar9 != null) {
								if (((uint)pCVar9.bounds.length <= (uint)k) || (uVar13 = pCVar9.bounds[1].length, (uint)uVar13 < 3)) goto LAB_029b0d40;
								uVar18 = 0;
								fVar26 = fVar47 * 0.55 + fVar27 * 0.85;
								fVar33 = auVar34._0_4_ * 0.55 + fVar51 * 0.85;
								fVar28 = fVar50 * 0.55 + fVar37 * 0.85;
								fVar51 = SQRT(fVar26 * fVar26 + fVar33 * fVar33 + fVar28 * fVar28);
								fVar27 = fVar28 / fVar51;
								UVar53 = pCVar9[uVar13 * lVar16 + 2].a;
								fVar37 = -fVar25;
								while( true ) {
									auVar32 = ZEXT416((uint)fVar37);
									pCVar9 = this.finger;
									if (pCVar9 == null) break;
									pIVar12 = pCVar9.bounds;
									if ((uint)pIVar12.length <= (uint)k) goto LAB_029b0d40;
									uVar19 = (uint)uVar18;
									if (((uint)pIVar12[1].length <= uVar19) || ((int)pIVar12[2].length == 0)) goto LAB_029b0d40;
									uVar22 = uVar18 & 0xffffffff;
									fVar37 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pCVar9.m_Items [pIVar12[2].length * (uVar22 + pIVar12[1].length * lVar16)].t,&uStack_c8);
									pCVar9 = this.finger;
									if (pCVar9 == null) break;
									pIVar12 = pCVar9.bounds;
									if ((((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) || ((pIVar12[2].length & 0xfffffffe) == 0)) goto LAB_029b0d40;
									fVar38 = auVar32._0_4_;
									fVar31 = fVar28;
									fVar29 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pCVar9.m_Items [pIVar12[2].length * (uVar22 + pIVar12[1].length * lVar16) + 1].t,&uStack_c8);
									pCVar9 = this.finger;
									if (pCVar9 == null) break;
									pIVar12 = pCVar9.bounds;
									if (((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) goto LAB_029b0d40;
									fVar39 = auVar32._0_4_;
									if ((uint)pIVar12[2].length < 3) goto LAB_029b0d40;
									fVar40 = fVar31;
									fVar30 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pCVar9.m_Items [pIVar12[2].length * (uVar22 + pIVar12[1].length * lVar16) + 2].t,&uStack_c8);
									pCVar9 = this.finger;
									if (pCVar9 == null) break;
									pIVar12 = pCVar9.bounds;
									if ((((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) || ((uint)pIVar12[2].length < 3)) goto LAB_029b0d40;
									pUVar15 = pCVar9.m_Items [pIVar12[2].length * (uVar22 + pIVar12[1].length * lVar16) + 2].t;
									if (pUVar15 == null) break;
									fVar41 = auVar32._0_4_;
									fStack_110 = fVar40;
									iVar8 = UnityEngine_Transform.get_childCount(pUVar15);
									if (iVar8 < 1) {
										pUVar15 = 0x0;
									}
									else {
										pCVar9 = this.finger;
										if (pCVar9 == null) break;
										pIVar12 = pCVar9.bounds;
										if ((((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) || ((uint)pIVar12[2].length < 3)) goto LAB_029b0d40;
										pUVar15 = pCVar9.m_Items [pIVar12[2].length * (uVar22 + pIVar12[1].length * lVar16) + 2].t;
										if (pUVar15 == null) break;
										pUVar15 = UnityEngine_Transform.GetChild(pUVar15,0);
									}
									bVar7 = UnityEngine_Object.op_Inequality(pUVar15,null);
									if (bVar7) {
										fStack_108 = (float)Courtwork_CourtworkPlayerSkin.<FingerHinges>g__L_182_0(pUVar15,&uStack_c8);
										fStack_10c = auVar32._0_4_;
									}
									else {
										fStack_108 = fVar30 + (fVar30 - fVar29);
										fStack_10c = fVar41 + (fVar41 - fVar39);
										fStack_110 = fVar40 + (fVar40 - fVar31);
									}
									lVar23 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,3);
									if (lVar23 == 0) break;
									uVar1 = *(uint *)(lVar23 + 0x18);
									if (uVar1 == 0) goto LAB_029b0d40;
									*(float *)(lVar23 + 0x20) = fVar29 - fVar37;
									*(float *)(lVar23 + 0x24) = fVar39 - fVar38;
									*(float *)(lVar23 + 0x28) = fVar31 - fVar28;
									if (uVar1 == 1) goto LAB_029b0d40;
									*(float *)(lVar23 + 0x2c) = fVar30 - fVar29;
									*(float *)(lVar23 + 0x30) = fVar41 - fVar39;
									*(float *)(lVar23 + 0x34) = fVar40 - fVar31;
									if (uVar1 < 3) goto LAB_029b0d40;
									uVar22 = 0;
									pfVar17 = (float *)(lVar23 + 0x28);
									lVar24 = 0x28;
									*(float *)(lVar23 + 0x38) = fStack_108 - fVar30;
									*(float *)(lVar23 + 0x3c) = fStack_10c - fVar41;
									*(float *)(lVar23 + 0x40) = fStack_110 - fVar40;
									do {
										pUVar20 = this.fingerRel;
										UStack_b0._0_8_ = UVar53._0_8_;
										UStack_b0._8_8_ = UVar53._8_8_;
										UVar54 = UnityEngine_Quaternion.Internal_Inverse(&UStack_b0);
										fVar29 = UVar54.w;
										fVar31 = UVar54.z;
										fVar28 = UVar54.y;
										fVar37 = UVar54.x;
										pCVar9 = this.finger;
										if (pCVar9 == null) goto LAB_029b0d44;
										pIVar12 = pCVar9.bounds;
										if ((((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) || ((pIVar12[2].length & 0xffffffff) <= uVar22)) goto LAB_029b0d40;
										if (pUVar20 == null) goto LAB_029b0d44;
										pIVar14 = pUVar20.bounds;
										if ((((uint)pIVar14.length <= (uint)k) || ((uint)pIVar14[1].length <= uVar19)) || ((pIVar14[2].length & 0xffffffff) <= uVar22)) goto LAB_029b0d40;
										lVar10 = uVar22 + pIVar14[2].length * (uVar18 + pIVar14[1].length * lVar16);
										pauVar2 = (undefined1 (*) [12]) ((long)pCVar9.m_Items + lVar24 + pIVar12[2].length * (uVar18 + pIVar12[1].length * lVar16) * 0x28 + -0x20);
										fVar45 = (float)*(undefined8 *)(*pauVar2 + 8);
										fVar46 = (float)((ulong)*(undefined8 *)(*pauVar2 + 8) >> 0x20);
										fVar43 = (float)*(undefined8 *)*pauVar2;
										fVar44 = (float)((ulong)*(undefined8 *)*pauVar2 >> 0x20);
										auVar32._4_4_ = fVar46;
										auVar32._0_4_ = fVar46;
										auVar32._8_4_ = fVar46;
										auVar32._12_4_ = fVar46;
										auVar5._12_4_ = fVar46;
										auVar5._0_12_ = *pauVar2;
										auVar32 = NEON_ext(auVar32,auVar5,4,1);
										fVar38 = fVar37 * fVar44;
										fVar39 = fVar28 * fVar44;
										fVar40 = fVar31 * fVar44;
										fVar30 = fVar37 * fVar45;
										fVar41 = fVar31 * fVar45;
										auVar35._4_4_ = fVar38;
										auVar35._0_4_ = fVar31 * fVar43;
										auVar35._8_4_ = fVar28 * fVar45;
										auVar35._12_4_ = fVar39;
										auVar42._4_4_ = fVar38;
										auVar42._0_4_ = fVar31 * fVar43;
										auVar42._8_4_ = fVar28 * fVar45;
										auVar42._12_4_ = fVar39;
										auVar42 = NEON_ext(auVar35,auVar42,4,1);
										auVar3._4_4_ = fVar40;
										auVar3._0_4_ = fVar28 * fVar43;
										auVar3._8_4_ = fVar30;
										auVar3._12_4_ = fVar41;
										auVar4._4_4_ = fVar40;
										auVar4._0_4_ = fVar28 * fVar43;
										auVar4._8_4_ = fVar30;
										auVar4._12_4_ = fVar41;
										auVar35 = NEON_ext(auVar3,auVar4,0xc,1);
										pUVar20[lVar10].z = (fVar45 * fVar29 + fVar31 * auVar32._8_4_ + fVar38) - auVar35._4_4_;
										pUVar20[lVar10].w = ((fVar46 * fVar29 - fVar37 * auVar32._12_4_) - fVar39) - fVar41;
										pUVar20[lVar10].x = (fVar43 * fVar29 + fVar37 * auVar32._0_4_ + auVar42._4_4_) - fVar40;
										pUVar20[lVar10].y = (fVar44 * fVar29 + fVar28 * auVar32._4_4_ + auVar42._12_4_) - fVar30;
										fVar28 = fVar47;
										fVar37 = fVar50;
										fVar31 = auVar34._0_4_;
										if ((uVar19 == 4) && (uVar22 != 0)) {
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											fVar28 = fVar26 / fVar51;
											fVar37 = fVar27;
											fVar31 = fVar33 / fVar51;
											if (fVar51 <= 1e-05) {
												pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
												fVar28 = *(float *)&pIVar11.interfaceType;
												fVar31 = *(float *)((long)&pIVar11.interfaceType + 4);
												fVar37 = (float)pIVar11.offset;
											}
										}
										if (*(uint *)(lVar23 + 0x18) <= uVar22) goto LAB_029b0d40;
										fVar29 = fVar37 * pfVar17[-1] - fVar31 * *pfVar17;
										fVar37 = fVar28 * *pfVar17 - fVar37 * pfVar17[-2];
										fVar28 = fVar31 * pfVar17[-2] - fVar28 * pfVar17[-1];
										fVar31 = fVar28 * fVar28 + fVar29 * fVar29 + fVar37 * fVar37;
										if (fVar31 < 1e-10) {
											return false;
										}
										pUVar21 = this.fingerAx;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar31 = SQRT(fVar31);
										if (fVar31 <= 1e-05) {
											pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
											fVar29 = *(float *)&pIVar11.interfaceType;
											fVar37 = *(float *)((long)&pIVar11.interfaceType + 4);
											fVar28 = (float)pIVar11.offset;
										}
										else {
											fVar29 = fVar29 / fVar31;
											fVar37 = fVar37 / fVar31;
											fVar28 = fVar28 / fVar31;
										}
										if (pUVar21 == null) goto LAB_029b0d44;
										pIVar12 = pUVar21.bounds;
										if ((((uint)pIVar12.length <= (uint)k) || ((uint)pIVar12[1].length <= uVar19)) || ((pIVar12[2].length & 0xffffffff) <= uVar22)) goto LAB_029b0d40;
										pfVar17 = pfVar17 + 3;
										lVar24 = lVar24 + 0x28;
										lVar10 = uVar22 + pIVar12[2].length * (uVar18 + pIVar12[1].length * lVar16);
										uVar22 = uVar22 + 1;
										pUVar21[lVar10].x = fVar29;
										pUVar21[lVar10].y = fVar37;
										pUVar21[lVar10].z = fVar28;
									} while (uVar22 != 3);
									if (uVar19 == 4) {
										if (*(int *)(lVar23 + 0x18) == 0) goto LAB_029b0d40;
										pUVar21 = this.oppAx;
										fVar27 = -fVar25;
										fVar37 = -fVar48;
										fVar26 = -fVar49;
										if (0.0 <= fVar50 * (fVar25 * *(float *)(lVar23 + 0x24) - fVar48 * *(float *)(lVar23 + 0x20)) + fVar47 * (fVar48 * *(float *)(lVar23 + 0x28) - fVar49 * *(float *)(lVar23 + 0x24)) + auVar34._0_4_ * (fVar49 * *(float *)(lVar23 + 0x20) - fVar25 * *(float *)(lVar23 + 0x28))) {
											fVar27 = fVar25;
											fVar37 = fVar48;
											fVar26 = fVar49;
										}
										if (pUVar21 == null) break;
										if ((uint)k < (uint)pUVar21.Length) {
											pUVar21[k].x = fVar27;
											pUVar21[k].y = fVar37;
											pUVar21[k].z = fVar26;
											return true;
										}
										goto LAB_029b0d40;
									}
									uVar18 = uVar18 + 1;
									if ((int)uVar18 == 5) {
										return true;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029b0d44:
		ThrowNullReferenceException();
	}

	private void PoseFingers(int k, bool left)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Courtwork_CourtworkPlayerSkin_Link_array *pCVar3;
		UnityEngine_Vector3_array *pUVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		Il2CppClass *pIVar6;
		UnityEngine_Quaternion_array *pUVar7;
		ulonglong uVar8;
		long lVar9;
		Il2CppArrayBounds *pIVar10;
		Il2CppArrayBounds *pIVar11;
		long lVar12;
		long lVar13;
		long lVar14;
		uint f;
		long lVar15;
		long lVar16;
		uint uVar17;
		long lVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar25;
		float fVar27;
		float fVar28;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Quaternion_o UVar39;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;
		float fVar24;
		float fVar26;
		float fVar29;

		pCVar3 = this.arm;
		if (pCVar3 != null) {
			if (((uint)pCVar3.bounds.length <= (uint)k) || (uVar8 = pCVar3.bounds[1].length, (uint)uVar8 < 3)) {
		LAB_029b9098:
				ThrowIndexOutOfRangeException();
			}
			lVar15 = (long)k;
			pUVar2 = pCVar3[uVar8 * lVar15 + 2].t;
			if (pUVar2 != null) {
				UVar39 = UnityEngine_Transform.get_rotation(pUVar2);
				fVar29 = UVar39.w;
				fVar26 = UVar39.z;
				fVar24 = UVar39.y;
				fVar19 = UVar39.x;
				lVar16 = 0;
				f = 0;
				bVar1 = false;
				while (this.avatar != null) {
					fVar20 = SunsetCourt_CourtworkAvatar.SheetCurl(this.avatar,left,f);
					fStack_b4 = 0.0;
					if ((0.0 <= fVar20) && (fStack_b4 = fVar20, 1.0 < fVar20)) {
						fStack_b4 = 1.0;
					}
					if (f == 4) {
						fStack_b4 = fStack_b4 * 0.25 + fStack_b4 * fStack_b4 * fStack_b4 * fStack_b4 * 0.75;
						fVar20 = 0.0;
						if ((0.0 <= fStack_b4) && (fVar20 = fStack_b4, 1.0 < fStack_b4)) {
							fVar20 = 1.0;
						}
						pUVar4 = this.oppAx;
						if (pUVar4 == null) break;
						if ((uint)pUVar4.Length <= (uint)k) goto LAB_029b9098;
						UStack_b0.z = pUVar4[k].z;
						UStack_b0.x = pUVar4[k].x;
						UStack_b0.y = pUVar4[k].y;
						UVar39 = UnityEngine_Quaternion.Internal_AngleAxis(fVar20 * 34.0 + 4.0,&UStack_b0);
						fVar34 = UVar39.w;
						fVar33 = UVar39.z;
						fVar35 = UVar39.y;
						fVar20 = UVar39.x;
					}
					else {
						pIVar5 = UnityEngine_Quaternion_TypeInfo.interfaceOffsets;
						fVar20 = *(float *)&pIVar5.interfaceType;
						fVar35 = *(float *)((long)&pIVar5.interfaceType + 4);
						fVar33 = (float)pIVar5.offset;
						fVar34 = *(float *)&pIVar5.field_0xc;
					}
					fVar21 = (float)func_0x05c33a90(fStack_b4,0x3f4ccccd);
					lVar18 = 0;
					lVar14 = 0x20;
					fVar23 = 1.0;
					if (fStack_b4 <= 1.0) {
						fVar23 = fStack_b4;
					}
					fVar22 = 0.0;
					if (0.0 <= fStack_b4) {
						fVar22 = fVar23;
					}
					do {
						uVar17 = (uint)lVar18;
						if (f == 4) {
							if (!bVar1) {
								if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar1 = true;
							}
							pIVar6 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xf].interfaceType;
							if (pIVar6 == null) goto LAB_029b909c;
							if (*(uint *)&pIVar6.namespaze <= uVar17) goto LAB_029b9098;
							lVar9 = *(long *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xf].offset;
							if (lVar9 == 0) goto LAB_029b909c;
							if (*(uint *)(lVar9 + 0x18) <= uVar17) goto LAB_029b9098;
							fVar23 = *(float *)((long)&(pIVar6.byval_arg).data + lVar18 * 4);
							fVar23 = fVar23 + (*(float *)(lVar9 + lVar18 * 4 + 0x20) - fVar23) * fVar22;
						}
						else {
							if (!bVar1) {
								if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar1 = true;
							}
							pIVar6 = Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xe].interfaceType;
							if (pIVar6 == null) goto LAB_029b909c;
							if ((*(uint *)pIVar6.name <= f) || (lVar9 = *(long *)((long)pIVar6.name + 0x10), (uint)lVar9 <= uVar17)) goto LAB_029b9098;
							lVar12 = *(long *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xe].offset;
							if (lVar12 == 0) goto LAB_029b909c;
							if ((**(uint **)(lVar12 + 0x10) <= f) || (lVar13 = *(long *)(*(uint **)(lVar12 + 0x10) + 4), (uint)lVar13 <= uVar17)) goto LAB_029b9098;
							fVar23 = fVar21;
							if (uVar17 != 0) {
								fVar23 = fStack_b4;
							}
							fVar25 = 0.0;
							if ((0.0 <= fVar23) && (fVar25 = fVar23, 1.0 < fVar23)) {
								fVar25 = 1.0;
							}
							fVar23 = *(float *)((long)&(pIVar6.byval_arg).data + (lVar18 + lVar16 * lVar9) * 4);
							fVar23 = fVar23 + (*(float *)(lVar12 + (lVar18 + lVar16 * lVar13) * 4 + 0x20) - fVar23) * fVar25;
						}
						pUVar4 = this.fingerAx;
						if (pUVar4 == null) goto LAB_029b909c;
						pIVar10 = pUVar4.bounds;
						if ((((uint)pIVar10.length <= (uint)k) || ((uint)pIVar10[1].length <= f)) || ((uint)pIVar10[2].length <= uVar17)) goto LAB_029b9098;
						lVar9 = lVar18 + pIVar10[2].length * (lVar16 + pIVar10[1].length * lVar15);
						UStack_b0.x = pUVar4[lVar9].x;
						UStack_b0.y = pUVar4[lVar9].y;
						UStack_b0.z = pUVar4[lVar9].z;
						UVar39 = UnityEngine_Quaternion.Internal_AngleAxis(fVar23,&UStack_b0);
						fVar30 = UVar39.w;
						fVar28 = UVar39.z;
						fVar25 = UVar39.y;
						fVar23 = UVar39.x;
						pCVar3 = this.finger;
						if (pCVar3 == null) goto LAB_029b909c;
						pIVar10 = pCVar3.bounds;
						if ((((uint)pIVar10.length <= (uint)k) || ((uint)pIVar10[1].length <= f)) || ((uint)pIVar10[2].length <= uVar17)) goto LAB_029b9098;
						pUVar7 = this.fingerRel;
						if (pUVar7 == null) goto LAB_029b909c;
						pIVar11 = pUVar7.bounds;
						if ((((uint)pIVar11.length <= (uint)k) || ((uint)pIVar11[1].length <= f)) || ((uint)pIVar11[2].length <= uVar17)) goto LAB_029b9098;
						pUVar2 = *(UnityEngine_Transform_o **) ((long)pCVar3.m_Items + lVar14 + pIVar10[2].length * (lVar16 + pIVar10[1].length * lVar15) * 0x28 + -0x20);
						if (pUVar2 == null) goto LAB_029b909c;
						fVar32 = fVar20 * fVar23;
						fVar36 = fVar34 * fVar28;
						fVar38 = fVar34 * fVar25;
						fVar31 = fVar20 * fVar25;
						fVar37 = fVar33 * fVar23;
						fVar27 = fVar20 * fVar28;
						lVar9 = lVar18 + pIVar11[2].length * (lVar16 + pIVar11[1].length * lVar15);
						fVar20 = (fVar35 * fVar28 + fVar34 * fVar23 + fVar20 * fVar30) - fVar33 * fVar25;
						fVar34 = ((fVar34 * fVar30 - fVar32) - fVar35 * fVar25) - fVar33 * fVar28;
						fVar33 = (fVar31 + fVar36 + fVar33 * fVar30) - fVar35 * fVar23;
						fVar35 = (fVar37 + fVar38 + fVar35 * fVar30) - fVar27;
						fVar23 = (fVar24 * fVar33 + fVar29 * fVar20 + fVar19 * fVar34) - fVar26 * fVar35;
						fVar25 = ((fVar29 * fVar34 - fVar19 * fVar20) - fVar24 * fVar35) - fVar26 * fVar33;
						fVar28 = (fVar19 * fVar35 + fVar29 * fVar33 + fVar26 * fVar34) - fVar24 * fVar20;
						fVar31 = pUVar7[lVar9].x;
						fVar36 = pUVar7[lVar9].y;
						fVar30 = (fVar26 * fVar20 + fVar29 * fVar35 + fVar24 * fVar34) - fVar19 * fVar33;
						fVar32 = pUVar7[lVar9].z;
						fVar27 = pUVar7[lVar9].w;
						UVar39.w = ((fVar25 * fVar27 - fVar23 * fVar31) - fVar30 * fVar36) - fVar28 * fVar32;
						UVar39.z = (fVar23 * fVar36 + fVar28 * fVar27 + fVar25 * fVar32) - fVar30 * fVar31;
						UVar39.y = (fVar28 * fVar31 + fVar30 * fVar27 + fVar25 * fVar36) - fVar23 * fVar32;
						UVar39.x = (fVar23 * fVar27 + fVar25 * fVar31 + fVar30 * fVar32) - fVar28 * fVar36;
						UnityEngine_Transform.set_rotation(pUVar2,UVar39);
						lVar18 = lVar18 + 1;
						lVar14 = lVar14 + 0x28;
					} while ((int)lVar18 != 3);
					f = f + 1;
					lVar16 = lVar16 + 1;
					if (f == 5) {
						return;
					}
				}
			}
		}
		LAB_029b909c:
		ThrowNullReferenceException();
	}

	private static void Limb(CourtworkPlayerSkin.Link up, CourtworkPlayerSkin.Link lo, CourtworkPlayerSkin.Link end, Transform gUp, Transform gLo, Transform gEnd, float l1, float l2, Vector3 target, Quaternion endRot)
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_98;
		UnityEngine_Vector3_o UStack_8c;
		float fVar9;

		if (up.t != null) {
			UVar24 = UnityEngine_Transform.get_position(up.t);
			fVar9 = UVar24.z;
			fVar6 = UVar24.y;
			fVar3 = UVar24.x;
			if (gUp != null) {
				UVar24 = UnityEngine_Transform.get_position(gUp);
				if (gLo != null) {
					UVar25 = UnityEngine_Transform.get_position(gLo);
					fVar10 = UVar25.z;
					fVar7 = UVar25.y;
					fVar4 = UVar25.x;
					if (gEnd != null) {
						UVar25 = UnityEngine_Transform.get_position(gEnd);
						fVar18 = target.x - fVar3;
						fVar22 = target.z - fVar9;
						fVar20 = target.y - fVar6;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar5 = SQRT(fVar22 * fVar22 + fVar18 * fVar18 + fVar20 * fVar20);
						if (fVar5 <= 1e-05) {
							pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar18 = *(float *)((long)&pIVar1[2].interfaceType + 4);
							fVar20 = (float)pIVar1[2].offset;
							fVar22 = *(float *)&pIVar1[2].field_0xc;
						}
						else {
							fVar18 = fVar18 / fVar5;
							fVar20 = fVar20 / fVar5;
							fVar22 = fVar22 / fVar5;
						}
						if (l1 + l2 + -0.001 < fVar5) {
							fVar8 = (fVar5 + 0.001) / (l1 + l2);
							l1 = fVar8 * l1;
							l2 = fVar8 * l2;
						}
						fVar8 = ABS(l1 - l2) + 0.001;
						if (fVar5 <= fVar8) {
							fVar5 = fVar8;
						}
						fVar17 = ((l1 * l1 - l2 * l2) + fVar5 * fVar5) / (fVar5 + fVar5);
						fVar5 = (fVar10 - fVar9) * fVar22 + (fVar4 - fVar3) * fVar18 + (fVar7 - fVar6) * fVar20;
						fVar23 = (fVar4 - fVar3) - fVar18 * fVar5;
						fVar19 = (fVar7 - fVar6) - fVar20 * fVar5;
						fVar21 = (fVar10 - fVar9) - fVar22 * fVar5;
						fVar8 = l1 * l1 - fVar17 * fVar17;
						fVar5 = 0.0;
						if (0.0 <= fVar8) {
							fVar5 = fVar8;
						}
						if (fVar21 * fVar21 + fVar23 * fVar23 + fVar19 * fVar19 < 1e-08) {
							pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar8 = *(float *)((long)&pIVar1[4].interfaceType + 4);
							fVar23 = fVar20 * fVar8 - fVar22 * *(float *)&pIVar1[4].interfaceType;
							fVar19 = fVar22 * *(float *)&pIVar1[3].field_0xc - fVar18 * fVar8;
							fVar21 = fVar18 * *(float *)&pIVar1[4].interfaceType - fVar20 * *(float *)&pIVar1[3].field_0xc;
						}
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar12 = 0.0;
						fVar8 = 0.0;
						fVar11 = 0.0;
						fVar13 = SQRT(fVar23 * fVar23 + fVar19 * fVar19 + fVar21 * fVar21);
						fVar5 = SQRT(fVar5);
						if (1e-05 < fVar13) {
							fVar8 = fVar23 / fVar13;
							fVar11 = fVar19 / fVar13;
							fVar12 = fVar21 / fVar13;
						}
						pUVar2 = up.t;
						fVar19 = fVar3 + fVar18 * fVar17 + fVar5 * fVar8;
						fVar21 = fVar6 + fVar20 * fVar17 + fVar5 * fVar11;
						fVar17 = fVar9 + fVar22 * fVar17 + fVar5 * fVar12;
						UStack_8c.x = fVar4 - UVar24.x;
						UStack_8c.y = fVar7 - UVar24.y;
						UStack_8c.z = fVar10 - UVar24.z;
						UStack_98.x = fVar19 - fVar3;
						UStack_98.y = fVar21 - fVar6;
						UStack_98.z = fVar17 - fVar9;
						UVar26 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_8c,&UStack_98);
						fVar5 = UVar26.w;
						fVar20 = UVar26.z;
						fVar9 = UVar26.y;
						fVar3 = UVar26.x;
						UVar26 = UnityEngine_Transform.get_rotation(gUp);
						fVar8 = UVar26.w;
						fVar22 = UVar26.z;
						fVar18 = UVar26.y;
						fVar6 = UVar26.x;
						if (pUVar2 != null) {
							fVar16 = (up.a).z;
							fVar12 = (up.a).w;
							fVar14 = (up.a).x;
							fVar15 = (up.a).y;
							fVar11 = ((fVar8 * fVar12 - fVar6 * fVar14) - fVar18 * fVar15) - fVar22 * fVar16;
							fVar13 = (fVar6 * fVar12 + fVar8 * fVar14 + fVar18 * fVar16) - fVar22 * fVar15;
							fVar23 = (fVar6 * fVar15 + fVar22 * fVar12 + fVar8 * fVar16) - fVar18 * fVar14;
							fVar6 = (fVar22 * fVar14 + fVar18 * fVar12 + fVar8 * fVar15) - fVar6 * fVar16;
							UVar26.w = ((fVar5 * fVar11 - fVar3 * fVar13) - fVar9 * fVar6) - fVar20 * fVar23;
							UVar26.z = (fVar3 * fVar6 + fVar20 * fVar11 + fVar5 * fVar23) - fVar9 * fVar13;
							UVar26.y = (fVar20 * fVar13 + fVar9 * fVar11 + fVar5 * fVar6) - fVar3 * fVar23;
							UVar26.x = (fVar9 * fVar23 + fVar3 * fVar11 + fVar5 * fVar13) - fVar20 * fVar6;
							UnityEngine_Transform.set_rotation(pUVar2,UVar26);
							pUVar2 = lo.t;
							UStack_8c.x = UVar25.x - fVar4;
							UStack_8c.y = UVar25.y - fVar7;
							UStack_8c.z = UVar25.z - fVar10;
							UStack_98.x = target.x - fVar19;
							UStack_98.z = target.z - fVar17;
							UStack_98.y = target.y - fVar21;
							UVar26 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_8c,&UStack_98);
							fVar18 = UVar26.w;
							fVar7 = UVar26.z;
							fVar9 = UVar26.y;
							fVar3 = UVar26.x;
							UVar26 = UnityEngine_Transform.get_rotation(gLo);
							fVar20 = UVar26.w;
							fVar10 = UVar26.z;
							fVar4 = UVar26.y;
							fVar6 = UVar26.x;
							if (pUVar2 != null) {
								fVar13 = (lo.a).z;
								fVar8 = (lo.a).w;
								fVar11 = (lo.a).x;
								fVar12 = (lo.a).y;
								fVar5 = ((fVar20 * fVar8 - fVar6 * fVar11) - fVar4 * fVar12) - fVar10 * fVar13;
								fVar23 = (fVar6 * fVar8 + fVar20 * fVar11 + fVar4 * fVar13) - fVar10 * fVar12;
								fVar22 = (fVar6 * fVar12 + fVar10 * fVar8 + fVar20 * fVar13) - fVar4 * fVar11;
								fVar6 = (fVar10 * fVar11 + fVar4 * fVar8 + fVar20 * fVar12) - fVar6 * fVar13;
								rotation.w = ((fVar18 * fVar5 - fVar3 * fVar23) - fVar9 * fVar6) - fVar7 * fVar22;
								rotation.z = (fVar3 * fVar6 + fVar7 * fVar5 + fVar18 * fVar22) - fVar9 * fVar23;
								rotation.y = (fVar7 * fVar23 + fVar9 * fVar5 + fVar18 * fVar6) - fVar3 * fVar22;
								rotation.x = (fVar9 * fVar22 + fVar3 * fVar5 + fVar18 * fVar23) - fVar7 * fVar6;
								UVar24.y = fVar21;
								UVar24.x = fVar19;
								UVar24.z = fVar17;
								UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar24,rotation);
								if (end.t != null) {
									UnityEngine_Transform.SetPositionAndRotation(end.t,target,endRot);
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
		float fVar1;
		System_Collections_Generic_Dictionary_Material__Material__c *pSVar2;
		System_Collections_Generic_List_Material__c *pSVar3;
		Courtwork_CourtworkPlayerSkin_c *pCVar4;
		UnityEngine_SkinnedMeshRenderer_array *pUVar5;
		UnityEngine_Mesh_array *pUVar6;
		System_ValueTuple_int__int__int__array *pSVar7;
		System_Collections_Generic_List_Material__o *__this_00;
		System_Collections_Generic_Dictionary_Transform__ValueTuple_Vector3__Vector3___o *__this_01;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o *__this_02;
		System_Collections_Generic_Dictionary_Mesh__Mesh__o *__this_03;
		System_Collections_Generic_HashSet_Mesh__o *__this_04;
		Courtwork_CourtworkPlayerSkin_Link_array *pCVar8;
		UnityEngine_Vector3_array *pUVar9;
		UnityEngine_Quaternion_array *pUVar10;
		System_Single_array *pSVar11;
		System_Collections_Generic_List_Renderer__o *__this_05;
		System_Collections_Generic_Dictionary_int__List_SkinnedMeshRenderer___o *pSVar12;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar13;
		System_Collections_Generic_List_SkinnedMeshRenderer__o *__this_06;
		System_Collections_Generic_Dictionary_Renderer__bool__o *__this_07;
		System_Collections_Generic_List_Transform__o *__this_08;
		System_Collections_Generic_List_bool__o *__this_09;
		System_Collections_Generic_List_MeshFilter__o *__this_10;
		undefined8 uVar14;
		Il2CppRuntimeInterfaceOffsetPair *pIVar15;
		Il2CppClass *pIVar16;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		this.wearPal = -1;
		this.wearBeard = -99;
		this.wearTop = -99;
		pIVar16 = UnityEngine_SkinnedMeshRenderer____TypeInfo;
		this.wearBot = -99;
		this.hairCut = -99;
		this.hairPal = -1;
		this.beardPal = -1;
		uStack_68 = 3;
		uStack_70 = 6;
		pUVar5 = func_0x02615000(pIVar16,&uStack_70);
		this.accSmr = pUVar5;
		func_0x02614f88();
		uStack_78 = 3;
		uStack_80 = 6;
		pUVar6 = func_0x02615000(UnityEngine_Mesh____TypeInfo,&uStack_80);
		this.accMesh = pUVar6;
		func_0x02614f88();
		pSVar7 =  func_0x02614ff8(System_ValueTuple<int,_int,_int>___TypeInfo,6);
		this.accOn = pSVar7;
		func_0x02614f88(&this.accOn,pSVar7);
		this.accHatHair = -99;
		if (*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pCVar4 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		uVar14 = *(undefined8 *) ((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].interfaceType + 4);
		(this.headCentreRest).z = *(float *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].field_0xc;
		(this.headCentreRest).x = (float)(int)uVar14;
		(this.headCentreRest).y = (float)(int)((ulong)uVar14 >> 0x20);
		pIVar15 = pCVar4.interfaceOffsets;
		pIVar16 = pIVar15[7].interfaceType;
		(this.headRadiiRest).z = (float)pIVar15[7].offset;
		*(Il2CppClass **)&this.headRadiiRest = pIVar16;
		pSVar3 = System_Collections_Generic_List<Material>_TypeInfo;
		pIVar15 = pCVar4.interfaceOffsets;
		fVar1 = *(float *)((long)&pIVar15[8].interfaceType + 4);
		uVar14 = *(undefined8 *)&pIVar15[7].field_0xc;
		(this.skinCol).b = 0.0;
		(this.skinCol).a = 0.0;
		(this.skinCol).r = -1.0;
		(this.skinCol).g = 0.0;
		(this.eyePointRest).z = fVar1;
		(this.eyePointRest).x = (float)(int)uVar14;
		(this.eyePointRest).y = (float)(int)((ulong)uVar14 >> 0x20);
		__this_00 = func_0x02615454(pSVar3);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<Material>__ctor__);
		this.ownMats = __this_00;
		func_0x02614f88(&this.ownMats,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_ValueTuple<Vector3,_Vector3>>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<Vector3,_Vector3>>__ctor__);
		this.wearRest = __this_01;
		func_0x02614f88(&this.wearRest,__this_01);
		__this_02 =  func_0x02615454(System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>__ctor__);
		this.wearOrig = __this_02;
		func_0x02614f88(&this.wearOrig,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_Dictionary<Mesh,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_03, Method_System_Collections_Generic_Dictionary<Mesh,_Mesh>__ctor__);
		this.wearMade = __this_03;
		func_0x02614f88(&this.wearMade,__this_03);
		__this_04 =  func_0x02615454(System_Collections_Generic_HashSet<Mesh>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(__this_04, Method_System_Collections_Generic_HashSet<Mesh>__ctor__);
		this.wearMadeSet = __this_04;
		func_0x02614f88(&this.wearMadeSet,__this_04);
		pIVar16 = Courtwork_CourtworkPlayerSkin_Link____TypeInfo;
		this.s0 = 1.0;
		uStack_88 = 3;
		uStack_90 = 2;
		pCVar8 = func_0x02615000(pIVar16,&uStack_90);
		this.arm = pCVar8;
		func_0x02614f88(&this.arm,pCVar8);
		uStack_98 = 3;
		uStack_a0 = 2;
		pCVar8 =  func_0x02615000(Courtwork_CourtworkPlayerSkin_Link____TypeInfo,&uStack_a0);
		this.leg = pCVar8;
		func_0x02614f88(&this.leg,pCVar8);
		uStack_b8 = 5;
		uStack_c0 = 2;
		uStack_b0 = 3;
		pCVar8 =  func_0x02615000(Courtwork_CourtworkPlayerSkin_Link_____TypeInfo,&uStack_c0);
		this.finger = pCVar8;
		func_0x02614f88(&this.finger,pCVar8);
		uStack_d8 = 5;
		uStack_e0 = 2;
		uStack_d0 = 3;
		pUVar9 = func_0x02615000(UnityEngine_Vector3_____TypeInfo,&uStack_e0);
		this.fingerAx = pUVar9;
		func_0x02614f88(&this.fingerAx,pUVar9);
		uStack_f8 = 5;
		uStack_100 = 2;
		uStack_f0 = 3;
		pUVar10 =  func_0x02615000(UnityEngine_Quaternion_____TypeInfo,&uStack_100);
		this.fingerRel = pUVar10;
		func_0x02614f88(&this.fingerRel,pUVar10);
		pUVar9 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,2);
		this.oppAx = pUVar9;
		func_0x02614f88(&this.oppAx,pUVar9);
		uStack_108 = 2;
		uStack_110 = 2;
		pSVar11 = func_0x02615000(float____TypeInfo,&uStack_110);
		this.armLen = pSVar11;
		func_0x02614f88(&this.armLen,pSVar11);
		uStack_118 = 2;
		uStack_120 = 2;
		pSVar11 = func_0x02615000(float____TypeInfo,&uStack_120);
		this.legLen = pSVar11;
		func_0x02614f88(&this.legLen,pSVar11);
		__this_05 =  func_0x02615454(System_Collections_Generic_List<Renderer>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_05, Method_System_Collections_Generic_List<Renderer>__ctor__);
		this.turnedOff = __this_05;
		func_0x02614f88(&this.turnedOff,__this_05);
		pSVar12 =  func_0x02615454(System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TypeInfo);
		System_Collections_Generic_Dictionary<int,___Canon>.ctor(pSVar12,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>__ctor__);
		this.hairs = pSVar12;
		func_0x02614f88(&this.hairs,pSVar12);
		pSVar13 =  func_0x02615454(System_Collections_Generic_Dictionary<Material,_Material>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(pSVar13,  Method_System_Collections_Generic_Dictionary<Material,_Material>__ctor__);
		this.hairMats = pSVar13;
		func_0x02614f88(&this.hairMats,pSVar13);
		this.hairOn = -1;
		this.childCount = -1;
		(this.hairCol).b = 0.0;
		(this.hairCol).a = 0.0;
		(this.hairCol).r = -1.0;
		pSVar2 = System_Collections_Generic_Dictionary<Material,_Material>_TypeInfo;
		(this.hairCol).g = 0.0;
		this.seenBuild = -1;
		pSVar13 = func_0x02615454(pSVar2);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(pSVar13,  Method_System_Collections_Generic_Dictionary<Material,_Material>__ctor__);
		this.clothMats = pSVar13;
		func_0x02614f88(&this.clothMats,pSVar13);
		pSVar12 =  func_0x02615454(System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>_TypeInfo);
		System_Collections_Generic_Dictionary<int,___Canon>.ctor(pSVar12,  Method_System_Collections_Generic_Dictionary<int,_List<SkinnedMeshRenderer>>__ctor__);
		this.shirts = pSVar12;
		func_0x02614f88(&this.shirts,pSVar12);
		__this_06 =  func_0x02615454(System_Collections_Generic_List<SkinnedMeshRenderer>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_06,  Method_System_Collections_Generic_List<SkinnedMeshRenderer>__ctor__);
		this.bodies = __this_06;
		func_0x02614f88(&this.bodies,__this_06);
		(this.shirtCol).b = 0.0;
		(this.shirtCol).a = 0.0;
		(this.shirtCol).r = -1.0;
		(this.shirtCol).g = 0.0;
		this.shirtOn = -2;
		__this_07 =  func_0x02615454(System_Collections_Generic_Dictionary<Renderer,_bool>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_bool>.ctor(__this_07,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>__ctor__);
		this.keptGear = __this_07;
		func_0x02614f88(&this.keptGear,__this_07);
		__this_08 =  func_0x02615454(System_Collections_Generic_List<Transform>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_08, Method_System_Collections_Generic_List<Transform>__ctor__);
		this.wearKids = __this_08;
		func_0x02614f88(&this.wearKids,__this_08);
		__this_09 =  func_0x02615454(System_Collections_Generic_List<bool>_TypeInfo);
		System_Collections_Generic_List<bool>.ctor(__this_09,Method_System_Collections_Generic_List<bool>__ctor__);
		this.wearKidFace = __this_09;
		func_0x02614f88(&this.wearKidFace,__this_09);
		__this_10 =  func_0x02615454(System_Collections_Generic_List<MeshFilter>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_10, Method_System_Collections_Generic_List<MeshFilter>__ctor__);
		this.wearKidMf = __this_10;
		func_0x02614f88(&this.wearKidMf,__this_10);
		this.wearKidsCount = -1;
		UnityEngine_MonoBehaviour.ctor(this);
		return;
	}

	private static void .cctor()
	{
		System_Collections_Generic_Dictionary_int__float____c *pSVar1;
		Courtwork_CourtworkPlayerSkin_c *pCVar2;
		System_String_o *pSVar3;
		int iVar4;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Il2CppClass *pIVar5;
		long *plVar6;
		undefined8 uVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets.interfaceType = 1;
		iVar4 = UnityEngine_Shader.PropertyToID("_CoverBits");
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[3].offset = iVar4;
		pSVar1 = System_Collections_Generic_Dictionary<int,_float[]>_TypeInfo;
		pIVar8 = pCVar2.interfaceOffsets;
		*(undefined8 *)&pIVar8[4].field_0xc = 0x3fc7ae1400000000;
		*(undefined4 *)((long)&pIVar8[5].interfaceType + 4) = 0xbba3d70a;
		this = func_0x02615454(pSVar1);
		System_Collections_Generic_Dictionary<int,___Canon>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_float[]>__ctor__);
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[5].offset = this;
		func_0x02614f88(&pCVar2.interfaceOffsets[5].offset,this);
		pSVar3 = "_CPSelfView";
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		*(undefined1 *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[6].interfaceType = 0;
		pIVar8 = pCVar2.interfaceOffsets;
		*(undefined8 *)((long)&pIVar8[6].interfaceType + 4) = 0x3ffa7efa00000000;
		*(undefined4 *)&pIVar8[6].field_0xc = 0x3d408312;
		pIVar8 = pCVar2.interfaceOffsets;
		pIVar8[7].offset = 0x3e1374bc;
		pIVar8[7].interfaceType = 0x3e21cac13df3b646;
		pIVar8 = pCVar2.interfaceOffsets;
		*(undefined8 *)&pIVar8[7].field_0xc = 0x3ffd0e5600000000;
		*(undefined4 *)((long)&pIVar8[8].interfaceType + 4) = 0x3dd70a3d;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		pSVar3 = "_HeadHideOn";
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].offset = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		pSVar3 = "_HeadHideMtx";
		*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[10].field_0xc = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		pSVar3 = "_HairColor";
		*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xb].interfaceType = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		pSVar3 = "_Kind";
		*(int *)((long)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xb].interfaceType + 4) = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xb].offset = iVar4;
		pIVar5 = func_0x02615454(System_Collections_Generic_List<Renderer>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(pIVar5, Method_System_Collections_Generic_List<Renderer>__ctor__);
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].interfaceType = pIVar5;
		func_0x02614f88(pCVar2.interfaceOffsets + 0xc,pIVar5);
		iVar4 = UnityEngine_Shader.PropertyToID("_SkinTint");
		pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xc].offset = iVar4;
		pSVar3 = "_ClothColor";
		pIVar8 = pCVar2.interfaceOffsets;
		*(undefined8 *)&pIVar8[0xc].field_0xc = 0x3fc000003fc66666;
		*(undefined4 *)((long)&pIVar8[0xd].interfaceType + 4) = 0x3fc66666;
		iVar4 = UnityEngine_Shader.PropertyToID(pSVar3);
		Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xd].offset = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID("_CoverMask");
		pIVar5 = float____TypeInfo;
		*(int *)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xd].field_0xc = iVar4;
		uStack_68 = 3;
		uStack_70 = 4;
		pIVar5 = func_0x02615000(pIVar5,&uStack_70);
		if (pIVar5 == null) {
		LAB_029b9e38:
			uVar7 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if ((long)pIVar5.namespaze * (ulong)*(uint *)(pIVar5.image + 0xfc) < 0x31) {
				func_0x05c33a00(&pIVar5.byval_arg,_DAT_06081a40);
				pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
				Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xe].interfaceType = pIVar5;
				func_0x02614f88(pCVar2.interfaceOffsets + 0xe,pIVar5);
				uStack_78 = 3;
				uStack_80 = 4;
				plVar6 = (long *)func_0x02615000(float____TypeInfo,&uStack_80);
				if (plVar6 == (long *)0x0) goto LAB_029b9e38;
				if (plVar6[3] * (ulong)*(uint *)(*plVar6 + 0xfc) < 0x31) {
					func_0x05c33a00(plVar6 + 4,_DAT_06081bc8);
					pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
					*(long **)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xe].offset = plVar6;
					func_0x02614f88(&pCVar2.interfaceOffsets[0xe].offset,plVar6);
					pIVar5 = func_0x02614ff8(float___TypeInfo,3);
					if (pIVar5 == null) goto LAB_029b9e38;
					if ((long)pIVar5.namespaze * (ulong)*(uint *)(pIVar5.image + 0xfc) < 0xd) {
						func_0x05c33a00(&pIVar5.byval_arg,_DAT_06081f58);
						pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
						Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xf].interfaceType = pIVar5;
						func_0x02614f88(pCVar2.interfaceOffsets + 0xf,pIVar5);
						plVar6 = (long *)func_0x02614ff8(float___TypeInfo,3);
						if (plVar6 == (long *)0x0) goto LAB_029b9e38;
						if (plVar6[3] * (ulong)*(uint *)(*plVar6 + 0xfc) < 0xd) {
							func_0x05c33a00(plVar6 + 4,_DAT_06081948);
							pCVar2 = Courtwork_CourtworkPlayerSkin_TypeInfo;
							*(long **)&Courtwork_CourtworkPlayerSkin_TypeInfo.interfaceOffsets[0xf].offset = plVar6;
							func_0x02614f88(&pCVar2.interfaceOffsets[0xf].offset,plVar6);
							return;
						}
					}
				}
			}
			uVar7 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar7,0);
	}

	[CompilerGenerated]
	internal static void <ApplyWear>g__Bit|57_0(int b, ref CourtworkPlayerSkin.<>c__DisplayClass57_0 )
	{
		uint uVar1;
		long lVar2;

		lVar2 = *param_2;
		uVar1 = param_1 / 0x18;
		if (uVar1 < *(uint *)(lVar2 + 0x18)) {
			lVar2 = lVar2 + (long)(int)uVar1 * 4;
			*(uint *)(lVar2 + 0x20) = *(uint *)(lVar2 + 0x20) | 1 << (ulong)(param_1 + uVar1 * 8 & 0x1f);
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	private Transform <Build>g__B|138_0(HumanBodyBones b, ref CourtworkPlayerSkin.<>c__DisplayClass138_0 )
	{
		bool bVar1;
		UnityEngine_Transform_o *x;
		System_String_o *pSVar2;
		System_String_o *str0;
		System_InvalidOperationException_o *this;
		undefined8 uVar3;
		undefined8 uStack_38;
		undefined8 uStack_30;
		int iStack_28;

		x = UnityEngine_Animator.GetBoneTransform(*param_3,param_2);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			return x;
		}
		uStack_38 = func_0x02614fe8(&UnityEngine_HumanBodyBones_TypeInfo);
		uStack_30 = 0xffffffffffffffff;
		iStack_28 = param_2;
		pSVar2 = System_Enum.ToString(&uStack_38);
		str0 = func_0x02614fe8(&"bone not mapped: ");
		pSVar2 = System_String.Concat(str0,pSVar2);
		func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
		this = func_0x02615454();
		System_InvalidOperationException.ctor(this,pSVar2);
		uVar3 = func_0x02614fe8(&Method_Courtwork_CourtworkPlayerSkin_<Build>g__B_138_0__);
		FUN_02615078(this,uVar3);
	}

	[CompilerGenerated]
	private CourtworkPlayerSkin.Link <Build>g__Rest|138_1(Transform t, ref CourtworkPlayerSkin.<>c__DisplayClass138_0 )
	{
		ulong uVar1;
		undefined1 auVar2 [16];
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		UnityEngine_Transform_o *this;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined4 extraout_var;
		undefined4 extraout_var_00;
		float fVar9;
		undefined1 auVar10 [16];
		float fVar11;
		undefined1 auVar12 [16];
		undefined1 auVar13 [16];
		float fVar14;
		undefined1 auVar15 [16];
		undefined1 auVar16 [16];
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Transform_o *pUStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;

		uStack_48 = 0;
		uStack_50 = 0;
		uStack_38 = 0;
		uStack_40 = 0;
		pUStack_58 = param_3;
		func_0x02614f88(&pUStack_58);
		if (param_3 != null) {
			fVar6 = *(float *)(param_4 + 0x14);
			fVar7 = *(float *)(param_4 + 0x10);
			uVar1 = *(ulong *)(param_4 + 8);
			UVar20 = UnityEngine_Transform.get_rotation(param_3);
			fVar14 = UVar20.w;
			fVar11 = UVar20.z;
			fVar9 = UVar20.y;
			fVar8 = UVar20.x;
			auVar2._8_8_ = 0;
			auVar2._0_8_ = uVar1;
			fVar17 = (float)uVar1;
			fVar18 = (float)(uVar1 >> 0x20);
			this = *(UnityEngine_Transform_o **)(param_2 + 0x138);
			auVar15._4_4_ = fVar14;
			auVar15._0_4_ = fVar14;
			auVar15._8_4_ = fVar14;
			auVar15._12_4_ = fVar14;
			auVar4._8_8_ = 0;
			auVar4._0_8_ = CONCAT44(0,fVar7);
			auVar3._8_8_ = 0;
			auVar3._0_8_ = CONCAT44(0,fVar7);
			auVar10._4_4_ = fVar14;
			auVar10._0_4_ = fVar8;
			auVar10._8_4_ = extraout_var;
			auVar10._12_4_ = extraout_var_00;
			auVar15 = NEON_ext(auVar15,auVar10,4,1);
			auVar13._4_4_ = fVar14;
			auVar13._0_4_ = fVar8;
			auVar13._8_4_ = fVar11;
			auVar13._12_4_ = extraout_var_00;
			auVar16._4_4_ = fVar14;
			auVar16._0_4_ = fVar8;
			auVar16._8_4_ = fVar11;
			auVar16._12_4_ = extraout_var_00;
			auVar16 = NEON_ext(auVar13,auVar16,4,1);
			fVar5 = auVar16._4_4_;
			auVar10 = NEON_ext(auVar3,auVar4,4,1);
			auVar10 = NEON_ext(auVar10,auVar2,0xc,1);
			auVar12._4_4_ = fVar9;
			auVar12._0_4_ = fVar5;
			auVar12._8_4_ = fVar5;
			auVar12._12_4_ = auVar16._12_4_;
			auVar13 = NEON_rev64(auVar12,4);
			uStack_48 = CONCAT44(((fVar6 * fVar14 - fVar17 * auVar15._12_4_) - fVar18 * fVar9) - auVar10._0_4_ * auVar13._12_4_, (fVar6 * fVar11 + fVar7 * auVar15._8_4_ + fVar17 * fVar9) - auVar10._8_4_ * auVar13._8_4_);
			uStack_50 = CONCAT44((fVar18 * fVar14 + fVar6 * fVar9 + fVar7 * auVar16._12_4_) - auVar10._4_4_ * auVar13._4_4_, (fVar6 * fVar8 + fVar17 * auVar15._0_4_ + fVar18 * fVar5) - auVar10._0_4_ * auVar13._0_4_);
			UVar19 = UnityEngine_Transform.get_position(param_3);
			if (this != null) {
				UVar19 = UnityEngine_Transform.InverseTransformPoint(this,UVar19);
				uStack_38 = CONCAT44(uStack_38._4_4_,UVar19.z);
				uStack_40 = UVar19._0_8_;
				param_1[1] = uStack_50;
				*param_1 = pUStack_58;
				param_1[3] = uStack_40;
				param_1[2] = uStack_48;
				param_1[4] = uStack_38;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static CourtworkPlayerSkin.Link <Build>g__Aim|138_2(CourtworkPlayerSkin.Link l, Vector3 ownDir, Vector3 avatarDir)
	{
		UnityEngine_Quaternion_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined1 auVar17 [16];
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];
		float fVar20;
		undefined1 auVar21 [16];
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Quaternion_o UVar25;
		UnityEngine_Vector3_o UStack_38;
		UnityEngine_Vector3_o UStack_2c;

		UStack_38.z = avatarDir.z;
		UStack_38.y = avatarDir.y;
		UStack_38.x = avatarDir.x;
		UStack_2c.z = ownDir.z;
		UStack_2c.y = ownDir.y;
		UStack_2c.x = ownDir.x;
		if ((1e-08 < UStack_2c.z * UStack_2c.z + UStack_2c.x * UStack_2c.x + UStack_2c.y * UStack_2c.y) && (1e-08 < UStack_38.z * UStack_38.z + UStack_38.x * UStack_38.x + UStack_38.y * UStack_38.y)) {
			UVar25 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_2c,&UStack_38);
			fVar20 = UVar25.w;
			fVar16 = UVar25.z;
			fVar15 = UVar25.y;
			fVar12 = UVar25.x;
			pUVar1 = &l.a;
			uVar7 = (l.a).z;
			uVar8 = (l.a).w;
			uVar5 = pUVar1.x;
			uVar6 = pUVar1.y;
			uVar9 = pUVar1.x;
			uVar10 = pUVar1.y;
			uVar11 = pUVar1.z;
			auVar18._8_4_ = uVar11;
			auVar18._4_4_ = uVar10;
			auVar18._0_4_ = uVar9;
			auVar17._4_4_ = uVar8;
			auVar17._0_4_ = uVar8;
			auVar17._8_4_ = uVar8;
			auVar17._12_4_ = uVar8;
			auVar18._12_4_ = uVar8;
			auVar18 = NEON_ext(auVar17,auVar18,4,1);
			fVar13 = fVar12 * (float)uVar6;
			fVar14 = fVar15 * (float)uVar6;
			fVar22 = fVar16 * (float)uVar6;
			fVar23 = fVar12 * (float)uVar7;
			fVar24 = fVar16 * (float)uVar7;
			auVar19._4_4_ = fVar13;
			auVar19._0_4_ = fVar16 * (float)uVar5;
			auVar19._8_4_ = fVar15 * (float)uVar7;
			auVar19._12_4_ = fVar14;
			auVar21._4_4_ = fVar13;
			auVar21._0_4_ = fVar16 * (float)uVar5;
			auVar21._8_4_ = fVar15 * (float)uVar7;
			auVar21._12_4_ = fVar14;
			auVar19 = NEON_ext(auVar19,auVar21,4,1);
			auVar3._4_4_ = fVar22;
			auVar3._0_4_ = fVar15 * (float)uVar5;
			auVar3._8_4_ = fVar23;
			auVar3._12_4_ = fVar24;
			auVar4._4_4_ = fVar22;
			auVar4._0_4_ = fVar15 * (float)uVar5;
			auVar4._8_4_ = fVar23;
			auVar4._12_4_ = fVar24;
			auVar21 = NEON_ext(auVar3,auVar4,0xc,1);
			(l.a).z = ((float)uVar7 * fVar20 + fVar16 * auVar18._8_4_ + fVar13) - auVar21._4_4_;
			(l.a).w = (((float)uVar8 * fVar20 - fVar12 * auVar18._12_4_) - fVar14) - fVar24;
			(l.a).x = ((float)uVar5 * fVar20 + fVar12 * auVar18._0_4_ + auVar19._4_4_) - fVar22;
			(l.a).y = ((float)uVar6 * fVar20 + fVar15 * auVar18._4_4_ + auVar19._12_4_) - fVar23;
		}
		fVar12 = (l.a).x;
		fVar13 = (l.a).y;
		pUVar2 = l.t;
		fVar14 = (l.rest).x;
		fVar15 = (l.rest).y;
		fVar16 = (l.a).z;
		fVar20 = (l.a).w;
		*(undefined8 *)&(__return_storage_ptr__.rest).z = *(undefined8 *)&(l.rest).z;
		(__return_storage_ptr__.a).x = fVar12;
		(__return_storage_ptr__.a).y = fVar13;
		__return_storage_ptr__.t = pUVar2;
		(__return_storage_ptr__.rest).x = fVar14;
		(__return_storage_ptr__.rest).y = fVar15;
		(__return_storage_ptr__.a).z = fVar16;
		(__return_storage_ptr__.a).w = fVar20;
		return;
	}

	[CompilerGenerated]
	private Transform <Pose>g__G|175_0(int i)
	{
		SunsetCourt_CourtworkAvatar_o *pSVar1;
		UnityEngine_Transform_array *pUVar2;

		pSVar1 = this.avatar;
		pUVar2 = pSVar1.bones;
		if (pUVar2 != null) {
			if ((uint)i < (uint)pUVar2.Length) {
				return pUVar2[i];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException(pSVar1,i,0);
	}

	[CompilerGenerated]
	internal static Vector3 <FingerHinges>g__L|182_0(Transform t, ref CourtworkPlayerSkin.<>c__DisplayClass182_0 )
	{
		if (param_1 != null) {
			UnityEngine_Transform.get_position(param_1);
			if (*(UnityEngine_Transform_o **)(param_2 + 0x10) != null) {
				UnityEngine_Transform.get_position(*(UnityEngine_Transform_o **)(param_2 + 0x10));
				return 0;
			}
		}
		ThrowNullReferenceException();
	}
}

