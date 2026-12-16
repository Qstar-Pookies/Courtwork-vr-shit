// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class UIIcons // TypeDefIndex: 2652
{
	// Fields
	private static readonly string[] Defs; // 0x0
	private const int Cell = 64;
	private const int Cols = 10;
	private const float Margin = 4.5;
	private const float Grid = 24;
	private static Texture2D atlas; // 0x8
	private static Sprite[] sprites; // 0x10
	private static readonly List<Vector2> poly; // 0x18

	// Properties
	public static Texture2D Atlas { get; }

	// Methods

	public static Texture2D get_Atlas()
	{
		SunsetCourt_UIIcons_c *method_00;

		method_00 = SunsetCourt_UIIcons_TypeInfo;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_UIIcons.Ensure(method_00);
		return *(UnityEngine_Texture2D_o **)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset;
	}

	public static Sprite Get(UIIcon icon)
	{
		SunsetCourt_UIIcons_c *method_00;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;

		method_00 = SunsetCourt_UIIcons_TypeInfo;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_UIIcons_TypeInfo,method);
		}
		SunsetCourt_UIIcons.Ensure(method_00);
		if (-1 < icon) {
			pIVar1 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType;
			if (icon < (int)*(uint *)&pIVar1.namespaze) {
				if ((uint)icon < *(uint *)&pIVar1.namespaze) {
					return (&(pIVar1.byval_arg).data)[(uint)icon];
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0x0;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int *piVar1;
		SunsetCourt_UIIcons_c *pSVar2;

		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = SunsetCourt_UIIcons_TypeInfo;
		*(undefined8 *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset = 0;
		piVar1 = &pSVar2.interfaceOffsets.offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private static void Ensure()
	{
		uint uVar1;
		int iVar2;
		ulonglong uVar3;
		SunsetCourt_UIIcons_c *pSVar4;
		bool bVar5;
		System_Single_array *cov;
		UnityEngine_Color32_array *colors;
		UnityEngine_Texture_o *this;
		UnityEngine_Texture2D_o *pUVar6;
		UnityEngine_Sprite_o *pUVar7;
		System_String_o *value;
		MethodInfo *in_x5;
		Il2CppClass *pIVar8;
		uint uVar9;
		int iVar10;
		UnityEngine_Object_o *pUVar11;
		char *pcVar12;
		uint uVar13;
		ulong uVar14;
		long lVar15;
		float fVar16;
		double dVar17;
		SunsetCourt_UIIcon_c *pSVar18;
		SunsetCourt_UIIcon_c *pSVar19;
		float fVar20;
		double dVar21;
		UnityEngine_Rect_o rect;
		SunsetCourt_UIIcon_c *pSStack_b8;
		undefined8 uStack_b0;
		uint uStack_a8;

		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar11 = *(UnityEngine_Object_o **)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if ((bVar5) && (SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType != null)) {
			return;
		}
		pIVar8 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar8 != null) {
			pcVar12 = pIVar8.namespaze;
			uVar9 = (uint)pcVar12;
			iVar2 = (int)(uVar9 + 9) / 10;
			cov = func_0x02614ff8(float___TypeInfo,iVar2 * 0xa000);
			if (0 < (int)uVar9) {
				iVar10 = 0;
				uVar14 = 0;
				do {
					pIVar8 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar8 == null) goto LAB_02968cc8;
					if (*(uint *)&pIVar8.namespaze <= uVar14) goto LAB_02968ccc;
					uVar13 = (uint)((ulong)((long)(int)uVar14 * -0x66666667) >> 0x20);
					SunsetCourt_UIIcons.Draw((&(pIVar8.byval_arg).data)[uVar14],cov,0x280, iVar10 + (int)((uVar14 & 0xffffffff) / 10) * -0x280, (iVar2 + 0x3ffffff + ((uVar13 >> 2) - ((int)uVar13 >> 0x1f))) * 0x40,in_x5);
					uVar14 = uVar14 + 1;
					iVar10 = iVar10 + 0x40;
				} while (((ulong)pcVar12 & 0xffffffff) != uVar14);
			}
			colors =  func_0x02614ff8(UnityEngine_Color32___TypeInfo,iVar2 * 0xa000);
			if (colors != null) {
				if (0 < (int)colors.Length) {
					uVar14 = 0;
					do {
						if (cov == null) goto LAB_02968cc8;
						if ((uint)cov.Length <= uVar14) goto LAB_02968ccc;
						fVar16 = cov[uVar14];
						fVar20 = 0.0;
						if ((0.0 <= fVar16) && (fVar20 = fVar16, 1.0 < fVar16)) {
							fVar20 = 1.0;
						}
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						dVar21 = (double)(fVar20 * 255.0);
						dVar17 = (double)func_0x05c33aa0(dVar21,&pSStack_b8);
						if (0.0 <= fVar20 * 255.0) {
							if (dVar17 == 0.5) {
								pSVar19 = ((double)pSStack_b8 + 1.0);
								goto LAB_029689c8;
							}
							pSVar18 = (long)(dVar21 + 0.5);
						}
						else if (dVar17 == -0.5) {
							pSVar19 = ((double)pSStack_b8 + -1.0);
		LAB_029689c8:
							pSVar18 = pSStack_b8;
							if (((long)(double)pSStack_b8 & 1U) != 0) {
								pSVar18 = pSVar19;
							}
						}
						else {
							pSVar18 = (long)(dVar21 + -0.5);
						}
						if ((uint)colors.Length <= uVar14) goto LAB_02968ccc;
						uVar3 = colors.Length;
						(&colors[0].rgba)[uVar14] = (int)(double)pSVar18 << 0x18 | 0xffffff;
						uVar14 = uVar14 + 1;
					} while ((long)uVar14 < (long)(int)uVar3);
				}
				this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
				UnityEngine_Texture2D.ctor(this,0x280,iVar2 << 6,4,true);
				if (this != null) {
					UnityEngine_Object.set_name(this,"UIIcons");
					UnityEngine_Texture.set_wrapMode(this,1);
					UnityEngine_Texture.set_filterMode(this,2);
					UnityEngine_Texture.set_anisoLevel(this,2);
					UnityEngine_Object.set_hideFlags(this,0x34);
					UnityEngine_Texture.set_mipMapBias(this,-0.4);
					pSVar4 = SunsetCourt_UIIcons_TypeInfo;
					*(UnityEngine_Texture_o **)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset = this;
					func_0x02614f88(&pSVar4.interfaceOffsets.offset,this);
					pUVar6 = *(UnityEngine_Texture2D_o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset;
					if (pUVar6 != null) {
						UnityEngine_Texture2D.SetPixels32(pUVar6,colors);
						pUVar6 = *(UnityEngine_Texture2D_o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset;
						if (pUVar6 != null) {
							UnityEngine_Texture2D.Apply(pUVar6,true,true);
							pIVar8 =  func_0x02614ff8(UnityEngine_Sprite_.TypeInfo,(ulong)pcVar12 & 0xffffffff);
							pSVar4 = SunsetCourt_UIIcons_TypeInfo;
							SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType = pIVar8;
							func_0x02614f88(pSVar4.interfaceOffsets + 1,pIVar8);
							if ((int)uVar9 < 1) {
								return;
							}
							iVar10 = 0;
							uVar13 = 0;
							lVar15 = 0x20;
							while( true ) {
								uVar1 = (uint)((ulong)((long)(int)uVar13 * -0x66666667) >> 0x20);
								rect.m_XMin = (float)(int)(iVar10 + (uVar13 / 10) * -0x280);
								rect.m_YMin = (float)(int)((iVar2 + 0x3ffffff + ((uVar1 >> 2) - ((int)uVar1 >> 0x1f))) * 0x40);
								pIVar8 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType;
								rect.m_Width = 64.0;
								rect.m_Height = 64.0;
								pUVar7 = UnityEngine_Sprite.Create(*(UnityEngine_Texture2D_o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets.offset,rect, (UnityEngine_Vector2_o)0x3f0000003f000000,100.0,0,0);
								if (pIVar8 == null) break;
								if (*(uint *)&pIVar8.namespaze <= uVar13) {
		LAB_02968ccc:
									ThrowIndexOutOfRangeException();
								}
								*(UnityEngine_Sprite_o **)((long)&pIVar8.image + lVar15) = pUVar7;
								func_0x02614f88((long)&pIVar8.image + lVar15,pUVar7);
								pIVar8 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType;
								if (pIVar8 == null) break;
								if (*(uint *)&pIVar8.namespaze <= uVar13) goto LAB_02968ccc;
								pSStack_b8 = SunsetCourt_UIIcon_TypeInfo;
								pUVar11 = *(UnityEngine_Object_o **)((long)&pIVar8.image + lVar15);
								uStack_b0 = 0xffffffffffffffff;
								uStack_a8 = uVar13;
								value = System_Enum.ToString(&pSStack_b8);
								if (pUVar11 == null) break;
								UnityEngine_Object.set_name(pUVar11,value);
								pIVar8 = SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].interfaceType;
								if (pIVar8 == null) break;
								if (*(uint *)&pIVar8.namespaze <= uVar13) goto LAB_02968ccc;
								pUVar11 = *(UnityEngine_Object_o **)((long)&pIVar8.image + lVar15);
								if (pUVar11 == null) break;
								UnityEngine_Object.set_hideFlags(pUVar11,0x34);
								uVar13 = uVar13 + 1;
								lVar15 = lVar15 + 8;
								iVar10 = iVar10 + 0x40;
								if (uVar9 == uVar13) {
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02968cc8:
		ThrowNullReferenceException();
	}

	private static void Draw(string def, float[] cov, int texW, int cx, int cy)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		SunsetCourt_UIIcons_c *pSVar4;
		bool bVar5;
		ushort uVar6;
		System_String_array *pSVar7;
		System_String_o *pSVar8;
		System_Char_array *separator;
		System_String_array *pSVar9;
		long lVar10;
		System_Globalization_CultureInfo_o *provider;
		long lVar11;
		MethodInfo *pMVar12;
		uint uVar13;
		int iVar14;
		ulong uVar15;
		long lVar16;
		UnityEngine_Vector2_array *pUVar17;
		float *pfVar18;
		uint uVar19;
		uint uVar20;
		ulong uVar21;
		int iVar22;
		System_Collections_Generic_List_Vector2__o *pSVar23;
		uint uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		undefined4 uVar28;
		double dVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		double dVar34;
		float fVar35;
		UnityEngine_Vector2_o item;
		UnityEngine_Vector2_o item_00;
		UnityEngine_Vector2_o item_01;
		UnityEngine_Vector2_o item_02;
		UnityEngine_Vector2_o UVar36;
		float fStack_b0;
		float fStack_ac;
		double dStack_a8;

		pMVar12 = (ulong)(uint)cy;
		if ((def != null) && (pSVar7 = System_String.Split(def,0x3b,0), pSVar7 != null)) {
			uVar13 = (uint)pSVar7.Length;
			if (0 < (int)uVar13) {
				bVar3 = false;
				fVar35 = 2.0;
				bVar2 = false;
				uVar24 = 0;
				do {
					if (uVar13 <= uVar24) goto LAB_02969e6c;
					if (pSVar7[(int)uVar24] == null) goto LAB_02969e70;
					pSVar8 = System_String.Trim(pSVar7[(int)uVar24]);
					separator = func_0x02614ff8(char___TypeInfo,1);
					if (separator == null) goto LAB_02969e70;
					if ((int)separator.Length == 0) goto LAB_02969e6c;
					separator[0] = 0x20;
					if ((pSVar8 == null) || (pSVar9 = System_String.Split(pSVar8,separator,1), pSVar9 == null)) goto LAB_02969e70;
					if (pSVar9.Length != 0) {
						lVar10 = func_0x02614ff8(float_.TypeInfo,(int)pSVar9.Length + -1);
						uVar13 = (uint)pSVar9.Length;
						if (1 < (int)uVar13) {
							uVar21 = 0;
							uVar15 = pSVar9.Length & 0xffffffff;
							do {
								if (uVar15 <= uVar21 + 1) goto LAB_02969e6c;
								pSVar8 = pSVar9[uVar21 + 1];
								if (!bVar2) {
									if (*(int *)&System_Globalization_CultureInfo_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar2 = true;
								}
								provider = System_Globalization_CultureInfo.get_InvariantCulture();
								fVar25 = System_Single.Parse(pSVar8,provider);
								if (lVar10 == 0) goto LAB_02969e70;
								if (*(uint *)(lVar10 + 0x18) <= uVar21) goto LAB_02969e6c;
								*(float *)(lVar10 + 0x20 + uVar21 * 4) = fVar25;
								lVar16 = uVar21 + 2;
								uVar21 = uVar21 + 1;
								uVar13 = (uint)pSVar9.Length;
								uVar15 = (ulong)uVar13;
							} while (lVar16 < (int)uVar13);
						}
						if (uVar13 == 0) goto LAB_02969e6c;
						pSVar8 = pSVar9[0];
						if ((pSVar8 != null) && (pSVar8._stringLength == 1)) {
							fVar25 = fVar35 * 0.5;
							uVar6 = System_String.get_Chars(pSVar8,0);
							uVar13 = (uint)uVar6;
							if (uVar6 < 0x4c) {
								if (uVar6 < 0x44) {
									if (uVar6 == 0x41) {
										if (lVar10 == 0) goto LAB_02969e70;
										uVar13 = *(uint *)(lVar10 + 0x18);
										if ((((uVar13 == 0) || (uVar13 == 1)) || (uVar13 < 3)) || ((uVar13 == 3 || (uVar13 < 5)))) goto LAB_02969e6c;
										UVar36 = *(lVar10 + 0x20);
										fVar26 = *(float *)(lVar10 + 0x28);
										fVar27 = *(float *)(lVar10 + 0x2c);
										fVar33 = *(float *)(lVar10 + 0x30);
										if (!bVar3) {
											if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar3 = true;
										}
										SunsetCourt_UIIcons.Arc(cov,texW,cx,cy,2.2916667,fVar25,UVar36,fVar26,fVar27,fVar33,pMVar12);
									}
									else {
										if (uVar6 == 0x42) goto LAB_029694bc;
										if (uVar6 == 0x43) {
											if (lVar10 == 0) goto LAB_02969e70;
											uVar13 = *(uint *)(lVar10 + 0x18);
											if (((uVar13 == 0) || (uVar13 == 1)) || (uVar13 < 3)) goto LAB_02969e6c;
											UVar36 = *(lVar10 + 0x20);
											fVar26 = *(float *)(lVar10 + 0x28);
											if (!bVar3) {
												if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar3 = true;
											}
											SunsetCourt_UIIcons.Arc(cov,texW,cx,cy,2.2916667,fVar25,UVar36,fVar26,0.0,360.0,pMVar12);
										}
									}
								}
								else if (uVar13 == 0x45 || uVar6 < 0x45) {
									if (uVar13 == 0x44) {
										if (lVar10 == 0) goto LAB_02969e70;
										uVar13 = *(uint *)(lVar10 + 0x18);
										if (((uVar13 == 0) || (uVar13 == 1)) || (uVar13 < 3)) goto LAB_02969e6c;
										UVar36 = *(lVar10 + 0x20);
										fVar25 = *(float *)(lVar10 + 0x28);
										if (!bVar3) {
											if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar3 = true;
										}
										SunsetCourt_UIIcons.Disc(cov,texW,cx,cy,2.2916667,UVar36,fVar25,pMVar12);
									}
									else if (uVar13 == 0x45) {
										if (!bVar3) {
											if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar3 = true;
										}
										lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
										if (lVar16 != 0) {
											*(undefined4 *)(lVar16 + 0x18) = 0;
											*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
											if (lVar10 != 0) {
												iVar14 = 0;
												do {
													uVar13 = *(uint *)(lVar10 + 0x18);
													if (uVar13 == 0) goto LAB_02969e6c;
													fVar33 = *(float *)(lVar10 + 0x20);
													pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
													fVar26 = ((float)iVar14 / 48.0) * 3.1415927;
													fVar26 = fVar26 + fVar26;
													fVar27 = (float)func_0x05c33a80(fVar26);
													if ((uVar13 < 3) || (uVar13 == 3)) goto LAB_02969e6c;
													fVar26 = (float)func_0x05c33a30(fVar26);
													if (pSVar23 == null) goto LAB_02969e70;
													pUVar17 = pSVar23._items;
													fVar30 = *(float *)(lVar10 + 0x24);
													fVar31 = *(float *)(lVar10 + 0x28);
													fVar32 = *(float *)(lVar10 + 0x2c);
													pSVar23._version = pSVar23._version + 1;
													if (pUVar17 == null) goto LAB_02969e70;
													uVar13 = pSVar23._size;
													item.x = fVar33 + fVar27 * fVar31;
													item.y = fVar30 + fVar26 * fVar32;
													if (uVar13 < (uint)pUVar17.Length) {
														pSVar23._size = uVar13 + 1;
														if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
														pUVar17[(int)uVar13].x = item.x;
														pUVar17[(int)uVar13].y = item.y;
													}
													else {
														System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,item, *(MethodInfo_35C28CC **) (*(long *)(Method_System_Collections_Generic_List<Vector2>_Add__ + 0x38) + 0x58));
													}
													iVar14 = iVar14 + 1;
												} while (iVar14 != 0x30);
												pMVar12 = 0x1;
												goto LAB_02969a34;
											}
										}
										goto LAB_02969e70;
									}
								}
								else if (uVar13 == 0x46) {
									if (!bVar3) {
										if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar3 = true;
									}
									lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
									if (lVar16 == 0) goto LAB_02969e70;
									*(undefined4 *)(lVar16 + 0x18) = 0;
									*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
									if (lVar10 == 0) goto LAB_02969e70;
									uVar13 = *(uint *)(lVar10 + 0x18);
									if (1 < (int)uVar13) {
										uVar20 = 1;
										do {
											if ((uVar13 <= uVar20 - 1) || (uVar13 <= uVar20)) goto LAB_02969e6c;
											pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
											if (pSVar23 == null) goto LAB_02969e70;
											pUVar17 = pSVar23._items;
											item_01.x = *(float *)(lVar10 + (long)(int)(uVar20 - 1) * 4 + 0x20);
											item_01.y = *(float *)(lVar10 + (long)(int)uVar20 * 4 + 0x20);
											pSVar23._version = pSVar23._version + 1;
											if (pUVar17 == null) goto LAB_02969e70;
											uVar13 = pSVar23._size;
											if (uVar13 < (uint)pUVar17.Length) {
												pSVar23._size = uVar13 + 1;
												if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
												pUVar17[(int)uVar13].x = item_01.x;
												pUVar17[(int)uVar13].y = item_01.y;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,item_01, *(MethodInfo_35C28CC **) (*(long *)(Method_System_Collections_Generic_List<Vector2>_Add__ + 0x38) + 0x58));
											}
											uVar13 = *(uint *)(lVar10 + 0x18);
											uVar20 = uVar20 + 2;
										} while ((int)uVar20 < (int)uVar13);
									}
									SunsetCourt_UIIcons.Fill(cov,texW,cx,cy,2.2916667,pMVar12);
								}
								else if (uVar13 == 0x47) {
									if (!bVar3) {
										if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar3 = true;
									}
									lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
									if (lVar16 == 0) goto LAB_02969e70;
									*(undefined4 *)(lVar16 + 0x18) = 0;
									*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
									if (lVar10 == 0) goto LAB_02969e70;
									if (*(uint *)(lVar10 + 0x18) < 5) goto LAB_02969e6c;
									fVar26 = *(float *)(lVar10 + 0x30);
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									dVar34 = (double)fVar26;
									dVar29 = (double)func_0x05c33aa0(dVar34,&dStack_a8);
									if (0.0 <= fVar26) {
										if (dVar29 == 0.5) {
											dVar29 = 1.0;
											goto LAB_02969950;
										}
										dVar34 = (double)(long)(dVar34 + 0.5);
									}
									else if (dVar29 == -0.5) {
										dVar29 = -1.0;
		LAB_02969950:
										dVar34 = dStack_a8;
										if (((long)dStack_a8 & 1U) != 0) {
											dVar34 = dStack_a8 + dVar29;
										}
									}
									else {
										dVar34 = (double)(long)(dVar34 + -0.5);
									}
									iVar14 = (int)dVar34;
									if (0 < iVar14) {
										iVar22 = 0;
										fVar26 = 360.0 / (float)iVar14;
										do {
											lVar16 = func_0x02614ff8(float___TypeInfo,4);
											if (lVar16 == 0) goto LAB_02969e70;
											uVar13 = *(uint *)(lVar16 + 0x18);
											if (uVar13 == 0) goto LAB_02969e6c;
											fVar27 = fVar26 * (float)iVar22 + -90.0;
											*(float *)(lVar16 + 0x20) = fVar26 * 0.12 + (fVar27 - fVar26 * 0.5);
											if (((uVar13 == 1) || (*(float *)(lVar16 + 0x24) = fVar27 - fVar26 * 0.2, uVar13 < 3)) || (*(float *)(lVar16 + 0x28) = fVar26 * 0.2 + fVar27, uVar13 == 3)) goto LAB_02969e6c;
											*(float *)(lVar16 + 0x2c) = (fVar26 * 0.5 + fVar27) - fVar26 * 0.12;
											lVar11 = func_0x02614ff8(float___TypeInfo,4);
											if ((*(uint *)(lVar10 + 0x18) & 0xfffffffc) == 0) goto LAB_02969e6c;
											if (lVar11 == 0) goto LAB_02969e70;
											uVar13 = *(uint *)(lVar11 + 0x18);
											if (((uVar13 == 0) || (*(undefined4 *)(lVar11 + 0x20) = *(undefined4 *)(lVar10 + 0x2c), *(uint *)(lVar10 + 0x18) < 3)) || (uVar13 == 1)) goto LAB_02969e6c;
											uVar28 = *(undefined4 *)(lVar10 + 0x28);
											*(undefined4 *)(lVar11 + 0x24) = uVar28;
											if (((*(uint *)(lVar10 + 0x18) < 3) || (uVar13 < 3)) || ((*(undefined4 *)(lVar11 + 0x28) = uVar28, (*(uint *)(lVar10 + 0x18) & 0xfffffffc) == 0 || (uVar13 == 3)))) goto LAB_02969e6c;
											uVar21 = 0;
											*(undefined4 *)(lVar11 + 0x2c) = *(undefined4 *)(lVar10 + 0x2c);
											do {
												if ((*(uint *)(lVar16 + 0x18) <= uVar21) || (iVar1 = *(int *)(lVar10 + 0x18), iVar1 == 0)) goto LAB_02969e6c;
												fVar33 = *(float *)(lVar10 + 0x20);
												fVar30 = *(float *)(lVar16 + 0x20 + uVar21 * 4) * 0.017453292;
												pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
												fVar27 = (float)func_0x05c33a80(fVar30);
												if ((*(uint *)(lVar11 + 0x18) <= uVar21) || (iVar1 == 1)) goto LAB_02969e6c;
												fVar32 = *(float *)(lVar11 + 0x20 + uVar21 * 4);
												fVar31 = *(float *)(lVar10 + 0x24);
												fVar30 = (float)func_0x05c33a30(fVar30);
												pMVar12 = Method_System_Collections_Generic_List<Vector2>_Add__;
												if (pSVar23 == null) goto LAB_02969e70;
												pUVar17 = pSVar23._items;
												pSVar23._version = pSVar23._version + 1;
												if (pUVar17 == null) goto LAB_02969e70;
												uVar13 = pSVar23._size;
												item_02.x = fVar33 + fVar27 * fVar32;
												item_02.y = fVar31 + fVar30 * fVar32;
												if (uVar13 < (uint)pUVar17.Length) {
													pSVar23._size = uVar13 + 1;
													if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
													pUVar17[(int)uVar13].x = item_02.x;
													pUVar17[(int)uVar13].y = item_02.y;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,item_02, *(MethodInfo_35C28CC **)(*(long *)(pMVar12 + 0x38) + 0x58));
												}
												uVar21 = uVar21 + 1;
											} while (uVar21 != 4);
											iVar22 = iVar22 + 1;
										} while (iVar22 != iVar14);
									}
									pMVar12 = 0x1;
									SunsetCourt_UIIcons.Stroke(cov,texW,cx,cy,2.2916667,fVar25,true,method);
								}
							}
							else if (uVar6 < 0x52) {
								if (uVar13 - 0x50 < 2) {
									if (!bVar3) {
										if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar3 = true;
									}
									lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
									if (lVar16 == 0) goto LAB_02969e70;
									*(undefined4 *)(lVar16 + 0x18) = 0;
									*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
									if (lVar10 == 0) goto LAB_02969e70;
									uVar13 = *(uint *)(lVar10 + 0x18);
									if (1 < (int)uVar13) {
										uVar20 = 1;
										do {
											if ((uVar13 <= uVar20 - 1) || (uVar13 <= uVar20)) goto LAB_02969e6c;
											pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
											if (pSVar23 == null) goto LAB_02969e70;
											pUVar17 = pSVar23._items;
											item_00.x = *(float *)(lVar10 + (long)(int)(uVar20 - 1) * 4 + 0x20);
											item_00.y = *(float *)(lVar10 + (long)(int)uVar20 * 4 + 0x20);
											pSVar23._version = pSVar23._version + 1;
											if (pUVar17 == null) goto LAB_02969e70;
											uVar13 = pSVar23._size;
											if (uVar13 < (uint)pUVar17.Length) {
												pSVar23._size = uVar13 + 1;
												if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
												pUVar17[(int)uVar13].x = item_00.x;
												pUVar17[(int)uVar13].y = item_00.y;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,item_00, *(MethodInfo_35C28CC **) (*(long *)(Method_System_Collections_Generic_List<Vector2>_Add__ + 0x38) + 0x58));
											}
											uVar13 = *(uint *)(lVar10 + 0x18);
											uVar20 = uVar20 + 2;
										} while ((int)uVar20 < (int)uVar13);
									}
									if ((int)pSVar9.Length == 0) goto LAB_02969e6c;
									bVar5 = System_String.op_Equality(pSVar9[0],"Q");
									pMVar12 = (ulong)bVar5;
								}
								else {
									if (uVar6 != 0x4c) goto LAB_02969e2c;
									if (!bVar3) {
										if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar3 = true;
									}
									pSVar4 = SunsetCourt_UIIcons_TypeInfo;
									lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
									if (lVar16 == 0) goto LAB_02969e70;
									*(undefined4 *)(lVar16 + 0x18) = 0;
									*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
									pMVar12 = Method_System_Collections_Generic_List<Vector2>_Add__;
									if (lVar10 == 0) goto LAB_02969e70;
									if ((*(int *)(lVar10 + 0x18) == 0) || (*(int *)(lVar10 + 0x18) == 1)) goto LAB_02969e6c;
									pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &pSVar4.interfaceOffsets[1].offset;
									if (pSVar23 == null) goto LAB_02969e70;
									pUVar17 = pSVar23._items;
									fVar26 = ((lVar10 + 0x20)).x;
									fVar27 = *(float *)(lVar10 + 0x24);
									UVar36 = *(lVar10 + 0x20);
									pSVar23._version = pSVar23._version + 1;
									if (pUVar17 == null) goto LAB_02969e70;
									uVar13 = pSVar23._size;
									if (uVar13 < (uint)pUVar17.Length) {
										pSVar23._size = uVar13 + 1;
										if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
										pUVar17[(int)uVar13].x = fVar26;
										pUVar17[(int)uVar13].y = fVar27;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,UVar36, *(MethodInfo_35C28CC **)(*(long *)(pMVar12 + 0x38) + 0x58));
									}
									pMVar12 = Method_System_Collections_Generic_List<Vector2>_Add__;
									if ((*(uint *)(lVar10 + 0x18) < 3) || (*(uint *)(lVar10 + 0x18) == 3)) goto LAB_02969e6c;
									pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
									if (pSVar23 == null) goto LAB_02969e70;
									pUVar17 = pSVar23._items;
									fVar26 = ((lVar10 + 0x28)).x;
									fVar27 = *(float *)(lVar10 + 0x2c);
									UVar36 = *(lVar10 + 0x28);
									pSVar23._version = pSVar23._version + 1;
									if (pUVar17 == null) goto LAB_02969e70;
									uVar13 = pSVar23._size;
									if (uVar13 < (uint)pUVar17.Length) {
										pSVar23._size = uVar13 + 1;
										if ((uint)pUVar17.Length <= uVar13) goto LAB_02969e6c;
										pUVar17[(int)uVar13].x = fVar26;
										pUVar17[(int)uVar13].y = fVar27;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,UVar36, *(MethodInfo_35C28CC **)(*(long *)(pMVar12 + 0x38) + 0x58));
									}
									pMVar12 = 0x0;
								}
		LAB_02969a34:
								SunsetCourt_UIIcons.Stroke(cov,texW,cx,cy,2.2916667,fVar25,SUB81(pMVar12,0),method);
							}
							else if (uVar6 == 0x52) {
		LAB_029694bc:
								if (lVar10 == 0) goto LAB_02969e70;
								uVar13 = *(uint *)(lVar10 + 0x18);
								if (((uVar13 == 0) || (uVar13 == 1)) || ((uVar13 < 3 || (((uVar13 == 3 || (uVar13 < 5)) || ((int)pSVar9.Length == 0)))))) {
		LAB_02969e6c:
									ThrowIndexOutOfRangeException();
								}
								fVar31 = *(float *)(lVar10 + 0x30);
								fVar26 = *(float *)(lVar10 + 0x20);
								fVar27 = *(float *)(lVar10 + 0x24);
								fVar33 = *(float *)(lVar10 + 0x28);
								fVar30 = *(float *)(lVar10 + 0x2c);
								bVar5 = System_String.op_Equality(pSVar9[0],"B");
								pMVar12 = (ulong)bVar5;
								if (!bVar3) {
									if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								SunsetCourt_UIIcons.RoundBox(cov,texW,cx,cy,2.2916667,fVar25,fVar26,fVar27,fVar33,fVar30,fVar31,bVar5, method);
							}
							else if (uVar6 == 0x53) {
								if (!bVar3) {
									if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								lVar16 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
								if (lVar16 == 0) goto LAB_02969e70;
								*(undefined4 *)(lVar16 + 0x18) = 0;
								*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
								if (lVar10 == 0) goto LAB_02969e70;
								if (*(uint *)(lVar10 + 0x18) < 5) goto LAB_02969e6c;
								fVar26 = *(float *)(lVar10 + 0x30);
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								dVar34 = (double)fVar26;
								dVar29 = (double)func_0x05c33aa0(dVar34,&dStack_a8);
								if (0.0 <= fVar26) {
									if (dVar29 == 0.5) {
										dVar29 = 1.0;
										goto LAB_02969978;
									}
									dVar34 = (double)(long)(dVar34 + 0.5);
								}
								else if (dVar29 == -0.5) {
									dVar29 = -1.0;
		LAB_02969978:
									dVar34 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar34 = dStack_a8 + dVar29;
									}
								}
								else {
									dVar34 = (double)(long)(dVar34 + -0.5);
								}
								uVar13 = (int)dVar34 * 2;
								if (0 < (int)uVar13) {
									uVar20 = 0;
									do {
										uVar19 = (uint)*(ulong *)(lVar10 + 0x18);
										if ((uVar20 & 1) == 0) {
											pfVar18 = (float *)(lVar10 + 0x28);
											if (uVar19 < 3) goto LAB_02969e6c;
										}
										else {
											pfVar18 = (float *)(lVar10 + 0x2c);
											if ((*(ulong *)(lVar10 + 0x18) & 0xfffffffc) == 0) goto LAB_02969e6c;
										}
										if ((uVar19 == 1) || (uVar19 == 0)) goto LAB_02969e6c;
										fVar26 = *pfVar18;
										pSVar23 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
										func_0x05c33a10((((float)(int)uVar20 * 360.0) / (float)(int)uVar13 + -90.0) * 0.017453292,&fStack_ac,&fStack_b0);
										if (pSVar23 == null) goto LAB_02969e70;
										pUVar17 = pSVar23._items;
										fVar27 = *(float *)(lVar10 + 0x20);
										fVar33 = *(float *)(lVar10 + 0x24);
										pSVar23._version = pSVar23._version + 1;
										if (pUVar17 == null) goto LAB_02969e70;
										uVar19 = pSVar23._size;
										UVar36.x = fStack_b0 * fVar26 + fVar27;
										UVar36.y = fStack_ac * fVar26 + fVar33;
										if (uVar19 < (uint)pUVar17.Length) {
											pSVar23._size = uVar19 + 1;
											if ((uint)pUVar17.Length <= uVar19) goto LAB_02969e6c;
											pUVar17[(int)uVar19].x = UVar36.x;
											pUVar17[(int)uVar19].y = UVar36.y;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(pSVar23,UVar36, *(MethodInfo_35C28CC **) (*(long *)(Method_System_Collections_Generic_List<Vector2>_Add__ + 0x38) + 0x58));
										}
										uVar20 = uVar20 + 1;
									} while (uVar13 != uVar20);
								}
								pMVar12 = 0x1;
								SunsetCourt_UIIcons.Stroke(cov,texW,cx,cy,2.2916667,fVar25,true,method);
							}
							else if (uVar13 == 0x57) {
								if (lVar10 == 0) goto LAB_02969e70;
								if (*(int *)(lVar10 + 0x18) == 0) goto LAB_02969e6c;
								fVar35 = *(float *)(lVar10 + 0x20);
							}
						}
					}
		LAB_02969e2c:
					uVar13 = (uint)pSVar7.Length;
					uVar24 = uVar24 + 1;
				} while ((int)uVar24 < (int)uVar13);
			}
			return;
		}
		LAB_02969e70:
		ThrowNullReferenceException();
	}

	private static Vector2 ToPx(Vector2 g, float s, int cx, int cy)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = g.x * s + (float)cx + 4.5;
		UVar1.y = ((float)(cy + 0x40) + -4.5) - g.y * s;
		return UVar1;
	}

	private static void Cover(float[] cov, int texW, int x, int y, float c)
	{
		uint uVar1;

		uVar1 = x + y * texW;
		if (uVar1 < (uint)cov.Length) {
			if (cov[(int)uVar1] < c) {
				cov[(int)uVar1] = c;
			}
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	private static float SegDist(Vector2 p, Vector2 a, Vector2 b)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar4 = a.y;
		fVar3 = a.x;
		fVar5 = b.x - fVar3;
		fVar6 = b.y - fVar4;
		fVar1 = fVar5 * fVar5 + fVar6 * fVar6;
		fVar2 = 1e-06;
		if (1e-06 <= fVar1) {
			fVar2 = fVar1;
		}
		fVar2 = ((p.x - fVar3) * fVar5 + (p.y - fVar4) * fVar6) / fVar2;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar2 = p.y - (fVar4 + fVar6 * fVar1);
		fVar1 = p.x - (fVar3 + fVar5 * fVar1);
		return SQRT(fVar1 * fVar1 + fVar2 * fVar2);
	}

	private static void Stroke(float[] cov, int texW, int cx, int cy, float s, float hw, bool closed)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		System_Math_c *method_00;
		System_Math_c *extraout_x0;
		MethodInfo *method_01;
		int iVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		long lVar9;
		int index;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector2_o UVar18;
		UnityEngine_Vector2_o UVar19;
		UnityEngine_Vector2_o b;

		method_01 = (ulong)closed;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar9 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
		if (lVar9 != 0) {
			iVar1 = *(int *)(lVar9 + 0x18);
			iVar3 = iVar1 - ((closed ^ 0xffffffff) & 1);
			if (0 < iVar3) {
				fVar17 = s * hw;
				index = 0;
				fVar10 = (float)(cy + 0x40) + -4.5;
				do {
					pSVar4 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
					if (pSVar4 == null) goto LAB_0296a20c;
					UVar18 = System_Collections_Generic_List<Vector2>.get_Item(pSVar4,index,null);
					pSVar4 = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
					if (pSVar4 == null) goto LAB_0296a20c;
					index = index + 1;
					iVar2 = 0;
					if (iVar1 != 0) {
						iVar2 = index / iVar1;
					}
					fVar13 = (float)cx + 4.5 + UVar18.x * s;
					UVar19 = System_Collections_Generic_List<Vector2>.get_Item(pSVar4,index - iVar2 * iVar1,null);
					fVar14 = (float)cx + 4.5 + UVar19.x * s;
					fVar15 = fVar13;
					if (fVar14 <= fVar13) {
						fVar15 = fVar14;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar5 = (int)(float)(int)((fVar15 - fVar17) + -1.0);
					iVar2 = cx;
					if (cx <= iVar5) {
						iVar2 = iVar5;
					}
					fVar15 = fVar13;
					if (fVar13 <= fVar14) {
						fVar15 = fVar14;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar6 = (int)(float)(int)(fVar17 + fVar15 + 1.0);
					fVar15 = fVar10 - UVar18.y * s;
					fVar16 = fVar10 - UVar19.y * s;
					iVar5 = cx + 0x3f;
					if (iVar6 <= cx + 0x3f) {
						iVar5 = iVar6;
					}
					fVar11 = fVar15;
					if (fVar16 <= fVar15) {
						fVar11 = fVar16;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar7 = (int)(float)(int)((fVar11 - fVar17) + -1.0);
					iVar6 = cy;
					if (cy <= iVar7) {
						iVar6 = iVar7;
					}
					fVar11 = fVar15;
					if (fVar15 <= fVar16) {
						fVar11 = fVar16;
					}
					method_00 = System_Math_TypeInfo;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						method_00 = func_0x02615088();
					}
					iVar8 = (int)(float)(int)(fVar17 + fVar11 + 1.0);
					iVar7 = cy + 0x3f;
					if (iVar8 <= cy + 0x3f) {
						iVar7 = iVar8;
					}
					for (; iVar6 <= iVar7; iVar6 = iVar6 + 1) {
						if (iVar2 <= iVar5) {
							iVar8 = iVar2;
							do {
								UVar19.x = (float)iVar8 + 0.5;
								UVar18.y = fVar15;
								UVar18.x = fVar13;
								UVar19.y = (float)iVar6 + 0.5;
								b.y = fVar16;
								b.x = fVar14;
								fVar11 = SunsetCourt_UIIcons.SegDist(UVar19,UVar18,b,method_00);
								fVar12 = (fVar17 - fVar11) + 0.5;
								fVar11 = 0.0;
								if ((0.0 <= fVar12) && (fVar11 = fVar12, 1.0 < fVar12)) {
									fVar11 = 1.0;
								}
								SunsetCourt_UIIcons.Cover(cov,texW,iVar8,iVar6,fVar11,method_01);
								iVar8 = iVar8 + 1;
								method_00 = extraout_x0;
							} while (iVar8 <= iVar5);
						}
					}
				} while (index != iVar3);
			}
			return;
		}
		LAB_0296a20c:
		ThrowNullReferenceException();
	}

	private static void Fill(float[] cov, int texW, int cx, int cy, float s)
	{
		ulong uVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		bool bVar6;
		System_Collections_Generic_List_Vector2__o *this;
		System_Math_c *method_00;
		System_Math_c *extraout_x0;
		System_Math_c *extraout_x0_00;
		long lVar7;
		long lVar8;
		float *pfVar9;
		ulong uVar10;
		int x;
		int y;
		uint uVar11;
		ulong uVar12;
		float *pfVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector2_o UVar20;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o b;

		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar7 = *(long *)&SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
		if (lVar7 != 0) {
			uVar5 = *(uint *)(lVar7 + 0x18);
			uVar10 = (ulong)uVar5;
			lVar7 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,uVar10);
			if ((int)uVar5 < 1) {
				fVar17 = 3.4028235e+38;
				fVar16 = -3.4028235e+38;
				fVar18 = -3.4028235e+38;
				fVar19 = 3.4028235e+38;
			}
			else {
				fVar18 = -3.4028235e+38;
				fVar19 = 3.4028235e+38;
				uVar12 = 0;
				pfVar9 = (float *)(lVar7 + 0x24);
				fVar17 = fVar19;
				fVar16 = fVar18;
				do {
					this = *(System_Collections_Generic_List_Vector2__o **) &SunsetCourt_UIIcons_TypeInfo.interfaceOffsets[1].offset;
					if (this == null) goto LAB_0296a674;
					UVar20 = System_Collections_Generic_List<Vector2>.get_Item(this,(int)uVar12,null);
					if (lVar7 == 0) goto LAB_0296a674;
					if (*(uint *)(lVar7 + 0x18) <= uVar12) {
		LAB_0296a670:
						ThrowIndexOutOfRangeException();
					}
					fVar15 = (float)cx + 4.5 + UVar20.x * s;
					fVar14 = ((float)(cy + 0x40) + -4.5) - UVar20.y * s;
					pfVar9[-1] = fVar15;
					*pfVar9 = fVar14;
					if (*(uint *)(lVar7 + 0x18) <= uVar12) goto LAB_0296a670;
					uVar12 = uVar12 + 1;
					pfVar9 = pfVar9 + 2;
					if (fVar15 <= fVar19) {
						fVar19 = fVar15;
					}
					if (fVar18 <= fVar15) {
						fVar18 = fVar15;
					}
					if (fVar14 <= fVar17) {
						fVar17 = fVar14;
					}
					if (fVar16 <= fVar14) {
						fVar16 = fVar14;
					}
				} while (uVar10 != uVar12);
				fVar19 = fVar19 + -2.0;
				fVar18 = fVar18 + 2.0;
				fVar17 = fVar17 + -2.0;
				fVar16 = fVar16 + 2.0;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = cx;
			if (cx <= (int)(float)(int)fVar19) {
				iVar2 = (int)(float)(int)fVar19;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar3 = cx + 0x3f;
			if ((int)(float)(int)fVar18 <= cx + 0x3f) {
				iVar3 = (int)(float)(int)fVar18;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			y = cy;
			if (cy <= (int)(float)(int)fVar17) {
				y = (int)(float)(int)fVar17;
			}
			method_00 = System_Math_TypeInfo;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			iVar4 = cy + 0x3f;
			if ((int)(float)(int)fVar16 <= cy + 0x3f) {
				iVar4 = (int)(float)(int)fVar16;
			}
			if (y <= iVar4) {
				pfVar9 = (float *)(lVar7 + 0x20);
				do {
					if (iVar2 <= iVar3) {
						fVar18 = (float)y + 0.5;
						x = iVar2;
						do {
							if ((int)uVar5 < 1) {
								fVar19 = -3.4028235e+38;
							}
							else {
								if (lVar7 == 0) goto LAB_0296a674;
								fVar19 = 3.4028235e+38;
								bVar6 = false;
								uVar12 = 0;
								pfVar13 = pfVar9;
								uVar11 = uVar5 - 1;
								do {
									if ((*(uint *)(lVar7 + 0x18) <= uVar12) || (*(uint *)(lVar7 + 0x18) <= uVar11)) goto LAB_0296a670;
									lVar8 = (long)(int)uVar11;
									b.y = pfVar13[1];
									UVar20.y = pfVar9[lVar8 * 2 + 1];
									if (fVar18 < b.y == UVar20.y <= fVar18) {
										fVar16 = *pfVar13;
										fVar17 = pfVar9[lVar8 * 2];
										if ((float)x + 0.5 < fVar16 + ((fVar18 - b.y) * (fVar17 - fVar16)) / (UVar20.y - b.y)) {
											bVar6 = (bool)(bVar6 ^ 1);
										}
									}
									else {
										fVar16 = *pfVar13;
										fVar17 = *(float *)(lVar7 + lVar8 * 8 + 0x20);
									}
									p.y = fVar18;
									p.x = (float)x + 0.5;
									UVar20.x = fVar17;
									b.x = fVar16;
									fVar17 = SunsetCourt_UIIcons.SegDist(p,UVar20,b,method_00);
									uVar1 = uVar12 + 1;
									uVar11 = (uint)uVar12;
									pfVar13 = pfVar13 + 2;
									if (fVar17 <= fVar19) {
										fVar19 = fVar17;
									}
									method_00 = extraout_x0;
									uVar12 = uVar1;
								} while (uVar10 != uVar1);
								if (!bVar6) {
									fVar19 = -fVar19;
								}
							}
							fVar19 = fVar19 + 0.5;
							fVar17 = 0.0;
							if ((0.0 <= fVar19) && (fVar17 = fVar19, 1.0 < fVar19)) {
								fVar17 = 1.0;
							}
							SunsetCourt_UIIcons.Cover(cov,texW,x,y,fVar17,method);
							x = x + 1;
							method_00 = extraout_x0_00;
						} while (x <= iVar3);
					}
					y = y + 1;
				} while (y <= iVar4);
			}
			return;
		}
		LAB_0296a674:
		ThrowNullReferenceException();
	}

	private static void Arc(float[] cov, int texW, int cx, int cy, float s, float hw, Vector2 c, float radius, float a0, float a1)
	{
		int iVar1;
		float fVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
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
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		fVar13 = c.y;
		fVar2 = c.x;
		fVar17 = s * radius;
		fVar19 = s * hw;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar15 = (float)cx + 4.5;
		fVar20 = fVar15 + fVar2 * s;
		func_0x05c33a10(a0 * 0.017453292,&fStack_ac,&fStack_b0);
		func_0x05c33a10(a1 * 0.017453292,&fStack_a4,&fStack_a8);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar14 = (float)(cy + 0x40) + -4.5;
		iVar3 = (int)(float)(int)(((fVar20 - fVar17) - fVar19) + -1.0);
		iVar1 = cx;
		if (cx <= iVar3) {
			iVar1 = iVar3;
		}
		fVar11 = fVar14 - fVar13 * s;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar4 = (int)(float)(int)(fVar19 + fVar17 + fVar20 + 1.0);
		iVar3 = cx + 0x3f;
		if (iVar4 <= cx + 0x3f) {
			iVar3 = iVar4;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar5 = (int)(float)(int)(((fVar11 - fVar17) - fVar19) + -1.0);
		iVar4 = cy;
		if (cy <= iVar5) {
			iVar4 = iVar5;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar6 = (int)(float)(int)(fVar19 + fVar17 + fVar11 + 1.0);
		iVar5 = cy + 0x3f;
		if (iVar6 <= cy + 0x3f) {
			iVar5 = iVar6;
		}
		if (iVar4 <= iVar5) {
			do {
				if (iVar1 <= iVar3) {
					fVar7 = (float)iVar4 + 0.5;
					fVar10 = fVar7 - fVar11;
					fVar12 = ((fVar13 + fStack_ac * radius) * s - fVar14) + fVar7;
					fVar7 = ((fVar13 + fStack_a4 * radius) * s - fVar14) + fVar7;
					fVar12 = fVar12 * fVar12;
					iVar6 = iVar1;
					do {
						fVar18 = (float)iVar6 + 0.5;
						fVar16 = fVar18 - fVar20;
						fVar8 = (float)func_0x05c33a40(-fVar10,fVar16);
						fVar9 = fVar8 * 57.29578 - a0;
						fVar9 = fVar9 - (float)(int)(fVar9 / 360.0) * 360.0;
						fVar8 = 0.0;
						if ((0.0 <= fVar9) && (fVar8 = fVar9, 360.0 < fVar9)) {
							fVar8 = 360.0;
						}
						if ((359.9 <= a1 - a0) || (fVar8 <= a1 - a0)) {
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar8 = ABS(SQRT(fVar10 * fVar10 + fVar16 * fVar16) - fVar17);
						}
						else {
							fVar8 = fVar18 - (fVar15 + (fVar2 + fStack_b0 * radius) * s);
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								fVar8 = SQRT(fVar12 + fVar8 * fVar8);
							}
							else {
								fVar8 = SQRT(fVar12 + fVar8 * fVar8);
							}
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar18 = fVar18 - (fVar15 + (fVar2 + fStack_a8 * radius) * s);
							fVar9 = SQRT(fVar7 * fVar7 + fVar18 * fVar18);
							if (fVar9 <= fVar8) {
								fVar8 = fVar9;
							}
						}
						fVar9 = (fVar19 - fVar8) + 0.5;
						fVar8 = 0.0;
						if ((0.0 <= fVar9) && (fVar8 = fVar9, 1.0 < fVar9)) {
							fVar8 = 1.0;
						}
						SunsetCourt_UIIcons.Cover(cov,texW,iVar6,iVar4,fVar8,method);
						iVar6 = iVar6 + 1;
					} while (iVar6 <= iVar3);
				}
				iVar4 = iVar4 + 1;
			} while (iVar4 <= iVar5);
		}
		return;
	}

	private static void Disc(float[] cov, int texW, int cx, int cy, float s, Vector2 c, float radius)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		fVar11 = s * radius;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar10 = (float)cx + 4.5 + c.x * s;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = (int)(float)(int)((fVar10 - fVar11) + -1.0);
		iVar1 = cx;
		if (cx <= iVar2) {
			iVar1 = iVar2;
		}
		fVar9 = ((float)(cy + 0x40) + -4.5) - c.y * s;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar3 = (int)(float)(int)(fVar11 + fVar10 + 1.0);
		iVar2 = cx + 0x3f;
		if (iVar3 <= cx + 0x3f) {
			iVar2 = iVar3;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar4 = (int)(float)(int)((fVar9 - fVar11) + -1.0);
		iVar3 = cy;
		if (cy <= iVar4) {
			iVar3 = iVar4;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar5 = (int)(float)(int)(fVar11 + fVar9 + 1.0);
		iVar4 = cy + 0x3f;
		if (iVar5 <= cy + 0x3f) {
			iVar4 = iVar5;
		}
		for (; iVar3 <= iVar4; iVar3 = iVar3 + 1) {
			if (iVar1 <= iVar2) {
				fVar6 = ((float)iVar3 + 0.5) - fVar9;
				iVar5 = iVar1;
				do {
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar7 = ((float)iVar5 + 0.5) - fVar10;
					fVar8 = (fVar11 - SQRT(fVar6 * fVar6 + fVar7 * fVar7)) + 0.5;
					fVar7 = 0.0;
					if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
						fVar7 = 1.0;
					}
					SunsetCourt_UIIcons.Cover(cov,texW,iVar5,iVar3,fVar7,method);
					iVar5 = iVar5 + 1;
				} while (iVar5 <= iVar2);
			}
		}
		return;
	}

	private static void RoundBox(float[] cov, int texW, int cx, int cy, float s, float hw, float gx, float gy, float gw, float gh, float gr, bool filled)
	{
		int iVar1;
		MethodInfo *method_00;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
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
		float fVar17;

		method_00 = (ulong)filled;
		if (*(int *)&SunsetCourt_UIIcons_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar9 = (float)(cy + 0x40) + -4.5;
		fVar16 = (float)cx + 4.5 + s * gx;
		fVar17 = (float)cx + 4.5 + (gx + gw) * s;
		fVar14 = fVar9 - (gy + gh) * s;
		fVar9 = fVar9 - s * gy;
		fVar13 = (fVar17 - fVar16) * 0.5;
		fVar6 = (fVar9 - fVar14) * 0.5;
		fVar11 = s * hw;
		fVar7 = fVar13;
		if (fVar6 <= fVar13) {
			fVar7 = fVar6;
		}
		fVar12 = s * gr;
		if (fVar7 <= s * gr) {
			fVar12 = fVar7;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = (int)(float)(int)((fVar16 - fVar11) + -1.0);
		iVar1 = cx;
		if (cx <= iVar2) {
			iVar1 = iVar2;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar3 = (int)(float)(int)(fVar11 + fVar17 + 1.0);
		iVar2 = cx + 0x3f;
		if (iVar3 <= cx + 0x3f) {
			iVar2 = iVar3;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar4 = (int)(float)(int)((fVar14 - fVar11) + -1.0);
		iVar3 = cy;
		if (cy <= iVar4) {
			iVar3 = iVar4;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar5 = (int)(float)(int)(fVar11 + fVar9 + 1.0);
		iVar4 = cy + 0x3f;
		if (iVar5 <= cy + 0x3f) {
			iVar4 = iVar5;
		}
		if (iVar3 <= iVar4) {
			do {
				if (iVar1 <= iVar2) {
					fVar15 = fVar12 + (ABS(((float)iVar3 + 0.5) - (fVar9 + fVar14) * 0.5) - fVar6);
					fVar7 = fVar15;
					if (fVar15 <= 0.0) {
						fVar7 = 0.0;
					}
					iVar5 = iVar1;
					do {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar8 = fVar12 + (ABS(((float)iVar5 + 0.5) - (fVar16 + fVar17) * 0.5) - fVar13);
						fVar10 = fVar8;
						if (fVar8 <= 0.0) {
							fVar10 = 0.0;
						}
						if (fVar8 <= fVar15) {
							fVar8 = fVar15;
						}
						fVar8 = (float)NEON_fminnm(fVar8,0);
						fVar10 = (fVar8 + SQRT(fVar7 * fVar7 + fVar10 * fVar10)) - fVar12;
						if (filled) {
							fVar10 = 0.5 - fVar10;
						}
						else {
							fVar10 = (fVar11 - ABS(fVar10)) + 0.5;
						}
						fVar8 = 0.0;
						if ((0.0 <= fVar10) && (fVar8 = fVar10, 1.0 < fVar10)) {
							fVar8 = 1.0;
						}
						SunsetCourt_UIIcons.Cover(cov,texW,iVar5,iVar3,fVar8,method_00);
						iVar5 = iVar5 + 1;
					} while (iVar5 <= iVar2);
				}
				iVar3 = iVar3 + 1;
			} while (iVar3 <= iVar4);
		}
		return;
	}

	private static void .cctor()
	{
		long lVar1;
		undefined8 *puVar2;

		lVar1 = func_0x02614ff8(string___TypeInfo,100);
		if (lVar1 != 0) {
			if (*(int *)(lVar1 + 0x18) != 0) {
				puVar2 = (undefined8 *)(lVar1 + 0x20);
				*puVar2 = "P 3 11 12 3.5 21 11; P 5.5 9 5.5 20 18.5 20 18.5 9; P 10 20 10 14.5 14 14.5 14 20";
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

