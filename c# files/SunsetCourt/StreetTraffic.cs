// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class StreetTraffic.RouteDef // TypeDefIndex: 2632
{
	// Fields
	public string id; // 0x10
	public Vector2[] pts; // 0x18
	public float y; // 0x20
	public float speed; // 0x24
	public float radius; // 0x28
	public bool loop; // 0x2C
	public int loopCars; // 0x30
	public Vector2 every; // 0x34
	public bool bus; // 0x3C
	public bool hidden; // 0x3D

	// Methods

	public void .ctor()
	{
		this.radius = 5.0;
		(this.every).x = 6.0;
		(this.every).y = 13.0;
		return;
	}
}

// Namespace: 
public sealed class StreetTraffic.Path // TypeDefIndex: 2633
{
	// Fields
	public Vector3[] p; // 0x10
	public float[] s; // 0x18
	public float[] vmax; // 0x20
	public float length; // 0x28
	public bool loop; // 0x2C

	// Methods

	public static StreetTraffic.Path Build(StreetTraffic.RouteDef d, float latAcc = 2.4, float brake = 2.2, float accel = 1.6)
	{
		bool bVar1;
		undefined4 *puVar2;
		byte bVar3;
		uint uVar4;
		byte bVar5;
		Il2CppClass *pIVar6;
		MethodInfo *pMVar7;
		long lVar8;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Vector3__o *__this_00;
		SunsetCourt_StreetTraffic_Path_o *__this_01;
		System_Single_array *pSVar9;
		uint uVar10;
		int iVar11;
		UnityEngine_Vector3_array *pUVar12;
		long lVar13;
		uint uVar14;
		undefined4 *puVar15;
		undefined8 *puVar16;
		float *pfVar17;
		ulong uVar18;
		uint uVar19;
		long lVar20;
		UnityEngine_Vector2_array *pUVar21;
		ulong uVar22;
		System_Single_array *pSVar23;
		int iVar24;
		ulong uVar25;
		UnityEngine_Vector3_array **ppUVar26;
		int iVar27;
		System_Single_array **ppSVar28;
		uint uVar29;
		float *pfVar30;
		ulong uVar31;
		float fVar32;
		float fVar34;
		double dVar33;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		undefined4 uVar47;
		undefined8 uVar48;
		undefined4 uVar49;
		undefined8 uVar50;
		float fVar51;
		undefined8 uVar52;
		float fVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o item_00;

		if ((d == null) || (d.pts == null)) goto LAB_0295aeb0;
		uVar25 = d.pts.Length;
		uVar31 = uVar25 & 0xffffffff;
		lVar8 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar25 & 0xffffffff);
		iVar24 = (int)uVar25;
		if (0 < iVar24) {
			uVar25 = 0;
			lVar20 = 0x20;
			puVar15 = (undefined4 *)(lVar8 + 0x28);
			do {
				pUVar21 = d.pts;
				if (pUVar21 == null) goto LAB_0295aeb0;
				if ((uint)pUVar21.Length <= uVar25) goto LAB_0295aeac;
				if (lVar8 == 0) goto LAB_0295aeb0;
				if (*(uint *)(lVar8 + 0x18) <= uVar25) goto LAB_0295aeac;
				puVar2 = (undefined4 *) ((long)&(((pUVar21.m_Items + -4)).obj).klass + lVar20);
				fVar35 = d.y;
				uVar25 = uVar25 + 1;
				uVar37 = puVar2[1];
				lVar20 = lVar20 + 8;
				puVar15[-2] = *puVar2;
				puVar15[-1] = fVar35;
				*puVar15 = uVar37;
				puVar15 = puVar15 + 3;
			} while (uVar31 != uVar25);
		}
		this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(this,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if (0 < iVar24) {
			uVar25 = 0;
			do {
				if ((d.loop == false) && ((uVar25 == 0 || (iVar24 - 1U <= uVar25)))) {
					if (lVar8 == 0) goto LAB_0295aeb0;
					if (*(uint *)(lVar8 + 0x18) <= uVar25) goto LAB_0295aeac;
					if (this == null) goto LAB_0295aeb0;
					lVar20 = lVar8 + uVar25 * 0xc;
					iVar27 = this._version;
					pUVar12 = this._items;
					fVar35 = *(float *)(lVar20 + 0x20);
					fVar46 = *(float *)(lVar20 + 0x24);
					fVar51 = *(float *)(lVar20 + 0x28);
		LAB_0295a524:
					pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
					this._version = iVar27 + 1;
					if (pUVar12 == null) goto LAB_0295aeb0;
					uVar10 = this._size;
					if (uVar10 < (uint)pUVar12.Length) {
						this._size = uVar10 + 1;
						if ((uint)pUVar12.Length <= uVar10) goto LAB_0295aeac;
						pUVar12[(int)uVar10].x = fVar35;
						pUVar12[(int)uVar10].y = fVar46;
						pUVar12[(int)uVar10].z = fVar51;
					}
					else {
						item.y = fVar46;
						item.x = fVar35;
						item.z = fVar51;
						System_Collections_Generic_List<Vector3>.AddWithResize(this,item,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
					}
				}
				else {
					if (lVar8 == 0) goto LAB_0295aeb0;
					iVar27 = (iVar24 - 1U) + (int)uVar25;
					iVar11 = 0;
					if (iVar24 != 0) {
						iVar11 = iVar27 / iVar24;
					}
					uVar10 = iVar27 - iVar11 * iVar24;
					uVar19 = (uint)*(ulong *)(lVar8 + 0x18);
					if (uVar19 <= uVar10) goto LAB_0295aeac;
					uVar14 = 0;
					if (uVar25 + 1 != uVar31) {
						uVar14 = (uint)(uVar25 + 1);
					}
					if ((uVar19 <= uVar14) || ((*(ulong *)(lVar8 + 0x18) & 0xffffffff) <= uVar25)) goto LAB_0295aeac;
					pfVar30 = (float *)(lVar8 + 0x20 + uVar25 * 0xc);
					lVar20 = lVar8 + (long)(int)uVar10 * 0xc;
					puVar16 = (undefined8 *)(lVar8 + 0x20 + (long)(int)uVar14 * 0xc);
					uVar52 = *(undefined8 *)(lVar20 + 0x20);
					fVar35 = *(float *)(lVar20 + 0x28);
					fVar46 = *(float *)(puVar16 + 1);
					uVar48 = *puVar16;
					uVar50 = *(undefined8 *)pfVar30;
					fVar51 = pfVar30[2];
					if ((*(int *)&System_Math_TypeInfo.field_0xdc == 0) && (func_0x02615088(), cRam000000000639d598 == '\0')) {
						func_0x02614fd4(&System_Math_TypeInfo);
						cRam000000000639d598 = '\x01';
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar38 = (float)uVar50;
					fVar32 = fVar38 - (float)uVar52;
					fVar41 = (float)((ulong)uVar50 >> 0x20);
					fVar34 = fVar41 - (float)((ulong)uVar52 >> 0x20);
					fVar35 = fVar51 - fVar35;
					fVar46 = fVar46 - fVar51;
					fVar45 = SQRT(fVar32 * fVar32 + fVar34 * fVar34 + fVar35 * fVar35);
					fVar38 = (float)uVar48 - fVar38;
					fVar41 = (float)((ulong)uVar48 >> 0x20) - fVar41;
					fVar43 = SQRT(fVar38 * fVar38 + fVar41 * fVar41 + fVar46 * fVar46);
					fVar32 = fVar32 / fVar45;
					fVar34 = fVar34 / fVar45;
					fVar38 = fVar38 / fVar43;
					fVar41 = fVar41 / fVar43;
					fVar35 = fVar35 / fVar45;
					fVar46 = fVar46 / fVar43;
					fVar36 = 0.0;
					fVar51 = SQRT((fVar35 * fVar35 + fVar32 * fVar32 + fVar34 * fVar34) * (fVar46 * fVar46 + fVar38 * fVar38 + fVar41 * fVar41));
					if (1e-15 <= fVar51) {
						fVar51 = (fVar35 * fVar46 + fVar32 * fVar38 + fVar34 * fVar41) / fVar51;
						fVar36 = -1.0;
						if ((-1.0 <= fVar51) && (fVar36 = fVar51, 1.0 < fVar51)) {
							fVar36 = 1.0;
						}
						dVar33 = (double)FUN_05c33ae0((double)fVar36);
						fVar36 = (float)dVar33 * 57.29578;
					}
					fVar36 = fVar36 * 0.017453292;
					if (fVar36 < 0.01) {
						if (uVar25 < *(uint *)(lVar8 + 0x18)) {
							if (this != null) {
								iVar27 = this._version;
								fVar35 = *pfVar30;
								fVar46 = pfVar30[1];
								pUVar12 = this._items;
								fVar51 = pfVar30[2];
								goto LAB_0295a524;
							}
							goto LAB_0295aeb0;
						}
						goto LAB_0295aeac;
					}
					lVar20 = func_0x02614ff8(float___TypeInfo,3);
					if (lVar20 == 0) goto LAB_0295aeb0;
					fVar51 = (float)func_0x05c33b10(fVar36 * 0.5);
					uVar10 = (uint)*(ulong *)(lVar20 + 0x18);
					if (uVar10 == 0) goto LAB_0295aeac;
					fVar51 = fVar51 * d.radius;
					*(float *)(lVar20 + 0x20) = fVar51;
					if ((uVar10 == 1) || (*(float *)(lVar20 + 0x24) = fVar45 * 0.45, uVar10 < 3)) goto LAB_0295aeac;
					*(float *)(lVar20 + 0x28) = fVar43 * 0.45;
					if (1 < (int)uVar10) {
						lVar13 = (*(ulong *)(lVar20 + 0x18) & 0xffffffff) - 1;
						pfVar17 = (float *)(lVar20 + 0x24);
						do {
							fVar43 = *pfVar17;
							if (fVar51 <= *pfVar17) {
								fVar43 = fVar51;
							}
							fVar51 = fVar43;
							lVar13 = lVar13 + -1;
							pfVar17 = pfVar17 + 1;
						} while (lVar13 != 0);
					}
					if (*(uint *)(lVar8 + 0x18) <= uVar25) goto LAB_0295aeac;
					uVar48 = *(undefined8 *)pfVar30;
					fVar43 = pfVar30[2];
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar27 = 0;
					fVar45 = (float)uVar48;
					fVar53 = (float)((ulong)uVar48 >> 0x20);
					iVar11 = (int)(float)(int)((fVar36 * fVar51) / 0.35);
					if (iVar11 < 5) {
						iVar11 = 4;
					}
					do {
						pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (*(uint *)(lVar8 + 0x18) <= uVar25) goto LAB_0295aeac;
						if (this == null) goto LAB_0295aeb0;
						fVar36 = pfVar30[2];
						pUVar12 = this._items;
						uVar48 = *(undefined8 *)pfVar30;
						this._version = this._version + 1;
						if (pUVar12 == null) goto LAB_0295aeb0;
						uVar10 = this._size;
						fVar39 = (float)iVar27 / (float)iVar11;
						fVar42 = 1.0 - fVar39;
						fVar40 = fVar39 * fVar39;
						fVar44 = fVar42 * fVar42;
						fVar42 = (fVar39 + fVar39) * fVar42;
						UVar56.x = (fVar38 * fVar51 + fVar45) * fVar40 + (fVar45 - fVar32 * fVar51) * fVar44 + (float)uVar48 * fVar42;
						fVar39 = (fVar41 * fVar51 + fVar53) * fVar40 + (fVar53 - fVar34 * fVar51) * fVar44 + (float)((ulong)uVar48 >> 0x20) * fVar42;
						UVar56.z = (fVar46 * fVar51 + fVar43) * fVar40 + (fVar43 - fVar35 * fVar51) * fVar44 + fVar42 * fVar36;
						if (uVar10 < (uint)pUVar12.Length) {
							this._size = uVar10 + 1;
							if ((uint)pUVar12.Length <= uVar10) goto LAB_0295aeac;
							pUVar12[(int)uVar10].x = UVar56.x;
							pUVar12[(int)uVar10].y = fVar39;
							pUVar12[(int)uVar10].z = UVar56.z;
						}
						else {
							UVar56.y = fVar39;
							System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar56,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						iVar27 = iVar27 + 1;
					} while (iVar27 <= iVar11);
				}
				uVar25 = uVar25 + 1;
			} while (uVar25 != uVar31);
		}
		if (d.loop != false) {
			if (this == null) goto LAB_0295aeb0;
			UVar56 = System_Collections_Generic_List<Vector3>.get_Item(this,0,null);
			pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pUVar12 = this._items;
			this._version = this._version + 1;
			if (pUVar12 == null) goto LAB_0295aeb0;
			uVar10 = this._size;
			if (uVar10 < (uint)pUVar12.Length) {
				this._size = uVar10 + 1;
				if ((uint)pUVar12.Length <= uVar10) goto LAB_0295aeac;
				pUVar12[(int)uVar10].x = UVar56.x;
				pUVar12[(int)uVar10].y = UVar56.y;
				pUVar12[(int)uVar10].z = UVar56.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar56,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
			}
		}
		__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if (this != null) {
			UVar56 = System_Collections_Generic_List<Vector3>.get_Item(this,0,null);
			pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (__this_00 == null) goto LAB_0295aeb0;
			pUVar12 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar12 == null) goto LAB_0295aeb0;
			uVar10 = __this_00._size;
			if (uVar10 < (uint)pUVar12.Length) {
				__this_00._size = uVar10 + 1;
				if ((uint)pUVar12.Length <= uVar10) goto LAB_0295aeac;
				pUVar12[(int)uVar10].x = UVar56.x;
				pUVar12[(int)uVar10].y = UVar56.y;
				pUVar12[(int)uVar10].z = UVar56.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar56,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
			}
			if (1 < this._size) {
				iVar24 = 1;
				do {
					UVar56 = System_Collections_Generic_List<Vector3>.get_Item(this,iVar24 + -1,null);
					fVar51 = UVar56.z;
					fVar46 = UVar56.y;
					fVar35 = UVar56.x;
					UVar56 = System_Collections_Generic_List<Vector3>.get_Item(this,iVar24,null);
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar32 = fVar35 - UVar56.x;
					fVar34 = fVar46 - UVar56.y;
					iVar27 = 1;
					fVar36 = fVar51 - UVar56.z;
					iVar11 = (int)(float)(int)SQRT(fVar36 * fVar36 + fVar32 * fVar32 + fVar34 * fVar34);
					if (iVar11 < 2) {
						iVar11 = 1;
					}
					do {
						pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
						fVar34 = (float)iVar27 / (float)iVar11;
						fVar32 = 0.0;
						if ((0.0 <= fVar34) && (fVar32 = fVar34, 1.0 < fVar34)) {
							fVar32 = 1.0;
						}
						pUVar12 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pUVar12 == null) goto LAB_0295aeb0;
						uVar10 = __this_00._size;
						item_00.x = fVar35 + (UVar56.x - fVar35) * fVar32;
						item_00.y = fVar46 + (UVar56.y - fVar46) * fVar32;
						item_00.z = fVar51 + (UVar56.z - fVar51) * fVar32;
						if (uVar10 < (uint)pUVar12.Length) {
							__this_00._size = uVar10 + 1;
							if ((uint)pUVar12.Length <= uVar10) goto LAB_0295aeac;
							pUVar12[(int)uVar10].x = item_00.x;
							pUVar12[(int)uVar10].y = item_00.y;
							pUVar12[(int)uVar10].z = item_00.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_00,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						iVar27 = iVar27 + 1;
					} while (iVar27 <= iVar11);
					iVar24 = iVar24 + 1;
				} while (iVar24 < this._size);
			}
			__this_01 =  func_0x02615454(SunsetCourt_StreetTraffic_Path_TypeInfo);
			System_Object.ctor(__this_01);
			pUVar12 = System_Collections_Generic_List<Vector3>.ToArray(__this_00,  Method_System_Collections_Generic_List<Vector3>_ToArray__);
			if (__this_01 != null) {
				ppUVar26 = &__this_01.p;
				*ppUVar26 = pUVar12;
				func_0x02614f88(ppUVar26,pUVar12);
				__this_01.loop = d.loop;
				if (*ppUVar26 != null) {
					uVar25 = (*ppUVar26).Length;
					uVar31 = uVar25 & 0xffffffff;
					pSVar9 = func_0x02614ff8(float___TypeInfo,uVar25 & 0xffffffff);
					ppSVar28 = &__this_01.s;
					*ppSVar28 = pSVar9;
					func_0x02614f88(ppSVar28,pSVar9);
					iVar24 = (int)uVar25;
					uVar10 = iVar24 - 2;
					if (1 < iVar24) {
						lVar8 = 0;
						uVar22 = 0;
						do {
							pSVar9 = *ppSVar28;
							if (pSVar9 == null) goto LAB_0295aeb0;
							if ((uint)pSVar9.Length <= uVar22) goto LAB_0295aeac;
							pUVar12 = *ppUVar26;
							if (pUVar12 == null) goto LAB_0295aeb0;
							uVar18 = (ulong)(uint)pUVar12.Length;
							if ((uVar18 <= uVar22) || (uVar18 <= uVar22 + 1)) goto LAB_0295aeac;
							uVar48 = *(undefined8 *)((long)&pUVar12[0].x + lVar8);
							fVar35 = *(float *)((long)&pUVar12[0].z + lVar8);
							uVar50 = *(undefined8 *)((long)&pUVar12[1].x + lVar8);
							fVar46 = pSVar9[uVar22];
							fVar51 = *(float *)((long)&pUVar12[1].z + lVar8);
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if ((ulong)(uint)pSVar9.Length <= uVar22 + 1) goto LAB_0295aeac;
							fVar32 = (float)uVar48 - (float)uVar50;
							fVar34 = (float)((ulong)uVar48 >> 0x20) - (float)((ulong)uVar50 >> 0x20);
							fVar35 = fVar35 - fVar51;
							uVar18 = uVar22 + 1;
							lVar8 = lVar8 + 0xc;
							pSVar9[uVar22 + 1] = fVar46 + SQRT(fVar35 * fVar35 + fVar32 * fVar32 + fVar34 * fVar34);
							uVar22 = uVar18;
						} while (uVar31 - 1 != uVar18);
					}
					pIVar6 = float___TypeInfo;
					pSVar9 = *ppSVar28;
					if (pSVar9 != null) {
						uVar19 = iVar24 - 1;
						if ((uint)pSVar9.Length <= uVar19) {
		LAB_0295aeac:
							ThrowIndexOutOfRangeException();
						}
						__this_01.length = pSVar9[(int)uVar19];
						pSVar9 = func_0x02614ff8(pIVar6,uVar25 & 0xffffffff);
						if (0 < iVar24) {
							lVar8 = 0;
							uVar25 = 0;
							do {
								uVar22 = uVar25 + 1;
								uVar4 = (int)uVar25 - 1;
								uVar14 = uVar10;
								if (uVar25 != 0) {
									uVar14 = uVar4;
								}
								uVar29 = (uint)uVar22;
								if (uVar31 <= uVar22 && d.loop != false) {
									uVar29 = 1;
								}
								if (d.loop != false) {
									uVar4 = uVar14;
								}
								if (pSVar9 == null) goto LAB_0295aeb0;
								if ((uint)pSVar9.Length <= uVar25) goto LAB_0295aeac;
								pSVar9[uVar25] = d.speed;
								if (((int)uVar29 < iVar24) && (-1 < (int)uVar4)) {
									pUVar12 = *ppUVar26;
									if (pUVar12 == null) goto LAB_0295aeb0;
									if ((((pUVar12.Length & 0xffffffff) <= uVar25) || (uVar14 = (uint)pUVar12.Length, uVar14 <= uVar4)) || (uVar14 <= uVar29)) goto LAB_0295aeac;
									uVar48 = *(undefined8 *)((long)&pUVar12[0].x + lVar8);
									fVar51 = *(float *)((long)&pUVar12[0].z + lVar8);
									uVar47 = pUVar12[uVar4].x;
									uVar49 = pUVar12[uVar4].y;
									fVar46 = pUVar12[uVar4].z;
									uVar54 = pUVar12[uVar29].x;
									uVar55 = pUVar12[uVar29].y;
									fVar35 = pUVar12[uVar29].z;
									if ((*(int *)&System_Math_TypeInfo.field_0xdc == 0) && (func_0x02615088(), cRam000000000639d598 == '\0')) {
										func_0x02614fd4(&System_Math_TypeInfo);
										cRam000000000639d598 = '\x01';
									}
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									fVar32 = (float)uVar48;
									fVar41 = fVar32 - (float)uVar47;
									fVar34 = (float)((ulong)uVar48 >> 0x20);
									fVar43 = fVar34 - (float)uVar49;
									fVar46 = fVar51 - fVar46;
									fVar32 = (float)uVar54 - fVar32;
									fVar34 = (float)uVar55 - fVar34;
									fVar35 = fVar35 - fVar51;
									fVar36 = fVar41 * fVar41 + fVar43 * fVar43 + fVar46 * fVar46;
									fVar38 = fVar32 * fVar32 + fVar34 * fVar34 + fVar35 * fVar35;
									fVar51 = (SQRT(fVar36) + SQRT(fVar38)) * 0.5;
									if (0.001 <= fVar51) {
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar45 = 0.0;
										fVar36 = SQRT(fVar36 * fVar38);
										if (1e-15 <= fVar36) {
											fVar36 = (fVar46 * fVar35 + fVar41 * fVar32 + fVar43 * fVar34) / fVar36;
											fVar35 = -1.0;
											if ((-1.0 <= fVar36) && (fVar35 = fVar36, 1.0 < fVar36)) {
												fVar35 = 1.0;
											}
											dVar33 = (double)FUN_05c33ae0((double)fVar35);
											fVar45 = (float)dVar33 * 57.29578;
										}
										fVar51 = (fVar45 * 0.017453292) / fVar51;
										if (0.0001 < fVar51) {
											if ((uint)pSVar9.Length <= uVar25) goto LAB_0295aeac;
											fVar46 = SQRT(latAcc / fVar51);
											fVar35 = d.speed;
											if (fVar46 <= d.speed) {
												fVar35 = fVar46;
											}
											pSVar9[uVar25] = fVar35;
										}
									}
								}
								lVar8 = lVar8 + 0xc;
								uVar25 = uVar22;
							} while (uVar31 != uVar22);
						}
						if (d.hidden != false) {
							if (pSVar9 == null) goto LAB_0295aeb0;
							if ((uint)pSVar9.Length <= uVar19) goto LAB_0295aeac;
							pSVar9[(int)uVar19] = 0.0;
						}
						pfVar30 = pSVar9.m_Items + (int)uVar19;
						bVar5 = 1;
						do {
							if (-1 < (int)uVar10) {
								lVar8 = ((long)(int)uVar10 << 0x20) + 0x100000000;
								uVar25 = (long)(int)uVar10;
								if (pSVar9 == null) goto LAB_0295aeb0;
								do {
									uVar22 = (ulong)(uint)pSVar9.Length;
									if ((uVar22 <= uVar25) || (uVar22 <= uVar25 + 1)) goto LAB_0295aeac;
									pSVar23 = *ppSVar28;
									if (pSVar23 == null) goto LAB_0295aeb0;
									if ((ulong)(uint)pSVar23.Length <= uVar25 + 1) goto LAB_0295aeac;
									lVar20 = lVar8 >> 0x20;
									lVar8 = lVar8 + -0x100000000;
									fVar46 = SQRT(pSVar9[lVar20] * pSVar9[lVar20] + (brake + brake) * (pSVar23[lVar20] - pSVar23[uVar25]));
									fVar35 = pSVar9[uVar25];
									if (fVar46 <= pSVar9[uVar25]) {
										fVar35 = fVar46;
									}
									pSVar9[uVar25] = fVar35;
									bVar1 = 0 < (long)uVar25;
									uVar25 = uVar25 - 1;
								} while (bVar1);
							}
							if (d.loop == false) {
								if (iVar24 < 2) break;
								if (pSVar9 == null) goto LAB_0295aeb0;
		LAB_0295adb4:
								lVar8 = 0;
								do {
									if ((ulong)(uint)pSVar9.Length <= lVar8 + 1U) goto LAB_0295aeac;
									pSVar23 = *ppSVar28;
									if (pSVar23 == null) goto LAB_0295aeb0;
									if ((ulong)(uint)pSVar23.Length <= lVar8 + 1U) goto LAB_0295aeac;
									lVar20 = lVar8 + 1;
									fVar46 = SQRT(pSVar9[lVar8] * pSVar9[lVar8] + (accel + accel) * (pSVar23[lVar8 + 1] - pSVar23[lVar8]));
									fVar35 = pSVar9[lVar8 + 1];
									if (fVar46 <= pSVar9[lVar8 + 1]) {
										fVar35 = fVar46;
									}
									pSVar9[lVar8 + 1] = fVar35;
									lVar8 = lVar20;
								} while (uVar31 - 1 != lVar20);
							}
							else {
								if (pSVar9 == null) goto LAB_0295aeb0;
								uVar14 = (uint)pSVar9.Length;
								if ((uVar14 == 0) || (uVar14 <= uVar19)) goto LAB_0295aeac;
								fVar35 = pSVar9[0];
								if (*pfVar30 <= pSVar9[0]) {
									fVar35 = *pfVar30;
								}
								pSVar9[0] = fVar35;
								*pfVar30 = fVar35;
								if (1 < iVar24) goto LAB_0295adb4;
							}
							if (d.loop == false) break;
							uVar14 = (uint)pSVar9.Length;
							if ((uVar14 == 0) || (uVar14 <= uVar19)) goto LAB_0295aeac;
							fVar35 = pSVar9[0];
							if (*pfVar30 <= pSVar9[0]) {
								fVar35 = *pfVar30;
							}
							pSVar9[0] = fVar35;
							*pfVar30 = fVar35;
							bVar3 = bVar5 ^ 1;
							bVar5 = 0;
						} while (!(bool)(d.loop == false | bVar3));
						__this_01.vmax = pSVar9;
						func_0x02614f88(&__this_01.vmax,pSVar9);
						return __this_01;
					}
				}
			}
		}
		LAB_0295aeb0:
		ThrowNullReferenceException();
	}

	private int Index(float d)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		System_Single_array *pSVar5;
		uint uVar6;

		pSVar5 = this.s;
		uVar2 = (uint)pSVar5.Length;
		uVar3 = 0;
		uVar6 = uVar2 - 1;
		while( true ) {
			uVar4 = uVar3;
			if ((int)(uVar6 - uVar4) < 2) {
				return uVar4;
			}
			uVar1 = (int)(uVar4 + uVar6) >> 1;
			if (uVar2 <= uVar1) break;
			uVar3 = uVar1;
			if (d < pSVar5[(int)uVar1]) {
				uVar3 = uVar4;
				uVar6 = uVar1;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private float Wrap(float d)
	{
		float fVar1;
		float fVar2;

		fVar2 = this.length;
		if (this.loop != false) {
			d = d - fVar2 * (float)(int)(d / fVar2);
		}
		fVar1 = 0.0;
		if ((0.0 <= d) && (fVar1 = d, fVar2 < d)) {
			return fVar2;
		}
		return fVar1;
	}

	public Vector3 At(float d)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Vector3_array *pUVar4;
		System_Single_array *pSVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float d_00;
		UnityEngine_Vector3_o UVar13;

		fVar6 = this.length;
		if (this.loop != false) {
			d = d - fVar6 * (float)(int)(d / fVar6);
		}
		d_00 = 0.0;
		if ((0.0 <= d) && (d_00 = d, fVar6 < d)) {
			d_00 = fVar6;
		}
		uVar3 = SunsetCourt_StreetTraffic_Path.Index(this,d_00,method);
		pSVar5 = this.s;
		if (pSVar5 == null) {
		LAB_0295d3fc:
			ThrowNullReferenceException();
		}
		uVar2 = (uint)pSVar5.Length;
		uVar1 = uVar3 + 1;
		if ((uVar1 < uVar2) && (uVar3 < uVar2)) {
			pUVar4 = this.p;
			if (pUVar4 == null) goto LAB_0295d3fc;
			uVar2 = (uint)pUVar4.Length;
			if ((uVar3 < uVar2) && (uVar1 < uVar2)) {
				fVar8 = 0.0;
				fVar6 = pSVar5[(int)uVar1] - pSVar5[(int)uVar3];
				uVar9 = pUVar4[(int)uVar3].x;
				uVar10 = pUVar4[(int)uVar3].y;
				uVar11 = pUVar4[(int)uVar1].x;
				uVar12 = pUVar4[(int)uVar1].y;
				fVar7 = pUVar4[(int)uVar3].z;
				if (1e-05 < fVar6) {
					fVar8 = (d_00 - pSVar5[(int)uVar3]) / fVar6;
				}
				UVar13.x = (float)uVar9 + ((float)uVar11 - (float)uVar9) * fVar8;
				UVar13.z = fVar7 + (pUVar4[(int)uVar1].z - fVar7) * fVar8;
				UVar13.y = (float)uVar10 + ((float)uVar12 - (float)uVar10) * fVar8;
				return UVar13;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public float Limit(float d)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		System_Single_array *pSVar4;
		System_Single_array *pSVar5;
		float fVar6;
		float fVar7;
		float d_00;

		fVar6 = this.length;
		if (this.loop != false) {
			d = d - fVar6 * (float)(int)(d / fVar6);
		}
		d_00 = 0.0;
		if ((0.0 <= d) && (d_00 = d, fVar6 < d)) {
			d_00 = fVar6;
		}
		uVar3 = SunsetCourt_StreetTraffic_Path.Index(this,d_00,method);
		pSVar4 = this.s;
		if (pSVar4 == null) {
		LAB_0295c030:
			ThrowNullReferenceException();
		}
		uVar2 = (uint)pSVar4.Length;
		uVar1 = uVar3 + 1;
		if ((uVar1 < uVar2) && (uVar3 < uVar2)) {
			pSVar5 = this.vmax;
			if (pSVar5 == null) goto LAB_0295c030;
			uVar2 = (uint)pSVar5.Length;
			if ((uVar3 < uVar2) && (uVar1 < uVar2)) {
				fVar7 = pSVar4[(int)uVar1] - pSVar4[(int)uVar3];
				fVar6 = 0.0;
				if ((1e-05 < fVar7) && ((fVar7 = (d_00 - pSVar4[(int)uVar3]) / fVar7, 0.0 <= fVar7 && (fVar6 = fVar7, 1.0 < fVar7)))) {
					fVar6 = 1.0;
				}
				return pSVar5[(int)uVar3] + (pSVar5[(int)uVar1] - pSVar5[(int)uVar3]) * fVar6;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public Vector3 Dir(float d)
	{
		MethodInfo *method_00;
		Il2CppClass *pIVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		UVar5 = SunsetCourt_StreetTraffic_Path.At(this,d + 1.2,method);
		UVar6 = SunsetCourt_StreetTraffic_Path.At(this,d + -1.2,method_00);
		fVar2 = UVar5.x - UVar6.x;
		fVar3 = UVar5.z - UVar6.z;
		fVar4 = fVar2 * fVar2 + fVar3 * fVar3;
		if (fVar4 <= 1e-06) {
			pIVar1 = *(Il2CppClass **)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
			fVar3 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar4 = SQRT(fVar4);
			if (fVar4 <= 1e-05) {
				pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar3 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				pIVar1 = CONCAT44(0.0 / fVar4,fVar2 / fVar4);
				fVar3 = fVar3 / fVar4;
			}
		}
		UVar5.z = fVar3;
		UVar5._0_8_ = pIVar1;
		return UVar5;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private sealed class StreetTraffic.Route // TypeDefIndex: 2634
{
	// Fields
	public StreetTraffic.RouteDef def; // 0x10
	public StreetTraffic.Path path; // 0x18
	public double next; // 0x20
	public readonly List<StreetTraffic.Car> cars; // 0x28

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<StreetTraffic_Car>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<StreetTraffic_Car>__ctor__);
		this.cars = __this_00;
		func_0x02614f88(&this.cars,__this_00);
		return;
	}
}

// Namespace: 
private sealed class StreetTraffic.Look // TypeDefIndex: 2635
{
	// Fields
	public TrafficCarSet.Car src; // 0x10
	public Mesh body; // 0x18
	public Mesh wheel; // 0x20
	public float weight; // 0x28
	public readonly Stack<GameObject> pool; // 0x30

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Stack_GameObject__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_Stack<GameObject>_TypeInfo,method);
		System_Collections_Generic_Stack<__Canon>.ctor(__this_00, Method_System_Collections_Generic_Stack<GameObject>__ctor__);
		this.pool = __this_00;
		func_0x02614f88(&this.pool,__this_00);
		return;
	}
}

// Namespace: 
private sealed class StreetTraffic.Car // TypeDefIndex: 2636
{
	// Fields
	public StreetTraffic.Look look; // 0x10
	public GameObject go; // 0x18
	public Transform body; // 0x20
	public readonly Transform[] wheels; // 0x28
	public StreetTraffic.Route route; // 0x30
	public float s; // 0x38
	public float v; // 0x3C
	public float factor; // 0x40
	public float pitch; // 0x44
	public float roll; // 0x48
	public float spin; // 0x4C
	public float len; // 0x50
	public float halfW; // 0x54
	public float lastV; // 0x58
	public Vector3 pos; // 0x5C
	public Vector3 fwd; // 0x68
	public bool swap; // 0x74
	public bool braking; // 0x75
	public int laps; // 0x78

	// Methods

	public void .ctor()
	{
		UnityEngine_Transform_array *pUVar1;

		pUVar1 = func_0x02614ff8(UnityEngine_Transform___TypeInfo,4);
		this.wheels = pUVar1;
		func_0x02614f88();
		return;
	}
}

// Namespace: SunsetCourt
public class StreetTraffic : MonoBehaviour // TypeDefIndex: 2637
{
	// Fields
	private static TrafficCarSet set; // 0x0
	private static bool setLoaded; // 0x8
	private readonly List<StreetTraffic.Route> routes; // 0x20
	private readonly List<StreetTraffic.Look> looks; // 0x28
	private readonly List<StreetTraffic.Car> cars; // 0x30
	private readonly List<Vector3> heads; // 0x38
	private Material palette; // 0x40
	private Color streetLight; // 0x48
	private int layer; // 0x58
	private string map; // 0x60
	private Camera cam; // 0x68
	private VRPlayerRig rig; // 0x70
	private float camCheck; // 0x78
	private int buses; // 0x7C
	private const int MaxCars = 18;
	private readonly List<Mesh> made; // 0x80
	private Mesh glowMesh; // 0x88
	private Mesh shadeMesh; // 0x90
	private Material glowMat; // 0x98
	private Material shadeMat; // 0xA0
	private Texture2D shadeTex; // 0xA8
	private Vector3[] gv; // 0xB0
	private Vector3[] sv; // 0xB8
	private Color32[] gc; // 0xC0
	private Color32[] sc; // 0xC8
	private Vector2[] gu; // 0xD0
	private Vector2[] su; // 0xD8
	private const int GlowQuads = 108;
	private float night; // 0xE0
	private float nightAt; // 0xE4

	// Methods

	private static StreetTraffic.RouteDef Road(string id, float y, float speed, float everyMin, float everyMax, bool bus, float[] xz)
	{
		SunsetCourt_StreetTraffic_RouteDef_o *this;
		UnityEngine_Vector2_array *pUVar1;
		MethodInfo *method_00;

		this =  func_0x02615454(SunsetCourt_StreetTraffic_RouteDef_TypeInfo);
		this.radius = 5.0;
		(this.every).x = 6.0;
		(this.every).y = 13.0;
		System_Object.ctor(this);
		this.id = id;
		func_0x02614f88(&this.id,id);
		this.y = y;
		this.speed = speed;
		(this.every).x = everyMin;
		(this.every).y = everyMax;
		this.bus = bus;
		pUVar1 = SunsetCourt_StreetTraffic.Pts(xz,method_00);
		this.pts = pUVar1;
		func_0x02614f88();
		this.radius = 7.0;
		return this;
	}

	private static StreetTraffic.RouteDef Run(string id, float y, float speed, float everyMin, float everyMax, float[] xz)
	{
		SunsetCourt_StreetTraffic_RouteDef_o *this;
		UnityEngine_Vector2_array *pUVar1;
		MethodInfo *method_00;

		this =  func_0x02615454(SunsetCourt_StreetTraffic_RouteDef_TypeInfo);
		this.radius = 5.0;
		(this.every).x = 6.0;
		(this.every).y = 13.0;
		System_Object.ctor(this);
		this.id = id;
		func_0x02614f88(&this.id,id);
		this.y = y;
		this.speed = speed;
		(this.every).x = everyMin;
		(this.every).y = everyMax;
		this.hidden = true;
		pUVar1 = SunsetCourt_StreetTraffic.Pts(xz,method_00);
		this.pts = pUVar1;
		func_0x02614f88();
		this.radius = 4.0;
		return this;
	}

	private static StreetTraffic.RouteDef Block(string id, float y, float speed, int cars, float radius, float[] xz)
	{
		SunsetCourt_StreetTraffic_RouteDef_o *this;
		UnityEngine_Vector2_array *pUVar1;
		MethodInfo *method_00;

		this =  func_0x02615454(SunsetCourt_StreetTraffic_RouteDef_TypeInfo);
		this.radius = 5.0;
		(this.every).x = 6.0;
		(this.every).y = 13.0;
		System_Object.ctor(this);
		this.id = id;
		func_0x02614f88(&this.id,id);
		this.y = y;
		this.speed = speed;
		this.loop = true;
		this.loopCars = cars;
		this.radius = radius;
		pUVar1 = SunsetCourt_StreetTraffic.Pts(xz,method_00);
		this.pts = pUVar1;
		func_0x02614f88();
		return this;
	}

	private static Vector2[] Pts(float[] xz)
	{
		long lVar1;
		long lVar2;
		int iVar3;
		uint uVar4;
		undefined1 auVar5 [16];
		UnityEngine_Vector2_array *pUVar6;
		ulong uVar7;
		long lVar8;
		ulong uVar9;
		ulong uVar10;
		ulong uVar11;
		float fVar12;
		undefined1 auVar13 [16];

		auVar13._8_8_ = method;
		auVar13._0_8_ = xz;
		if (xz != null) {
			iVar3 = (int)xz.Length;
			if (iVar3 < 0) {
				iVar3 = iVar3 + 1;
			}
			auVar13 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,iVar3 >> 1);
			pUVar6 = auVar13._0_8_;
			auVar5._8_8_ = 0;
			auVar5._0_8_ = auVar13._8_8_;
			auVar13 = auVar5 << 0x40;
			if (pUVar6 != null) {
				if (0 < (int)pUVar6.Length) {
					lVar8 = 0;
					uVar9 = 0;
					uVar10 = pUVar6.Length & 0xffffffff;
					uVar7 = 0;
					do {
						uVar11 = (ulong)(uint)xz.Length;
						lVar1 = lVar8 >> 0x1e;
						lVar2 = lVar8 + 0x100000000;
						uVar9 = uVar9 + 1;
						lVar8 = lVar8 + 0x200000000;
						uVar4 = (uint)pUVar6.Length;
						uVar10 = (ulong)uVar4;
						fVar12 = *(float *)((long)xz.m_Items + (lVar2 >> 0x1e));
						(&pUVar6[0].x)[uVar7] = *(float *)((long)xz.m_Items + lVar1);
						(&pUVar6[0].y)[uVar7] = fVar12;
						uVar7 = uVar7 + 2;
					} while ((long)uVar9 < (long)(int)uVar4);
				}
				return pUVar6;
			}
		}
		ThrowNullReferenceException(auVar13._0_8_,auVar13._8_8_);
	}

	public static List<StreetTraffic.RouteDef> Streets(string map)
	{
		uint uVar1;
		bool bVar2;
		ushort uVar3;
		System_Collections_Generic_List_StreetTraffic_RouteDef__o *this;
		System_Single_array *pSVar4;
		SunsetCourt_StreetTraffic_RouteDef_o *pSVar5;
		System_String_o *pSVar6;
		undefined8 uVar7;
		int iVar8;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		System_String_o **ppSVar10;
		SunsetCourt_StreetTraffic_RouteDef_array *pSVar11;
		float speed;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;

		this =  func_0x02615454(System_Collections_Generic_List<StreetTraffic_RouteDef>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(this,  Method_System_Collections_Generic_List<StreetTraffic_RouteDef>__ctor__);
		if (map == null) {
			return this;
		}
		iVar8 = map._stringLength;
		if (6 < iVar8) {
			if (iVar8 == 7) {
				uVar3 = System_String.get_Chars(map,0);
				if (uVar3 == 0x4b) {
					pMVar9 = 0x0;
					bVar2 = System_String.op_Equality(map,"Kings78");
					if (!bVar2) {
						return this;
					}
					pSVar4 = func_0x02614ff8(float___TypeInfo,4);
					uStack_50 = _DAT_06081de8;
					uStack_48 = 0x10;
					func_0x022ede40(pSVar4,&uStack_50);
					pSVar5 = SunsetCourt_StreetTraffic.Run("K7_UnderEl",-0.03,8.0,7.0,14.0,pSVar4,pMVar9);
					if (this != null) {
						pMVar9 = Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__;
						func_0x022edf0c(this,pSVar5);
						pSVar4 = func_0x02614ff8(float___TypeInfo,4);
						uStack_60 = _DAT_06081cd8;
						uStack_58 = 0x10;
						func_0x022ede40(pSVar4,&uStack_60);
						pSVar5 = SunsetCourt_StreetTraffic.Run("K7_East",-0.03,8.0,7.0,14.0,pSVar4,pMVar9);
						goto LAB_02958bf0;
					}
					goto LAB_02958c14;
				}
				if (uVar3 != 0x53) {
					return this;
				}
				bVar2 = System_String.op_Equality(map,"SkyDeck");
				if (!bVar2) {
					return this;
				}
				pSVar4 = func_0x02614ff8(float___TypeInfo,4);
				uStack_50 = _DAT_06081c78;
				uStack_48 = 0x10;
				func_0x022ede40(pSVar4,&uStack_50);
				fVar14 = -40.05;
				pSVar5 = SunsetCourt_StreetTraffic.Road("SD_EastN",-40.05,12.0,3.0,8.0,true,pSVar4,in_x3);
				if (this == null) goto LAB_02958c14;
				func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
				pSVar4 = func_0x02614ff8(float___TypeInfo,4);
				uStack_60 = _DAT_06081a30;
				uStack_58 = 0x10;
				func_0x022ede40(pSVar4,&uStack_60);
				pSVar5 = SunsetCourt_StreetTraffic.Road("SD_WestS",-40.05,11.0,5.0,11.0,false,pSVar4,in_x3);
				func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
				pSVar4 = func_0x02614ff8(float___TypeInfo,4);
				uStack_70 = _DAT_06081930;
				uStack_68 = 0x10;
				func_0x022ede40(pSVar4,&uStack_70);
				fVar12 = 5.0;
				ppSVar10 = &"SD_WestN";
				fVar13 = 11.0;
		LAB_02958af4:
				speed = 11.0;
				pSVar6 = *ppSVar10;
				bVar2 = false;
			}
			else {
				if (iVar8 == 8) {
					bVar2 = System_String.op_Equality(map,"BrickRow");
					if (!bVar2) {
						return this;
					}
					pSVar4 = func_0x02614ff8(float___TypeInfo,10);
					if (pSVar4 == null) goto LAB_02958c18;
					pMVar9 =  (pSVar4.Length * (ulong)*(uint *)&((pSVar4.obj).klass).field_0xfc);
					if (0x28 < pMVar9) goto LAB_02958c28;
					func_0x05c33a00(pSVar4.m_Items,_DAT_060818e0);
					pSVar5 = SunsetCourt_StreetTraffic.Run("BR_Round",-0.03,7.5,8.0,16.0,pSVar4,pMVar9);
					pMVar9 = Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__;
					goto joined_r0x0295859c;
				}
				if (iVar8 != 9) {
					return this;
				}
				uVar3 = System_String.get_Chars(map,0);
				if (uVar3 == 0x43) {
					bVar2 = System_String.op_Equality(map,"CedarLake");
					if (!bVar2) {
						return this;
					}
					pSVar4 = func_0x02614ff8(float___TypeInfo,4);
					uStack_50 = _DAT_06081e60;
					uStack_48 = 0x10;
					func_0x022ede40(pSVar4,&uStack_50);
					pSVar5 = SunsetCourt_StreetTraffic.Road("CL_East",0.0,11.0,7.0,15.0,true,pSVar4,in_x3);
					if (this == null) goto LAB_02958c14;
					func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
					pSVar4 = func_0x02614ff8(float___TypeInfo,4);
					uStack_60 = _DAT_06081ba0;
					uStack_58 = 0x10;
					func_0x022ede40(pSVar4,&uStack_60);
					speed = 11.0;
					ppSVar10 = &"CL_West";
					fVar12 = 7.0;
					fVar13 = 15.0;
				}
				else {
					if (uVar3 == 0x48) {
						bVar2 = System_String.op_Equality(map,"Hillcrest");
						if (!bVar2) {
							return this;
						}
						pSVar4 = func_0x02614ff8(float___TypeInfo,4);
						uStack_50 = _DAT_06081958;
						uStack_48 = 0x10;
						func_0x022ede40(pSVar4,&uStack_50);
						pSVar5 = SunsetCourt_StreetTraffic.Road("HC_South",0.0,11.0,6.0,13.0,false,pSVar4,in_x3);
						if (this == null) goto LAB_02958c14;
						func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
						pSVar4 = func_0x02614ff8(float___TypeInfo,0xc);
						uStack_60 = _DAT_06081b80;
						uStack_58 = 0x30;
						func_0x022ede40(pSVar4,&uStack_60);
						fVar14 = 0.0;
						ppSVar10 = &"HC_North";
						fVar12 = 6.0;
						fVar13 = 13.0;
						goto LAB_02958af4;
					}
					if (uVar3 != 0x4c) {
						return this;
					}
					bVar2 = System_String.op_Equality(map,"Lakeshore");
					if (!bVar2) {
						return this;
					}
					pSVar4 = func_0x02614ff8(float___TypeInfo,4);
					uStack_50 = _DAT_06081af8;
					uStack_48 = 0x10;
					func_0x022ede40(pSVar4,&uStack_50);
					pSVar5 = SunsetCourt_StreetTraffic.Road("LS_South",0.0,12.0,5.0,11.0,true,pSVar4,in_x3);
					if (this == null) goto LAB_02958c14;
					func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
					pSVar4 = func_0x02614ff8(float___TypeInfo,4);
					uStack_60 = _DAT_06081df8;
					uStack_58 = 0x10;
					func_0x022ede40(pSVar4,&uStack_60);
					speed = 12.0;
					ppSVar10 = &"LS_North";
					fVar12 = 5.0;
					fVar13 = 11.0;
				}
				fVar14 = 0.0;
				pSVar6 = *ppSVar10;
				bVar2 = true;
			}
			pSVar5 = SunsetCourt_StreetTraffic.Road(pSVar6,fVar14,speed,fVar12,fVar13,bVar2,pSVar4,in_x3);
		LAB_02958bf0:
			func_0x022edf0c(this,pSVar5, Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__);
			return this;
		}
		if (iVar8 == 3) {
			uVar3 = System_String.get_Chars(map,1);
			if (uVar3 == 0x65) {
				bVar2 = System_String.op_Equality(map,"Pen");
				if (!bVar2) {
					return this;
				}
				pSVar4 = func_0x02614ff8(float___TypeInfo,8);
				uStack_50 = _DAT_06081d10;
				uStack_48 = 0x20;
				func_0x022ede40(pSVar4,&uStack_50);
				fVar12 = 8.5;
				fVar13 = 6.0;
				iVar8 = 5;
				fVar14 = -0.03;
				pSVar6 = "PN_Ring";
			}
			else {
				if (uVar3 != 0x69) {
					return this;
				}
				bVar2 = System_String.op_Equality(map,"Pit");
				if (!bVar2) {
					return this;
				}
				pSVar4 = func_0x02614ff8(float___TypeInfo,8);
				uStack_50 = _DAT_06081e48;
				uStack_48 = 0x20;
				func_0x022ede40(pSVar4,&uStack_50);
				fVar12 = 7.5;
				fVar13 = 4.5;
				iVar8 = 4;
				fVar14 = 2.97;
				pSVar6 = "PT_Block";
			}
			pSVar5 = SunsetCourt_StreetTraffic.Block(pSVar6,fVar14,fVar12,iVar8,fVar13,pSVar4,in_x3);
			if (this == null) goto LAB_02958c14;
			goto LAB_02958bf0;
		}
		if (iVar8 != 5) {
			return this;
		}
		bVar2 = System_String.op_Equality(map,"Kings");
		if (!bVar2) {
			return this;
		}
		pSVar4 = func_0x02614ff8(float___TypeInfo,8);
		if (pSVar4 == null) {
		LAB_02958c18:
			uVar7 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		LAB_02958c3c:
			FUN_02615078(uVar7,0);
		}
		if (0x20 < pSVar4.Length * (ulong)*(uint *)&((pSVar4.obj).klass).field_0xfc) {
		LAB_02958c28:
			uVar7 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
			goto LAB_02958c3c;
		}
		func_0x05c33a00(pSVar4.m_Items,_DAT_06081998);
		pSVar5 = SunsetCourt_StreetTraffic.Road("KC_Round",-0.03,9.0,7.0,14.0,false,pSVar4,in_x3);
		pMVar9 = Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__;
		joined_r0x0295859c:
		Method_System_Collections_Generic_List<StreetTraffic_RouteDef>_Add__ = pMVar9;
		if (this != null) {
			pSVar11 = this._items;
			this._version = this._version + 1;
			if (pSVar11 != null) {
				uVar1 = this._size;
				if ((uint)pSVar11.Length <= uVar1) {
					System_Collections_Generic_List<__Canon>.AddWithResize(this,pSVar5, *(MethodInfo_35D41F4 **)(*(long *)(pMVar9 + 0x38) + 0x58));
					return this;
				}
				this._size = uVar1 + 1;
				if (uVar1 < (uint)pSVar11.Length) {
					pSVar11[(int)uVar1] = pSVar5;
					func_0x02614f88();
					return this;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02958c14:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		bool bVar2;
		System_Delegate_o *value;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		func_0x02614f88(SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets,0);
		pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
		*(undefined1 *)&SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets.offset = 0;
		value = func_0x02615454(pUVar1);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,0x0, (longlong)Method_SunsetCourt_StreetTraffic_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		source = *(System_Delegate_o **) &UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pUVar1);
				}
			}
			pIVar6 = UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *pUVar3;
		UnityEngine_SceneManagement_Scene_o s;
		int mode;
		MethodInfo *method_00;

		pUVar3 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar3,0x0, (longlong)Method_SunsetCourt_StreetTraffic_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(pUVar3);
		pUVar3 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		method_00 = Method_SunsetCourt_StreetTraffic_OnLoaded__;
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar3,0x0, (longlong)Method_SunsetCourt_StreetTraffic_OnLoaded__,null);
		UnityEngine_SceneManagement_SceneManager.add_sceneLoaded(pUVar3);
		iVar1 = UnityEngine_SceneManagement_SceneManager.get_sceneCount();
		if (0 < iVar1) {
			iVar1 = 0;
			do {
				s = UnityEngine_SceneManagement_SceneManager.GetSceneAt(iVar1);
				SunsetCourt_StreetTraffic.OnLoaded(s,mode,method_00);
				iVar1 = iVar1 + 1;
				iVar2 = UnityEngine_SceneManagement_SceneManager.get_sceneCount();
			} while (iVar1 < iVar2);
		}
		return;
	}

	private static string MapOf(Scene s)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		UnityEngine_SceneManagement_Scene_o UStack_18;

		UStack_18.m_Handle.m_Value.m_rawData = s.m_Handle.m_Value.m_rawData;
		pSVar2 = UnityEngine_SceneManagement_Scene.get_name(&UStack_18);
		if (pSVar2 != null) {
			bVar1 = System_String.EndsWith(pSVar2,"_Quest");
			pSVar2 = UnityEngine_SceneManagement_Scene.get_name(&UStack_18);
			if (bVar1) {
				pSVar3 = UnityEngine_SceneManagement_Scene.get_name(&UStack_18);
				if ((pSVar3 == null) || (pSVar2 == null)) goto LAB_029591f0;
				pSVar2 = System_String.Substring(pSVar2,0,pSVar3._stringLength + -6);
			}
			return pSVar2;
		}
		LAB_029591f0:
		ThrowNullReferenceException();
	}

	private static void OnLoaded(Scene s, LoadSceneMode mode)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_SceneManagement_Scene_o UVar3;
		bool bVar4;
		bool bVar5;
		System_String_o *pSVar6;
		System_Collections_Generic_List_StreetTraffic_RouteDef__o *defs;
		UnityEngine_GameObject_array *pUVar7;
		UnityEngine_Object_o *x;
		Il2CppClass *pIVar8;
		UnityEngine_GameObject_o *this;
		SunsetCourt_StreetTraffic_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		char *pcVar10;
		uint uVar11;
		UnityEngine_SceneManagement_Scene_o UStack_48;

		UStack_48.m_Handle.m_Value.m_rawData = s.m_Handle.m_Value.m_rawData;
		bVar4 = UnityEngine_SceneManagement_Scene.IsValid(&UStack_48);
		if ((!bVar4) || (bVar4 = UnityEngine_SceneManagement_Scene.get_isLoaded(&UStack_48), !bVar4)) {
			return;
		}
		pSVar6 = SunsetCourt_StreetTraffic.MapOf(UStack_48,method_00);
		defs = SunsetCourt_StreetTraffic.Streets(pSVar6,method_01);
		if (defs != null) {
			if (defs._size == 0) {
				return;
			}
			pUVar7 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_48);
			if (pUVar7 != null) {
				uVar1 = (uint)pUVar7.Length;
				if (0 < (int)uVar1) {
					bVar4 = false;
					uVar11 = 0;
					uVar2 = uVar1;
					do {
						if (pUVar7[(int)uVar11] == null) goto LAB_02959140;
						x =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar7[(int)uVar11],  Method_UnityEngine_GameObject_GetComponent<StreetTraffic>__);
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						bVar5 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar5) {
							return;
						}
						uVar2 = (uint)pUVar7.Length;
						uVar11 = uVar11 + 1;
					} while ((int)uVar11 < (int)uVar2);
				}
				pIVar9 = SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets;
				if ((char)pIVar9.offset == '\0') {
					*(undefined1 *)&pIVar9.offset = 1;
					pIVar8 =  UnityEngine_Resources.Load<__Canon>("Traffic/TrafficCars", Method_UnityEngine_Resources_Load<TrafficCarSet>__);
					SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets.interfaceType = pIVar8;
					func_0x02614f88(SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets,pIVar8);
					pIVar9 = SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets;
				}
				pIVar8 = pIVar9.interfaceType;
				if (((int)uVar1 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				bVar4 = UnityEngine_Object.op_Equality(pIVar8,null);
				if (bVar4) {
		LAB_029590fc:
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_Debug.LogWarning("[Traffic] no Resources/Traffic/TrafficCars (Tools/Courtwork/Traffic/Build Traffic Cars)");
					return;
				}
				pIVar8 = SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar8 != null) {
					pcVar10 = pIVar8.namespaze;
					if ((pcVar10 == (char *)0x0) || (*(long *)(pcVar10 + 0x18) == 0)) goto LAB_029590fc;
					this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(this,"StreetTraffic");
					UVar3.m_Handle.m_Value.m_rawData = UStack_48.m_Handle.m_Value.m_rawData;
					if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_SceneManagement_SceneManager.MoveGameObjectToScene(this,UVar3);
					if (this != null) {
						__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<StreetTraffic>__);
						UVar3.m_Handle.m_Value.m_rawData = UStack_48.m_Handle.m_Value.m_rawData;
						pSVar6 = SunsetCourt_StreetTraffic.MapOf(UStack_48,method_02);
						if (__this_00 != null) {
							SunsetCourt_StreetTraffic.Init(__this_00,UVar3,pSVar6,defs,in_x4);
							return;
						}
					}
				}
			}
		}
		LAB_02959140:
		ThrowNullReferenceException();
	}

	private void Init(Scene scene, string mapName, List<StreetTraffic.RouteDef> defs)
	{
		uint uVar1;
		System_Object_array *d;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		SunsetCourt_StreetTraffic_Look_o *__this_00;
		UnityEngine_Mesh_o *pUVar5;
		SunsetCourt_StreetTraffic_Route_o *__this_01;
		SunsetCourt_StreetTraffic_Path_o *pSVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar7;
		Il2CppClass *pIVar8;
		ulong uVar9;
		SunsetCourt_StreetTraffic_Look_array *pSVar10;
		SunsetCourt_StreetTraffic_Route_array *pSVar11;
		long lVar12;
		System_String_o **ppSVar13;
		System_Collections_Generic_List_StreetTraffic_Route__o *__this_02;
		UnityEngine_Material_o *x;
		SunsetCourt_TrafficCarSet_Car_o *pSVar14;
		System_Collections_Generic_List_StreetTraffic_Look__o *__this_03;
		char *pcVar15;
		ulong uVar16;
		float fVar17;
		undefined1 auVar18 [16];
		undefined1 auStack_b8 [8];
		undefined8 uStack_b0;
		char cStack_a8;
		undefined7 uStack_a7;
		undefined1 auStack_a0 [8];
		void *pvStack_98;
		System_Object_array *pSStack_90;

		pSVar4 = mapName;
		auStack_a0 = (undefined1  [8])0x0;
		pvStack_98 = (void *)0x0;
		ppSVar13 = &this.map;
		*ppSVar13 = mapName;
		pSStack_90 = 0x0;
		func_0x02614f88(ppSVar13,mapName);
		iVar3 = UnityEngine_LayerMask.NameToLayer("Detail");
		this.layer = iVar3;
		SunsetCourt_StreetTraffic.FindPalette(this,scene,pSVar4);
		x = this.palette;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			pIVar8 = SunsetCourt_StreetTraffic_TypeInfo.interfaceOffsets.interfaceType;
			if ((pIVar8 != null) && (pcVar15 = pIVar8.namespaze, pcVar15 != (char *)0x0)) {
				if (0 < (int)*(ulong *)(pcVar15 + 0x18)) {
					uVar16 = 0;
					uVar9 = *(ulong *)(pcVar15 + 0x18) & 0xffffffff;
					do {
						if (uVar9 <= uVar16) goto LAB_029596ec;
						pSVar14 = *(SunsetCourt_TrafficCarSet_Car_o **)(pcVar15 + uVar16 * 8 + 0x20);
						if ((pSVar14 != null) && (bVar2 = UnityEngine_Object.op_Equality(pSVar14.body,null), !bVar2)) {
							pMVar7 = 0x0;
							bVar2 = UnityEngine_Object.op_Equality(pSVar14.wheel,null);
							if (!bVar2) {
								if (pSVar14.classic != false) {
									pMVar7 = 0x0;
									bVar2 = System_String.op_Inequality(*ppSVar13,"Kings78");
									if (bVar2) goto LAB_02959514;
								}
								__this_03 = this.looks;
								auVar18 = func_0x02615454(SunsetCourt_StreetTraffic_Look_TypeInfo);
								__this_00 = auVar18._0_8_;
								SunsetCourt_StreetTraffic_Look.ctor(__this_00,auVar18._8_8_);
								if (__this_00 == null) goto LAB_029596f4;
								__this_00.src = pSVar14;
								func_0x02614f88(&__this_00.src,pSVar14);
								fVar17 = 0.0;
								if ((pSVar14.bus == false) && (fVar17 = 1.0, pSVar14.classic != false)) {
									fVar17 = 1.5;
								}
								__this_00.weight = fVar17;
								pUVar5 = SunsetCourt_StreetTraffic.Tint(this,pSVar14.body,pMVar7);
								__this_00.body = pUVar5;
								func_0x02614f88();
								pUVar5 = SunsetCourt_StreetTraffic.Tint(this,pSVar14.wheel,pMVar7);
								__this_00.wheel = pUVar5;
								func_0x02614f88();
								pMVar7 = Method_System_Collections_Generic_List<StreetTraffic_Look>_Add__;
								if (__this_03 == null) goto LAB_029596f4;
								pSVar10 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								if (pSVar10 == null) goto LAB_029596f4;
								uVar1 = __this_03._size;
								if (uVar1 < (uint)pSVar10.Length) {
									__this_03._size = uVar1 + 1;
									if ((uint)pSVar10.Length <= uVar1) {
		LAB_029596ec:
										ThrowIndexOutOfRangeException();
									}
									pSVar10[(int)uVar1] = __this_00;
									func_0x02614f88(pSVar10.m_Items + (int)uVar1,__this_00);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(__this_03, __this_00, *(MethodInfo_35D41F4 **)(*(long *)(pMVar7 + 0x38) + 0x58));
								}
							}
						}
		LAB_02959514:
						uVar9 = (ulong)*(uint *)(pcVar15 + 0x18);
						uVar16 = uVar16 + 1;
					} while ((long)uVar16 < (long)(int)*(uint *)(pcVar15 + 0x18));
				}
				if (this.looks != null) {
					if (this.looks._size == 0) goto LAB_02959658;
					if (defs != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_b8, defs,null);
						pSStack_90 = CONCAT71(uStack_a7,cStack_a8);
						pvStack_98 = uStack_b0;
						auStack_a0 = auStack_b8;
						uStack_b0._0_4_ = 0;
						uStack_b0._4_4_ = 0;
						cStack_a8 = '\0';
						auStack_b8 = (undefined1  [8])auStack_a0;
						while( true ) {
							bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_a0, 0x0);
							d = pSStack_90;
							if (!bVar2) {
								System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b8, 0x0);
								if (cStack_a8 != '\0') {
									FUN_0264fc44();
								}
								SunsetCourt_StreetTraffic.BuildBatches(this,method_01);
								SunsetCourt_StreetTraffic.Fill(this,method_02);
								return;
							}
							__this_02 = this.routes;
							auVar18 = func_0x02615454(SunsetCourt_StreetTraffic_Route_TypeInfo);
							__this_01 = auVar18._0_8_;
							SunsetCourt_StreetTraffic_Route.ctor(__this_01,auVar18._8_8_);
							__this_01.def = d;
							func_0x02614f88(&__this_01.def,d);
							pSVar6 = SunsetCourt_StreetTraffic_Path.Build(d,2.4,2.2,1.6,method_00);
							__this_01.path = pSVar6;
							func_0x02614f88();
							pMVar7 = Method_System_Collections_Generic_List<StreetTraffic_Route>_Add__;
							if (__this_02 == null) break;
							pSVar11 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar11 == null) break;
							uVar1 = __this_02._size;
							if (uVar1 < (uint)pSVar11.Length) {
								__this_02._size = uVar1 + 1;
								pSVar11[(int)uVar1] = __this_01;
								func_0x02614f88(pSVar11.m_Items + (int)uVar1,__this_01);
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(__this_02, __this_01, *(MethodInfo_35D41F4 **)(*(long *)(pMVar7 + 0x38) + 0x58));
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		LAB_029596f4:
			ThrowNullReferenceException();
		}
		pSVar4 = System_String.Concat("[Traffic] ",*ppSVar13,": no street palette material in the scene; no traffic");
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(pSVar4);
		LAB_02959658:
		if (this == null) {
			ThrowNullReferenceException(0,0,0);
		}
		lVar12 = this.m_CachedPtr;
		if (lVar12 != 0) {
			if (pcRam00000000063b9b30 == (code *)0x0) {
				pcRam00000000063b9b30 = (code *)func_0x02614fa0(&UNK_01175591 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam00000000063b9b30)(lVar12,0);
			return;
		}
		FUN_05931ee8(this,0);
	}

	private void FindPalette(Scene scene)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_GameObject_array *pUVar5;
		System___Canon_array *pSVar6;
		UnityEngine_Material_array *pUVar7;
		System_String_o *pSVar8;
		UnityEngine_Color_array *pUVar9;
		ulong uVar10;
		float *pfVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_Object_o *pUVar13;
		ulong uVar14;
		UnityEngine_GameObject_o *__this_00;
		uint uVar15;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Material_o *x;
		UnityEngine_Material_o *x_00;
		uint uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_SceneManagement_Scene_o UStack_68;

		UStack_68.m_Handle.m_Value.m_rawData = scene.m_Handle.m_Value.m_rawData;
		pUVar5 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_68);
		if (pUVar5 != null) {
			uVar1 = (uint)pUVar5.Length;
			if ((int)uVar1 < 1) {
				pUVar12 = 0x0;
			}
			else {
				bVar4 = false;
				uVar15 = 0;
				pUVar12 = 0x0;
				uVar2 = uVar1;
				do {
					if (uVar2 <= uVar15) {
		LAB_02959c10:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = pUVar5[(int)uVar15];
					if (!bVar4) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar4 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					if (bVar3) goto LAB_02959a74;
					if ((__this_00 == null) || (pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__), pSVar6 == null)) goto LAB_02959c0c;
					uVar2 = (uint)pSVar6.Length;
					if (0 < (int)uVar2) {
						uVar16 = 0;
						do {
							if (uVar2 <= uVar16) goto LAB_02959c10;
							__this_01 = pSVar6[(int)uVar16];
							if ((__this_01 == null) || (pUVar7 = UnityEngine_Renderer.get_sharedMaterials(__this_01), pUVar7 == null)) goto LAB_02959c0c;
							if (0 < (int)pUVar7.Length) {
								uVar14 = 0;
								uVar10 = pUVar7.Length & 0xffffffff;
								pUVar13 = pUVar12;
								do {
									if (uVar10 <= uVar14) goto LAB_02959c10;
									x = pUVar7[uVar14];
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									pUVar12 = pUVar13;
									if (bVar3) {
										if ((x == null) || (pSVar8 = UnityEngine_Object.get_name(x), pSVar8 == null)) goto LAB_02959c0c;
										bVar3 = System_String.EndsWith(pSVar8,"Palette");
										if (bVar3) {
											x_00 = this.palette;
											if (!bVar4) {
												if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar4 = true;
											}
											bVar3 = UnityEngine_Object.op_Equality(x_00,null);
											if (!bVar3) {
												pSVar8 = UnityEngine_Object.get_name(__this_01);
												bVar3 = System_String.op_Equality(pSVar8,"Props");
												if (!bVar3) goto LAB_029599d8;
											}
											this.palette = x;
											func_0x02614f88(&this.palette,x);
											pSVar8 = UnityEngine_Object.get_name(__this_01);
											bVar3 = System_String.op_Equality(pSVar8,"Props");
											pUVar12 = __this_01;
											if (!bVar3) {
												pUVar12 = pUVar13;
											}
										}
									}
		LAB_029599d8:
									uVar2 = (uint)pUVar7.Length;
									uVar10 = (ulong)uVar2;
									uVar14 = uVar14 + 1;
									pUVar13 = pUVar12;
								} while ((long)uVar14 < (long)(int)uVar2);
							}
							if (!bVar4) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar4 = true;
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
							if (bVar3) break;
							uVar16 = uVar16 + 1;
							uVar2 = (uint)pSVar6.Length;
						} while ((int)uVar16 < (int)uVar2);
					}
					uVar2 = (uint)pUVar5.Length;
					uVar15 = uVar15 + 1;
				} while ((int)uVar15 < (int)uVar2);
			}
			if (((int)uVar1 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
		LAB_02959a74:
			bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar4) {
				return;
			}
			if (pUVar12 != null) {
				pUVar12 =  UnityEngine_Component.GetComponent<__Canon>(pUVar12,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
				bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar4) {
					if (pUVar12 != null) {
						pUVar12 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar12);
						bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
						if (!bVar4) {
							if (pUVar12 == null) goto LAB_02959c0c;
							bVar4 = UnityEngine_Mesh.get_isReadable(pUVar12);
							if (((bVar4) && (pUVar9 = UnityEngine_Mesh.get_colors(pUVar12), pUVar9 != null)) && (uVar14 = pUVar9.Length, uVar14 != 0)) {
								if ((int)uVar14 < 1) {
									fVar18 = 0.0;
									fVar20 = 0.0;
									fVar17 = 0.0;
								}
								else {
									fVar17 = 0.0;
									fVar20 = 0.0;
									uVar10 = uVar14 & 0xffffffff;
									fVar18 = 0.0;
									pfVar11 = &pUVar9[0].b;
									do {
										uVar10 = uVar10 - 1;
										fVar18 = fVar18 + ((pfVar11 + -2)).r;
										fVar20 = fVar20 + pfVar11[-1];
										fVar17 = fVar17 + *pfVar11;
										pfVar11 = pfVar11 + 4;
									} while (uVar10 != 0);
								}
								fVar22 = (float)(int)uVar14;
								fVar18 = fVar18 / fVar22;
								fVar19 = 0.15;
								fVar20 = fVar20 / fVar22;
								fVar21 = fVar19;
								if ((0.15 <= fVar18) && (fVar21 = fVar18, 1.2 < fVar18)) {
									fVar21 = 1.2;
								}
								fVar17 = fVar17 / fVar22;
								fVar18 = fVar19;
								if ((0.15 <= fVar20) && (fVar18 = fVar20, 1.2 < fVar20)) {
									fVar18 = 1.2;
								}
								if ((0.15 <= fVar17) && (fVar19 = fVar17, 1.2 < fVar17)) {
									fVar19 = 1.2;
								}
								(this.streetLight).r = fVar21;
								(this.streetLight).g = fVar18;
								(this.streetLight).b = fVar19;
								(this.streetLight).a = 1.0;
							}
						}
						return;
					}
				}
				else {
					bVar4 = UnityEngine_Object.op_Equality(0x0,null);
					if (bVar4) {
						return;
					}
				}
			}
		}
		LAB_02959c0c:
		ThrowNullReferenceException();
	}

	private Mesh Tint(Mesh src)
	{
		uint uVar1;
		UnityEngine_Color_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		MethodInfo *pMVar6;
		int iVar7;
		UnityEngine_Object_o *__this_00;
		System_String_o *pSVar8;
		UnityEngine_Color_array *value;
		System_Collections_Generic_List_Mesh__o *__this_01;
		ulong uVar9;
		UnityEngine_Mesh_array *pUVar10;
		ulong uVar11;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 =  UnityEngine_Object.Instantiate<__Canon>(src, Method_UnityEngine_Object_Instantiate<Mesh>__);
		if (src != null) {
			pSVar8 = UnityEngine_Object.get_name(src);
			pSVar8 = System_String.Concat(pSVar8,"_",this.map);
			if (__this_00 != null) {
				UnityEngine_Object.set_name(__this_00,pSVar8);
				iVar7 = UnityEngine_Mesh.get_vertexCount(__this_00);
				value = func_0x02614ff8(UnityEngine_Color___TypeInfo,iVar7);
				if (value != null) {
					if (0 < (int)value.Length) {
						uVar9 = 0;
						uVar11 = value.Length & 0xffffffff;
						do {
							if (uVar11 <= uVar9) goto LAB_02959e70;
							fVar3 = (this.streetLight).a;
							fVar4 = (this.streetLight).r;
							fVar5 = (this.streetLight).g;
							uVar1 = (uint)value.Length;
							uVar11 = (ulong)uVar1;
							pUVar2 = value.m_Items + uVar9;
							pUVar2.b = (this.streetLight).b;
							pUVar2.a = fVar3;
							pUVar2.r = fVar4;
							pUVar2.g = fVar5;
							uVar9 = uVar9 + 1;
						} while ((long)uVar9 < (long)(int)uVar1);
					}
					UnityEngine_Mesh.set_colors(__this_00,value);
					UnityEngine_Mesh.UploadMeshData(__this_00,true);
					pMVar6 = Method_System_Collections_Generic_List<Mesh>_Add__;
					__this_01 = this.made;
					if (__this_01 != null) {
						pUVar10 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pUVar10 != null) {
							uVar1 = __this_01._size;
							if (uVar1 < (uint)pUVar10.Length) {
								__this_01._size = uVar1 + 1;
								if ((uint)pUVar10.Length <= uVar1) {
		LAB_02959e70:
									ThrowIndexOutOfRangeException();
								}
								pUVar10[(int)uVar1] = __this_00;
								func_0x02614f88(pUVar10.m_Items + (int)uVar1,__this_00);
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(__this_01, __this_00, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							return __this_00;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private StreetTraffic.Look Pick(bool busOk)
	{
		bool bVar1;
		System_Object_array *pSVar2;
		int iVar3;
		float fVar4;
		float fVar5;
		undefined1 auStack_68 [8];
		void *pvStack_60;
		char cStack_58;
		undefined7 uStack_57;
		System_Collections_Generic_List_T__c *pSStack_50;
		void *pvStack_48;
		System_Object_array *pSStack_40;

		pSStack_50 = 0x0;
		pvStack_48 = (void *)0x0;
		pSStack_40 = 0x0;
		if (this.looks != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.looks,null);
			pvStack_48 = pvStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			fVar5 = 0.0;
			pvStack_60 = (void *)0x0;
			pSStack_50 = auStack_68;
			cStack_58 = '\0';
			pSVar2 = 0x0;
			auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar1) {
				fVar5 = fVar5 + *(float *)(pSStack_40.m_Items + 1);
				if ((pSStack_40.bounds).bus != false) {
					pSVar2 = pSStack_40;
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
			if (cStack_58 != '\0') {
		LAB_0295b538:
				FUN_0264fc44();
			}
			if ((((!busOk) || (pSVar2 == null)) || (this.buses != 0)) || (fVar4 = UnityEngine_Random.get_value(), 0.07 <= fVar4)) {
				fVar4 = UnityEngine_Random.get_value();
				if (this.looks == null) goto LAB_0295b534;
				fVar5 = fVar5 * fVar4;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.looks,null);
				pvStack_48 = pvStack_60;
				pSStack_40 = CONCAT71(uStack_57,cStack_58);
				pvStack_60 = (void *)0x0;
				pSStack_50 = auStack_68;
				cStack_58 = '\0';
				auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null);
					if (!bVar1) {
						pSVar2 = 0x0;
						iVar3 = 9;
						goto LAB_0295b44c;
					}
				} while ((*(float *)(pSStack_40.m_Items + 1) <= 0.0) || (fVar5 = fVar5 - *(float *)(pSStack_40.m_Items + 1), 0.0 < fVar5));
				iVar3 = 8;
				pSVar2 = pSStack_40;
		LAB_0295b44c:
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
				if (cStack_58 != '\0') goto LAB_0295b538;
				if ((iVar3 == 9) || (iVar3 == 0)) {
					if (this.looks == null) goto LAB_0295b534;
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.looks,null);
					pvStack_48 = pvStack_60;
					pSStack_40 = CONCAT71(uStack_57,cStack_58);
					pvStack_60 = (void *)0x0;
					pSStack_50 = auStack_68;
					cStack_58 = '\0';
					auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
					do {
						bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null);
						if (!bVar1) {
							iVar3 = 0xc;
							goto LAB_0295b4d0;
						}
					} while (*(float *)(pSStack_40.m_Items + 1) <= 0.0);
					iVar3 = 8;
					pSVar2 = pSStack_40;
		LAB_0295b4d0:
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
					if (cStack_58 != '\0') goto LAB_0295b538;
					if ((iVar3 == 0xc) || (iVar3 == 0)) {
						if (this.looks == null) goto LAB_0295b534;
						pSVar2 =  System_Collections_Generic_List<__Canon>.get_Item(this.looks,0, 0x0);
					}
				}
			}
			return pSVar2;
		}
		LAB_0295b534:
		ThrowNullReferenceException();
	}

	private GameObject Make(StreetTraffic.Look l)
	{
		uint uVar1;
		System_Collections_Generic_Stack_GameObject__o *__this_00;
		UnityEngine_GameObject_o *pUVar2;
		System_String_o *pSVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		System___Canon_array *pSVar7;
		MethodInfo *pMVar8;
		UnityEngine_Vector3_array *pUVar9;
		long lVar10;
		uint uStack_64;

		if ((l != null) && (__this_00 = l.pool, __this_00 != null)) {
			if (__this_00._size < 1) {
				if (l.src != null) {
					pSVar3 = System_String.Concat("Car_",l.src.name);
					pUVar2 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar2,pSVar3);
					if (pUVar2 != null) {
						pUVar4 = UnityEngine_GameObject.get_transform(pUVar2);
						pUVar5 = UnityEngine_Component.get_transform(this);
						if (pUVar4 != null) {
							UnityEngine_Transform.SetParent(pUVar4,pUVar5,false);
							pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar6,"Body");
							if (pUVar6 != null) {
								pUVar4 = UnityEngine_GameObject.get_transform(pUVar6);
								pUVar5 = UnityEngine_GameObject.get_transform(pUVar2);
								if (pUVar4 != null) {
									pMVar8 = 0x0;
									UnityEngine_Transform.SetParent(pUVar4,pUVar5,false);
									SunsetCourt_StreetTraffic.Draw(this,pUVar6,l.body,pMVar8);
									uStack_64 = 0;
									do {
										pSVar3 = System_Int32.ToString((int)&uStack_64);
										pSVar3 = System_String.Concat("Wheel",pSVar3);
										__this_01 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(__this_01,pSVar3);
										if (__this_01 == null) goto LAB_0295ba40;
										pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
										pUVar5 = UnityEngine_GameObject.get_transform(pUVar6);
										if (pUVar4 == null) goto LAB_0295ba40;
										UnityEngine_Transform.SetParent(pUVar4,pUVar5,false);
										pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
										if ((l.src == null) || (pUVar9 = l.src.wheels, pUVar9 == null)) goto LAB_0295ba40;
										if ((uint)pUVar9.Length <= uStack_64) goto LAB_0295ba44;
										if (pUVar4 == null) goto LAB_0295ba40;
										UnityEngine_Transform.set_localPosition(pUVar4,pUVar9[(int)uStack_64]);
										__this_02 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(__this_02,"Rim");
										if (__this_02 == null) goto LAB_0295ba40;
										pUVar4 = UnityEngine_GameObject.get_transform(__this_02);
										pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
										if (pUVar4 == null) goto LAB_0295ba40;
										pMVar8 = 0x0;
										UnityEngine_Transform.SetParent(pUVar4,pUVar5,false);
										SunsetCourt_StreetTraffic.Draw(this,__this_02,l.wheel,pMVar8);
										uStack_64 = uStack_64 + 1;
									} while ((int)uStack_64 < 4);
									if (-1 < this.layer) {
										pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar2,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
										if (pSVar7 == null) goto LAB_0295ba40;
										uVar1 = (uint)pSVar7.Length;
										if (0 < (int)uVar1) {
											lVar10 = 0;
											do {
												if (uVar1 <= (uint)lVar10) {
		LAB_0295ba44:
													ThrowIndexOutOfRangeException();
												}
												if ((pSVar7[lVar10] == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pSVar7[lVar10]), pUVar6 == null)) goto LAB_0295ba40;
												UnityEngine_GameObject.set_layer(pUVar6,this.layer);
												uVar1 = (uint)pSVar7.Length;
												lVar10 = lVar10 + 1;
											} while ((int)lVar10 < (int)uVar1);
										}
									}
									return pUVar2;
								}
							}
						}
					}
				}
			}
			else {
				pUVar2 =  System_Collections_Generic_Stack<__Canon>.Pop(__this_00,  Method_System_Collections_Generic_Stack<GameObject>_Pop__);
				if (pUVar2 != null) {
					UnityEngine_GameObject.SetActive(pUVar2,true);
					return pUVar2;
				}
			}
		}
		LAB_0295ba40:
		ThrowNullReferenceException();
	}

	private void Draw(GameObject g, Mesh mesh)
	{
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		long lVar1;

		if ((g != null) && (__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(g, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), __this_00 != null)) {
			UnityEngine_MeshFilter.set_sharedMesh(__this_00,mesh);
			__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(g, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if (__this_01 != null) {
				UnityEngine_Renderer.set_sharedMaterial(__this_01,this.palette);
				UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
				UnityEngine_Renderer.set_receiveShadows(__this_01,false);
				UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
				UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
				if (__this_01 == null) {
					ThrowNullReferenceException(0,2,0);
				}
				lVar1 = __this_01.m_CachedPtr;
				if (lVar1 == 0) {
					FUN_05931ee8(__this_01,0);
				}
				if (pcRam00000000063b8cf0 == (code *)0x0) {
					pcRam00000000063b8cf0 = (code *)func_0x02614fa0(&UNK_01151dd2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam00000000063b8cf0)(lVar1,2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private StreetTraffic.Car Spawn(StreetTraffic.Route r, float s, StreetTraffic.Look look)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		SunsetCourt_StreetTraffic_Car_o *__this_00;
		System_Collections_Generic_List_StreetTraffic_Car__o *pSVar3;
		SunsetCourt_StreetTraffic_o *__this_01;
		SunsetCourt_StreetTraffic_o *extraout_x0;
		MethodInfo *method_00;
		SunsetCourt_StreetTraffic_Look_o *method_01;
		SunsetCourt_StreetTraffic_Car_array *pSVar4;
		float fVar5;
		float fVar6;
		undefined1 auVar7 [16];

		method_01 = look;
		if (this.cars != null) {
			if (0x11 < this.cars._size) {
				return 0x0;
			}
			if (look == null) {
				if ((r == null) || (r.def == null)) goto LAB_0295bd80;
				look = SunsetCourt_StreetTraffic.Pick(this,r.def.bus,method_01);
			}
			auVar7 = func_0x02615454(SunsetCourt_StreetTraffic_Car_TypeInfo);
			__this_00 = auVar7._0_8_;
			SunsetCourt_StreetTraffic_Car.ctor(__this_00,auVar7._8_8_);
			if (__this_00 == null) goto LAB_0295bd80;
			__this_00.look = look;
			func_0x02614f88(&__this_00.look,look);
			__this_00.route = r;
			func_0x02614f88(&__this_00.route,r);
			__this_00.s = s;
			fVar5 = UnityEngine_Random.Range(0.86,1.06);
			__this_00.factor = fVar5;
			SunsetCourt_StreetTraffic.Dress(this,__this_00,method_01);
			if ((r == null) || (r.path == null)) goto LAB_0295bd80;
			fVar5 = SunsetCourt_StreetTraffic_Path.Limit(r.path,s,method_00);
			if (r.def == null) goto LAB_0295bd80;
			fVar6 = r.def.speed * __this_00.factor;
			if (fVar6 <= fVar5) {
				fVar5 = fVar6;
			}
			__this_00.v = fVar5;
			__this_00.lastV = fVar5;
			pMVar2 = Method_System_Collections_Generic_List<StreetTraffic_Car>_Add__;
			pSVar3 = this.cars;
			if (pSVar3 == null) goto LAB_0295bd80;
			pSVar4 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pSVar4 == null) goto LAB_0295bd80;
			uVar1 = pSVar3._size;
			if (uVar1 < (uint)pSVar4.Length) {
				pSVar3._size = uVar1 + 1;
				if ((uint)pSVar4.Length <= uVar1) goto LAB_0295bd84;
				pSVar4[(int)uVar1] = __this_00;
				func_0x02614f88(pSVar4.m_Items + (int)uVar1,__this_00);
			}
			else {
				method_01 = *(SunsetCourt_StreetTraffic_Look_o **)(*(long *)(pMVar2 + 0x38) + 0x58);
				System_Collections_Generic_List<__Canon>.AddWithResize(pSVar3,__this_00, method_01);
			}
			pMVar2 = Method_System_Collections_Generic_List<StreetTraffic_Car>_Add__;
			pSVar3 = r.cars;
			if (pSVar3 != null) {
				pSVar4 = pSVar3._items;
				pSVar3._version = pSVar3._version + 1;
				if (pSVar4 != null) {
					uVar1 = pSVar3._size;
					if (uVar1 < (uint)pSVar4.Length) {
						pSVar3._size = uVar1 + 1;
						if ((uint)pSVar4.Length <= uVar1) {
		LAB_0295bd84:
							ThrowIndexOutOfRangeException();
						}
						pSVar4[(int)uVar1] = __this_00;
						__this_01 =  func_0x02614f88(pSVar4.m_Items + (int)uVar1,__this_00);
					}
					else {
						method_01 = *(SunsetCourt_StreetTraffic_Look_o **)(*(long *)(pMVar2 + 0x38) + 0x58);
						System_Collections_Generic_List<__Canon>.AddWithResize(pSVar3,__this_00, method_01);
						__this_01 = extraout_x0;
					}
					if ((look != null) && (look.src != null)) {
						if (look.src.bus != false) {
							this.buses = this.buses + 1;
						}
						SunsetCourt_StreetTraffic.Place(__this_01,__this_00,0.0,method_01);
						return __this_00;
					}
				}
			}
		}
		LAB_0295bd80:
		ThrowNullReferenceException();
	}

	private void Dress(StreetTraffic.Car c)
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		long lVar3;
		undefined8 uVar4;
		SunsetCourt_StreetTraffic_Look_o *pSVar5;
		UnityEngine_GameObject_o **ppUVar6;
		ulong uVar7;
		long lVar8;
		UnityEngine_Transform_array *pUVar9;

		if (c != null) {
			pUVar1 = SunsetCourt_StreetTraffic.Make(this,c.look,method);
			ppUVar6 = &c.go;
			*ppUVar6 = pUVar1;
			func_0x02614f88(ppUVar6,pUVar1);
			if ((*ppUVar6 != null) && (pUVar2 = UnityEngine_GameObject.get_transform(*ppUVar6), pUVar2 != null)) {
				pUVar2 = UnityEngine_Transform.GetChild(pUVar2,0);
				c.body = pUVar2;
				func_0x02614f88();
				uVar7 = 0;
				lVar8 = 0x20;
				do {
					if (c.body == null) goto LAB_0295bef8;
					pUVar9 = c.wheels;
					pUVar2 = UnityEngine_Transform.GetChild(c.body,(int)uVar7);
					if (pUVar9 == null) goto LAB_0295bef8;
					*(UnityEngine_Transform_o **)((long)pUVar9.m_Items + lVar8 + -0x20) = pUVar2;
					func_0x02614f88((long)pUVar9.m_Items + lVar8 + -0x20,pUVar2);
					uVar7 = uVar7 + 1;
					lVar8 = lVar8 + 8;
				} while (uVar7 != 4);
				pSVar5 = c.look;
				if ((pSVar5 != null) && (pSVar5.src != null)) {
					c.len = (pSVar5.src.size).z;
					if (pSVar5.src != null) {
						c.halfW = (pSVar5.src.size).x * 0.5;
						return;
					}
				}
			}
		}
		LAB_0295bef8:
		ThrowNullReferenceException();
	}

	private void Undress(StreetTraffic.Car c)
	{
		bool bVar1;
		System_Collections_Generic_Stack_GameObject__o *__this_00;
		UnityEngine_GameObject_o **ppUVar2;
		UnityEngine_Object_o *x;

		if (c != null) {
			ppUVar2 = &c.go;
			x = *ppUVar2;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if (*ppUVar2 != null) {
				UnityEngine_GameObject.SetActive(*ppUVar2,false);
				if ((c.look != null) && (__this_00 = c.look.pool, __this_00 != null)) {
					System_Collections_Generic_Stack<__Canon>.Push(__this_00,*ppUVar2, Method_System_Collections_Generic_Stack<GameObject>_Push__);
					*ppUVar2 = 0x0;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)ppUVar2 >> 0xc & 0x3f), ((ulong)ppUVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Remove(StreetTraffic.Car c)
	{
		int index;
		SunsetCourt_StreetTraffic_o *__this_00;
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_01;
		MethodInfo_35D55F4 *method_00;
		SunsetCourt_TrafficCarSet_Car_o *pSVar1;

		__this_00 = this;
		SunsetCourt_StreetTraffic.Undress(__this_00,c,method);
		if (((c != null) && (c.look != null)) && (pSVar1 = c.look.src, pSVar1 != null)) {
			if (pSVar1.bus != false) {
				this.buses = this.buses + -1;
			}
			if (this.cars != null) {
				System_Collections_Generic_List<__Canon>.Remove(this.cars,c,  Method_System_Collections_Generic_List<StreetTraffic_Car>_Remove__);
				if ((c.route != null) && (__this_01 = c.route.cars, __this_01 != null)) {
					method_00 = 0x0;
					index = FUN_0332e630(__this_01._items,c,0,__this_01._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<StreetTraffic_Car>_Remove__ + 0x38) + 0xa8) + 0x38) + 0x110));
					if (-1 < index) {
						System_Collections_Generic_List<__Canon>.RemoveAt(__this_01,index,method_00);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Fill()
	{
		int iVar1;
		System_Object_array *r;
		bool bVar2;
		MethodInfo *in_x3;
		SunsetCourt_StreetTraffic_RouteDef_o *pSVar3;
		SunsetCourt_StreetTraffic_Path_o *pSVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		double dVar8;
		float fVar9;
		undefined1 auStack_98 [8];
		undefined8 uStack_90;
		char cStack_88;
		undefined7 uStack_87;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		System_Object_array *pSStack_70;

		auStack_80 = (undefined1  [8])0x0;
		pvStack_78 = (void *)0x0;
		pSStack_70 = 0x0;
		dVar8 = UnityEngine_Time.get_timeAsDouble();
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_98, this.routes,null);
		pSStack_70 = CONCAT71(uStack_87,cStack_88);
		pvStack_78 = uStack_90;
		auStack_80 = auStack_98;
		uStack_90._0_4_ = 0;
		uStack_90._4_4_ = 0;
		cStack_88 = '\0';
		auStack_98 = (undefined1  [8])auStack_80;
		while( true ) {
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_80, 0x0);
				r = pSStack_70;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_98, 0x0);
					if (cStack_88 == '\0') {
						return;
					}
					FUN_0264fc44();
				}
				pSVar3 = pSStack_70.bounds;
				if (pSVar3.loop == false) break;
				iVar1 = pSVar3.loopCars;
				iVar5 = 0;
				if (iVar1 < 2) {
					iVar1 = 1;
				}
				fVar9 = (pSStack_70.Length).length / (float)iVar1;
				while (iVar5 < pSVar3.loopCars) {
					fVar6 = UnityEngine_Random.Range(0.0,fVar9 * 0.4);
					SunsetCourt_StreetTraffic.Spawn(this,r,fVar9 * (float)iVar5 + fVar6, 0x0,in_x3);
					pSVar3 = r.bounds;
					iVar5 = iVar5 + 1;
				}
			}
			fVar6 = pSVar3.speed * ((pSVar3.every).x + (pSVar3.every).y) * 0.5;
			fVar9 = UnityEngine_Random.Range(5.0,fVar6);
			pSVar4 = r.Length;
			while( true ) {
				if (pSVar4.length + -10.0 <= fVar9) break;
				SunsetCourt_StreetTraffic.Spawn(this,r,fVar9, 0x0,in_x3);
				fVar7 = UnityEngine_Random.Range(0.7,1.3);
				pSVar4 = r.Length;
				fVar9 = fVar9 + fVar6 * fVar7;
			}
			pSVar3 = r.bounds;
			if (pSVar3 == null) break;
			fVar9 = UnityEngine_Random.Range((pSVar3.every).x,(pSVar3.every).y);
			r[0] = (dVar8 + (double)fVar9);
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		void *pvVar4;
		System_Object_array *r;
		bool bVar5;
		SunsetCourt_VRPlayerRig_o *pSVar6;
		SunsetCourt_StreetTraffic_Car_o *pSVar7;
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_00;
		System___Canon_o *pSVar8;
		SunsetCourt_StreetTraffic_Path_o *pSVar9;
		SunsetCourt_StreetTraffic_o *extraout_x0;
		SunsetCourt_StreetTraffic_o *extraout_x0_00;
		SunsetCourt_StreetTraffic_o *pSVar10;
		SunsetCourt_StreetTraffic_o *extraout_x0_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_05;
		MethodInfo *pMVar11;
		MethodInfo *in_x3;
		UnityEngine_Vector3_array *pUVar12;
		SunsetCourt_StreetTraffic_RouteDef_o *pSVar13;
		System___Canon_c *pSVar14;
		SunsetCourt_StreetTraffic_Route_o *pSVar15;
		int index;
		SunsetCourt_VRPlayerRig_o **ppSVar16;
		int index_00;
		UnityEngine_Camera_o *pUVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		double dVar22;
		float fVar23;
		float fVar24;
		double dVar25;
		UnityEngine_Vector3_o UVar26;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		undefined1 auStack_c8 [8];
		void *pvStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [32];
		System_Collections_Generic_List_T__c *pSStack_90;
		void *pvStack_88;
		System_Object_array *pSStack_80;

		pSStack_90 = 0x0;
		pvStack_88 = (void *)0x0;
		pSStack_80 = 0x0;
		auStack_b0._0_8_ = 0x0;
		auStack_b0._8_8_ = 0;
		auStack_b0._16_8_ = 0x0;
		fVar18 = UnityEngine_Time.get_deltaTime();
		fVar18 = (float)NEON_fminnm(fVar18,0x3d4ccccd);
		if (fVar18 <= 0.0) {
			return;
		}
		dVar22 = UnityEngine_Time.get_timeAsDouble();
		pUVar17 = this.cam;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
		if ((bVar5) || (fVar19 = UnityEngine_Time.get_unscaledTime(), pMVar11 = extraout_x1, this.camCheck < fVar19)) {
			fVar19 = UnityEngine_Time.get_unscaledTime();
			this.camCheck = fVar19 + 1.0;
			pUVar17 = UnityEngine_Camera.get_main();
			this.cam = pUVar17;
			func_0x02614f88(&this.cam,pUVar17);
			ppSVar16 = &this.rig;
			bVar5 = UnityEngine_Object.op_Equality(*ppSVar16,null);
			pMVar11 = extraout_x1_00;
			if (bVar5) {
				pSVar6 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
				*ppSVar16 = pSVar6;
				func_0x02614f88(ppSVar16,pSVar6);
				pMVar11 = extraout_x1_01;
			}
		}
		SunsetCourt_StreetTraffic.Heads(this,pMVar11);
		if (this.routes == null) {
		LAB_0295cb24:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8, this.routes,null);
		pSStack_80 = CONCAT71(uStack_b7,cStack_b8);
		cStack_b8 = '\0';
		pvStack_88 = pvStack_c0;
		pSStack_90 = auStack_c8;
		pvStack_c0 = (void *)0x0;
		auStack_c8 = (undefined1  [8])&stack0xffffffffffffff70;
		while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffff70,null), r = pSStack_80, pvVar4 = pvStack_c0, bVar5) {
			if (((pSStack_80.bounds).loop == false) && ((double)pSStack_80[0] <= dVar22)) {
				System_Collections_Generic_List<__Canon>.GetEnumerator(&SStack_e0,pSStack_80[1], 0x0);
				uVar2 = SStack_e0._8_8_;
				auStack_b0._16_8_ = CONCAT71(SStack_e0._current._1_7_,(char)SStack_e0._current);
				SStack_e0._index = 0;
				SStack_e0._version = 0;
				uVar3 = SStack_e0._8_8_;
				SStack_e0._current._0_1_ = '\0';
				SStack_e0._index = (int)uVar2;
				SStack_e0._version = SUB84(uVar2,4);
				auStack_b0._8_4_ = SStack_e0._index;
				auStack_b0._12_4_ = SStack_e0._version;
				auStack_b0._0_8_ = SStack_e0._list;
				SStack_e0._list = auStack_b0;
				SStack_e0._8_8_ = uVar3;
				do {
					bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
					if (!bVar5) break;
				} while (*(float *)&((auStack_b0._16_8_ + 0x50)).klass + 16.0 <= *(float *)&((auStack_b0._16_8_ + 0x30)).monitor);
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(SStack_e0._list, 0x0);
				if (SStack_e0._8_8_ != 0) {
					func_0x0261545c();
		LAB_0295ce10:
					ThrowNullReferenceException();
				}
				if ((char)SStack_e0._current != '\0') {
					FUN_0264fc44();
				}
				dVar25 = 0.5;
				if (!bVar5) {
					if (r.bounds == null) goto LAB_0295ce10;
					if ((r.bounds).hidden != false) {
						pUVar12 = (r.Length).p;
						bVar5 = SunsetCourt_StreetTraffic.OutOfView(this,pUVar12[0],method_00);
						if (!bVar5) goto LAB_0295ca14;
					}
					pSVar7 = SunsetCourt_StreetTraffic.Spawn(this,r,0.0, 0x0,in_x3);
					pSVar13 = r.bounds;
					if (pSVar7 == null) {
		LAB_0295ca00:
					}
					else {
						if (pSVar13.hidden != false) {
							pSVar7.v = 0.0;
							pSVar7.lastV = 0.0;
							pSVar13 = r.bounds;
							goto LAB_0295ca00;
						}
					}
					fVar19 = UnityEngine_Random.Range((pSVar13.every).x,(pSVar13.every).y);
					dVar25 = (double)fVar19;
				}
		LAB_0295ca14:
				r[0] = (dVar22 + dVar25);
			}
		}
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8,null);
		if (pvVar4 == (void *)0x0) {
			if (cStack_b8 == '\0') {
				__this_00 = this.cars;
				if (__this_00 != null) {
					index_00 = 0;
					while( true ) {
						index = __this_00._size;
						if (index <= index_00) {
							if (index + -1 < 0) {
								return;
							}
							goto LAB_0295cb98;
						}
						pSVar8 = System_Collections_Generic_List<__Canon>.get_Item(__this_00,index_00, 0x0);
						if (((pSVar8 == null) || (pSVar8[2].klass == null)) || (pSVar9 = (pSVar8[2].klass).namespaze, pSVar9 == null)) break;
						UVar26 = SunsetCourt_StreetTraffic_Path.At(pSVar9,*(float *)&pSVar8[2].monitor,method_01);
						pSVar14 = pSVar8[2].klass;
						*(float *)&pSVar8[3].field_0x14 = UVar26.x;
						*(float *)&pSVar8[4].klass = UVar26.y;
						*(float *)((long)&pSVar8[4].klass + 4) = UVar26.z;
						if ((pSVar14 == null) || (pSVar9 = pSVar14.namespaze, pSVar9 == null)) break;
						UVar26 = SunsetCourt_StreetTraffic_Path.Dir(pSVar9,*(float *)&pSVar8[2].monitor,method_02);
						*(float *)&pSVar8[4].monitor = UVar26.x;
						*(float *)((long)&pSVar8[4].monitor + 4) = UVar26.y;
						index_00 = index_00 + 1;
						*(float *)&pSVar8[4].field_0x10 = UVar26.z;
						__this_00 = this.cars;
						if (__this_00 == null) break;
					}
				}
				goto LAB_0295cb24;
			}
		}
		else {
			func_0x0261545c(pvVar4);
		}
		FUN_0264fc44();
		LAB_0295cb98:
		if (this.cars == null) goto LAB_0295cb24;
		index = index + -1;
		pMVar11 = 0x0;
		pSVar7 =  System_Collections_Generic_List<__Canon>.get_Item(this.cars,index, 0x0);
		if (((pSVar7 == null) || (pSVar7.route == null)) || (pSVar9 = pSVar7.route.path, pSVar9 == null)) goto LAB_0295cb24;
		fVar19 = SunsetCourt_StreetTraffic_Path.Limit(pSVar9,pSVar7.s + pSVar7.v * 0.6,method_03);
		if ((pSVar7.route == null) || (pSVar13 = pSVar7.route.def, pSVar13 == null)) goto LAB_0295cb24;
		fVar23 = pSVar13.speed * pSVar7.factor;
		if (fVar23 <= fVar19) {
			fVar19 = fVar23;
		}
		fVar23 = SunsetCourt_StreetTraffic.Follow(this,pSVar7,pMVar11);
		if (fVar23 <= fVar19) {
			fVar19 = fVar23;
		}
		fVar23 = SunsetCourt_StreetTraffic.Yield(this,pSVar7,pMVar11);
		if (fVar23 <= fVar19) {
			fVar19 = fVar23;
		}
		fVar20 = pSVar7.v;
		pSVar7.lastV = fVar20;
		fVar24 = fVar19 - fVar20;
		fVar23 = fVar18 * -5.5;
		if ((fVar18 * -5.5 <= fVar24) && (fVar23 = fVar24, fVar18 * 1.8 < fVar24)) {
			fVar23 = fVar18 * 1.8;
		}
		fVar21 = 0.0;
		if (0.0 <= fVar20 + fVar23) {
			fVar21 = fVar20 + fVar23;
		}
		pSVar7.v = fVar21;
		if (-0.4 <= fVar24) {
			if (0.3 <= fVar21) {
				bVar5 = false;
			}
			else {
				bVar5 = fVar19 < 0.3;
			}
		}
		else {
			bVar5 = true;
		}
		pSVar15 = pSVar7.route;
		pSVar7.braking = bVar5;
		fVar19 = pSVar7.s + fVar18 * fVar21;
		pSVar7.s = fVar19;
		if ((pSVar15 == null) || (pSVar13 = pSVar15.def, pSVar13 == null)) goto LAB_0295cb24;
		pSVar10 = extraout_x0;
		if (pSVar13.loop == false) {
			pSVar9 = pSVar15.path;
			if (pSVar13.hidden != false) {
				if (pSVar9 != null) {
					fVar23 = pSVar9.length + -0.05;
					if (fVar23 <= fVar19) {
						fVar21 = 0.0;
						pSVar7.s = fVar23;
						pSVar7.v = 0.0;
						fVar19 = fVar23;
					}
					if (pSVar15.path != null) {
						if ((pSVar15.path.length + -1.5 <= fVar19) && (fVar21 < 0.2)) {
							bVar5 = SunsetCourt_StreetTraffic.OutOfView(this,pSVar7.pos,method_04);
							pSVar10 = (ulong)bVar5;
							if (bVar5) goto LAB_0295cdc8;
						}
						goto LAB_0295cda0;
					}
				}
				goto LAB_0295cb24;
			}
			if (pSVar9 == null) goto LAB_0295cb24;
			if (fVar19 < pSVar9.length) goto LAB_0295cda0;
		LAB_0295cdc8:
			SunsetCourt_StreetTraffic.Remove(this,pSVar7,pMVar11);
		}
		else {
			if (pSVar15.path == null) goto LAB_0295cb24;
			fVar23 = pSVar15.path.length;
			method_05 = method_04;
			if (fVar23 <= fVar19) {
				uVar1 = pSVar7.laps;
				pSVar7.laps = uVar1 + 1;
				pSVar7.s = fVar19 - fVar23;
				if ((uVar1 < 0x7fffffff) && (fVar19 = UnityEngine_Random.get_value(), fVar19 < 0.6)) {
					pSVar7.swap = true;
				}
				fVar19 = UnityEngine_Random.Range(0.86,1.06);
				pSVar7.factor = fVar19;
				pSVar10 = extraout_x0_00;
				method_05 = extraout_x1_02;
			}
			if (pSVar7.swap != false) {
				bVar5 = SunsetCourt_StreetTraffic.OutOfView(this,pSVar7.pos,method_05);
				pSVar10 = (ulong)bVar5;
				if (bVar5) {
					SunsetCourt_StreetTraffic.Swap(this,pSVar7,pMVar11);
					pSVar10 = extraout_x0_01;
				}
			}
		LAB_0295cda0:
			SunsetCourt_StreetTraffic.Place(pSVar10,pSVar7,fVar18,pMVar11);
		}
		if (index < 1) {
			return;
		}
		goto LAB_0295cb98;
	}

	private void Heads()
	{
		uint uVar1;
		UnityEngine_Object_c *pUVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *x;
		System___Canon_o *pSVar5;
		SunsetCourt_NetPlayer_o *__this_01;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Vector3__o *pSVar6;
		UnityEngine_Vector3_array *pUVar7;
		SunsetCourt_VRPlayerRig_o *x_00;
		Il2CppClass *__this_02;
		int index;
		UnityEngine_Vector3_o UVar8;

		pUVar2 = UnityEngine_Object_TypeInfo;
		pSVar6 = this.heads;
		if (pSVar6 == null) goto LAB_0295d148;
		pSVar6._size = 0;
		pSVar6._version = pSVar6._version + 1;
		x_00 = this.rig;
		if (*(int *)&pUVar2.field_0xdc == 0) {
			func_0x02615088(pUVar2,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar4) {
			if (this.rig == null) goto LAB_0295d148;
			bVar4 = UnityEngine_Object.op_Inequality(this.rig.head,null);
			if (bVar4) {
				if ((this.rig == null) || (__this_00 = this.rig.head, __this_00 == null)) goto LAB_0295d148;
				pSVar6 = this.heads;
				UVar8 = UnityEngine_Transform.get_position(__this_00);
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (pSVar6 == null) goto LAB_0295d148;
				pUVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pUVar7 == null) goto LAB_0295d148;
				uVar1 = pSVar6._size;
				if (uVar1 < (uint)pUVar7.Length) {
					pSVar6._size = uVar1 + 1;
					if ((uint)pUVar7.Length <= uVar1) {
		LAB_0295d14c:
						ThrowIndexOutOfRangeException();
					}
					pUVar7[(int)uVar1].x = UVar8.x;
					pUVar7[(int)uVar1].y = UVar8.y;
					pUVar7[(int)uVar1].z = UVar8.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar6,UVar8,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
				}
			}
		}
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_02 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_02 != null) {
			if (0 < *(int *)&__this_02.namespaze) {
				index = 0;
				do {
					x =  System_Collections_Generic_List<__Canon>.get_Item(__this_02,index, 0x0);
					bVar4 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar4) {
						pSVar5 = System_Collections_Generic_List<__Canon>.get_Item(__this_02,index, 0x0);
						if (pSVar5 == null) goto LAB_0295d148;
						if (*(char *)((long)&pSVar5[0xc3].klass + 6) == '\0') {
							pSVar6 = this.heads;
							__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(__this_02,index, 0x0);
							if (__this_01 == null) goto LAB_0295d148;
							UVar8 = SunsetCourt_NetPlayer.get_HeadPosition(__this_01);
							pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
							if (pSVar6 == null) goto LAB_0295d148;
							pUVar7 = pSVar6._items;
							pSVar6._version = pSVar6._version + 1;
							if (pUVar7 == null) goto LAB_0295d148;
							uVar1 = pSVar6._size;
							if (uVar1 < (uint)pUVar7.Length) {
								pSVar6._size = uVar1 + 1;
								if ((uint)pUVar7.Length <= uVar1) goto LAB_0295d14c;
								pUVar7[(int)uVar1].x = UVar8.x;
								pUVar7[(int)uVar1].y = UVar8.y;
								pUVar7[(int)uVar1].z = UVar8.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(pSVar6,UVar8,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
							}
						}
					}
					index = index + 1;
				} while (index < *(int *)&__this_02.namespaze);
			}
			return;
		}
		LAB_0295d148:
		ThrowNullReferenceException();
	}

	private float Follow(StreetTraffic.Car c)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_00;
		SunsetCourt_StreetTraffic_Car_o *pSVar4;
		SunsetCourt_StreetTraffic_Route_o *pSVar5;
		float fVar6;
		int index;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;

		if ((c != null) && (__this_00 = this.cars, __this_00 != null)) {
			fVar13 = (c.fwd).z;
			fVar14 = (c.fwd).x;
			index = 0;
			fVar12 = 0.0;
			fVar6 = 3.4028235e+38;
			do {
				if (__this_00._size <= index) {
					fVar13 = 3.4028235e+38;
					if (fVar6 != 3.4028235e+38) {
						fVar12 = fVar12 + (fVar6 - (c.v * 1.4 + 2.5)) * 0.7;
						fVar13 = 0.0;
						if (0.0 <= fVar12) {
							fVar13 = fVar12;
						}
					}
					return fVar13;
				}
				pSVar4 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
				if (pSVar4 != c) {
					if (pSVar4 == null) break;
					pSVar5 = pSVar4.route;
					if (pSVar5 == c.route) {
						if ((pSVar5 == null) || (pSVar5.def == null)) break;
						fVar7 = pSVar4.s - c.s;
						if ((fVar7 < 0.0) && (pSVar5.def.loop != false)) {
							if (pSVar5.path == null) break;
							fVar7 = fVar7 + pSVar5.path.length;
						}
						if ((0.0 < fVar7) && (fVar7 <= 45.0)) goto LAB_0295d680;
					}
					else {
						fVar10 = (pSVar4.pos).x - (c.pos).x;
						fVar9 = (c.fwd).x;
						fVar11 = (pSVar4.pos).z - (c.pos).z;
						fVar8 = (c.fwd).z;
						fVar7 = fVar10 * fVar9 + fVar11 * fVar8;
						bVar1 = false;
						bVar2 = false;
						bVar3 = false;
						if (0.0 < fVar7) {
							bVar1 = false;
							bVar2 = false;
							bVar3 = true;
							if (!NAN(fVar7)) {
								bVar1 = fVar7 < 30.0;
								bVar2 = fVar7 == 30.0;
								bVar3 = false;
							}
						}
						if (((bVar2 || bVar1 != bVar3) && (ABS(fVar13 * fVar10 - fVar14 * fVar11) <= c.halfW + pSVar4.halfW + 0.4)) && (-0.5 <= fVar8 * (pSVar4.fwd).z + fVar9 * (pSVar4.fwd).x + (c.fwd).y * (pSVar4.fwd).y)) {
		LAB_0295d680:
							fVar7 = fVar7 + (c.len + pSVar4.len) * -0.5;
							if (fVar7 < fVar6) {
								fVar12 = pSVar4.v;
								fVar6 = fVar7;
							}
						}
					}
				}
				__this_00 = this.cars;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private float Yield(StreetTraffic.Car c)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *__this_00;
		float fVar4;
		int index;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		if ((c != null) && (__this_00 = this.heads, __this_00 != null)) {
			fVar8 = (c.fwd).z;
			fVar9 = (c.fwd).x;
			index = 0;
			fVar4 = 3.4028235e+38;
			do {
				if (__this_00._size <= index) {
					return fVar4;
				}
				UVar10 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,index,null);
				fVar5 = UVar10.y - (c.pos).y;
				bVar1 = false;
				bVar2 = false;
				bVar3 = false;
				if (-1.0 <= fVar5) {
					bVar1 = false;
					bVar2 = false;
					bVar3 = true;
					if (!NAN(fVar5)) {
						bVar1 = fVar5 < 3.5;
						bVar2 = fVar5 == 3.5;
						bVar3 = false;
					}
				}
				if (bVar2 || bVar1 != bVar3) {
					fVar6 = UVar10.x - (c.pos).x;
					fVar7 = UVar10.z - (c.pos).z;
					fVar5 = fVar6 * (c.fwd).x + fVar7 * (c.fwd).z;
					bVar1 = false;
					bVar2 = false;
					bVar3 = false;
					if (0.0 < fVar5) {
						bVar1 = false;
						bVar2 = false;
						bVar3 = true;
						if (!NAN(fVar5)) {
							bVar1 = fVar5 < 22.0;
							bVar2 = fVar5 == 22.0;
							bVar3 = false;
						}
					}
					if ((bVar2 || bVar1 != bVar3) && (ABS(fVar8 * fVar6 - fVar9 * fVar7) <= c.halfW + 0.9)) {
						fVar6 = (fVar5 + c.len * -0.5 + -1.6) * 0.75;
						fVar5 = 0.0;
						if (0.0 <= fVar6) {
							fVar5 = fVar6;
						}
						if (fVar5 <= fVar4) {
							fVar4 = fVar5;
						}
					}
				}
				__this_00 = this.heads;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private bool OutOfView(Vector3 p)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		x = this.cam;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if ((this.cam != null) && (pUVar2 = UnityEngine_Component.get_transform(this.cam), pUVar2 != null)) {
				UVar7 = UnityEngine_Transform.get_position(pUVar2);
				fVar5 = p.x - UVar7.x;
				fVar4 = p.y - UVar7.y;
				fVar3 = p.z - UVar7.z;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar6 = SQRT(fVar3 * fVar3 + fVar5 * fVar5 + fVar4 * fVar4);
				if (140.0 < fVar6) {
					return true;
				}
				if ((this.cam != null) && (pUVar2 = UnityEngine_Component.get_transform(this.cam), pUVar2 != null)) {
					UVar7 = UnityEngine_Transform.get_forward(pUVar2);
					return (fVar3 / fVar6) * UVar7.z + (fVar5 / fVar6) * UVar7.x + (fVar4 / fVar6) * UVar7.y < 0.15;
				}
			}
			ThrowNullReferenceException();
		}
		return true;
	}

	private void Swap(StreetTraffic.Car c)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		SunsetCourt_StreetTraffic_Path_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		SunsetCourt_StreetTraffic_o *__this_00;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		UnityEngine_Transform_array *pUVar7;
		SunsetCourt_TrafficCarSet_Car_o *pSVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar13;
		float fVar15;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		float fVar12;
		float fVar14;
		float fVar16;

		if (c != null) {
			c.swap = false;
			c.laps = 0;
			__this_00 = SunsetCourt_StreetTraffic.Pick(this,false,method);
			if (__this_00 == c.look) {
				return;
			}
			SunsetCourt_StreetTraffic.Undress(__this_00,c,method);
			if ((c.look != null) && (pSVar8 = c.look.src, pSVar8 != null)) {
				if (pSVar8.bus != false) {
					this.buses = this.buses + -1;
				}
				c.look = __this_00;
				func_0x02614f88(&c.look,__this_00);
				SunsetCourt_StreetTraffic.Dress(this,c,method);
				if (((c != null) && (c.route != null)) && (pSVar4 = c.route.path, pSVar4 != null)) {
					position = SunsetCourt_StreetTraffic_Path.At(pSVar4,c.s,c);
					if ((c.route != null) && (pSVar4 = c.route.path, pSVar4 != null)) {
						UVar19 = SunsetCourt_StreetTraffic_Path.Dir(pSVar4,c.s,method_00);
						if (c.go != null) {
							pUVar5 = UnityEngine_GameObject.get_transform(c.go);
							pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							UStack_80.x = (float)pIVar6[1].offset;
							UStack_80.y = *(float *)&pIVar6[1].field_0xc;
							UStack_80.z = *(float *)&pIVar6[2].interfaceType;
							UStack_70.x = UVar19.x;
							UStack_70.y = UVar19.y;
							UStack_70.z = UVar19.z;
							UVar20 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_70,&UStack_80);
							if (pUVar5 != null) {
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar20);
								UStack_70.x = c.pitch;
								UStack_70.z = c.roll;
								(c.pos).x = position.x;
								(c.pos).y = position.y;
								pUVar5 = c.body;
								(c.pos).z = position.z;
								(c.fwd).x = UVar19.x;
								UStack_70.x = UStack_70.x * 0.017453292;
								UStack_70.z = UStack_70.z * 0.017453292;
								(c.fwd).y = UVar19.y;
								(c.fwd).z = UVar19.z;
								UStack_70.y = 0.0;
								UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
								if (pUVar5 != null) {
									UnityEngine_Transform.set_localRotation(pUVar5,UVar20);
									UStack_70.x = c.spin * 0.017453292;
									UStack_70.y = 0.0;
									UStack_70.z = 0.0;
									UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
									UStack_70.z = 0.0;
									UStack_70.x = 0.0;
									UStack_70.y = 3.1415927;
									UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
									fVar16 = UVar21.w;
									fVar14 = UVar21.z;
									fVar12 = UVar21.y;
									fVar10 = UVar21.x;
									UStack_70.x = c.spin * -0.017453292;
									UStack_70.y = 0.0;
									UStack_70.z = 0.0;
									UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
									fVar17 = UVar21.w;
									fVar15 = UVar21.z;
									fVar13 = UVar21.y;
									fVar11 = UVar21.x;
									uVar9 = 0;
									while (pUVar7 = c.wheels, pUVar7 != null) {
										if (pUVar7[uVar9] == null) break;
										fVar18 = UVar20.w;
										fVar1 = UVar20.z;
										fVar2 = UVar20.y;
										fVar3 = UVar20.x;
										if ((uVar9 & 1) != 0) {
											fVar18 = ((fVar16 * fVar17 - fVar10 * fVar11) - fVar12 * fVar13) - fVar14 * fVar15;
											fVar1 = (fVar10 * fVar13 + fVar16 * fVar15 + fVar14 * fVar17) - fVar12 * fVar11;
											fVar2 = (fVar14 * fVar11 + fVar16 * fVar13 + fVar12 * fVar17) - fVar10 * fVar15;
											fVar3 = (fVar12 * fVar15 + fVar16 * fVar11 + fVar10 * fVar17) - fVar14 * fVar13;
										}
										UVar21.y = fVar2;
										UVar21.x = fVar3;
										UVar21.w = fVar18;
										UVar21.z = fVar1;
										UnityEngine_Transform.set_localRotation(pUVar7[uVar9],UVar21);
										uVar9 = uVar9 + 1;
										if (uVar9 == 4) {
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
		}
		ThrowNullReferenceException();
	}

	private void Place(StreetTraffic.Car c, float dt)
	{
		SunsetCourt_StreetTraffic_Path_o *pSVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		SunsetCourt_TrafficCarSet_Car_o *pSVar4;
		UnityEngine_Transform_array *pUVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		double dVar14;
		float fVar15;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		float fVar16;

		if (((c != null) && (c.route != null)) && (pSVar1 = c.route.path, pSVar1 != null)) {
			position = SunsetCourt_StreetTraffic_Path.At(pSVar1,c.s,c);
			if ((c.route != null) && (pSVar1 = c.route.path, pSVar1 != null)) {
				UVar23 = SunsetCourt_StreetTraffic_Path.Dir(pSVar1,c.s,method_00);
				fVar16 = UVar23.z;
				fVar13 = UVar23.y;
				fVar12 = UVar23.x;
				if (c.go != null) {
					pUVar2 = UnityEngine_GameObject.get_transform(c.go);
					pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					UStack_80.x = (float)pIVar3[1].offset;
					UStack_80.y = *(float *)&pIVar3[1].field_0xc;
					UStack_80.z = *(float *)&pIVar3[2].interfaceType;
					UStack_70.x = fVar12;
					UStack_70.y = fVar13;
					UStack_70.z = fVar16;
					UVar21 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_70,&UStack_80);
					if (dt <= 0.0) {
						if (pUVar2 == null) goto LAB_0295c5dc;
					}
					else {
						if (pUVar2 == null) goto LAB_0295c5dc;
						fVar7 = c.v;
						fVar20 = c.lastV;
						UVar23 = UnityEngine_Transform.get_forward(pUVar2);
						fVar17 = UVar23.z;
						fVar19 = UVar23.y;
						fVar11 = UVar23.x;
						pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar18 = (float)pIVar3[1].offset;
						fVar8 = *(float *)&pIVar3[1].field_0xc;
						fVar9 = *(float *)&pIVar3[2].interfaceType;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar15 = SQRT((fVar16 * fVar16 + fVar12 * fVar12 + fVar13 * fVar13) * (fVar17 * fVar17 + fVar11 * fVar11 + fVar19 * fVar19));
						fVar10 = 0.0;
						if (1e-15 <= fVar15) {
							fVar15 = (fVar16 * fVar17 + fVar12 * fVar11 + fVar13 * fVar19) / fVar15;
							fVar10 = -1.0;
							if ((-1.0 <= fVar15) && (fVar10 = fVar15, 1.0 < fVar15)) {
								fVar10 = 1.0;
							}
							dVar14 = (double)FUN_05c33ae0((double)fVar10);
							fVar10 = (float)dVar14 * 57.29578;
						}
						fVar15 = -fVar10;
						if (0.0 <= (fVar13 * fVar11 - fVar12 * fVar19) * fVar9 + fVar18 * (fVar16 * fVar19 - fVar13 * fVar17) + (fVar12 * fVar17 - fVar16 * fVar11) * fVar8) {
							fVar15 = fVar10;
						}
						fVar11 = (float)func_0x05c33a20(dt * -6.0);
						fVar11 = 1.0 - fVar11;
						fVar8 = ((fVar7 - fVar20) / dt) * -0.32;
						fVar7 = -1.1;
						if ((-1.1 <= fVar8) && (fVar7 = fVar8, 1.4 < fVar8)) {
							fVar7 = 1.4;
						}
						fVar8 = 0.0;
						if ((0.0 <= fVar11) && (fVar8 = fVar11, 1.0 < fVar11)) {
							fVar8 = 1.0;
						}
						fVar9 = (fVar15 / dt) * c.v * 0.0035;
						c.pitch = c.pitch + (fVar7 - c.pitch) * fVar8;
						fVar7 = -1.8;
						if ((-1.8 <= fVar9) && (fVar7 = fVar9, 1.8 < fVar9)) {
							fVar7 = 1.8;
						}
						fVar8 = 0.0;
						if ((0.0 <= fVar11) && (fVar8 = fVar11, 1.0 < fVar11)) {
							fVar8 = 1.0;
						}
						c.roll = c.roll + (fVar7 - c.roll) * fVar8;
						if ((c.look == null) || (pSVar4 = c.look.src, pSVar4 == null)) goto LAB_0295c5dc;
						fVar11 = pSVar4.wheelRadius;
						fVar7 = 0.2;
						if (0.2 <= fVar11) {
							fVar7 = fVar11;
						}
						fVar11 = c.spin + ((c.v * dt) / fVar7) * 57.29578;
						fVar11 = fVar11 - (float)(int)(fVar11 / 360.0) * 360.0;
						fVar7 = 0.0;
						if ((0.0 <= fVar11) && (fVar7 = fVar11, 360.0 < fVar11)) {
							fVar7 = 360.0;
						}
						c.spin = fVar7;
					}
					UnityEngine_Transform.SetPositionAndRotation(pUVar2,position,UVar21);
					UStack_70.x = c.pitch;
					UStack_70.z = c.roll;
					(c.pos).x = position.x;
					(c.pos).y = position.y;
					pUVar2 = c.body;
					(c.pos).z = position.z;
					(c.fwd).x = fVar12;
					UStack_70.x = UStack_70.x * 0.017453292;
					UStack_70.z = UStack_70.z * 0.017453292;
					(c.fwd).y = fVar13;
					(c.fwd).z = fVar16;
					UStack_70.y = 0.0;
					UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
					if (pUVar2 != null) {
						UnityEngine_Transform.set_localRotation(pUVar2,UVar21);
						UStack_70.x = c.spin * 0.017453292;
						UStack_70.y = 0.0;
						UStack_70.z = 0.0;
						UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
						UStack_70.z = 0.0;
						UStack_70.x = 0.0;
						UStack_70.y = 3.1415927;
						UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
						fVar9 = UVar22.w;
						fVar11 = UVar22.z;
						fVar16 = UVar22.y;
						fVar12 = UVar22.x;
						UStack_70.x = c.spin * -0.017453292;
						UStack_70.y = 0.0;
						UStack_70.z = 0.0;
						UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
						fVar19 = UVar22.w;
						fVar8 = UVar22.z;
						fVar7 = UVar22.y;
						fVar13 = UVar22.x;
						uVar6 = 0;
						while (pUVar5 = c.wheels, pUVar5 != null) {
							if (pUVar5[uVar6] == null) break;
							fVar10 = UVar21.w;
							fVar17 = UVar21.z;
							fVar18 = UVar21.y;
							fVar20 = UVar21.x;
							if ((uVar6 & 1) != 0) {
								fVar10 = ((fVar9 * fVar19 - fVar12 * fVar13) - fVar16 * fVar7) - fVar11 * fVar8;
								fVar17 = (fVar12 * fVar7 + fVar9 * fVar8 + fVar11 * fVar19) - fVar16 * fVar13;
								fVar18 = (fVar11 * fVar13 + fVar9 * fVar7 + fVar16 * fVar19) - fVar12 * fVar8;
								fVar20 = (fVar16 * fVar8 + fVar9 * fVar13 + fVar12 * fVar19) - fVar11 * fVar7;
							}
							UVar22.y = fVar18;
							UVar22.x = fVar20;
							UVar22.w = fVar10;
							UVar22.z = fVar17;
							UnityEngine_Transform.set_localRotation(pUVar5[uVar6],UVar22);
							uVar6 = uVar6 + 1;
							if (uVar6 == 4) {
								return;
							}
						}
					}
				}
			}
		}
		LAB_0295c5dc:
		ThrowNullReferenceException();
	}

	private void BuildBatches()
	{
		int iVar1;
		System_String_o *name;
		UnityEngine_Mesh_o *pUVar2;
		UnityEngine_Texture_o *tex;
		UnityEngine_Material_o *pUVar3;
		MethodInfo *method_00;
		UnityEngine_Texture2D_o *pUVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		UnityEngine_Texture2D_o **ppUVar5;
		UnityEngine_Material_o **ppUVar6;
		long lVar7;
		UnityEngine_Color_o col;

		pUVar2 = SunsetCourt_StreetTraffic.Batch("TrafficGlow",0x6c,&this.gv,&this.gc,&this.gu,in_x5);
		this.glowMesh = pUVar2;
		func_0x02614f88();
		method_01 = &this.su;
		pUVar2 = SunsetCourt_StreetTraffic.Batch("TrafficShade",0x12,&this.sv,&this.sc, (UnityEngine_Vector2_array **)method_01,in_x5);
		this.shadeMesh = pUVar2;
		func_0x02614f88();
		tex = SunsetCourt_FxKit.get_Glow();
		col.b = 1.0;
		col.a = 1.0;
		col.r = 1.0;
		col.g = 1.0;
		pUVar3 = SunsetCourt_FxKit.Mat(tex,col,false,false);
		this.glowMat = pUVar3;
		method_00 = func_0x02614f88();
		pUVar4 = SunsetCourt_StreetTraffic.ShadeTex(method_00);
		ppUVar5 = &this.shadeTex;
		*ppUVar5 = pUVar4;
		func_0x02614f88(ppUVar5,pUVar4);
		pUVar3 = SunsetCourt_FxKit.Mat(*ppUVar5, (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40),true,false);
		ppUVar6 = &this.shadeMat;
		*ppUVar6 = pUVar3;
		func_0x02614f88(ppUVar6,pUVar3);
		UnityEngine_Material.set_renderQueue(*ppUVar6,0xbb3);
		SunsetCourt_StreetTraffic.Holder(this,"Glow",this.glowMesh,this.glowMat,method_01);
		name = "Shade";
		pUVar2 = this.shadeMesh;
		pUVar3 = this.shadeMat;
		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_02 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_02,pUVar2);
					__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,pUVar3);
						SunsetCourt_FxKit.Plain(__this_03);
						iVar1 = this.layer;
						if (iVar1 < 0) {
							return;
						}
						if (__this_00 != null) {
							lVar7 = __this_00.m_CachedPtr;
							if (lVar7 == 0) {
								FUN_05931ee8(__this_00,0);
							}
							if (pcRam00000000063b9c00 == (code *)0x0) {
								pcRam00000000063b9c00 = (code *)func_0x02614fa0(&UNK_01170771 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
							}
							(*pcRam00000000063b9c00)(lVar7,iVar1);
							return;
						}
						ThrowNullReferenceException(0,iVar1,0);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Mesh Batch(string name, int quads, out Vector3[] v, out Color32[] c, out Vector2[] u)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Color32_array *pUVar6;
		UnityEngine_Vector2_array *pUVar7;
		System_Int32_array *value;
		UnityEngine_Object_o *this;
		uint uVar8;
		long lVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		uint uVar11;
		UnityEngine_Vector2_o UVar12;
		Il2CppClass *pIStack_78;
		float fStack_70;
		UnityEngine_Vector3_o UStack_6c;

		iVar1 = quads << 2;
		pUVar5 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar1);
		*v = pUVar5;
		func_0x02614f88(v,pUVar5);
		pUVar6 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,iVar1);
		*c = pUVar6;
		func_0x02614f88(c,pUVar6);
		pUVar7 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,iVar1);
		*u = pUVar7;
		func_0x02614f88(u,pUVar7);
		value = func_0x02614ff8(int___TypeInfo,quads * 6);
		if (0 < quads) {
			UVar12 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
			lVar9 = 0;
			uVar11 = 3;
			do {
				pUVar7 = *u;
				if (pUVar7 == null) goto LAB_0295dc58;
				uVar2 = uVar11 - 3;
				if ((uint)pUVar7.Length <= uVar2) {
		LAB_0295dc54:
					ThrowIndexOutOfRangeException();
				}
				pUVar7[(int)uVar2].x = 0.0;
				pUVar7[(int)uVar2].y = 0.0;
				pUVar7 = *u;
				if (pUVar7 == null) goto LAB_0295dc58;
				uVar3 = uVar11 - 2;
				if ((uint)pUVar7.Length <= uVar3) goto LAB_0295dc54;
				pUVar7[(int)uVar3].x = 1.0;
				pUVar7[(int)uVar3].y = 0.0;
				pUVar7 = *u;
				if (pUVar7 == null) goto LAB_0295dc58;
				uVar4 = uVar11 - 1;
				if ((uint)pUVar7.Length <= uVar4) goto LAB_0295dc54;
				pUVar7[(int)uVar4] = UVar12;
				pUVar7 = *u;
				if (pUVar7 == null) goto LAB_0295dc58;
				if ((uint)pUVar7.Length <= uVar11) goto LAB_0295dc54;
				pUVar7[(int)uVar11].x = 0.0;
				pUVar7[(int)uVar11].y = 1.0;
				if (value == null) goto LAB_0295dc58;
				uVar8 = (uint)lVar9;
				if ((uint)value.Length <= uVar8) goto LAB_0295dc54;
				value[(int)uVar8] = uVar2;
				if ((uint)value.Length <= uVar8 + 1) goto LAB_0295dc54;
				value[(int)(uVar8 + 1)] = uVar4;
				if ((uint)value.Length <= uVar8 + 2) goto LAB_0295dc54;
				value[(int)(uVar8 + 2)] = uVar3;
				if ((uint)value.Length <= uVar8 + 3) goto LAB_0295dc54;
				value[(int)(uVar8 + 3)] = uVar2;
				if ((uint)value.Length <= uVar8 + 4) goto LAB_0295dc54;
				value[(int)(uVar8 + 4)] = uVar11;
				if ((uint)value.Length <= uVar8 + 5) goto LAB_0295dc54;
				lVar9 = lVar9 + 6;
				uVar11 = uVar11 + 4;
				value[(int)(uVar8 + 5)] = uVar4;
			} while ((ulong)(uint)quads * 6 - lVar9 != 0);
		}
		this = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,name);
			UnityEngine_Mesh.MarkDynamic(this);
			UnityEngine_Mesh.set_vertices(this,*v);
			UnityEngine_Mesh.set_uv(this,*u);
			UnityEngine_Mesh.set_colors32(this,*c);
			UnityEngine_Mesh.set_triangles(this,value);
			pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			UStack_6c.x = (float)*(undefined8 *)&pIVar10.field_0xc * 2000.0 * 0.5;
			UStack_6c.y = (float)((ulong)*(undefined8 *)&pIVar10.field_0xc >> 0x20) * 2000.0 * 0.5;
			pIStack_78 = pIVar10.interfaceType;
			UStack_6c.z = *(float *)((long)&pIVar10[1].interfaceType + 4) * 2000.0 * 0.5;
			fStack_70 = (float)pIVar10.offset;
			UnityEngine_Mesh.set_bounds(this,&pIStack_78);
			return this;
		}
		LAB_0295dc58:
		ThrowNullReferenceException();
	}

	private void Holder(string name, Mesh m, Material mat)
	{
		int iVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		long lVar2;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_02 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_02,m);
					__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,mat);
						SunsetCourt_FxKit.Plain(__this_03);
						iVar1 = this.layer;
						if (iVar1 < 0) {
							return;
						}
						if (__this_00 != null) {
							lVar2 = __this_00.m_CachedPtr;
							if (lVar2 == 0) {
								FUN_05931ee8(__this_00,0);
							}
							if (pcRam00000000063b9c00 == (code *)0x0) {
								pcRam00000000063b9c00 = (code *)func_0x02614fa0(&UNK_01170771 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
							}
							(*pcRam00000000063b9c00)(lVar2,iVar1);
							return;
						}
						ThrowNullReferenceException(0,iVar1,0);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Texture2D ShadeTex()
	{
		int iVar1;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		long lVar2;
		long lVar3;
		UnityEngine_Color32_o *pUVar4;
		long lVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x20,0x40,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x800);
			lVar2 = 0;
			lVar3 = 0;
			pUVar4 = colors.m_Items;
			do {
				lVar5 = 0;
				fVar6 = ((float)(int)lVar3 + 0.5) * 0.015625;
				fVar7 = ABS(fVar6 + fVar6 + -1.0);
				fVar6 = 1.0;
				if (fVar7 <= 1.0) {
					fVar6 = fVar7;
				}
				fVar6 = fVar6 * fVar6 * 3.0 - fVar6 * fVar6 * (fVar6 + fVar6);
				do {
					fVar7 = ((float)(int)lVar5 + 0.5) * 0.03125;
					fVar8 = ABS(fVar7 + fVar7 + -1.0);
					fVar7 = 1.0;
					if (fVar8 <= 1.0) {
						fVar7 = fVar8;
					}
					fVar7 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
					iVar1 = func_0x02793148(0x3f800000,0x3f800000,0x3f800000, (fVar6 * 0.78 + (1.0 - fVar6)) * (fVar7 * 0.55 + (1.0 - fVar7)) * 0.72,0);
					if (colors == null) goto LAB_0295de88;
					(&pUVar4.rgba)[lVar5] = iVar1;
					lVar5 = lVar5 + 1;
				} while (lVar5 != 0x20);
				lVar3 = lVar3 + 1;
				lVar2 = lVar2 + 0x20;
				pUVar4 = pUVar4 + 0x10;
				if (lVar3 == 0x40) {
					UnityEngine_Texture2D.SetPixels32(this,colors);
					UnityEngine_Texture2D.Apply(this,true,true);
					return this;
				}
			} while( true );
		}
		LAB_0295de88:
		ThrowNullReferenceException();
	}

	private static float NightAmount()
	{
		SunsetCourt_TimeOfDay_c *method_00;
		MethodInfo *in_x3;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fStack_24;
		undefined8 uStack_18;

		uStack_18 = 0;
		fStack_24 = 0.0;
		method_00 = SunsetCourt_TimeOfDay_TypeInfo;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar1 = SunsetCourt_TimeOfDay.get_Hour(method_00);
		SunsetCourt_TimeOfDay.At(fVar1,(int *)((long)&uStack_18 + 4),(int *)&uStack_18,&fStack_24,in_x3);
		fVar1 = 0.0;
		fVar2 = 0.0;
		if (uStack_18._4_4_ < 4) {
			fVar2 = *(float *)(&UNK_0110bc50 /* constant table: float[] {1, 0.45, 0, 0.75} or int[] {1065353216, 1055286886, 0, 1061158912} */ + (ulong)uStack_18._4_4_ * 4);
		}
		if ((uint)uStack_18 < 4) {
			fVar1 = *(float *)(&UNK_0110bc50 /* constant table: float[] {1, 0.45, 0, 0.75} or int[] {1065353216, 1055286886, 0, 1061158912} */ + (uStack_18 & 0xffffffff) * 4);
		}
		fVar3 = fStack_24;
		if (1.0 < fStack_24) {
			fVar3 = 1.0;
		}
		fVar4 = 0.0;
		if (0.0 <= fStack_24) {
			fVar4 = fVar3;
		}
		return fVar2 + (fVar1 - fVar2) * fVar4;
	}

	private static float Dark(int mode)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((uint)mode < 4) {
			fVar1 = *(float *)(&UNK_0110bc50 /* constant table: float[] {1, 0.45, 0, 0.75} or int[] {1065353216, 1055286886, 0, 1061158912} */ + (ulong)(uint)mode * 4);
		}
		return fVar1;
	}

	private void LateUpdate()
	{
		UnityEngine_Vector3_o c;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		bool bVar1;
		int iVar2;
		undefined4 uVar3;
		MethodInfo *extraout_x0;
		UnityEngine_Transform_o *pUVar4;
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_00;
		System___Canon_o *pSVar5;
		ulong uVar6;
		UnityEngine_Mesh_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar8;
		UnityEngine_Color32_o col_03;
		MethodInfo *in_x3;
		UnityEngine_Color32_o *pUVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		ulong uVar11;
		uint q;
		UnityEngine_Object_o *x;
		UnityEngine_Color32_array *pUVar12;
		long lVar13;
		undefined8 unaff_x29;
		undefined8 unaff_x30;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		undefined8 uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		void *pvVar26;
		float fVar28;
		undefined8 uVar27;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o p_02;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o eye_00;
		UnityEngine_Vector3_o eye_01;
		UnityEngine_Vector3_o eye_02;
		UnityEngine_Vector3_o b_00;
		float fStack_e4;
		float fStack_a8;
		float fStack_a4;
		undefined4 uVar35;
		uint uVar36;
		float fVar29;

		x = this.glowMesh;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pMVar8 = 0x0;
		if ((this.night < 0.0) || (fVar14 = UnityEngine_Time.get_unscaledTime(), pMVar8 = extraout_x0, this.nightAt < fVar14)) {
			fVar14 = SunsetCourt_StreetTraffic.NightAmount(pMVar8);
			this.night = fVar14;
			fVar14 = UnityEngine_Time.get_unscaledTime();
			this.nightAt = fVar14 + 5.0;
		}
		col_03.rgba = 0;
		col_03.r = 0;
		col_03.g = 0;
		col_03.b = 0;
		col_03.a = 0;
		bVar1 = UnityEngine_Object.op_Inequality(this.cam,null);
		if (bVar1) {
			if ((this.cam == null) || (pUVar4 = UnityEngine_Component.get_transform(this.cam), pUVar4 == null)) goto LAB_0295eb80;
			UVar34 = UnityEngine_Transform.get_position(pUVar4);
			fStack_a8 = UVar34.z;
			fStack_e4 = UVar34.y;
			fStack_a4 = UVar34.x;
		}
		else {
			pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fStack_a4 = *(float *)&pIVar10.interfaceType;
			fStack_e4 = *(float *)((long)&pIVar10.interfaceType + 4);
			fStack_a8 = (float)pIVar10.offset;
		}
		__this_00 = this.cars;
		if (__this_00 != null) {
			iVar2 = 0;
			q = 0;
			do {
				if (__this_00._size <= (int)q) {
					if (iVar2 < 0x6c) {
						do {
							SunsetCourt_StreetTraffic.Hide(this.gv,iVar2,col_03);
							iVar2 = iVar2 + 1;
						} while (iVar2 != 0x6c);
					}
					uVar36 = (uint)((ulong)unaff_x30 >> 0x20);
					uVar35 = (undefined4)((ulong)unaff_x29 >> 0x20);
					if (q < 0x12) {
						do {
							SunsetCourt_StreetTraffic.Hide(this.sv,q,col_03);
							uVar36 = (uint)((ulong)unaff_x30 >> 0x20);
							uVar35 = (undefined4)((ulong)unaff_x29 >> 0x20);
							q = q + 1;
						} while (q != 0x12);
					}
					if (this.glowMesh != null) {
						UnityEngine_Mesh.set_vertices(this.glowMesh,this.gv);
						if (this.glowMesh != null) {
							UnityEngine_Mesh.set_colors32(this.glowMesh,this.gc);
							if (this.shadeMesh != null) {
								UnityEngine_Mesh.set_vertices(this.shadeMesh,this.sv);
								pUVar7 = this.shadeMesh;
								if (pUVar7 != null) {
									pUVar12 = this.sc;
									pMVar8 = Method_UnityEngine_Mesh_SetArrayForChannel<Color32>__;
									if (*(long *)(Method_UnityEngine_Mesh_SetArrayForChannel<Color32>__ + 0x38) == 0) {
										func_0x02650e78(Method_UnityEngine_Mesh_SetArrayForChannel<Color32>__,3,2,4);
									}
									uVar3 = FUN_059c21f8(pUVar12,0);
									if (pUVar12 == null) {
										iVar2 = 0;
										pUVar9 = 0x0;
									}
									else {
										uVar11 = pUVar12.Length;
										uVar6 = (uVar11 & 0xffffffff) << 2;
										if ((-(uVar11 >> 0x1f & 1) & 0xfffffffc00000000 | uVar6) != (long)(int)uVar6) {
											uVar27 = *(undefined8 *)(*(long *)(pMVar8 + 0x38) + 8);
											uVar18 = func_0x02615488();
											FUN_02615078(uVar18,uVar27);
										}
										pUVar9 = pUVar12.m_Items;
										iVar2 = (int)uVar11;
									}
									FUN_058e98c4(pUVar7,3,2,4,pUVar9,iVar2 << 2,uVar3,0,CONCAT44(uVar35,uVar3), (ulong)uVar36 << 0x20,0);
									return;
								}
							}
						}
					}
					break;
				}
				pMVar8 = 0x0;
				pSVar5 = System_Collections_Generic_List<__Canon>.get_Item(__this_00,q, 0x0);
				if (((pSVar5 == null) || (*(long *)&pSVar5.field_0x10 == 0)) || (lVar13 = *(long *)(*(long *)&pSVar5.field_0x10 + 0x10), lVar13 == 0)) break;
				fVar21 = *(float *)&pSVar5[4].field_0x10;
				pvVar26 = pSVar5[4].monitor;
				uVar18 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
				fVar24 = SUB84(pvVar26,0);
				fVar30 = *(float *)((long)&pSVar5[4].klass + 4);
				fVar14 = *(float *)(lVar13 + 100) * 0.5 + 0.18;
				pUVar4 = pSVar5[1].monitor;
				fVar16 = *(float *)(lVar13 + 0x6c) * 0.5 + 0.22;
				fVar31 = (float)*(undefined8 *)&pSVar5[3].field_0x14;
				fVar17 = fVar31 + (float)uVar18 * 0.025;
				fVar32 = (float)((ulong)*(undefined8 *)&pSVar5[3].field_0x14 >> 0x20);
				fVar19 = fVar32 + (float)((ulong)uVar18 >> 0x20) * 0.025;
				fVar15 = fVar14 * -fVar24;
				fVar20 = fVar30 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.025;
				fVar29 = (float)((ulong)pvVar26 >> 0x20);
				fVar25 = fVar24 * fVar16;
				fVar28 = fVar29 * fVar16;
				fVar16 = fVar21 * fVar16;
				fVar22 = fVar17 - fVar21 * fVar14;
				fVar23 = fVar19 - fVar14 * 0.0;
				fVar17 = fVar21 * fVar14 + fVar17;
				fVar19 = fVar14 * 0.0 + fVar19;
				fVar14 = fVar20 - fVar15;
				fVar15 = fVar15 + fVar20;
				a.x = fVar22 - fVar25;
				b.x = fVar17 - fVar25;
				a.z = fVar14 - fVar16;
				b.z = fVar15 - fVar16;
				d.y = fVar28 + fVar23;
				d.x = fVar25 + fVar22;
				UVar34.y = fVar28 + fVar19;
				UVar34.x = fVar25 + fVar17;
				UVar34.z = fVar16 + fVar15;
				d.z = fVar16 + fVar14;
				a.y = fVar23 - fVar28;
				b.y = fVar19 - fVar28;
				SunsetCourt_StreetTraffic.Quad(this.sv,q,a,b,UVar34,d,pMVar8);
				col_03.rgba = -1;
				col_03.r = 0;
				col_03.g = 0;
				col_03.b = 0;
				col_03.a = 0;
				SunsetCourt_StreetTraffic.Fill(this.sc,q,(UnityEngine_Color32_o)0xffffffff,in_x3);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar16 = fStack_a8 - fVar30;
				fVar17 = fStack_a4 - fVar31;
				fVar15 = SQRT(fVar17 * fVar17 + fVar16 * fVar16);
				fVar14 = fVar21;
				if (0.01 < fVar15) {
					pvVar26 = (void *)CONCAT44(0.0 / fVar15,fVar17 / fVar15);
					fVar14 = fVar16 / fVar15;
				}
				fVar16 = (fVar21 * fVar14 + fVar29 * (float)((ulong)pvVar26 >> 0x20) + fVar24 * SUB84(pvVar26,0)) * 1.3;
				fVar17 = fVar16 + 0.15;
				fVar14 = 0.0;
				if ((0.0 <= fVar17) && (fVar14 = fVar17, 1.0 < fVar17)) {
					fVar14 = 1.0;
				}
				fVar16 = 0.15 - fVar16;
				fVar17 = 0.0;
				if ((0.0 <= fVar16) && (fVar17 = fVar16, 1.0 < fVar16)) {
					fVar17 = 1.0;
				}
				fVar19 = fVar15 * 0.006 + 0.32;
				fVar16 = this.night;
				fVar15 = 1.4;
				if (fVar19 <= 1.4) {
					fVar15 = fVar19;
				}
				if (0.0 <= fVar16) {
					fVar20 = 1.0;
					fVar19 = 1.0;
					if (fVar16 <= 1.0) {
						fVar19 = fVar16 * 0.82 + 0.18;
					}
					fVar14 = fVar14 * fVar19;
					if (pSVar5[4].field_0x15 == '\0') {
						if (1.0 < fVar16) {
							fVar16 = 1.0;
						}
						goto LAB_0295e818;
					}
				}
				else {
					fVar14 = fVar14 * 0.18;
					fVar20 = 1.0;
					if (pSVar5[4].field_0x15 == '\0') {
						fVar16 = 0.0;
		LAB_0295e818:
						fVar20 = fVar16 * 0.35000002 + 0.25;
					}
				}
				if (pUVar4 == null) break;
				UVar34 = UnityEngine_Transform.TransformPoint(pUVar4,*(lVar13 + 0x34));
				fVar19 = fVar24 * 0.08;
				fVar16 = fVar29 * 0.08;
				fVar22 = fVar21 * 0.08;
				p.x = fVar19 + UVar34.x;
				p.y = fVar16 + UVar34.y;
				p.z = fVar22 + UVar34.z;
				col.b = 0.78;
				col.r = 1.0;
				col.g = 0.93;
				col.a = fVar14;
				eye.y = fStack_e4;
				eye.x = fStack_a4;
				eye.z = fStack_a8;
				iVar2 = SunsetCourt_StreetTraffic.Lamp(this,iVar2,p,eye,fVar15 * 1.1,col,col_03);
				UVar34 = UnityEngine_Transform.TransformPoint(pUVar4,*(lVar13 + 0x40));
				p_00.x = fVar19 + UVar34.x;
				p_00.y = fVar16 + UVar34.y;
				p_00.z = fVar22 + UVar34.z;
				col_00.b = 0.78;
				col_00.r = 1.0;
				col_00.g = 0.93;
				col_00.a = fVar14;
				eye_00.y = fStack_e4;
				eye_00.x = fStack_a4;
				eye_00.z = fStack_a8;
				iVar2 = SunsetCourt_StreetTraffic.Lamp(this,iVar2,p_00,eye_00,fVar15 * 1.1,col_00,col_03);
				UVar34 = UnityEngine_Transform.TransformPoint(pUVar4,*(lVar13 + 0x4c));
				p_01.x = UVar34.x - fVar19;
				fVar14 = 0.75;
				if (pSVar5[4].field_0x15 != '\0') {
					fVar14 = 0.95;
				}
				p_01.y = UVar34.y - fVar16;
				p_01.z = UVar34.z - fVar22;
				col_01.b = 0.06;
				col_01.r = 1.0;
				col_01.g = 0.12;
				col_01.a = fVar17 * fVar20;
				eye_01.y = fStack_e4;
				eye_01.x = fStack_a4;
				eye_01.z = fStack_a8;
				iVar2 = SunsetCourt_StreetTraffic.Lamp(this,iVar2,p_01,eye_01,fVar15 * fVar14,col_01,col_03);
				UVar34 = UnityEngine_Transform.TransformPoint(pUVar4,*(lVar13 + 0x58));
				p_02.z = UVar34.z - fVar22;
				p_02.y = UVar34.y - fVar16;
				p_02.x = UVar34.x - fVar19;
				fVar14 = 0.75;
				if (pSVar5[4].field_0x15 != '\0') {
					fVar14 = 0.95;
				}
				col_02.b = 0.06;
				col_02.r = 1.0;
				col_02.g = 0.12;
				col_02.a = fVar17 * fVar20;
				eye_02.y = fStack_e4;
				eye_02.x = fStack_a4;
				eye_02.z = fStack_a8;
				iVar2 = SunsetCourt_StreetTraffic.Lamp(this,iVar2,p_02,eye_02,fVar15 * fVar14,col_02,col_03);
				if (0.3 < this.night) {
					uVar18 = NEON_fmov(0x40f00000,4);
					fVar14 = *(float *)(lVar13 + 0x6c) * 0.5 + 0.4;
					fVar25 = fVar24 * (float)uVar18;
					fVar28 = fVar29 * (float)((ulong)uVar18 >> 0x20);
					fVar16 = *(float *)(lVar13 + 100) * 0.95;
					uVar27 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					uVar18 = NEON_fmov(0x3fa00000,4);
					fVar23 = fVar16 * -fVar24;
					fVar33 = fVar23 * 1.25;
					fVar19 = fVar21 * fVar16 * (float)uVar18;
					fVar20 = fVar16 * 0.0 * (float)((ulong)uVar18 >> 0x20);
					fVar22 = fVar30 + fVar21 * fVar14 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.03;
					fVar15 = fVar31 + fVar24 * fVar14 + (float)uVar27 * 0.03;
					fVar14 = fVar32 + fVar29 * fVar14 + (float)((ulong)uVar27 >> 0x20) * 0.03;
					fVar17 = fVar21 * fVar16 * 0.55;
					fVar16 = fVar16 * 0.0 * 0.55;
					fVar23 = fVar23 * 0.55;
					a_00.x = fVar15 - fVar17;
					b_00.x = fVar15 + fVar17;
					a_00.z = fVar22 - fVar23;
					fVar17 = ((this.night + -0.3) / 0.7) * 0.22;
					b_00.z = fVar22 + fVar23;
					c.y = fVar28 + fVar14 + fVar20;
					c.x = fVar25 + fVar15 + fVar19;
					d_00.y = fVar28 + (fVar14 - fVar20);
					d_00.x = fVar25 + (fVar15 - fVar19);
					c.z = fVar21 * 7.5 + fVar22 + fVar33;
					d_00.z = fVar21 * 7.5 + (fVar22 - fVar33);
					a_00.y = fVar14 - fVar16;
					b_00.y = fVar14 + fVar16;
					SunsetCourt_StreetTraffic.Quad(this.gv,iVar2,a_00,b_00,c,d_00,col_03);
					pUVar12 = this.gc;
					uVar6 = func_0x02793148(fVar17,fVar17 * 0.9,fVar17 * 0.7,0x3f800000,0);
					col_03 = (UnityEngine_Color32_o)(uVar6 & 0xffffffff);
					SunsetCourt_StreetTraffic.Fill(pUVar12,iVar2,col_03,in_x3);
					iVar2 = iVar2 + 1;
				}
				__this_00 = this.cars;
				q = q + 1;
			} while (__this_00 != null);
		}
		LAB_0295eb80:
		ThrowNullReferenceException();
	}

	private int Lamp(int q, Vector3 p, Vector3 eye, float s, Color col)
	{
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o d;
		ulong uVar1;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		UnityEngine_Color32_array *c_00;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o b;

		if ((q < 0x6c) && (0.01 <= col.a)) {
			fVar11 = eye.x - p.x;
			fVar12 = eye.y - p.y;
			fVar14 = eye.z - p.z;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar3 = SQRT(fVar14 * fVar14 + fVar11 * fVar11 + fVar12 * fVar12);
			if (fVar3 <= 0.01) {
				pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar11 = *(float *)((long)&pIVar2[5].interfaceType + 4);
				fVar12 = (float)pIVar2[5].offset;
				fVar14 = *(float *)&pIVar2[5].field_0xc;
			}
			else {
				fVar11 = fVar11 / fVar3;
				pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar12 = fVar12 / fVar3;
				fVar14 = fVar14 / fVar3;
			}
			fVar3 = fVar14 * *(float *)&pIVar2[1].field_0xc - fVar12 * *(float *)&pIVar2[2].interfaceType;
			fVar13 = fVar11 * *(float *)&pIVar2[2].interfaceType - fVar14 * (float)pIVar2[1].offset;
			fVar15 = fVar12 * (float)pIVar2[1].offset - fVar11 * *(float *)&pIVar2[1].field_0xc;
			if (fVar15 * fVar15 + fVar3 * fVar3 + fVar13 * fVar13 < 0.0001) {
				fVar3 = *(float *)&pIVar2[3].field_0xc;
				fVar13 = *(float *)&pIVar2[4].interfaceType;
				fVar15 = *(float *)((long)&pIVar2[4].interfaceType + 4);
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar7 = 0.0;
			fVar9 = 0.0;
			fVar6 = p.z + fVar14 * 0.15;
			fVar10 = SQRT(fVar3 * fVar3 + fVar13 * fVar13 + fVar15 * fVar15);
			fVar4 = p.x + fVar11 * 0.15;
			fVar5 = p.y + fVar12 * 0.15;
			fVar8 = 0.0;
			if (1e-05 < fVar10) {
				fVar7 = fVar3 / fVar10;
				fVar8 = fVar13 / fVar10;
				fVar9 = fVar15 / fVar10;
			}
			fVar16 = s * 0.5;
			fVar13 = fVar4 - fVar16 * fVar7;
			fVar15 = fVar5 - fVar16 * fVar8;
			fVar5 = fVar5 + fVar16 * fVar8;
			fVar3 = (fVar12 * fVar9 - fVar14 * fVar8) * s * 0.5;
			fVar10 = fVar6 - fVar16 * fVar9;
			fVar6 = fVar6 + fVar16 * fVar9;
			fVar14 = (fVar14 * fVar7 - fVar11 * fVar9) * s * 0.5;
			fVar11 = (fVar11 * fVar8 - fVar12 * fVar7) * s * 0.5;
			fVar4 = fVar4 + fVar16 * fVar7;
			a.x = fVar13 - fVar3;
			a.y = fVar15 - fVar14;
			b.y = fVar5 - fVar14;
			a.z = fVar10 - fVar11;
			b.x = fVar4 - fVar3;
			b.z = fVar6 - fVar11;
			c.y = fVar5 + fVar14;
			c.x = fVar4 + fVar3;
			c.z = fVar6 + fVar11;
			d.y = fVar15 + fVar14;
			d.x = fVar13 + fVar3;
			d.z = fVar10 + fVar11;
			SunsetCourt_StreetTraffic.Quad(this.gv,q,a,b,c,d,method);
			c_00 = this.gc;
			uVar1 = func_0x02793148(col.r * col.a,col.g * col.a,col.b * col.a,0x3f800000,0);
			SunsetCourt_StreetTraffic.Fill(c_00,q,(UnityEngine_Color32_o)(uVar1 & 0xffffffff),in_x3);
			q = q + 1;
		}
		return q;
	}

	private static void Quad(Vector3[] v, int q, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		uint uVar1;
		uint uVar2;

		uVar1 = q << 2;
		if (uVar1 < (uint)v.Length) {
			v[(int)uVar1].x = a.x;
			v[(int)uVar1].y = a.y;
			v[(int)uVar1].z = a.z;
			uVar2 = uVar1 | 1;
			if (uVar2 < (uint)v.Length) {
				v[(int)uVar2].x = b.x;
				v[(int)uVar2].y = b.y;
				v[(int)uVar2].z = b.z;
				uVar2 = uVar1 | 2;
				if (uVar2 < (uint)v.Length) {
					uVar1 = uVar1 | 3;
					v[(int)uVar2].x = c.x;
					v[(int)uVar2].y = c.y;
					v[(int)uVar2].z = c.z;
					if (uVar1 < (uint)v.Length) {
						v[(int)uVar1].x = d.x;
						v[(int)uVar1].y = d.y;
						v[(int)uVar1].z = d.z;
						return;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static void Fill(Color32[] c, int q, Color32 col)
	{
		int iVar1;
		ulong uVar2;

		iVar1 = col.rgba;
		uVar2 = (ulong)(q << 2);
		if ((uint)(uVar2 | 3) < (uint)c.Length) {
			(&c[0].rgba)[uVar2 | 3] = iVar1;
			if ((uint)(uVar2 | 2) < (uint)c.Length) {
				(&c[0].rgba)[uVar2 | 2] = iVar1;
				if (((uint)(uVar2 | 1) < (uint)c.Length) && ((&c[0].rgba)[uVar2 | 1] = iVar1, (uint)(q << 2) < (uint)c.Length)) {
					(&c[0].rgba)[uVar2] = iVar1;
					return;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static void Hide(Vector3[] v, int q)
	{
		uint uVar1;
		uint uVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		uVar1 = q << 2;
		uVar2 = uVar1 | 3;
		if (uVar2 < (uint)v.Length) {
			pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar4 = *(float *)&pIVar3.interfaceType;
			fVar5 = *(float *)((long)&pIVar3.interfaceType + 4);
			fVar6 = (float)pIVar3.offset;
			v[(int)uVar2].z = fVar6;
			v[(int)uVar2].x = fVar4;
			v[(int)uVar2].y = fVar5;
			uVar2 = uVar1 | 2;
			if (uVar2 < (uint)v.Length) {
				v[(int)uVar2].x = fVar4;
				v[(int)uVar2].y = fVar5;
				v[(int)uVar2].z = fVar6;
				uVar2 = uVar1 | 1;
				if (uVar2 < (uint)v.Length) {
					v[(int)uVar2].x = fVar4;
					v[(int)uVar2].y = fVar5;
					v[(int)uVar2].z = fVar6;
					if (uVar1 < (uint)v.Length) {
						v[(int)uVar1].x = fVar4;
						v[(int)uVar1].y = fVar5;
						v[(int)uVar1].z = fVar6;
						return;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void OnDestroy()
	{
		System_Object_array *x;
		bool bVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x_00;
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
		if (this.made == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.made,null);
		pSStack_40 = CONCAT71(uStack_57,cStack_58);
		bVar2 = false;
		cStack_58 = '\0';
		pvStack_48 = uStack_60;
		auStack_50 = auStack_68;
		uStack_60._0_4_ = 0;
		uStack_60._4_4_ = 0;
		auStack_68 = (undefined1  [8])auStack_50;
		while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_50, 0x0), x = pSStack_40, bVar1) {
			if (!bVar2) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				UnityEngine_Object.Destroy(x);
			}
		}
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68,null);
		if (cStack_58 == '\0') {
			x_00 = this.glowMesh;
			if (!bVar2) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar2) {
				UnityEngine_Object.Destroy(this.glowMesh);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this.shadeMesh,null);
			if (bVar2) {
				UnityEngine_Object.Destroy(this.shadeMesh);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this.glowMat,null);
			if (bVar2) {
				UnityEngine_Object.Destroy(this.glowMat);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this.shadeMat,null);
			if (bVar2) {
				UnityEngine_Object.Destroy(this.shadeMat);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this.shadeTex,null);
			if (bVar2) {
				UnityEngine_Object.Destroy(this.shadeTex);
			}
			return;
		}
		FUN_0264fc44();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Mesh__c *pSVar1;
		System_Collections_Generic_List_StreetTraffic_Route__o *__this_00;
		System_Collections_Generic_List_StreetTraffic_Look__o *__this_01;
		System_Collections_Generic_List_StreetTraffic_Car__o *__this_02;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_Mesh__o *__this_04;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<StreetTraffic_Route>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,  Method_System_Collections_Generic_List<StreetTraffic_Route>__ctor__);
		this.routes = __this_00;
		func_0x02614f88(&this.routes,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<StreetTraffic_Look>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_01,  Method_System_Collections_Generic_List<StreetTraffic_Look>__ctor__);
		this.looks = __this_01;
		func_0x02614f88(&this.looks,__this_01);
		__this_02 =  func_0x02615454(System_Collections_Generic_List<StreetTraffic_Car>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_02, Method_System_Collections_Generic_List<StreetTraffic_Car>__ctor__);
		this.cars = __this_02;
		func_0x02614f88(&this.cars,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_03,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.heads = __this_03;
		func_0x02614f88(&this.heads,__this_03);
		pSVar1 = System_Collections_Generic_List<Mesh>_TypeInfo;
		this.layer = -1;
		(this.streetLight).b = 0.42;
		(this.streetLight).a = 1.0;
		(this.streetLight).r = 0.52;
		(this.streetLight).g = 0.48;
		__this_04 = func_0x02615454(pSVar1);
		System_Collections_Generic_List<__Canon>.ctor(__this_04, Method_System_Collections_Generic_List<Mesh>__ctor__);
		this.made = __this_04;
		func_0x02614f88(&this.made,__this_04);
		this.night = -1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

