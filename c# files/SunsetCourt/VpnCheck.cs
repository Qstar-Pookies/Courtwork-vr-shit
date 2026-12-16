// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class VpnCheck // TypeDefIndex: 2446
{
	// Fields
	private const float Every = 10;
	private static float next; // 0x0
	private static bool active; // 0x4
	private const int TransportVpn = 4;

	// Properties
	public static bool Active { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		*(undefined4 *)&SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets.interfaceType = 0;
		*(undefined1 *)((long)&SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets.interfaceType + 4) = 0;
		return;
	}

	public static bool get_Active()
	{
		bool bVar1;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		float fVar3;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		pIVar2 = SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets;
		if (*(float *)&pIVar2.interfaceType <= fVar3) {
			fVar3 = UnityEngine_Time.get_unscaledTime();
			*(float *)&SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets.interfaceType = fVar3 + 10.0;
			bVar1 = SunsetCourt_VpnCheck.Look(method_00);
			*(bool *)((long)&SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
			pIVar2 = SunsetCourt_VpnCheck_TypeInfo.interfaceOffsets;
		}
		return (bool)*(undefined1 *)((long)&pIVar2.interfaceType + 4);
	}

	private static bool Look()
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		UnityEngine_AndroidJavaClass_o *this;
		long lVar4;
		System___Canon_o *__this_00;
		System___Canon_o *__this_01;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		byte *pbVar7;
		long *plVar8;
		System___Canon_c *pSVar9;
		UnityEngine_AndroidJavaClass_c *pUVar10;
		ulong uVar11;
		int *piVar12;
		byte bVar13;

		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar2 = UnityEngine_Application.get_internetReachability();
		pMVar3 = (ulong)uVar2;
		if (uVar2 != 0) {
			bVar1 = SunsetCourt_VpnCheck.VpnNetwork(pMVar3);
			if (!bVar1) {
				this =  func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
				UnityEngine_AndroidJavaClass.ctor(this,"java.net.NetworkInterface");
				pMVar3 = Method_System_Array_Empty<object>__;
				plVar8 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
				if (plVar8 == (long *)0x0) {
					func_0x02650e78(Method_System_Array_Empty<object>__);
					plVar8 = *(long **)(pMVar3 + 0x38);
				}
				lVar4 = *plVar8;
				if (*(int *)(lVar4 + 0xdc) == 0) {
					func_0x02615088();
					lVar4 = **(long **)(pMVar3 + 0x38);
				}
				__this_00 = UnityEngine_AndroidJavaObject.CallStatic<__Canon>(this,"getNetworkInterfaces", **(undefined8 **)(lVar4 + 0x98),  Method_UnityEngine_AndroidJavaObject_CallStatic<AndroidJavaObject>__);
				if (__this_00 == null) {
					bVar13 = 0;
					uVar2 = 3;
				}
				else {
					bVar13 = 0;
					do {
						pMVar3 = Method_System_Array_Empty<object>__;
						plVar8 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
						if (plVar8 == (long *)0x0) {
							func_0x02650e78(Method_System_Array_Empty<object>__);
							plVar8 = *(long **)(pMVar3 + 0x38);
						}
						lVar4 = *plVar8;
						if (*(int *)(lVar4 + 0xdc) == 0) {
							func_0x02615088();
							lVar4 = **(long **)(pMVar3 + 0x38);
						}
						bVar1 = UnityEngine_AndroidJavaObject.Call<bool>(__this_00,"hasMoreElements", **(undefined8 **)(lVar4 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<bool>__);
						pMVar3 = Method_System_Array_Empty<object>__;
						if (!bVar1) {
							uVar2 = 8;
							break;
						}
						plVar8 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
						if (plVar8 == (long *)0x0) {
							func_0x02650e78(Method_System_Array_Empty<object>__);
							plVar8 = *(long **)(pMVar3 + 0x38);
						}
						lVar4 = *plVar8;
						if (*(int *)(lVar4 + 0xdc) == 0) {
							func_0x02615088();
							lVar4 = **(long **)(pMVar3 + 0x38);
						}
						__this_01 = UnityEngine_AndroidJavaObject.Call<__Canon>(__this_00,"nextElement", **(undefined8 **)(lVar4 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
						pMVar3 = Method_System_Array_Empty<object>__;
						plVar8 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
						if (plVar8 == (long *)0x0) {
							func_0x02650e78(Method_System_Array_Empty<object>__);
							plVar8 = *(long **)(pMVar3 + 0x38);
						}
						lVar4 = *plVar8;
						if (*(int *)(lVar4 + 0xdc) == 0) {
							func_0x02615088();
							lVar4 = **(long **)(pMVar3 + 0x38);
						}
						pSVar5 =  UnityEngine_AndroidJavaObject.Call<__Canon>(__this_01,"getName", **(undefined8 **)(lVar4 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<string>__);
						pSVar6 = "";
						if (pSVar5 != null) {
							pSVar6 = pSVar5;
						}
						pSVar6 = System_String.ToLowerInvariant(pSVar6);
						bVar1 = System_String.StartsWith(pSVar6,"tun");
						if ((((bVar1) || (bVar1 = System_String.StartsWith(pSVar6,"tap"), bVar1)) || (bVar1 = System_String.StartsWith(pSVar6,"ppp"), bVar1)) || (bVar1 = System_String.StartsWith(pSVar6,"wg"), bVar1)) {
							pMVar3 = Method_System_Array_Empty<object>__;
							plVar8 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
							if (plVar8 == (long *)0x0) {
								func_0x02650e78(Method_System_Array_Empty<object>__);
								plVar8 = *(long **)(pMVar3 + 0x38);
							}
							lVar4 = *plVar8;
							if (*(int *)(lVar4 + 0xdc) == 0) {
								func_0x02615088();
								lVar4 = **(long **)(pMVar3 + 0x38);
							}
							bVar1 = UnityEngine_AndroidJavaObject.Call<bool>(__this_01,"isUp", **(undefined8 **)(lVar4 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<bool>__);
							if (!bVar1) goto LAB_028ca2a4;
							uVar2 = 3;
							bVar13 = 1;
						}
						else {
		LAB_028ca2a4:
							uVar2 = 2;
						}
						if (__this_01 != null) {
							pSVar9 = __this_01.klass;
							uVar11 = (ulong)*(ushort *)&pSVar9.field_0x126;
							if (uVar11 != 0) {
								piVar12 = (int *)(*(long *)&pSVar9.field_0x90 + 8);
								do {
									if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
										pbVar7 = &pSVar9.typeHierarchyDepth + (long)*piVar12 * 0x10;
										goto LAB_028ca308;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							pbVar7 = (byte *)func_0x0265150c(__this_01,System_IDisposable_TypeInfo,0);
		LAB_028ca308:
							(**(code **)pbVar7)(__this_01, (((System___Canon_VTable *)(pbVar7 + 8))._0_Equals).methodPtr);
						}
					} while ((uVar2 | 2) == 2);
				}
				if (__this_00 != null) {
					pSVar9 = __this_00.klass;
					uVar11 = (ulong)*(ushort *)&pSVar9.field_0x126;
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)&pSVar9.field_0x90 + 8);
						do {
							if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
								pbVar7 = &pSVar9.typeHierarchyDepth + (long)*piVar12 * 0x10;
								goto LAB_028ca434;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					pbVar7 = (byte *)func_0x0265150c(__this_00,System_IDisposable_TypeInfo,0);
		LAB_028ca434:
					(**(code **)pbVar7)(__this_00,(((System___Canon_VTable *)(pbVar7 + 8))._0_Equals).methodPtr);
				}
				if ((uVar2 | 8) == 8) {
					uVar2 = 9;
				}
				if (this != null) {
					pUVar10 = this.klass;
					uVar11 = (ulong)*(ushort *)&pUVar10.field_0x126;
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)&pUVar10.field_0x90 + 8);
						do {
							if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
								pbVar7 = &pUVar10.typeHierarchyDepth + (long)*piVar12 * 0x10;
								goto LAB_028ca4c0;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					pbVar7 = (byte *)func_0x0265150c(this,System_IDisposable_TypeInfo,0);
		LAB_028ca4c0:
					(**(code **)pbVar7)(this,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar7 + 8))._0_Equals).methodPtr);
				}
				return (bool)(uVar2 == 3 & bVar13);
			}
			pMVar3 = 0x1;
		}
		return SUB81(pMVar3,0);
	}

	private static bool VpnNetwork()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_AndroidJavaClass_o *pUVar3;
		System___Canon_o *pSVar4;
		System_Object_array *pSVar5;
		long lVar6;
		System___Canon_o *pSVar7;
		MethodInfo **ppMVar8;
		byte *pbVar9;
		System_String_o *pSVar10;
		System_String_o *str0;
		long *plVar11;
		undefined8 uVar12;
		long *plVar13;
		ulong uVar14;
		Il2CppClass *pIVar15;
		System___Canon_c *pSVar16;
		UnityEngine_AndroidJavaClass_c *pUVar17;
		int *piVar18;
		Il2CppObject *pIVar19;
		int iVar20;
		ulong uVar21;
		undefined1 auVar22 [12];
		undefined4 uStack_114;
		System___Canon_o **ppSStack_110;
		long lStack_108;
		char cStack_100;
		Il2CppObject **ppIStack_f8;
		long lStack_f0;
		char cStack_e8;
		System___Canon_o **ppSStack_e0;
		long lStack_d8;
		char cStack_d0;
		System___Canon_o **ppSStack_c8;
		long lStack_c0;
		char cStack_b8;
		UnityEngine_AndroidJavaClass_o **ppUStack_b0;
		long lStack_a8;
		char cStack_a0;
		long lStack_98;
		int iStack_90;
		System___Canon_o *pSStack_88;
		Il2CppObject *pIStack_80;
		System___Canon_o *pSStack_78;
		System___Canon_o *pSStack_70;
		UnityEngine_AndroidJavaClass_o *pUStack_68;

		pSStack_70 = 0x0;
		pUStack_68 = 0x0;
		pIStack_80 = 0x0;
		pSStack_78 = 0x0;
		pSStack_88 = 0x0;
		iStack_90 = 0;
		pUVar3 = func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
		UnityEngine_AndroidJavaClass.ctor(pUVar3,"com.unity3d.player.UnityPlayer");
		ppUStack_b0 = &pUStack_68;
		lStack_a8 = 0;
		cStack_a0 = '\0';
		pUStack_68 = pUVar3;
		pSVar4 = UnityEngine_AndroidJavaObject.GetStatic<__Canon>(pUVar3,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
		ppSStack_c8 = &pSStack_70;
		lStack_c0 = 0;
		cStack_b8 = '\0';
		pSStack_70 = pSVar4;
		pSVar5 = func_0x02614ff8(object___TypeInfo,1);
		if (pSVar5 != null) {
			pSVar5[0] = "connectivity";
			func_0x02614f88();
			if (pSVar4 != null) {
				pSVar4 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar4,"getSystemService",pSVar5,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				pMVar1 = Method_System_Array_Empty<object>__;
				ppSStack_e0 = &pSStack_78;
				pSStack_78 = pSVar4;
				lStack_d8 = 0;
				cStack_d0 = '\0';
				bVar2 = false;
				if (pSVar4 != null) {
					plVar13 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
					if (plVar13 == (long *)0x0) {
						func_0x02650e78(Method_System_Array_Empty<object>__);
						plVar13 = *(long **)(pMVar1 + 0x38);
					}
					lVar6 = *plVar13;
					if (*(int *)(lVar6 + 0xdc) == 0) {
						func_0x02615088();
						lVar6 = **(long **)(pMVar1 + 0x38);
					}
					pSVar4 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar4,"getAllNetworks", **(undefined8 **)(lVar6 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject[]>__);
					if ((pSVar4 == null) || ((int)pSVar4[1].klass < 1)) {
						bVar2 = false;
					}
					else {
						uVar21 = 0;
						bVar2 = false;
						uVar14 = (ulong)pSVar4[1].klass & 0xffffffff;
						do {
							pSVar7 = pSStack_78;
							lStack_f0 = 0;
							cStack_e8 = '\0';
							pIVar19 = (&pSVar4[1].monitor)[uVar21];
							pIStack_80 = pIVar19;
							ppIStack_f8 = &pIStack_80;
							if (bVar2 == false) {
								pSVar5 = func_0x02614ff8(object___TypeInfo,1);
								if (pSVar5 == null) {
		LAB_028c9930:
									ThrowNullReferenceException();
								}
								pSVar5[0] = pIVar19;
								func_0x02614f88(pSVar5.m_Items,pIVar19);
								if (pSVar7 == null) goto LAB_028c9930;
								pSVar7 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getNetworkCapabilities", pSVar5, Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
								pSStack_88 = pSVar7;
								lStack_108 = 0;
								cStack_100 = '\0';
								bVar2 = false;
								ppSStack_110 = &pSStack_88;
								if (pSVar7 != null) {
									pSVar5 = func_0x02614ff8(object___TypeInfo,1);
									uStack_114 = 4;
									pIVar19 = func_0x02615090(int_TypeInfo,&uStack_114);
									pSVar5[0] = pIVar19;
									func_0x02614f88(pSVar5.m_Items,pIVar19);
									bVar2 = UnityEngine_AndroidJavaObject.Call<bool>(pSVar7,"hasTransport", pSVar5, Method_UnityEngine_AndroidJavaObject_Call<bool>__);
								}
								pSVar7 = *ppSStack_110;
								if (pSVar7 != null) {
									pSVar16 = pSVar7.klass;
									uVar14 = (ulong)*(ushort *)&pSVar16.field_0x126;
									if (uVar14 != 0) {
										piVar18 = (int *)(*(long *)&pSVar16.field_0x90 + 8);
										do {
											if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
												pbVar9 = &pSVar16.typeHierarchyDepth + (long)*piVar18 * 0x10;
												goto LAB_028c9870;
											}
											uVar14 = uVar14 - 1;
											piVar18 = piVar18 + 4;
										} while (uVar14 != 0);
									}
									pbVar9 = (byte *)func_0x0265150c(pSVar7,System_IDisposable_TypeInfo,0);
		LAB_028c9870:
									(**(code **)pbVar9)(pSVar7,(((System___Canon_VTable *)(pbVar9 + 8))._0_Equals). methodPtr);
								}
								if (lStack_108 != 0) {
									auVar22 = func_0x0261545c();
									iVar20 = auVar22._8_4_;
									uVar12 = auVar22._0_8_;
									func_0x022edda4(&ppIStack_f8);
									if (iVar20 == 2) {
										func_0x05c339b0(uVar12);
										cStack_d0 = '\x01';
										func_0x05c339c0();
									}
									else {
										if (iVar20 != 1) {
											func_0x022edda4(&ppSStack_e0);
											bVar2 = false;
											if (iVar20 == 2) {
												func_0x05c339b0(uVar12);
												cStack_b8 = '\x01';
												func_0x05c339c0();
											}
											else {
												if (iVar20 != 1) {
													func_0x022edda4(&ppSStack_c8);
													if (iVar20 == 2) {
														func_0x05c339b0(uVar12);
														cStack_a0 = '\x01';
														func_0x05c339c0();
													}
													else {
														if (iVar20 != 1) {
															func_0x022edda4(&ppUStack_b0);
															if (iVar20 == 1) {
																plVar13 = (long *)func_0x05c339b0(uVar12);
																uVar21 = func_0x026156d0(System_Exception_TypeInfo, *(undefined8 *)*plVar13);
																if ((uVar21 & 1) != 0) {
																	(&lStack_98)[iStack_90] = *plVar13;
																	iVar20 = iStack_90;
																	iStack_90 = iStack_90 + 1;
																	func_0x05c339c0();
																	goto LAB_028c9bc4;
																}
																plVar11 = (long *)func_0x05c339d0(8);
																*plVar11 = *plVar13;
																uVar12 = func_0x05c339e0(plVar11,& PTR__ZTVN10__cxxabiv117__class_type_infoE_16__05c39ef8,0);
																func_0x05c339c0();
															}
															FUN_02708c2c(uVar12);
														}
														plVar13 = (long *)func_0x05c339b0(uVar12);
														lStack_a8 = *plVar13;
														func_0x05c339c0();
													}
													iVar20 = 0;
													goto LAB_028c9b44;
												}
												plVar13 = (long *)func_0x05c339b0(uVar12);
												lStack_c0 = *plVar13;
												func_0x05c339c0();
											}
											iVar20 = 0;
											bVar2 = false;
											goto LAB_028c9ad0;
										}
										plVar13 = (long *)func_0x05c339b0(uVar12);
										lStack_d8 = *plVar13;
										func_0x05c339c0();
									}
									iVar20 = 0;
									bVar2 = false;
									goto LAB_028c9a5c;
								}
								if (cStack_100 != '\0') {
									FUN_0264fc44();
								}
							}
							else {
								bVar2 = true;
							}
							pIVar19 = *ppIStack_f8;
							if (pIVar19 != null) {
								pIVar15 = pIVar19.klass;
								uVar14 = (ulong)*(ushort *)&pIVar15.field_0x126;
								if (uVar14 != 0) {
									piVar18 = (int *)(*(long *)&pIVar15.field_0x90 + 8);
									do {
										if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
											ppMVar8 = &pIVar15.vtable[(long)*piVar18 + -1].method;
											goto LAB_028c98f4;
										}
										uVar14 = uVar14 - 1;
										piVar18 = piVar18 + 4;
									} while (uVar14 != 0);
								}
								ppMVar8 = (MethodInfo **)func_0x0265150c(pIVar19,System_IDisposable_TypeInfo,0);
		LAB_028c98f4:
								(*(code *)*ppMVar8)(pIVar19,ppMVar8[1]);
							}
							if (lStack_f0 != 0) {
								func_0x0261545c();
								goto LAB_028c9c54;
							}
							if (cStack_e8 != '\0') {
								FUN_0264fc44();
							}
							uVar14 = (ulong)*(uint *)&pSVar4[1].klass;
							uVar21 = uVar21 + 1;
						} while ((long)uVar21 < (long)(int)*(uint *)&pSVar4[1].klass);
					}
				}
				iVar20 = 3;
		LAB_028c9a5c:
				pSVar4 = *ppSStack_e0;
				if (pSVar4 != null) {
					pSVar16 = pSVar4.klass;
					uVar21 = (ulong)*(ushort *)&pSVar16.field_0x126;
					if (uVar21 != 0) {
						piVar18 = (int *)(*(long *)&pSVar16.field_0x90 + 8);
						do {
							if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
								pbVar9 = &pSVar16.typeHierarchyDepth + (long)*piVar18 * 0x10;
								goto LAB_028c9ab4;
							}
							uVar21 = uVar21 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar21 != 0);
					}
					pbVar9 = (byte *)func_0x0265150c(pSVar4,System_IDisposable_TypeInfo,0);
		LAB_028c9ab4:
					(**(code **)pbVar9)(pSVar4,(((System___Canon_VTable *)(pbVar9 + 8))._0_Equals).methodPtr);
				}
				if (lStack_d8 == 0) {
					if (cStack_d0 == '\0') {
		LAB_028c9ad0:
						pSVar4 = *ppSStack_c8;
						if (pSVar4 != null) {
							pSVar16 = pSVar4.klass;
							uVar21 = (ulong)*(ushort *)&pSVar16.field_0x126;
							if (uVar21 != 0) {
								piVar18 = (int *)(*(long *)&pSVar16.field_0x90 + 8);
								do {
									if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
										pbVar9 = &pSVar16.typeHierarchyDepth + (long)*piVar18 * 0x10;
										goto LAB_028c9b28;
									}
									uVar21 = uVar21 - 1;
									piVar18 = piVar18 + 4;
								} while (uVar21 != 0);
							}
							pbVar9 = (byte *)func_0x0265150c(pSVar4,System_IDisposable_TypeInfo,0);
		LAB_028c9b28:
							(**(code **)pbVar9)(pSVar4,(((System___Canon_VTable *)(pbVar9 + 8))._0_Equals). methodPtr);
						}
						if (lStack_c0 == 0) {
							if (cStack_b8 == '\0') {
		LAB_028c9b44:
								pUVar3 = *ppUStack_b0;
								if (pUVar3 != null) {
									pUVar17 = pUVar3.klass;
									uVar21 = (ulong)*(ushort *)&pUVar17.field_0x126;
									if (uVar21 != 0) {
										piVar18 = (int *)(*(long *)&pUVar17.field_0x90 + 8);
										do {
											if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
												pbVar9 = &pUVar17.typeHierarchyDepth + (long)*piVar18 * 0x10;
												goto LAB_028c9b9c;
											}
											uVar21 = uVar21 - 1;
											piVar18 = piVar18 + 4;
										} while (uVar21 != 0);
									}
									pbVar9 = (byte *)func_0x0265150c(pUVar3,System_IDisposable_TypeInfo,0);
		LAB_028c9b9c:
									(**(code **)pbVar9)(pUVar3,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar9 + 8)). _0_Equals).methodPtr);
								}
								if (lStack_a8 == 0) {
									if (cStack_a0 == '\0') {
										if (iVar20 == 0) {
											iVar20 = iStack_90 + -1;
		LAB_028c9bc4:
											plVar13 = (long *)(&lStack_98)[iVar20];
											pSVar10 =  (**(code **)(*plVar13 + 0x180)) (plVar13,*(undefined8 *)(*plVar13 + 0x188));
											str0 = func_0x02614fe8(&"[Vpn] networks: ");
											pSVar10 = System_String.Concat(str0,pSVar10);
											lVar6 = func_0x02614fe8(&UnityEngine_Debug_TypeInfo);
											if (*(int *)(lVar6 + 0xdc) == 0) {
												func_0x02615088();
											}
											UnityEngine_Debug.LogWarning(pSVar10);
											bVar2 = false;
										}
										return bVar2;
									}
								}
								else {
									func_0x0261545c();
								}
								FUN_0264fc44();
							}
						}
						else {
							func_0x0261545c();
						}
						FUN_0264fc44();
					}
				}
				else {
					func_0x0261545c();
				}
				FUN_0264fc44();
			}
		}
		LAB_028c9c54:
		ThrowNullReferenceException();
	}

	private static bool TunnelInterface()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_AndroidJavaClass_o *this;
		long lVar3;
		System___Canon_o *__this_00;
		System___Canon_o *__this_01;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		byte *pbVar6;
		long *plVar7;
		System___Canon_c *pSVar8;
		UnityEngine_AndroidJavaClass_c *pUVar9;
		ulong uVar10;
		int *piVar11;
		uint uVar12;
		byte bVar13;

		this = func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
		UnityEngine_AndroidJavaClass.ctor(this,"java.net.NetworkInterface");
		pMVar1 = Method_System_Array_Empty<object>__;
		plVar7 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
		if (plVar7 == (long *)0x0) {
			func_0x02650e78(Method_System_Array_Empty<object>__);
			plVar7 = *(long **)(pMVar1 + 0x38);
		}
		lVar3 = *plVar7;
		if (*(int *)(lVar3 + 0xdc) == 0) {
			func_0x02615088();
			lVar3 = **(long **)(pMVar1 + 0x38);
		}
		__this_00 = UnityEngine_AndroidJavaObject.CallStatic<__Canon>(this,"getNetworkInterfaces", **(undefined8 **)(lVar3 + 0x98),  Method_UnityEngine_AndroidJavaObject_CallStatic<AndroidJavaObject>__);
		if (__this_00 == null) {
			bVar13 = 0;
			uVar12 = 3;
		}
		else {
			bVar13 = 0;
			do {
				pMVar1 = Method_System_Array_Empty<object>__;
				plVar7 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
				if (plVar7 == (long *)0x0) {
					func_0x02650e78(Method_System_Array_Empty<object>__);
					plVar7 = *(long **)(pMVar1 + 0x38);
				}
				lVar3 = *plVar7;
				if (*(int *)(lVar3 + 0xdc) == 0) {
					func_0x02615088();
					lVar3 = **(long **)(pMVar1 + 0x38);
				}
				bVar2 = UnityEngine_AndroidJavaObject.Call<bool>(__this_00,"hasMoreElements", **(undefined8 **)(lVar3 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<bool>__);
				pMVar1 = Method_System_Array_Empty<object>__;
				if (!bVar2) {
					uVar12 = 8;
					break;
				}
				plVar7 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
				if (plVar7 == (long *)0x0) {
					func_0x02650e78(Method_System_Array_Empty<object>__);
					plVar7 = *(long **)(pMVar1 + 0x38);
				}
				lVar3 = *plVar7;
				if (*(int *)(lVar3 + 0xdc) == 0) {
					func_0x02615088();
					lVar3 = **(long **)(pMVar1 + 0x38);
				}
				__this_01 = UnityEngine_AndroidJavaObject.Call<__Canon>(__this_00,"nextElement", **(undefined8 **)(lVar3 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				pMVar1 = Method_System_Array_Empty<object>__;
				plVar7 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
				if (plVar7 == (long *)0x0) {
					func_0x02650e78(Method_System_Array_Empty<object>__);
					plVar7 = *(long **)(pMVar1 + 0x38);
				}
				lVar3 = *plVar7;
				if (*(int *)(lVar3 + 0xdc) == 0) {
					func_0x02615088();
					lVar3 = **(long **)(pMVar1 + 0x38);
				}
				pSVar4 =  UnityEngine_AndroidJavaObject.Call<__Canon>(__this_01,"getName", **(undefined8 **)(lVar3 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<string>__);
				pSVar5 = "";
				if (pSVar4 != null) {
					pSVar5 = pSVar4;
				}
				pSVar5 = System_String.ToLowerInvariant(pSVar5);
				bVar2 = System_String.StartsWith(pSVar5,"tun");
				if ((((bVar2) || (bVar2 = System_String.StartsWith(pSVar5,"tap"), bVar2)) || (bVar2 = System_String.StartsWith(pSVar5,"ppp"), bVar2)) || (bVar2 = System_String.StartsWith(pSVar5,"wg"), bVar2))
				{
					pMVar1 = Method_System_Array_Empty<object>__;
					plVar7 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
					if (plVar7 == (long *)0x0) {
						func_0x02650e78(Method_System_Array_Empty<object>__);
						plVar7 = *(long **)(pMVar1 + 0x38);
					}
					lVar3 = *plVar7;
					if (*(int *)(lVar3 + 0xdc) == 0) {
						func_0x02615088();
						lVar3 = **(long **)(pMVar1 + 0x38);
					}
					bVar2 = UnityEngine_AndroidJavaObject.Call<bool>(__this_01,"isUp", **(undefined8 **)(lVar3 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<bool>__);
					if (!bVar2) goto LAB_028ca2a4;
					uVar12 = 3;
					bVar13 = 1;
				}
				else {
		LAB_028ca2a4:
					uVar12 = 2;
				}
				if (__this_01 != null) {
					pSVar8 = __this_01.klass;
					uVar10 = (ulong)*(ushort *)&pSVar8.field_0x126;
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)&pSVar8.field_0x90 + 8);
						do {
							if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
								pbVar6 = &pSVar8.typeHierarchyDepth + (long)*piVar11 * 0x10;
								goto LAB_028ca308;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					pbVar6 = (byte *)func_0x0265150c(__this_01,System_IDisposable_TypeInfo,0);
		LAB_028ca308:
					(**(code **)pbVar6)(__this_01,(((System___Canon_VTable *)(pbVar6 + 8))._0_Equals).methodPtr);
				}
			} while ((uVar12 | 2) == 2);
		}
		if (__this_00 != null) {
			pSVar8 = __this_00.klass;
			uVar10 = (ulong)*(ushort *)&pSVar8.field_0x126;
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)&pSVar8.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
						pbVar6 = &pSVar8.typeHierarchyDepth + (long)*piVar11 * 0x10;
						goto LAB_028ca434;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pbVar6 = (byte *)func_0x0265150c(__this_00,System_IDisposable_TypeInfo,0);
		LAB_028ca434:
			(**(code **)pbVar6)(__this_00,(((System___Canon_VTable *)(pbVar6 + 8))._0_Equals).methodPtr);
		}
		if ((uVar12 | 8) == 8) {
			uVar12 = 9;
		}
		if (this != null) {
			pUVar9 = this.klass;
			uVar10 = (ulong)*(ushort *)&pUVar9.field_0x126;
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)&pUVar9.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
						pbVar6 = &pUVar9.typeHierarchyDepth + (long)*piVar11 * 0x10;
						goto LAB_028ca4c0;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pbVar6 = (byte *)func_0x0265150c(this,System_IDisposable_TypeInfo,0);
		LAB_028ca4c0:
			(**(code **)pbVar6)(this,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar6 + 8))._0_Equals). methodPtr);
		}
		return (bool)(uVar12 == 3 & bVar13);
	}
}

