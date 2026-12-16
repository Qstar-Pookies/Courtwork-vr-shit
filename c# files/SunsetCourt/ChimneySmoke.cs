// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class ChimneySmoke : MonoBehaviour // TypeDefIndex: 1988
{
	// Fields
	public int puffs; // 0x20
	public float life; // 0x24
	public Vector3 wind; // 0x28
	private Transform[] items; // 0x38
	private float[] age; // 0x40
	private Vector3[] drift; // 0x48
	private Material mat; // 0x50
	private static Mesh sphere; // 0x0

	// Methods

	private void Start()
	{
		bool bVar1;
		UnityEngine_Material_o *source;
		UnityEngine_Material_o *__this_00;
		Il2CppClass *pIVar2;
		UnityEngine_Transform_array *pUVar3;
		System_Single_array *pSVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		long lVar7;
		undefined8 uVar8;
		UnityEngine_Material_o **ppUVar9;
		long lVar10;
		UnityEngine_Transform_array **ppUVar11;
		System_Single_array **ppSVar12;
		long lVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Vector4_o value_03;

		source =  UnityEngine_Resources.Load<__Canon>("Clouds/ToonCloud", Method_UnityEngine_Resources_Load<Material>__);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(source,null);
		if (bVar1) {
			if (this == null) {
				ThrowNullReferenceException(0,0,0);
			}
			lVar10 = this.m_CachedPtr;
			if (lVar10 == 0) {
				FUN_05931ee8(this,0);
			}
			if (pcRam00000000063b9b30 == (code *)0x0) {
				pcRam00000000063b9b30 = (code *)func_0x02614fa0(&UNK_01175591 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam00000000063b9b30)(lVar10,0);
			return;
		}
		__this_00 = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(__this_00,source);
		ppUVar9 = &this.mat;
		*ppUVar9 = __this_00;
		func_0x02614f88(ppUVar9,__this_00);
		if (*ppUVar9 != null) {
			value.b = 0.86;
			value.a = 1.0;
			value.r = 0.86;
			value.g = 0.84;
			UnityEngine_Material.SetColor(*ppUVar9,"_Lit",value);
			if (*ppUVar9 != null) {
				value_00.b = 0.7;
				value_00.a = 1.0;
				value_00.r = 0.66;
				value_00.g = 0.64;
				UnityEngine_Material.SetColor(*ppUVar9,"_Body",value_00);
				if (*ppUVar9 != null) {
					value_01.b = 0.5;
					value_01.a = 1.0;
					value_01.r = 0.44;
					value_01.g = 0.42;
					UnityEngine_Material.SetColor(*ppUVar9,"_Shade",value_01);
					if (*ppUVar9 != null) {
						value_02.b = 0.7;
						value_02.a = 1.0;
						value_02.r = 1.0;
						value_02.g = 0.85;
						UnityEngine_Material.SetColor(*ppUVar9,"_Rim",value_02);
						if (*ppUVar9 != null) {
							UnityEngine_Material.SetFloat(*ppUVar9,"_HazeAmount",0.0);
							if (*ppUVar9 != null) {
								UnityEngine_Material.SetFloat(*ppUVar9,"_OutlineWidth",0.0035);
								if (*ppUVar9 != null) {
									value_03.z = 1.0;
									value_03.w = 0.0;
									value_03.x = 0.1;
									value_03.y = 0.4;
									UnityEngine_Material.SetVector(*ppUVar9,"_SunDir",value_03);
									bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_ChimneySmoke_TypeInfo.interfaceOffsets. interfaceType,null);
									if (bVar1) {
										pIVar2 = SunsetCourt_ChimneySmoke.Ball(0x1);
										SunsetCourt_ChimneySmoke_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
										func_0x02614f88(SunsetCourt_ChimneySmoke_TypeInfo.interfaceOffsets,pIVar2);
									}
									pUVar3 =  func_0x02614ff8(UnityEngine_Transform___TypeInfo,this.puffs);
									ppUVar11 = &this.items;
									*ppUVar11 = pUVar3;
									func_0x02614f88(ppUVar11,pUVar3);
									pSVar4 = func_0x02614ff8(float___TypeInfo,this.puffs);
									ppSVar12 = &this.age;
									*ppSVar12 = pSVar4;
									func_0x02614f88(ppSVar12,pSVar4);
									pUVar5 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,this.puffs);
									this.drift = pUVar5;
									func_0x02614f88();
									if (0 < this.puffs) {
										uVar14 = 0;
										lVar10 = 0x20;
										lVar13 = 0;
										do {
											__this_01 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
											UnityEngine_GameObject.ctor(__this_01,"Puff");
											if (__this_01 == null) goto LAB_029f1780;
											pUVar6 = UnityEngine_GameObject.get_transform(__this_01);
											parent = UnityEngine_Component.get_transform(this);
											if (pUVar6 == null) goto LAB_029f1780;
											UnityEngine_Transform.SetParent(pUVar6,parent,false);
											__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
											if (__this_02 == null) goto LAB_029f1780;
											UnityEngine_MeshFilter.set_sharedMesh(__this_02,  SunsetCourt_ChimneySmoke_TypeInfo.interfaceOffsets.interfaceType);
											__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
											if (__this_03 == null) goto LAB_029f1780;
											UnityEngine_Renderer.set_sharedMaterial(__this_03,*ppUVar9);
											UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
											UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
											pUVar3 = *ppUVar11;
											pUVar6 = UnityEngine_GameObject.get_transform(__this_01);
											if (pUVar3 == null) goto LAB_029f1780;
											if ((uint)pUVar3.Length <= uVar14) {
		LAB_029f1784:
												ThrowIndexOutOfRangeException();
											}
											*(UnityEngine_Transform_o **)((long)pUVar3.m_Items + lVar10 + -0x20) = pUVar6;
											func_0x02614f88((long)pUVar3.m_Items + lVar10 + -0x20,pUVar6);
											pSVar4 = *ppSVar12;
											if (pSVar4 == null) goto LAB_029f1780;
											if ((uint)pSVar4.Length <= uVar14) goto LAB_029f1784;
											pSVar4[uVar14] = (this.life * (float)(int)uVar14) / (float)this.puffs;
											pUVar5 = this.drift;
											fVar15 = UnityEngine_Random.Range(-0.12,0.12);
											fVar16 = UnityEngine_Random.Range(-0.12,0.12);
											if (pUVar5 == null) goto LAB_029f1780;
											if ((uint)pUVar5.Length <= uVar14) goto LAB_029f1784;
											uVar14 = uVar14 + 1;
											lVar10 = lVar10 + 8;
											*(float *)((long)&pUVar5[0].x + lVar13) = fVar15;
											*(undefined4 *)((long)&pUVar5[0].y + lVar13) = 0;
											*(float *)((long)&pUVar5[0].z + lVar13) = fVar16;
											lVar13 = lVar13 + 0xc;
										} while ((long)uVar14 < (long)this.puffs);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_029f1780:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		undefined8 uVar2;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar3;
		UnityEngine_Material_o *pUVar4;

		pUVar4 = this.mat;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			pUVar4 = this.mat;
			uVar2 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar2 = extraout_x1_01;
			}
			lVar3 = 0;
			if (pUVar4 != null) {
				lVar3 = pUVar4.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar3);
			return;
		}
		return;
	}

	private void Update()
	{
		UnityEngine_Transform_array *pUVar1;
		System_Single_array *pSVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		uint uVar4;
		UnityEngine_Vector3_array *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		if (this.items == null) {
			return;
		}
		fVar6 = UnityEngine_Time.get_deltaTime();
		pUVar1 = this.items;
		if (pUVar1 != null) {
			uVar4 = 0;
			do {
				if ((int)pUVar1.Length <= (int)uVar4) {
					return;
				}
				pSVar2 = this.age;
				if (pSVar2 == null) break;
				if ((uint)pSVar2.Length <= uVar4) {
		LAB_029f1eb4:
					ThrowIndexOutOfRangeException();
				}
				pSVar2[(int)uVar4] = fVar6 + pSVar2[(int)uVar4];
				pSVar2 = this.age;
				if (pSVar2 == null) break;
				if ((uint)pSVar2.Length <= uVar4) goto LAB_029f1eb4;
				if (this.life < pSVar2[(int)uVar4]) {
					pSVar2[(int)uVar4] = pSVar2[(int)uVar4] - this.life;
					pUVar5 = this.drift;
					fVar7 = UnityEngine_Random.Range(-0.12,0.12);
					fVar8 = UnityEngine_Random.Range(-0.12,0.12);
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar4) goto LAB_029f1eb4;
					pUVar5[(int)uVar4].x = fVar7;
					pUVar5[(int)uVar4].y = 0.0;
					pUVar5[(int)uVar4].z = fVar8;
					pSVar2 = this.age;
					if (pSVar2 == null) break;
				}
				if ((uint)pSVar2.Length <= uVar4) goto LAB_029f1eb4;
				pUVar5 = this.drift;
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar4) goto LAB_029f1eb4;
				pUVar1 = this.items;
				if (pUVar1 == null) break;
				if ((uint)pUVar1.Length <= uVar4) goto LAB_029f1eb4;
				if (pUVar1[(int)uVar4] == null) break;
				fVar15 = pSVar2[(int)uVar4] / this.life;
				uVar11 = pUVar5[(int)uVar4].x;
				uVar12 = pUVar5[(int)uVar4].y;
				uVar13 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
				fVar14 = 1.0 - fVar15;
				uVar9 = (this.wind).x;
				uVar10 = (this.wind).y;
				fVar7 = this.life * fVar15 * fVar15 * 1.4;
				fVar8 = fVar15 * 1.2 + (1.0 - fVar14 * fVar14) * 4.2;
				value.x = ((float)uVar9 + (float)uVar11) * fVar7 + (float)uVar13 * fVar8;
				value.z = fVar7 * ((this.wind).z + pUVar5[(int)uVar4].z) + fVar8 * *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
				value.y = ((float)uVar10 + (float)uVar12) * fVar7 + (float)((ulong)uVar13 >> 0x20) * fVar8;
				UnityEngine_Transform.set_localPosition(pUVar1[(int)uVar4],value);
				fVar14 = fVar14 * 4.0;
				fVar7 = 1.0;
				if (SQRT(fVar15) <= 1.0) {
					fVar7 = SQRT(fVar15);
				}
				fVar8 = 0.0;
				if ((0.0 <= fVar14) && (fVar8 = fVar14, 1.0 < fVar14)) {
					fVar8 = 1.0;
				}
				fVar15 = fVar15 / 0.06;
				fVar14 = 0.0;
				if ((0.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
					fVar14 = 1.0;
				}
				pUVar1 = this.items;
				if (pUVar1 == null) break;
				if ((uint)pUVar1.Length <= uVar4) goto LAB_029f1eb4;
				if (pUVar1[(int)uVar4] == null) break;
				pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar14 = (fVar7 + 0.25) * fVar8 * fVar14;
				fVar7 = 0.001;
				if (0.001 <= fVar14) {
					fVar7 = fVar14;
				}
				value_00.z = fVar7 * *(float *)((long)&pIVar3[1].interfaceType + 4);
				value_00.y = fVar7 * *(float *)&pIVar3[1].interfaceType;
				value_00.x = fVar7 * *(float *)&pIVar3.field_0xc;
				UnityEngine_Transform.set_localScale(pUVar1[(int)uVar4],value_00);
				pUVar1 = this.items;
				uVar4 = uVar4 + 1;
			} while (pUVar1 != null);
		}
		ThrowNullReferenceException();
	}

	private static Mesh Ball()
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector3_array *value_00;
		UnityEngine_Color_array *value_01;
		System_Int32_array *value_02;
		UnityEngine_Object_o *this;
		int iVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fStack_a8;
		float fStack_a4;
		float fStack_98;
		float fStack_94;

		value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,0x58);
		if (value != null) {
			value_00 =  func_0x02614ff8(UnityEngine_Vector3_.TypeInfo,(int)value.Length);
			value_01 =  func_0x02614ff8(UnityEngine_Color_.TypeInfo,(int)value.Length);
			iVar8 = 0;
			iVar9 = 0;
			do {
				func_0x05c33a10(((float)iVar9 / 7.0) * 3.1415927,&fStack_94,&fStack_98);
				fVar5 = fStack_94;
				fVar4 = fStack_98;
				iVar10 = 0;
				fVar13 = fStack_98 * 0.5;
				do {
					uVar1 = iVar8 + iVar10;
					fVar11 = ((float)iVar10 / 10.0) * 3.1415927;
					func_0x05c33a10(fVar11 + fVar11,&fStack_a4,&fStack_a8);
					if ((uint)value.Length <= uVar1) goto LAB_029f1b0c;
					fVar12 = fVar5 * fStack_a8;
					fVar11 = fVar5 * fStack_a4;
					value[(int)uVar1].x = fVar12 * 0.5;
					value[(int)uVar1].y = fVar13;
					value[(int)uVar1].z = fVar11 * 0.5;
					if (value_00 == null) goto LAB_029f1b10;
					if ((uint)value_00.Length <= uVar1) goto LAB_029f1b0c;
					value_00[(int)uVar1].x = fVar12;
					value_00[(int)uVar1].y = fVar4;
					value_00[(int)uVar1].z = fVar11;
					if (value_01 == null) goto LAB_029f1b10;
					if ((uint)value_01.Length <= uVar1) goto LAB_029f1b0c;
					iVar10 = iVar10 + 1;
					value_01[(int)uVar1].b = 0.0;
					value_01[(int)uVar1].a = 1.0;
					value_01[(int)uVar1].r = 0.5;
					value_01[(int)uVar1].g = 0.0;
				} while (iVar10 != 0xb);
				iVar9 = iVar9 + 1;
				iVar8 = iVar8 + 0xb;
			} while (iVar9 != 8);
			value_02 = func_0x02614ff8(int___TypeInfo,0x1a4);
			if (value_02 != null) {
				iVar10 = 0;
				iVar9 = 0;
				iVar8 = 0xc;
				do {
					iVar6 = 0;
					iVar7 = iVar8;
					do {
						uVar1 = iVar10 + iVar6;
						if ((uint)value_02.Length <= uVar1) {
		LAB_029f1b0c:
							ThrowIndexOutOfRangeException();
						}
						value_02[(int)uVar1] = iVar7 + -0xc;
						if ((uint)value_02.Length <= uVar1 + 1) goto LAB_029f1b0c;
						value_02[(int)(uVar1 + 1)] = iVar7 + -0xb;
						if ((uint)value_02.Length <= uVar1 + 2) goto LAB_029f1b0c;
						iVar3 = iVar7 + -1;
						value_02[iVar10 + iVar6 + 2] = iVar3;
						if (((uint)value_02.Length <= uVar1 + 3) || (value_02[iVar10 + iVar6 + 3] = iVar7 + -0xb, (uint)value_02.Length <= uVar1 + 4)) goto LAB_029f1b0c;
						iVar2 = iVar10 + iVar6;
						value_02[iVar2 + 4] = iVar7;
						if ((uint)value_02.Length <= uVar1 + 5) goto LAB_029f1b0c;
						iVar6 = iVar6 + 6;
						iVar7 = iVar7 + 1;
						value_02[iVar2 + 5] = iVar3;
					} while (iVar6 != 0x3c);
					iVar9 = iVar9 + 1;
					iVar10 = iVar10 + 0x3c;
					iVar8 = iVar8 + 0xb;
				} while (iVar9 != 7);
				this = func_0x02615454(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(this);
				if (this != null) {
					UnityEngine_Object.set_name(this,"SmokePuff");
					UnityEngine_Mesh.set_vertices(this,value);
					UnityEngine_Mesh.set_normals(this,value_00);
					UnityEngine_Mesh.set_colors(this,value_01);
					UnityEngine_Mesh.set_triangles(this,value_02);
					UnityEngine_Mesh.RecalculateBounds(this);
					return this;
				}
			}
		}
		LAB_029f1b10:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.puffs = 0xc;
		(this.wind).y = 0.0;
		(this.wind).z = 0.15;
		this.life = 6.0;
		(this.wind).x = -0.35;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

