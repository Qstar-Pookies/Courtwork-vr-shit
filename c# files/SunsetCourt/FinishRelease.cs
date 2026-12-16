// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct FinishRelease.Samples // TypeDefIndex: 2000
{
	// Fields
	public Vector3[] hand; // 0x0
	public Vector3[] rig; // 0x8
	public float[] time; // 0x10
	public float[] grip; // 0x18
	public int head; // 0x20
	public int count; // 0x24

	// Properties
	public int N { get; }
	public float Now { get; }

	// Methods

	public int get_N()
	{
		if (this.time != null) {
			return (int)this.time.Length;
		}
		ThrowNullReferenceException();
	}

	public int At(int back)
	{
		int iVar1;
		int iVar2;
		int iVar3;

		if (this.time != null) {
			iVar2 = (int)this.time.Length;
			iVar1 = (this.head - back) + iVar2;
			iVar3 = 0;
			if (iVar2 != 0) {
				iVar3 = iVar1 / iVar2;
			}
			return iVar1 - iVar3 * iVar2;
		}
		ThrowNullReferenceException();
	}

	public float get_Now()
	{
		System_Single_array *pSVar1;

		pSVar1 = this.time;
		if ((uint)this.head < (uint)pSVar1.Length) {
			return pSVar1[this.head];
		}
		ThrowIndexOutOfRangeException();
	}
}

// Namespace: SunsetCourt
public static class FinishRelease // TypeDefIndex: 2001
{
	// Fields
	public const float FirmGrip = 0.55;
	public const float MaxOpenTime = 0.12;
	public const float SeparationLag = 0.01;
	public const float PeakBefore = 0.1;
	public const float PeakAfter = 0.015;
	public const float SlopeWindow = 0.045;

	// Methods

	public static float IntentTime(in FinishRelease.Samples s)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		System_Single_array *pSVar7;
		int iVar8;
		System_Single_array *pSVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		SunsetCourt_FinishRelease_Samples_o SStack_40;

		SStack_40.rig = s.rig;
		SStack_40.hand = s.hand;
		SStack_40.grip = s.grip;
		SStack_40.time = s.time;
		SStack_40.head = s.head;
		SStack_40.count = s.count;
		fVar10 = SunsetCourt_FinishRelease_Samples.get_Now(&SStack_40,method);
		if (s.count < 1) {
			return fVar10;
		}
		iVar8 = 0;
		do {
			SStack_40.rig = s.rig;
			SStack_40.hand = s.hand;
			SStack_40.grip = s.grip;
			SStack_40.time = s.time;
			SStack_40.head = s.head;
			SStack_40.count = s.count;
			if ((SStack_40.time == null) || (pSVar7 = s.time, pSVar7 == null)) {
		LAB_029fa444:
				ThrowNullReferenceException();
			}
			iVar6 = (int)(SStack_40.time).Length;
			iVar1 = iVar8 + SStack_40.head + iVar6;
			iVar5 = 0;
			if (iVar6 != 0) {
				iVar5 = iVar1 / iVar6;
			}
			uVar4 = iVar1 - iVar5 * iVar6;
			uVar2 = (uint)pSVar7.Length;
			if (uVar2 <= uVar4) goto LAB_029fa448;
			fVar11 = pSVar7[(int)uVar4];
			if (0.25 < fVar10 - fVar11) {
				return fVar10;
			}
			pSVar9 = s.grip;
			if (pSVar9 == null) goto LAB_029fa444;
			uVar3 = (uint)pSVar9.Length;
			if (uVar3 <= uVar4) {
		LAB_029fa448:
				ThrowIndexOutOfRangeException();
			}
			fVar13 = pSVar9[(int)uVar4];
			if (0.55 <= fVar13) {
				if (iVar8 == 0) {
					return fVar10;
				}
				SStack_40.rig = s.rig;
				SStack_40.hand = s.hand;
				SStack_40.grip = s.grip;
				SStack_40.time = s.time;
				SStack_40.head = s.head;
				SStack_40.count = s.count;
				if (SStack_40.time == null) goto LAB_029fa444;
				iVar1 = (int)(SStack_40.time).Length;
				iVar8 = SStack_40.head + iVar8 + iVar1 + 1;
				iVar6 = 0;
				if (iVar1 != 0) {
					iVar6 = iVar8 / iVar1;
				}
				uVar4 = iVar8 - iVar6 * iVar1;
				if (uVar4 < uVar3) {
					fVar12 = fVar13 - pSVar9[(int)uVar4];
					if (fVar12 <= 0.0001) {
						fVar12 = 0.0001;
					}
					fVar12 = (fVar13 + -0.55) / fVar12;
					fVar13 = 0.0;
					if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
						fVar13 = 1.0;
					}
					if (uVar4 < uVar2) {
						fVar12 = 0.0;
						if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
							fVar12 = 1.0;
						}
						fVar11 = fVar11 + (pSVar7[(int)uVar4] - fVar11) * fVar12;
						if (0.12 < fVar10 - fVar11) {
							return fVar10;
						}
						fVar11 = fVar11 + 0.01;
						if (fVar10 < fVar11) {
							return fVar10;
						}
						return fVar11;
					}
				}
				goto LAB_029fa448;
			}
			iVar8 = iVar8 + -1;
			if (-s.count == iVar8) {
				return fVar10;
			}
		} while( true );
	}

	public static bool Slope(in FinishRelease.Samples s, float tEnd, float window, out Vector3 v)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		System_Single_array *pSVar7;
		int iVar8;
		int iVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Vector3_array *pUVar11;
		float fVar12;
		Il2CppClass *pIVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		Il2CppClass *pIVar17;
		float fVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;

		fVar14 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
		*(Il2CppClass **)v = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
		v.z = fVar14;
		iVar5 = s.count;
		if (0 < iVar5) {
			pSVar7 = s.time;
			if (pSVar7 == null) {
		LAB_029fa6e4:
				ThrowNullReferenceException(s,v,method);
			}
			fVar16 = 0.0;
			uVar1 = (uint)pSVar7.Length;
			iVar6 = 0;
			fVar15 = (tEnd - window) + -0.0001;
			pIVar13 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fVar12 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			iVar8 = s.head + uVar1;
			fVar14 = fVar12;
			pIVar17 = pIVar13;
			iVar9 = iVar5;
			do {
				iVar4 = 0;
				if (uVar1 != 0) {
					iVar4 = iVar8 / (int)uVar1;
				}
				uVar3 = iVar8 - iVar4 * uVar1;
				if (uVar1 <= uVar3) goto LAB_029fa6e0;
				fVar18 = pSVar7[(int)uVar3];
				if (fVar18 <= tEnd + 0.0001) {
					if (fVar18 < fVar15) break;
					pUVar10 = s.hand;
					if (pUVar10 == null) goto LAB_029fa6e4;
					if ((uint)pUVar10.Length <= uVar3) goto LAB_029fa6e0;
					pUVar11 = s.rig;
					if (pUVar11 == null) goto LAB_029fa6e4;
					uVar2 = (uint)pUVar11.Length;
					method = (ulong)uVar2;
					if (uVar2 <= uVar3) goto LAB_029fa6e0;
					fVar16 = fVar16 + fVar18;
					iVar6 = iVar6 + 1;
					uVar19 = pUVar10[(int)uVar3].x;
					uVar22 = pUVar10[(int)uVar3].y;
					uVar25 = pUVar11[(int)uVar3].x;
					uVar26 = pUVar11[(int)uVar3].y;
					pIVar17 =  CONCAT44((float)((ulong)pIVar17 >> 0x20) + ((float)uVar22 - (float)uVar26), SUB84(pIVar17,0) + ((float)uVar19 - (float)uVar25));
					fVar14 = fVar14 + (pUVar10[(int)uVar3].z - pUVar11[(int)uVar3].z);
				}
				iVar9 = iVar9 + -1;
				iVar8 = iVar8 + -1;
			} while (iVar9 != 0);
			if ((2 < iVar6) && (0 < iVar5)) {
				pSVar7 = s.time;
				if (pSVar7 == null) goto LAB_029fa6e4;
				fVar20 = (float)iVar6;
				uVar1 = (uint)pSVar7.Length;
				iVar6 = s.head + uVar1;
				fVar18 = 0.0;
				do {
					iVar8 = 0;
					if (uVar1 != 0) {
						iVar8 = iVar6 / (int)uVar1;
					}
					uVar3 = iVar6 - iVar8 * uVar1;
					if (uVar1 <= uVar3) goto LAB_029fa6e0;
					fVar21 = pSVar7[(int)uVar3];
					if (fVar21 <= tEnd + 0.0001) {
						if (fVar21 < fVar15) break;
						pUVar10 = s.hand;
						if (pUVar10 == null) goto LAB_029fa6e4;
						if ((uint)pUVar10.Length <= uVar3) {
		LAB_029fa6e0:
							ThrowIndexOutOfRangeException();
						}
						pUVar11 = s.rig;
						if (pUVar11 == null) goto LAB_029fa6e4;
						if ((uint)pUVar11.Length <= uVar3) goto LAB_029fa6e0;
						fVar21 = fVar21 - fVar16 / fVar20;
						uVar23 = pUVar10[(int)uVar3].x;
						uVar24 = pUVar10[(int)uVar3].y;
						uVar27 = pUVar11[(int)uVar3].x;
						uVar28 = pUVar11[(int)uVar3].y;
						fVar18 = fVar18 + fVar21 * fVar21;
						pIVar13 =  CONCAT44((float)((ulong)pIVar13 >> 0x20) + (((float)uVar24 - (float)uVar28) - (float)((ulong)pIVar17 >> 0x20) / fVar20) * fVar21, SUB84(pIVar13,0) + (((float)uVar23 - (float)uVar27) - SUB84(pIVar17,0) / fVar20) * fVar21);
						fVar12 = fVar12 + fVar21 * ((pUVar10[(int)uVar3].z - pUVar11[(int)uVar3].z) - fVar14 / fVar20);
					}
					iVar5 = iVar5 + -1;
					iVar6 = iVar6 + -1;
				} while (iVar5 != 0);
				if (1e-08 <= fVar18) {
					v.z = fVar12 / fVar18;
					v.x = SUB84(pIVar13,0) / fVar18;
					v.y = (float)((ulong)pIVar13 >> 0x20) / fVar18;
					return true;
				}
			}
		}
		return false;
	}

	public static Vector3 Push(in FinishRelease.Samples s)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		int iVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		System_Single_array *pSVar9;
		float fVar10;
		int iVar11;
		int iVar12;
		float tEnd;
		float tEnd_00;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		float fStack_110;
		float fStack_10c;
		UnityEngine_Vector3_o UStack_100;
		SunsetCourt_FinishRelease_Samples_o SStack_f0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		if (2 < s.count) {
			SStack_f0.rig = s.rig;
			SStack_f0.hand = s.hand;
			SStack_f0.grip = s.grip;
			SStack_f0.time = s.time;
			SStack_f0.head = s.head;
			SStack_f0.count = s.count;
			tEnd = SunsetCourt_FinishRelease_Samples.get_Now(&SStack_f0,method);
			tEnd_00 = SunsetCourt_FinishRelease.IntentTime(s,method_00);
			bVar6 = SunsetCourt_FinishRelease.Slope(s,tEnd_00,0.1,&UStack_b0,in_x2);
			fVar19 = UStack_b0.z;
			if (bVar6) {
				fVar16 = UStack_b0.x;
				fVar18 = UStack_b0.y;
				fVar20 = UStack_b0.x * UStack_b0.x + UStack_b0.y * UStack_b0.y + UStack_b0.z * UStack_b0.z;
				if (fVar20 <= 0.01) goto LAB_029fa820;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar20 = SQRT(fVar20);
				if (fVar20 <= 1e-05) goto LAB_029fa820;
				fVar16 = fVar16 / fVar20;
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar18 = fVar18 / fVar20;
				fVar19 = fVar19 / fVar20;
				fStack_10c = *(float *)&pIVar8.interfaceType;
				fStack_110 = *(float *)((long)&pIVar8.interfaceType + 4);
				fVar20 = (float)pIVar8.offset;
			}
			else {
		LAB_029fa820:
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar16 = *(float *)&pIVar8.interfaceType;
				fVar18 = *(float *)((long)&pIVar8.interfaceType + 4);
				fVar19 = (float)pIVar8.offset;
				fStack_10c = fVar16;
				fStack_110 = fVar18;
				fVar20 = fVar19;
			}
			if (0 < s.count) {
				fVar10 = -3.4028235e+38;
				iVar11 = 0;
				bVar5 = false;
				iVar12 = 0;
				do {
					SStack_f0.rig = s.rig;
					SStack_f0.hand = s.hand;
					SStack_f0.grip = s.grip;
					SStack_f0.time = s.time;
					SStack_f0.head = s.head;
					SStack_f0.count = s.count;
					iVar2 = (int)(SStack_f0.time).Length;
					iVar1 = iVar11 + SStack_f0.head + iVar2;
					iVar4 = 0;
					if (iVar2 != 0) {
						iVar4 = iVar1 / iVar2;
					}
					uVar3 = iVar1 - iVar4 * iVar2;
					fVar13 = pSVar9[(int)uVar3];
					if (fVar13 <= tEnd_00 + 0.015) {
						if (fVar13 < tEnd_00 + -0.1) break;
						bVar7 = SunsetCourt_FinishRelease.Slope(s,fVar13,0.045,&UStack_100,in_x2);
						if (bVar7) {
							pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar17 = fVar19 - (float)pIVar8.offset;
							fVar15 = fVar18 - *(float *)((long)&pIVar8.interfaceType + 4);
							fVar13 = fVar16 - *(float *)&pIVar8.interfaceType;
							if (fVar17 * fVar17 + fVar13 * fVar13 + fVar15 * fVar15 < 9.9999994e-11) {
								fVar17 = UStack_100.z;
								fVar13 = UStack_100.x;
								fVar15 = UStack_100.y;
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar14 = SQRT(fVar13 * fVar13 + fVar15 * fVar15 + fVar17 * fVar17);
							}
							else {
								fVar14 = fVar19 * UStack_100.z + fVar16 * UStack_100.x + fVar18 * UStack_100.y;
								fVar13 = UStack_100.x;
								fVar15 = UStack_100.y;
								fVar17 = UStack_100.z;
							}
							if (fVar10 < fVar14) {
								bVar5 = true;
								fVar20 = fVar17;
								fVar10 = fVar14;
								fStack_110 = fVar15;
								fStack_10c = fVar13;
							}
						}
					}
					iVar12 = iVar12 + 1;
					iVar11 = iVar11 + -1;
				} while (iVar12 < s.count);
				if (bVar5) goto LAB_029faa58;
			}
			if (bVar6) {
				fVar20 = UStack_b0.z;
				fStack_110 = UStack_b0.y;
				fStack_10c = UStack_b0.x;
				goto LAB_029faa58;
			}
			bVar6 = SunsetCourt_FinishRelease.Slope(s,tEnd,0.09,&UStack_c0,in_x2);
			if (bVar6) {
				fVar20 = UStack_c0.z;
				fStack_110 = UStack_c0.y;
				fStack_10c = UStack_c0.x;
				goto LAB_029faa58;
			}
		}
		pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fStack_10c = *(float *)&pIVar8.interfaceType;
		fStack_110 = *(float *)((long)&pIVar8.interfaceType + 4);
		fVar20 = (float)pIVar8.offset;
		LAB_029faa58:
		UVar21.y = fStack_110;
		UVar21.x = fStack_10c;
		UVar21.z = fVar20;
		return UVar21;
	}

	public static float Weight(Vector3 p, out HoopRim rim, out float dist)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		JapanCourt_HoopRim_o *pJVar4;
		UnityEngine_Transform_o *this;
		SunsetCourt_GameFeel_o *pSVar5;
		Il2CppClass *__this_00;
		int index;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		*rim = 0x0;
		func_0x02614f88(rim,0);
		*dist = 3.4028235e+38;
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_00 != null) {
			iVar1 = *(int *)&__this_00.namespaze;
			if (0 < iVar1) {
				bVar3 = false;
				index = 0;
				do {
					pJVar4 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar2 = UnityEngine_Object.op_Equality(pJVar4,null);
					if (!bVar2) {
						if ((pJVar4 == null) || (this = UnityEngine_Component.get_transform(pJVar4), this == null)) goto LAB_029fad20;
						UVar8 = UnityEngine_Transform.get_position(this);
						fVar6 = p.y - UVar8.y;
						if ((-2.3 <= fVar6) && (fVar6 <= 1.0)) {
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar6 = p.x - UVar8.x;
							fVar7 = p.z - UVar8.z;
							fVar6 = SQRT(fVar6 * fVar6 + fVar7 * fVar7);
							if (fVar6 < *dist) {
								*dist = fVar6;
								*rim = pJVar4;
								func_0x02614f88(rim,pJVar4);
							}
						}
					}
					index = index + 1;
				} while (index < *(int *)&__this_00.namespaze);
			}
			pJVar4 = *rim;
			if ((iVar1 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(pJVar4,null);
			fVar6 = 0.0;
			if (!bVar3) {
				pSVar5 = SunsetCourt_GameFeel.get_I();
				if (pSVar5 == null) goto LAB_029fad20;
				fVar7 = pSVar5.finishNear;
				fVar6 = 0.0;
				if (((fVar7 != pSVar5.finishFar) && (fVar7 = (*dist - fVar7) / (pSVar5.finishFar - fVar7), 0.0 <= fVar7)) && (fVar6 = fVar7, 1.0 < fVar7)) {
					fVar6 = 1.0;
				}
				fVar6 = 1.0 - fVar6 * fVar6 * (3.0 - (fVar6 + fVar6));
			}
			return fVar6;
		}
		LAB_029fad20:
		ThrowNullReferenceException();
	}

	public static float Boost(float pushSpeed, float full, float soft)
	{
		SunsetCourt_GameFeel_o *pSVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		pSVar1 = SunsetCourt_GameFeel.get_I(method);
		if (full <= soft) {
			soft = full;
		}
		if (pSVar1 != null) {
			fVar2 = pSVar1.finishSoftUpTo;
			fVar3 = pSVar1.finishFullFrom;
			if (pSVar1.finishFullFrom <= fVar2 + 0.01) {
				fVar3 = fVar2 + 0.01;
			}
			if ((0.0001 <= pushSpeed) && (fVar2 < pushSpeed)) {
				if (fVar3 <= pushSpeed) {
					fVar3 = (pushSpeed - fVar3) + (fVar3 - fVar2) * 0.5;
				}
				else {
					fVar4 = (pushSpeed - fVar2) / (fVar3 - fVar2);
					fVar3 = (fVar3 - fVar2) * (fVar4 * fVar4 * fVar4 + fVar4 * fVar4 * fVar4 * fVar4 * -0.5);
				}
				soft = soft + ((full - soft) * fVar3) / pushSpeed;
			}
			return soft;
		}
		ThrowNullReferenceException();
	}
}

