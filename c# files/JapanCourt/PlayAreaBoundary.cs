// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: JapanCourt
public class PlayAreaBoundary : MonoBehaviour // TypeDefIndex: 1852
{
	// Fields
	[Tooltip("Closed polygon in world XZ (last point connects back to the first).")]
	public Vector2[] points; // 0x20
	public float bottom; // 0x28
	public float top; // 0x2C
	public float thickness; // 0x30

	// Methods

	public bool Contains(Vector3 p)
	{
		ulong uVar1;
		UnityEngine_Vector2_array *pUVar2;
		uint uVar3;
		bool bVar4;
		uint uVar5;
		ulong uVar6;
		float *pfVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar9 = p.z;
		pUVar2 = this.points;
		if (pUVar2 == null) {
			ThrowNullReferenceException(p.x,p.y);
		}
		uVar3 = (uint)pUVar2.Length;
		uVar5 = uVar3 - 1;
		if ((int)uVar3 < 1) {
			bVar4 = false;
		}
		else {
			bVar4 = false;
			pfVar7 = &pUVar2[0].y;
			uVar6 = 0;
			do {
				fVar8 = *pfVar7;
				fVar10 = pUVar2[(int)uVar5].y;
				if ((fVar9 < fVar8 == fVar10 <= fVar9) && (p.x < ((pfVar7 + -1)).x + ((fVar9 - fVar8) * (pUVar2[(int)uVar5].x - ((pfVar7 + -1)).x)) / (fVar10 - fVar8))) {
					bVar4 = (bool)(bVar4 ^ 1);
				}
				uVar1 = uVar6 + 1;
				uVar5 = (uint)uVar6;
				pfVar7 = pfVar7 + 2;
				uVar6 = uVar1;
			} while ((pUVar2.Length & 0xffffffff) != uVar1);
		}
		return bVar4;
	}

	public float DistanceToEdge(Vector3 p)
	{
		uint uVar1;
		undefined8 uVar2;
		undefined8 extraout_x1;
		UnityEngine_Vector2_array *pUVar3;
		float fVar4;
		long lVar5;
		uint uVar6;
		ulong uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined1 auVar14 [16];

		auVar14._8_8_ = method;
		auVar14._0_8_ = this;
		fVar9 = p.y;
		pUVar3 = this.points;
		if (pUVar3 != null) {
			fVar8 = 1e-06;
			lVar5 = 0;
			uVar6 = (int)pUVar3.Length - 1;
			fVar4 = 3.4028235e+38;
			uVar7 = 0;
			do {
				uVar2 = auVar14._8_8_;
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar7) {
					return fVar4;
				}
				if ((uVar1 <= uVar6) || (uVar1 <= uVar7)) {
					ThrowIndexOutOfRangeException(fVar8,fVar9,auVar14._0_8_,uVar2);
				}
				fVar11 = pUVar3[(int)uVar6].x;
				fVar12 = pUVar3[(int)uVar6].y;
				fVar13 = *(float *)((long)&pUVar3[0].x + lVar5) - fVar11;
				fVar10 = *(float *)((long)&pUVar3[0].y + lVar5) - fVar12;
				fVar8 = ((p.x - fVar11) * fVar13 + (p.z - fVar12) * fVar10) / (fVar13 * fVar13 + fVar10 * fVar10);
				fVar9 = 0.0;
				if ((0.0 <= fVar8) && (fVar9 = fVar8, 1.0 < fVar8)) {
					fVar9 = 1.0;
				}
				auVar14._8_8_ = uVar2;
				auVar14._0_8_ = System_Math_TypeInfo;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					auVar14 = func_0x02615088();
				}
				pUVar3 = this.points;
				uVar6 = (uint)uVar7;
				lVar5 = lVar5 + 8;
				fVar8 = (fVar11 + fVar13 * fVar9) - p.x;
				fVar9 = (fVar12 + fVar10 * fVar9) - p.z;
				fVar9 = fVar9 * fVar9;
				fVar8 = SQRT(fVar8 * fVar8 + fVar9);
				if (fVar8 <= fVar4) {
					fVar4 = fVar8;
				}
				uVar7 = uVar7 + 1;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	[ContextMenu("Rebuild Walls")]
	public void Rebuild()
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar8;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_BoxCollider_o *__this_01;
		UnityEngine_Vector2_array *pUVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		float fVar11;
		undefined8 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Vector3_o UStack_c0;
		Il2CppClass *pIStack_b0;
		float fStack_a8;
		uint uStack_54;

		pUVar7 = UnityEngine_Component.get_transform(this);
		if (pUVar7 != null) {
			iVar6 = UnityEngine_Transform.get_childCount(pUVar7);
			if (-1 < iVar6 + -1) {
				bVar4 = false;
				bVar3 = false;
				do {
					pUVar7 = UnityEngine_Component.get_transform(this);
					if (pUVar7 == null) goto LAB_02796fe4;
					iVar6 = iVar6 + -1;
					pUVar7 = UnityEngine_Transform.GetChild(pUVar7,iVar6);
					if (pUVar7 == null) goto LAB_02796fe4;
					obj =  UnityEngine_Component.get_gameObject(pUVar7);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar5 = UnityEngine_Application.get_isPlaying();
					if (bVar5) {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.Destroy(obj);
					}
					else {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.DestroyImmediate(obj);
					}
				} while (0 < iVar6);
			}
			pUVar9 = this.points;
			uStack_54 = 0;
			if (pUVar9 != null) {
				fVar13 = this.top - this.bottom;
				do {
					uVar1 = (uint)pUVar9.Length;
					if ((int)uVar1 <= (int)uStack_54) {
						return;
					}
					if (uVar1 <= uStack_54) {
		LAB_02797018:
						ThrowIndexOutOfRangeException();
					}
					iVar6 = 0;
					if (uVar1 != 0) {
						iVar6 = (int)(uStack_54 + 1) / (int)uVar1;
					}
					uVar2 = (uStack_54 + 1) - iVar6 * uVar1;
					if (uVar1 <= uVar2) goto LAB_02797018;
					fVar14 = pUVar9[(int)uStack_54].x;
					fVar15 = pUVar9[(int)uStack_54].y;
					fVar16 = pUVar9[(int)uVar2].x;
					fVar17 = pUVar9[(int)uVar2].y;
					pSVar8 = System_Int32.ToString((int)&uStack_54);
					pSVar8 = System_String.Concat("Wall_",pSVar8);
					__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_00,pSVar8);
					if (__this_00 == null) break;
					pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
					parent = UnityEngine_Component.get_transform(this);
					if (pUVar7 == null) break;
					UnityEngine_Transform.SetParent(pUVar7,parent,false);
					pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar7 == null) break;
					fVar11 = fVar13 * 0.5 + this.bottom;
					uVar12 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					value.x = (float)uVar12 * fVar11 + (fVar14 + fVar16) * 0.5;
					value.z = (fVar15 + fVar17) * 0.5 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * fVar11;
					value.y = (float)((ulong)uVar12 >> 0x20) * fVar11 + 0.0;
					UnityEngine_Transform.set_position(pUVar7,value);
					pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar16 = fVar16 - fVar14;
					fVar17 = fVar17 - fVar15;
					fVar14 = SQRT(fVar16 * fVar16 + fVar17 * fVar17);
					if (fVar14 <= 1e-05) {
						pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						pIStack_b0 = pIVar10.interfaceType;
						fStack_a8 = (float)pIVar10.offset;
					}
					else {
						fStack_a8 = fVar17 / fVar14;
						pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						pIStack_b0 = CONCAT44(0.0 / fVar14,fVar16 / fVar14);
					}
					UStack_c0.x = (float)pIVar10[1].offset;
					UStack_c0.y = *(float *)&pIVar10[1].field_0xc;
					UStack_c0.z = *(float *)&pIVar10[2].interfaceType;
					value_01 = UnityEngine_Quaternion.Internal_LookRotation(&pIStack_b0,&UStack_c0);
					if (pUVar7 == null) break;
					UnityEngine_Transform.set_rotation(pUVar7,value_01);
					__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
					fVar17 = this.thickness;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (__this_01 == null) break;
					value_00.z = fVar14 + this.thickness;
					value_00.y = fVar13;
					value_00.x = fVar17;
					UnityEngine_BoxCollider.set_size(__this_01,value_00);
					pUVar9 = this.points;
					uStack_54 = uStack_54 + 1;
				} while (pUVar9 != null);
			}
		}
		LAB_02796fe4:
		ThrowNullReferenceException();
	}

	private void OnDrawGizmos()
	{
		uint uVar1;
		int iVar2;
		long lVar3;
		UnityEngine_Vector2_array *pUVar4;
		ulong uVar5;
		ulong uVar6;
		ulong uVar7;
		uint uVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o to_00;

		if ((this.points == null) || ((int)this.points.Length < 2))
		{
			return;
		}
		value.b = 1.0;
		value.a = 0.9;
		value.r = 0.2;
		value.g = 0.9;
		UnityEngine_Gizmos.set_color(value);
		pUVar4 = this.points;
		if (pUVar4 != null) {
			uVar7 = 0;
			do {
				uVar8 = (uint)pUVar4.Length;
				if ((long)(int)uVar8 <= (long)uVar7) {
					return;
				}
				if ((pUVar4.Length & 0xffffffff) <= uVar7) {
		LAB_0279719c:
					ThrowIndexOutOfRangeException();
				}
				iVar2 = 0;
				iVar9 = (int)(uVar7 + 1);
				if (uVar8 != 0) {
					iVar2 = iVar9 / (int)uVar8;
				}
				uVar1 = iVar9 - iVar2 * uVar8;
				if (uVar8 <= uVar1) goto LAB_0279719c;
				fVar10 = pUVar4[uVar7].x;
				fVar11 = pUVar4[uVar7].y;
				fVar12 = pUVar4[(int)uVar1].x;
				fVar13 = pUVar4[(int)uVar1].y;
				lVar3 = func_0x02614ff8(float___TypeInfo,2);
				if (lVar3 == 0) break;
				uVar5 = *(ulong *)(lVar3 + 0x18);
				if ((uVar5 & 0xfffffffe) == 0) goto LAB_0279719c;
				uVar6 = uVar5 & 0xffffffff;
				*(undefined4 *)(lVar3 + 0x24) = 0x40000000;
				if (0 < (int)uVar5) {
					uVar5 = 0;
					do {
						if (uVar6 <= uVar5) goto LAB_0279719c;
						from.y = *(undefined4 *)(lVar3 + 0x20 + uVar5 * 4);
						from.x = fVar10;
						from.z = fVar11;
						to.y = (float)from.y;
						to.x = fVar12;
						to.z = fVar13;
						UnityEngine_Gizmos.DrawLine(from,to);
						uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
						uVar5 = uVar5 + 1;
					} while ((long)uVar5 < (long)(int)*(uint *)(lVar3 + 0x18));
				}
				from_00.y = 0.0;
				from_00.x = fVar10;
				from_00.z = fVar11;
				to_00.y = 2.0;
				to_00.x = fVar10;
				to_00.z = fVar11;
				UnityEngine_Gizmos.DrawLine(from_00,to_00);
				pUVar4 = this.points;
				uVar7 = uVar7 + 1;
			} while (pUVar4 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		uint uVar1;
		UnityEngine_Vector2_array *pUVar2;

		pUVar2 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,10);
		if (pUVar2 != null) {
			uVar1 = (uint)pUVar2.Length;
			if (uVar1 != 0) {
				pUVar2[0].x = -46.0;
				pUVar2[0].y = 39.0;
				if (uVar1 != 1) {
					pUVar2[1].x = -24.0;
					pUVar2[1].y = 39.0;
					if (2 < uVar1) {
						pUVar2[2].x = -20.0;
						pUVar2[2].y = 36.0;
						if (uVar1 != 3) {
							pUVar2[3].x = 33.0;
							pUVar2[3].y = 36.0;
							if (4 < uVar1) {
								pUVar2[4].x = 33.0;
								pUVar2[4].y = -32.0;
								if (uVar1 != 5) {
									pUVar2[5].x = 14.0;
									pUVar2[5].y = -32.0;
									if (6 < uVar1) {
										pUVar2[6].x = 14.0;
										pUVar2[6].y = -48.0;
										if (uVar1 != 7) {
											pUVar2[7].x = -14.0;
											pUVar2[7].y = -48.0;
											if (8 < uVar1) {
												pUVar2[8].x = -14.0;
												pUVar2[8].y = -32.0;
												if (uVar1 != 9) {
													pUVar2[9].x = -46.0;
													pUVar2[9].y = -32.0;
													this.points = pUVar2;
													func_0x02614f88();
													this.thickness = 0.5;
													this.bottom = -10.0;
													this.top = 30.0;
													if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

