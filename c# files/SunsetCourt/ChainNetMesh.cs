// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
internal sealed class ChainNetMesh // TypeDefIndex: 1986
{
	// Fields
	internal const int FullSections = 10;
	internal const int FullSides = 4;
	internal const int MidSections = 6;
	internal const int MidSides = 3;
	private readonly int Sections; // 0x10
	private readonly int Sides; // 0x14
	private readonly float[] arcCos; // 0x18
	private readonly float[] arcSin; // 0x20
	private readonly float[] ringCos; // 0x28
	private readonly float[] ringSin; // 0x30
	private const float Wire = 0.0021;
	private const float Width = 0.0062;
	private const float Joint = 0.0085;
	private readonly HoopNet net; // 0x38
	private readonly int[] start; // 0x40
	private readonly int[] end; // 0x48
	private readonly int knots; // 0x50
	private readonly Vector3[] points; // 0x58
	private readonly Vector3[] vertices; // 0x60
	private readonly Vector3[] normals; // 0x68
	private readonly Material steel; // 0x70
	internal readonly Mesh Mesh; // 0x78

	// Methods

	internal void .ctor(HoopNet net, int[] start, int[] end, MeshRenderer view, int sections = 10, int sides = 4)
	{
		uint uVar1;
		ulong uVar2;
		int iVar3;
		int iVar4;
		System_String_o **ppSVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		Il2CppClass *pIVar9;
		bool bVar10;
		int iVar11;
		System_Single_array *pSVar12;
		UnityEngine_Vector3_array *pUVar13;
		UnityEngine_Color32_array *value;
		System_Int32_array *value_00;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Material_o *pUVar15;
		UnityEngine_Object_o *x;
		uint uVar16;
		Il2CppRuntimeInterfaceOffsetPair *pIVar17;
		int iVar18;
		long lVar19;
		int iVar20;
		int iVar21;
		UnityEngine_Material_o **ppUVar22;
		UnityEngine_Mesh_o **ppUVar23;
		System_Single_array **ppSVar24;
		UnityEngine_Vector3_array **ppUVar25;
		ulong uVar26;
		System_Single_array **ppSVar27;
		long lVar28;
		ulong uVar29;
		float fVar30;
		undefined8 uVar31;
		float fVar32;
		UnityEngine_Bounds_o UStack_a0;

		System_Object.ctor(this);
		this.net = net;
		func_0x02614f88(&this.net,net);
		this.start = start;
		func_0x02614f88(&this.start,start);
		this.end = end;
		func_0x02614f88(&this.end,end);
		pIVar9 = float___TypeInfo;
		this.Sections = sections;
		this.Sides = sides;
		iVar11 = sections;
		if (sections < 0) {
			iVar11 = sections + 1;
		}
		uVar26 = (ulong)(uint)(iVar11 >> 1);
		pSVar12 = func_0x02614ff8(pIVar9,uVar26);
		ppSVar24 = &this.arcCos;
		*ppSVar24 = pSVar12;
		func_0x02614f88(ppSVar24,pSVar12);
		pSVar12 = func_0x02614ff8(float___TypeInfo,uVar26);
		ppSVar27 = &this.arcSin;
		*ppSVar27 = pSVar12;
		func_0x02614f88(ppSVar27,pSVar12);
		if (1 < sections) {
			uVar29 = 0;
			do {
				pSVar12 = *ppSVar24;
				fVar32 = ((float)(int)uVar29 / (float)(int)((iVar11 >> 1) - 1) + -0.5) * 3.1415927;
				fVar30 = (float)func_0x05c33a80(fVar32);
				if (pSVar12 == null) goto LAB_029f04c8;
				if ((uint)pSVar12.Length <= uVar29) goto LAB_029f04c4;
				pSVar12[uVar29] = fVar30;
				pSVar12 = *ppSVar27;
				fVar30 = (float)func_0x05c33a30(fVar32);
				if (pSVar12 == null) goto LAB_029f04c8;
				if ((uint)pSVar12.Length <= uVar29) goto LAB_029f04c4;
				uVar2 = uVar29 + 1;
				pSVar12[uVar29] = fVar30;
				uVar29 = uVar2;
			} while (uVar26 != uVar2);
		}
		pSVar12 = func_0x02614ff8(float___TypeInfo,this.Sides);
		ppSVar24 = &this.ringCos;
		*ppSVar24 = pSVar12;
		func_0x02614f88(ppSVar24,pSVar12);
		pSVar12 = func_0x02614ff8(float___TypeInfo,this.Sides);
		ppSVar27 = &this.ringSin;
		*ppSVar27 = pSVar12;
		func_0x02614f88(ppSVar27,pSVar12);
		uVar26 = (ulong)(uint)this.Sides;
		if (0 < this.Sides) {
			lVar28 = 8;
			do {
				uVar29 = lVar28 - 8;
				pSVar12 = *ppSVar24;
				fVar32 = ((float)(int)uVar29 * 6.2831855) / (float)(int)uVar26;
				fVar30 = (float)func_0x05c33a80(fVar32);
				if (pSVar12 == null) goto LAB_029f04c8;
				if ((uint)pSVar12.Length <= uVar29) {
		LAB_029f04c4:
					ThrowIndexOutOfRangeException();
				}
				pSVar12[lVar28 + -8] = fVar30;
				pSVar12 = *ppSVar27;
				fVar30 = (float)func_0x05c33a30(fVar32);
				if (pSVar12 == null) goto LAB_029f04c8;
				if ((uint)pSVar12.Length <= uVar29) goto LAB_029f04c4;
				pSVar12[lVar28 + -8] = fVar30;
				lVar19 = lVar28 + -7;
				lVar28 = lVar28 + 1;
				uVar26 = (ulong)this.Sides;
			} while (lVar19 < (long)uVar26);
		}
		if (net != null) {
			this.knots = net.loops + net.loops * net.rows;
			iVar11 = SunsetCourt_HoopNet.get_ParticleCount(net);
			pUVar13 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar11);
			this.points = pUVar13;
			func_0x02614f88();
			if (start != null) {
				iVar11 = this.Sections * (this.knots + (int)start.Length) * this.Sides;
				pUVar13 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar11);
				ppUVar25 = &this.vertices;
				*ppUVar25 = pUVar13;
				func_0x02614f88(ppUVar25,pUVar13);
				pUVar13 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar11);
				this.normals = pUVar13;
				func_0x02614f88();
				value = func_0x02614ff8(UnityEngine_Color32___TypeInfo,iVar11);
				value_00 = func_0x02614ff8(int___TypeInfo,iVar11 * 6);
				if (0 < iVar11) {
					iVar20 = this.Sides;
					uVar16 = 0;
					iVar18 = 0;
					do {
						iVar3 = iVar20 + iVar18;
						iVar6 = this.Sections * iVar20;
						iVar21 = 0;
						if (iVar6 != 0) {
							iVar21 = iVar3 / iVar6;
						}
						iVar7 = 0;
						if (iVar6 != 0) {
							iVar7 = iVar18 / iVar6;
						}
						if (iVar3 != iVar21 * iVar6) {
							iVar6 = 0;
						}
						iVar7 = iVar7 - (int)start.Length;
						if (iVar7 < 0) {
							bVar10 = false;
						}
						else if (iVar7 < net.loops) {
							bVar10 = true;
						}
						else {
							bVar10 = this.knots - net.loops <= iVar7;
						}
						if (0 < iVar20) {
							iVar21 = 0;
							iVar7 = -0x1728;
							if (bVar10) {
								iVar7 = -0xdb7001;
							}
							do {
								if (value == null) goto LAB_029f04c8;
								if ((uint)value.Length <= (uint)(iVar21 + iVar18)) goto LAB_029f04c4;
								(&value[0].rgba)[iVar21 + iVar18] = iVar7;
								if (value_00 == null) goto LAB_029f04c8;
								if ((uint)value_00.Length <= uVar16) goto LAB_029f04c4;
								value_00[(int)uVar16] = iVar21 + iVar18;
								if ((uint)value_00.Length <= uVar16 + 1) goto LAB_029f04c4;
								iVar4 = iVar21 + (iVar3 - iVar6);
								value_00[(int)(uVar16 + 1)] = iVar4;
								if ((uint)value_00.Length <= uVar16 + 2) goto LAB_029f04c4;
								iVar21 = iVar21 + 1;
								iVar8 = 0;
								if (iVar20 != 0) {
									iVar8 = iVar21 / iVar20;
								}
								iVar8 = iVar21 - iVar8 * iVar20;
								iVar20 = iVar8 + iVar18;
								value_00[(int)(uVar16 + 2)] = iVar20;
								if ((uint)value_00.Length <= uVar16 + 3) goto LAB_029f04c4;
								value_00[(int)(uVar16 + 3)] = iVar20;
								if ((uint)value_00.Length <= uVar16 + 4) goto LAB_029f04c4;
								value_00[(int)(uVar16 + 4)] = iVar4;
								uVar1 = uVar16 + 5;
								if ((uint)value_00.Length <= uVar1) goto LAB_029f04c4;
								uVar16 = uVar16 + 6;
								value_00[(int)uVar1] = iVar8 + (iVar3 - iVar6);
								iVar20 = this.Sides;
							} while (iVar21 < iVar20);
							iVar3 = iVar20 + iVar18;
						}
						iVar18 = iVar3;
					} while (iVar18 < iVar11);
				}
				pUVar14 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(pUVar14);
				if (pUVar14 != null) {
					ppSVar5 = &"Chain net";
					if (sections != 10) {
						ppSVar5 = &"Chain net (mid)";
					}
					UnityEngine_Object.set_name(pUVar14,*ppSVar5);
					ppUVar23 = &this.Mesh;
					*ppUVar23 = pUVar14;
					func_0x02614f88(ppUVar23,pUVar14);
					if (*ppUVar23 != null) {
						UnityEngine_Mesh.MarkDynamic(*ppUVar23);
						if (*ppUVar23 != null) {
							UnityEngine_Mesh.set_vertices(*ppUVar23,*ppUVar25);
							if (*ppUVar23 != null) {
								UnityEngine_Mesh.set_colors32(*ppUVar23,value);
								if (*ppUVar23 != null) {
									UnityEngine_Mesh.set_triangles(*ppUVar23,value_00);
									if (*ppUVar23 != null) {
										pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
										uVar31 = *(undefined8 *)((long)&pIVar17[2].interfaceType + 4);
										UStack_a0.m_Center.x = (float)uVar31 * 0.25;
										UStack_a0.m_Center.y = (float)((ulong)uVar31 >> 0x20) * 0.25;
										UStack_a0.m_Center.z = *(float *)&pIVar17[2].field_0xc * 0.25;
										UStack_a0.m_Extents.x = *(float *)&pIVar17.field_0xc * 1.3 * 0.5;
										UStack_a0.m_Extents.y = SUB84(pIVar17[1].interfaceType,0) * 1.3 * 0.5;
										UStack_a0.m_Extents.z = (float)((ulong)pIVar17[1].interfaceType >> 0x20) * 1.3 * 0.5;
										UnityEngine_Mesh.set_bounds(*ppUVar23,&UStack_a0);
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar10 = UnityEngine_Object.op_Implicit(view);
										if (!bVar10) {
											return;
										}
										pUVar14 =  UnityEngine_Resources.Load<__Canon>("Shaders/ChainSteel",  Method_UnityEngine_Resources_Load<Shader>__);
										if (view != null) {
											pUVar15 = UnityEngine_Renderer.get_sharedMaterial(view);
											bVar10 = UnityEngine_Object.op_Implicit(pUVar15);
											if (bVar10) {
												pUVar15 = UnityEngine_Renderer.get_sharedMaterial(view);
												if (pUVar15 == null) goto LAB_029f04c8;
												x =  UnityEngine_Material.get_shader(pUVar15);
												bVar10 = UnityEngine_Object.op_Equality(x,pUVar14);
												if (bVar10) {
													return;
												}
											}
											pUVar15 =  func_0x02615454(UnityEngine_Material_TypeInfo);
											UnityEngine_Material.ctor(pUVar15,pUVar14);
											if (pUVar15 != null) {
												UnityEngine_Object.set_name(pUVar15,"Polished net steel");
												ppUVar22 = &this.steel;
												*ppUVar22 = pUVar15;
												func_0x02614f88(ppUVar22,pUVar15);
												UnityEngine_Renderer.set_sharedMaterial(view,*ppUVar22);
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
		LAB_029f04c8:
		ThrowNullReferenceException();
	}

	internal void Dispose()
	{
		bool bVar1;
		UnityEngine_Material_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		UnityEngine_Object_o *obj;

		obj = this.Mesh;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		UnityEngine_Object.Destroy(obj);
		bVar1 = UnityEngine_Object.op_Implicit(this.steel);
		if (bVar1) {
			pUVar2 = this.steel;
			uVar3 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar3 = extraout_x1_01;
			}
			lVar4 = 0;
			if (pUVar2 != null) {
				lVar4 = pUVar2.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar4);
			return;
		}
		return;
	}

	internal void Draw(Matrix4x4 worldToLocal)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o wide;
		MethodInfo *pMVar5;
		bool bVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		UnityEngine_Mesh_o *pUVar9;
		undefined8 uVar10;
		UnityEngine_Vector3_o *pUVar11;
		int iVar12;
		UnityEngine_Vector3_array *pUVar13;
		System_Int32_array *pSVar14;
		Il2CppRuntimeInterfaceOffsetPair *pIVar15;
		ulong uVar16;
		System_Int32_array *pSVar17;
		ulong uVar18;
		UnityEngine_Vector3_array *pUVar19;
		undefined8 uVar20;
		uint uVar21;
		long lVar22;
		ulonglong uVar23;
		undefined8 unaff_x29;
		undefined8 unaff_x30;
		undefined4 uVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		float fVar31;
		undefined4 uVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		undefined4 uVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		UnityEngine_Vector3_o axis;
		uint uVar52;

		if ((this.net != null) && (pUVar13 = this.net.pos, pUVar13 != null)) {
			if (0 < (int)pUVar13.Length) {
				uVar16 = 0;
				uVar18 = pUVar13.Length & 0xffffffff;
				lVar22 = 0;
				do {
					if (uVar18 <= uVar16) goto LAB_029f0c28;
					pUVar19 = this.points;
					if (pUVar19 == null) goto LAB_029f0a70;
					if ((uint)pUVar19.Length <= uVar16) goto LAB_029f0c28;
					uVar24 = worldToLocal.m00;
					uVar26 = worldToLocal.m10;
					uVar27 = worldToLocal.m01;
					uVar30 = worldToLocal.m11;
					fVar31 = *(float *)((long)&pUVar13[0].x + lVar22);
					fVar37 = *(float *)((long)&pUVar13[0].y + lVar22);
					fVar39 = worldToLocal.m20;
					fVar42 = worldToLocal.m21;
					uVar16 = uVar16 + 1;
					fVar44 = worldToLocal.m22;
					uVar40 = worldToLocal.m02;
					uVar41 = worldToLocal.m12;
					fVar43 = *(float *)((long)&pUVar13[0].z + lVar22);
					fVar38 = worldToLocal.m23;
					uVar32 = worldToLocal.m03;
					uVar36 = worldToLocal.m13;
					*(ulong *)((long)&pUVar19[0].x + lVar22) = CONCAT44((float)uVar36 + (float)uVar26 * fVar31 + (float)uVar30 * fVar37 + (float)uVar41 * fVar43, (float)uVar32 + (float)uVar24 * fVar31 + (float)uVar27 * fVar37 + (float)uVar40 * fVar43);
					*(float *)((long)&pUVar19[0].z + lVar22) = fVar38 + fVar31 * fVar39 + fVar37 * fVar42 + fVar43 * fVar44;
					uVar21 = (uint)pUVar13.Length;
					uVar18 = (ulong)uVar21;
					lVar22 = lVar22 + 0xc;
				} while ((long)uVar16 < (long)(int)uVar21);
			}
			pSVar14 = this.start;
			if (pSVar14 != null) {
				uVar21 = 0;
				do {
					uVar52 = (uint)((ulong)unaff_x30 >> 0x20);
					uVar47 = (undefined4)((ulong)unaff_x29 >> 0x20);
					uVar2 = (uint)pSVar14.Length;
					if ((int)uVar2 <= (int)uVar21) {
						if (this.knots < 1) goto LAB_029f0bd4;
						lVar22 = 0;
						uVar16 = 0;
						goto LAB_029f0aa0;
					}
					if (uVar2 <= uVar21) goto LAB_029f0c28;
					pUVar13 = this.points;
					if (pUVar13 == null) break;
					uVar2 = (uint)pUVar13.Length;
					uVar52 = pSVar14[(int)uVar21];
					if (uVar2 <= uVar52) goto LAB_029f0c28;
					pSVar14 = this.end;
					if (pSVar14 == null) break;
					if (((uint)pSVar14.Length <= uVar21) || (uVar3 = pSVar14[(int)uVar21], uVar2 <= uVar3)) goto LAB_029f0c28;
					fVar38 = pUVar13[(int)uVar52].x;
					fVar31 = pUVar13[(int)uVar52].y;
					fVar39 = pUVar13[(int)uVar52].z;
					fVar42 = pUVar13[(int)uVar3].x;
					fVar37 = pUVar13[(int)uVar3].y;
					fVar43 = pUVar13[(int)uVar3].z;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar44 = fVar42 - fVar38;
					fVar28 = fVar37 - fVar31;
					fVar33 = fVar43 - fVar39;
					fVar51 = SQRT(fVar44 * fVar44 + fVar28 * fVar28 + fVar33 * fVar33);
					if (fVar51 <= 0.0001) {
						pIVar15 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar44 = *(float *)((long)&pIVar15[2].interfaceType + 4);
						fVar28 = (float)pIVar15[2].offset;
						fVar33 = *(float *)&pIVar15[2].field_0xc;
					}
					else {
						fVar44 = fVar44 / fVar51;
						fVar28 = fVar28 / fVar51;
						fVar33 = fVar33 / fVar51;
					}
					fVar39 = fVar39 + fVar43;
					fVar38 = fVar38 + fVar42;
					fVar42 = fVar33 * 0.0;
					fVar43 = fVar44 * 0.0;
					fVar48 = fVar39 * fVar28 - fVar42;
					fVar50 = fVar38 * fVar33 - fVar39 * fVar44;
					fVar49 = fVar43 - fVar38 * fVar28;
					if (fVar49 * fVar49 + fVar48 * fVar48 + fVar50 * fVar50 < 1e-07) {
						pIVar15 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						bVar6 = 0.9 <= ABS(fVar28);
						lVar22 = 0x1c;
						if (bVar6) {
							lVar22 = 0x40;
						}
						lVar1 = 0x20;
						if (bVar6) {
							lVar1 = 0x44;
						}
						fVar49 = *(float *)((long)&pIVar15.interfaceType + lVar22);
						lVar22 = 0x18;
						if (bVar6) {
							lVar22 = 0x3c;
						}
						fVar50 = *(float *)((long)&pIVar15.interfaceType + lVar1);
						fVar34 = *(float *)((long)&pIVar15.interfaceType + lVar22);
						fVar48 = fVar28 * fVar50 - fVar33 * fVar49;
						fVar50 = fVar33 * fVar34 - fVar44 * fVar50;
						fVar49 = fVar44 * fVar49 - fVar28 * fVar34;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar35 = 0.0;
					fVar46 = SQRT(fVar48 * fVar48 + fVar50 * fVar50 + fVar49 * fVar49);
					fVar25 = 0.0;
					fVar29 = 0.0;
					fVar34 = fVar42;
					fVar45 = fVar43;
					if (1e-05 < fVar46) {
						fVar29 = fVar50 / fVar46;
						fVar35 = fVar49 / fVar46;
						fVar42 = fVar33 * fVar29;
						fVar43 = fVar44 * fVar29;
						fVar25 = fVar48 / fVar46;
						fVar45 = fVar44 * fVar35;
						fVar34 = fVar33 * fVar25;
					}
					pSVar14 = this.start;
					if (pSVar14 == null) break;
					if ((uint)pSVar14.Length <= uVar21) goto LAB_029f0c28;
					pSVar17 = this.end;
					iVar12 = this.knots;
					fVar42 = fVar42 - fVar28 * fVar35;
					fVar43 = fVar28 * fVar25 - fVar43;
					if (pSVar14[(int)uVar21] < iVar12) {
						fVar48 = 0.0085;
		LAB_029f0950:
						if (pSVar17 == null) break;
						fVar49 = fVar25 * 0.342 + fVar42 * 0.94;
						fVar50 = fVar29 * 0.342 + (fVar45 - fVar34) * 0.94;
						fVar42 = fVar35 * 0.342 + fVar43 * 0.94;
					}
					else {
						if (pSVar17 == null) break;
						if ((uint)pSVar17.Length <= uVar21) goto LAB_029f0c28;
						fVar48 = 0.0;
						if (pSVar17[(int)uVar21] < iVar12) goto LAB_029f0950;
						fVar49 = fVar25 * 0.94 - fVar42 * 0.342;
						fVar50 = fVar29 * 0.94 - (fVar45 - fVar34) * 0.342;
						fVar42 = fVar35 * 0.94 - fVar43 * 0.342;
					}
					if ((uint)pSVar17.Length <= uVar21) goto LAB_029f0c28;
					fVar43 = 0.0085;
					if (iVar12 <= pSVar17[(int)uVar21]) {
						fVar43 = 0.0;
					}
					fVar34 = fVar48 - fVar43;
					fVar51 = ((fVar51 - fVar48) - fVar43) * 0.5 + 0.0021;
					fVar43 = 0.0062;
					if (0.0062 <= fVar51) {
						fVar43 = fVar51;
					}
					center.y = (fVar31 + fVar37 + fVar28 * fVar34) * 0.5;
					center.x = (fVar38 + fVar44 * fVar34) * 0.5;
					center.z = (fVar39 + fVar33 * fVar34) * 0.5;
					UVar4.y = fVar50;
					UVar4.x = fVar49;
					UVar4.z = fVar42;
					axis.y = fVar28;
					axis.x = fVar44;
					axis.z = fVar33;
					SunsetCourt_ChainNetMesh.Oval(this,uVar21,center,axis,UVar4,fVar43 + -0.0062,fVar43 + -0.0062,method);
					pSVar14 = this.start;
					uVar21 = uVar21 + 1;
				} while (pSVar14 != null);
			}
		}
		goto LAB_029f0a70;
		LAB_029f0aa0:
		do {
			pUVar13 = this.points;
			if (pUVar13 == null) goto LAB_029f0a70;
			if ((uint)pUVar13.Length <= uVar16) {
		LAB_029f0c28:
				ThrowIndexOutOfRangeException();
			}
			fVar31 = *(float *)((long)&pUVar13[0].x + lVar22);
			center_00.z = *(float *)((long)&pUVar13[0].z + lVar22);
			if (1e-07 <= fVar31 * fVar31 + center_00.z * center_00.z) {
				fVar39 = -center_00.z;
				fVar38 = 0.0;
				fVar37 = fVar31;
			}
			else {
				pIVar15 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar39 = *(float *)&pIVar15[3].field_0xc;
				fVar38 = *(float *)&pIVar15[4].interfaceType;
				fVar37 = *(float *)((long)&pIVar15[4].interfaceType + 4);
			}
			if (this.start == null) goto LAB_029f0a70;
			uVar47 = *(undefined4 *)((long)&pUVar13[0].y + lVar22);
			uVar23 = this.start.Length;
			UVar4 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar42 = SQRT(fVar39 * fVar39 + fVar38 * fVar38 + fVar37 * fVar37);
			if (fVar42 <= 1e-05) {
				pIVar15 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar39 = *(float *)&pIVar15.interfaceType;
				fVar38 = *(float *)((long)&pIVar15.interfaceType + 4);
				fVar37 = (float)pIVar15.offset;
			}
			else {
				fVar39 = fVar39 / fVar42;
				fVar38 = fVar38 / fVar42;
				fVar37 = fVar37 / fVar42;
			}
			wide.y = fVar38;
			wide.x = fVar39;
			wide.z = fVar37;
			center_00.y = (float)uVar47;
			center_00.x = fVar31;
			SunsetCourt_ChainNetMesh.Oval(this,(int)uVar16 + (int)uVar23,center_00,UVar4,wide,fVar37,0.0,method);
			uVar52 = (uint)((ulong)unaff_x30 >> 0x20);
			uVar47 = (undefined4)((ulong)unaff_x29 >> 0x20);
			uVar16 = uVar16 + 1;
			lVar22 = lVar22 + 0xc;
		} while ((long)uVar16 < (long)this.knots);
		LAB_029f0bd4:
		if (this.Mesh != null) {
			UnityEngine_Mesh.set_vertices(this.Mesh,this.vertices);
			pUVar9 = this.Mesh;
			if (pUVar9 != null) {
				pUVar13 = this.normals;
				pMVar5 = Method_UnityEngine_Mesh_SetArrayForChannel<Vector3>__;
				if (*(long *)(Method_UnityEngine_Mesh_SetArrayForChannel<Vector3>__ + 0x38) == 0) {
					func_0x02650e78(Method_UnityEngine_Mesh_SetArrayForChannel<Vector3>__);
				}
				uVar7 = FUN_059c21f8(pUVar13,0);
				uVar8 = FUN_058e9828(1,0);
				if (pUVar13 == null) {
					iVar12 = 0;
					pUVar11 = 0x0;
				}
				else {
					iVar12 = (int)pUVar13.Length;
					if ((long)iVar12 - 0xaaaaaabU < 0xffffffffeaaaaaab) {
						uVar20 = *(undefined8 *)(*(long *)(pMVar5 + 0x38) + 8);
						uVar10 = func_0x02615488();
						FUN_02615078(uVar10,uVar20);
					}
					pUVar11 = pUVar13.m_Items;
				}
				FUN_058e98c4(pUVar9,1,0,uVar8,pUVar11,iVar12 * 0xc,uVar7,0,CONCAT44(uVar47,uVar7), (ulong)uVar52 << 0x20,0);
				return;
			}
		}
		LAB_029f0a70:
		ThrowNullReferenceException();
	}

	private void Oval(int index, Vector3 center, Vector3 axis, Vector3 wide, float straight, float radius)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_Vector3_o face;
		System_Single_array *pSVar3;
		ulong uVar4;
		System_Single_array *pSVar5;
		int iVar6;
		long lVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float radius_00;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o n;
		int iStack_64;

		fVar14 = axis.z;
		fVar13 = axis.y;
		fVar12 = axis.x;
		radius_00 = fVar12 * wide.z;
		fVar8 = fVar14 * wide.x - radius_00;
		iStack_64 = this.Sections * index * this.Sides;
		pSVar3 = this.arcCos;
		iVar6 = 1;
		while (pSVar3 != null) {
			fVar9 = (float)iVar6;
			lVar7 = 8;
			while( true ) {
				uVar2 = (uint)pSVar3.Length;
				uVar4 = lVar7 - 8;
				if ((long)(int)uVar2 <= (long)uVar4) break;
				if (uVar2 <= uVar4) {
		LAB_029f0de4:
					ThrowIndexOutOfRangeException();
				}
				pSVar5 = this.arcSin;
				if (pSVar5 == null) goto LAB_029f0de0;
				if ((uint)pSVar5.Length <= uVar4) goto LAB_029f0de4;
				fVar10 = pSVar3[lVar7 + -8];
				fVar11 = pSVar5[lVar7 + -8];
				n.x = fVar12 * fVar9 * fVar10 + wide.x * fVar9 * fVar11;
				n.y = fVar13 * fVar9 * fVar10 + wide.y * fVar9 * fVar11;
				n.z = fVar14 * fVar9 * fVar10 + wide.z * fVar9 * fVar11;
				face.y = fVar8;
				face.x = fVar13 * wide.z - fVar14 * wide.y;
				face.z = fVar12 * wide.y - fVar13 * wide.x;
				c.y = center.y + fVar13 * fVar9 * radius;
				c.x = center.x + fVar12 * fVar9 * radius;
				c.z = center.z + fVar14 * fVar9 * radius;
				SunsetCourt_ChainNetMesh.Slice(this,&iStack_64,c,n,face,radius_00,method);
				pSVar3 = this.arcCos;
				lVar7 = lVar7 + 1;
				if (pSVar3 == null) goto LAB_029f0de0;
			}
			bVar1 = iVar6 < 1;
			iVar6 = iVar6 + -2;
			if (bVar1) {
				return;
			}
		}
		LAB_029f0de0:
		ThrowNullReferenceException();
	}

	private void Slice(ref int v, Vector3 c, Vector3 n, Vector3 face, float radius)
	{
		uint uVar1;
		long lVar2;
		System_Single_array *pSVar3;
		UnityEngine_Vector3_array *pUVar4;
		long lVar5;
		System_Single_array *pSVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float in_stack_00000010;

		if (0 < this.Sides) {
			lVar2 = 8;
			do {
				pSVar3 = this.ringCos;
				if (pSVar3 == null) {
		LAB_029f0f08:
					ThrowNullReferenceException();
				}
				if ((ulong)(uint)pSVar3.Length <= lVar2 - 8U) {
		LAB_029f0f0c:
					ThrowIndexOutOfRangeException();
				}
				pSVar6 = this.ringSin;
				if (pSVar6 == null) goto LAB_029f0f08;
				if ((ulong)(uint)pSVar6.Length <= lVar2 - 8U) goto LAB_029f0f0c;
				pUVar4 = this.vertices;
				if (pUVar4 == null) goto LAB_029f0f08;
				uVar1 = *v;
				if ((uint)pUVar4.Length <= uVar1) goto LAB_029f0f0c;
				fVar7 = pSVar3[lVar2 + -8];
				fVar8 = pSVar6[lVar2 + -8];
				fVar9 = n.x * fVar7 + face.x * fVar8;
				fVar10 = n.y * fVar7 + face.y * fVar8;
				fVar7 = n.z * fVar7 + face.z * fVar8;
				pUVar4[(int)uVar1].x = c.x + n.x * in_stack_00000010 + fVar9 * 0.0021;
				pUVar4[(int)uVar1].y = c.y + n.y * in_stack_00000010 + fVar10 * 0.0021;
				pUVar4[(int)uVar1].z = c.z + n.z * in_stack_00000010 + fVar7 * 0.0021;
				uVar1 = *v;
				pUVar4 = this.normals;
				*v = uVar1 + 1;
				if (pUVar4 == null) goto LAB_029f0f08;
				if ((uint)pUVar4.Length <= uVar1) goto LAB_029f0f0c;
				lVar5 = lVar2 + -7;
				lVar2 = lVar2 + 1;
				pUVar4[(int)uVar1].x = fVar9;
				pUVar4[(int)uVar1].y = fVar10;
				pUVar4[(int)uVar1].z = fVar7;
			} while (lVar5 < this.Sides);
		}
		return;
	}
}

