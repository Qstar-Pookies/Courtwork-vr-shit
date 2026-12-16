// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GroundMove // TypeDefIndex: 2139
{
	// Methods

	public static float StickSpeed(GameFeel f, float deflection, bool sprint)
	{
		float fVar1;
		float fVar2;

		if (0.0 <= deflection) {
			fVar1 = 1.0;
			if (deflection <= 1.0) {
				fVar1 = deflection;
			}
			if (!sprint) {
				if (0.5 < fVar1) {
					if (f != null) {
						fVar2 = fVar1 + -0.5 + fVar1 + -0.5;
						fVar1 = 0.0;
						if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
							fVar1 = 1.0;
						}
						return f.walkSpeed + (f.jogSpeed - f.walkSpeed) * fVar1;
					}
					goto LAB_02a9ff00;
				}
				goto LAB_02a9fee8;
			}
		}
		else {
			fVar1 = 0.0;
			if (!sprint) {
		LAB_02a9fee8:
				if (f == null) goto LAB_02a9ff00;
				fVar1 = fVar1 + fVar1;
				fVar2 = f.walkSpeed;
				goto LAB_02a9fef4;
			}
		}
		if (f == null) {
		LAB_02a9ff00:
			ThrowNullReferenceException();
		}
		fVar2 = f.sprintSpeed;
		LAB_02a9fef4:
		return fVar1 * fVar2;
	}

	public static float DirectionScale(GameFeel f, Vector2 stickDir)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar2 = stickDir.y;
		fVar5 = stickDir.x;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar3 = SQRT(fVar5 * fVar5 + fVar2 * fVar2);
		fVar1 = 1.0;
		if (0.0001 <= fVar3) {
			if (0.0 <= fVar2 / fVar3) {
				fVar6 = 1.0;
				if (f == null) goto LAB_02aa0004;
			}
			else {
				if (f == null) {
		LAB_02aa0004:
					ThrowNullReferenceException();
				}
				fVar6 = 0.05;
				if (0.05 <= f.backwardSpeedScale) {
					fVar6 = f.backwardSpeedScale;
				}
			}
			fVar4 = 0.05;
			if (0.05 <= f.sidewaysSpeedScale) {
				fVar4 = f.sidewaysSpeedScale;
			}
			fVar6 = (fVar2 / fVar3) / fVar6;
			fVar4 = (fVar5 / fVar3) / fVar4;
			fVar5 = fVar6 * fVar6 + fVar4 * fVar4;
			if (1e-06 < fVar5) {
				fVar5 = 1.0 / SQRT(fVar5);
				fVar1 = 1.0;
				if (fVar5 <= 1.0) {
					fVar1 = fVar5;
				}
			}
		}
		return fVar1;
	}

	public static float Accel(GameFeel f, float speed, float targetSpeed)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar3 = 1.0;
		if (0.001 < targetSpeed) {
			fVar1 = speed / targetSpeed;
			fVar3 = 0.0;
			if ((0.0 <= fVar1) && (fVar3 = fVar1, 1.0 < fVar1)) {
				fVar3 = 1.0;
			}
		}
		if (f != null) {
			fVar1 = fVar3;
			if (1.0 < fVar3) {
				fVar1 = 1.0;
			}
			fVar2 = 0.0;
			if (0.0 <= fVar3) {
				fVar2 = fVar1;
			}
			return f.acceleration * ((f.accelerationAtTopSpeed + -1.0) * fVar2 + 1.0);
		}
		ThrowNullReferenceException();
	}

	public static float Traction(GameFeel f, float speed)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		if (f != null) {
			fVar2 = f.sprintSpeed * 1.42;
			fVar3 = f.jogSpeed * 1.42;
			fVar1 = 0.5;
			if (0.5 <= fVar2) {
				fVar1 = fVar2;
			}
			fVar2 = 0.0;
			if (((fVar3 != fVar1) && (fVar1 = (speed - fVar3) / (fVar1 - fVar3), 0.0 <= fVar1)) && (fVar2 = 1.0, fVar1 <= 1.0)) {
				fVar2 = fVar1;
			}
			return f.cutBraking * ((f.sprintTraction + -1.0) * fVar2 + 1.0);
		}
		ThrowNullReferenceException();
	}

	public static Vector3 Ground(GameFeel f, Vector3 planar, Vector3 target, Vector3 facing, float accelScale, ref float slideLeft, float dt)
	{
		char cVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar2;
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
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		float in_stack_00000018;

		fVar16 = target.z;
		fVar18 = target.y;
		fVar17 = target.x;
		fVar5 = planar.z;
		fVar3 = planar.y;
		fVar2 = planar.x;
		method_00 = slideLeft;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		cVar1 = cRam000000000639d598;
		fVar19 = SQRT(fVar5 * fVar5 + fVar2 * fVar2 + fVar3 * fVar3);
		fVar13 = fVar16 * fVar16 + fVar17 * fVar17 + fVar18 * fVar18;
		if (1e-06 <= fVar13) {
			*slideLeft = f.maxStoppingDistance;
			if (cVar1 == '\0') {
				func_0x02614fd4(&System_Math_TypeInfo);
				cRam000000000639d598 = '\x01';
				method_00 = extraout_x1_01;
			}
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_00 = extraout_x1_02;
			}
			fVar13 = SQRT(fVar13);
			if (0.05 <= fVar19) {
				fVar15 = fVar2 / fVar19;
				fVar11 = fVar3 / fVar19;
				fVar12 = fVar5 / fVar19;
				fVar14 = (fVar16 - fVar5) * fVar12 + (fVar17 - fVar2) * fVar15 + (fVar18 - fVar3) * fVar11;
				fVar9 = SunsetCourt_GroundMove.Traction(f,fVar19,method_00);
				fVar6 = fVar14;
				if (0.0 <= fVar14) {
					fVar13 = SunsetCourt_GroundMove.Accel(f,fVar19,fVar13,method_01);
					fVar13 = fVar13 * dt * in_stack_00000018;
					if (fVar13 <= fVar14) {
						fVar6 = fVar13;
					}
				}
				else {
					fVar13 = (fVar16 * fVar12 + fVar17 * fVar15 + fVar18 * fVar11) / fVar13;
					fVar10 = facing.z * fVar12 + facing.x * fVar15 + facing.y * fVar11;
					fVar4 = 0.0;
					if (0.0 <= fVar10) {
						fVar4 = fVar10;
					}
					fVar10 = 1.0;
					if (0.25 < facing.z * facing.z + facing.x * facing.x + facing.y * facing.y) {
						fVar10 = fVar4;
					}
					fVar4 = 0.0;
					if (fVar13 <= -0.0) {
						fVar4 = -fVar13;
					}
					fVar7 = (fVar13 + -0.7) / -0.7;
					fVar19 = f.groundDeceleration + fVar19 * f.groundFriction;
					fVar13 = 1.0;
					if (fVar7 <= 1.0) {
						fVar13 = fVar7;
					}
					fVar8 = 0.0;
					if (0.0 <= fVar7) {
						fVar8 = fVar13;
					}
					fVar13 = -((fVar19 + (fVar9 * (fVar10 * fVar4 * f.directionChangeResistance * -0.5 + 1.0) - fVar19) * fVar8) * in_stack_00000018);
					if (fVar14 <= fVar13) {
						fVar6 = fVar13;
					}
				}
				fVar9 = fVar9 * in_stack_00000018;
				fVar18 = (fVar18 - fVar3) - fVar11 * fVar14;
				fVar17 = (fVar17 - fVar2) - fVar15 * fVar14;
				fVar16 = (fVar16 - fVar5) - fVar12 * fVar14;
				fVar13 = fVar16 * fVar16 + fVar17 * fVar17 + fVar18 * fVar18;
				if (fVar9 * fVar9 < fVar13) {
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar13 = SQRT(fVar13);
					fVar17 = (fVar17 / fVar13) * fVar9;
					fVar18 = (fVar18 / fVar13) * fVar9;
					fVar16 = (fVar16 / fVar13) * fVar9;
				}
				fVar17 = fVar2 + fVar15 * fVar6 + fVar17;
				fVar18 = fVar3 + fVar11 * fVar6 + fVar18;
				fVar16 = fVar5 + fVar12 * fVar6 + fVar16;
			}
			else {
				fVar13 = SunsetCourt_GroundMove.Accel(f,fVar19,fVar13,method_00);
				fVar15 = fVar17 - fVar2;
				fVar6 = fVar18 - fVar3;
				fVar9 = fVar16 - fVar5;
				fVar19 = fVar9 * fVar9 + fVar15 * fVar15 + fVar6 * fVar6;
				if ((fVar19 != 0.0) && ((fVar13 = fVar13 * dt * in_stack_00000018, fVar13 < 0.0 || (fVar13 * fVar13 < fVar19)))) {
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar19 = SQRT(fVar19);
					fVar17 = fVar2 + (fVar15 / fVar19) * fVar13;
					fVar18 = fVar3 + (fVar6 / fVar19) * fVar13;
					fVar16 = fVar5 + (fVar9 / fVar19) * fVar13;
				}
			}
		}
		else {
			UVar20 = SunsetCourt_GroundMove.Coast(f,planar,fVar19,slideLeft,in_stack_00000018,method);
			fVar16 = UVar20.z;
			fVar18 = UVar20.y;
			fVar17 = UVar20.x;
		}
		UVar20.y = fVar18;
		UVar20.x = fVar17;
		UVar20.z = fVar16;
		return UVar20;
	}

	public static float CoastDecel(GameFeel f, float speed)
	{
		if (f != null) {
			return f.groundDeceleration + f.groundFriction * speed;
		}
		ThrowNullReferenceException();
	}

	private static Vector3 Coast(GameFeel f, Vector3 planar, float speed, ref float slideLeft, float dt)
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		if (speed < 0.0001) {
			pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar2 = *(float *)&pIVar1.interfaceType;
			fVar3 = *(float *)((long)&pIVar1.interfaceType + 4);
			fVar4 = (float)pIVar1.offset;
			goto LAB_02aa071c;
		}
		fVar3 = 0.0;
		fVar6 = *slideLeft;
		fVar2 = 0.1;
		if (0.1 <= f.groundDeceleration) {
			fVar2 = f.groundDeceleration;
		}
		fVar4 = 0.0;
		if (0.0 <= f.groundFriction) {
			fVar4 = f.groundFriction;
		}
		if (fVar6 <= 0.001) {
		LAB_02aa06ac:
			if (fVar4 <= 0.0001) goto LAB_02aa06d8;
			fVar3 = (float)func_0x05c33a20(-(fVar4 * dt));
			fVar2 = (fVar2 / fVar4 + speed) * fVar3 - fVar2 / fVar4;
		}
		else {
			if (0.0 < speed) {
				if (0.0001 <= fVar4) {
					fVar3 = (float)func_0x05c33b70((fVar4 * speed) / fVar2 + 1.0);
					fVar3 = speed / fVar4 - (fVar2 / (fVar4 * fVar4)) * fVar3;
				}
				else {
					fVar3 = (speed * speed) / (fVar2 + fVar2);
				}
			}
			if (fVar3 <= fVar6) goto LAB_02aa06ac;
			fVar2 = (speed * speed) / (fVar6 + fVar6);
		LAB_02aa06d8:
			fVar2 = speed - fVar2 * dt;
		}
		fVar4 = 0.0;
		if (0.0 <= fVar2) {
			fVar4 = fVar2;
		}
		fVar3 = fVar4 / speed;
		fVar6 = fVar6 + (fVar4 + speed) * -0.5 * dt;
		fVar4 = planar.z * fVar3;
		fVar5 = 0.0;
		if (0.0 <= fVar6) {
			fVar5 = fVar6;
		}
		fVar2 = planar.x * fVar3;
		fVar3 = planar.y * fVar3;
		*slideLeft = fVar5;
		LAB_02aa071c:
		UVar7.y = fVar3;
		UVar7.x = fVar2;
		UVar7.z = fVar4;
		return UVar7;
	}

	public static float StopDistance(GameFeel f, float speed)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		if (f != null) {
			fVar2 = 0.0;
			if (0.0 < speed) {
				fVar2 = f.groundFriction;
				fVar3 = f.groundDeceleration;
				if (0.0001 <= fVar2) {
					fVar1 = (float)func_0x05c33b70((fVar2 * speed) / fVar3 + 1.0);
					fVar2 = speed / fVar2 - (fVar3 / (fVar2 * fVar2)) * fVar1;
				}
				else {
					fVar2 = (speed * speed) / (fVar3 + fVar3);
				}
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	private static float StopDistance(float a, float k, float v)
	{
		float fVar1;

		fVar1 = 0.0;
		if (0.0 < v) {
			if (0.0001 <= k) {
				fVar1 = (float)func_0x05c33b70((k * v) / a + 1.0);
				fVar1 = v / k - (a / (k * k)) * fVar1;
			}
			else {
				fVar1 = (v * v) / (a + a);
			}
		}
		return fVar1;
	}

	public static Vector3 Air(GameFeel f, Vector3 planar, Vector3 target, float takeoffSpeed, float speedScale, float dt)
	{
		char cVar1;
		long lVar2;
		MethodInfo *extraout_x1;
		uint uVar3;
		long lVar4;
		float *pfVar5;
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
		UnityEngine_Vector3_o UVar18;

		fVar11 = target.z;
		fVar9 = target.y;
		fVar7 = target.x;
		fVar12 = planar.z;
		fVar10 = planar.y;
		fVar8 = planar.x;
		if (fVar11 * fVar11 + fVar7 * fVar7 + fVar9 * fVar9 < 1e-06) {
		LAB_02aa0aec:
			UVar18.y = fVar10;
			UVar18.x = fVar8;
			UVar18.z = fVar12;
			return UVar18;
		}
		if (f != null) {
			fVar6 = f.acceleration;
			fVar14 = f.airControl;
			fVar13 = fVar7 - fVar8;
			fVar17 = fVar9 - fVar10;
			fVar16 = fVar11 - fVar12;
			fVar15 = fVar16 * fVar16 + fVar13 * fVar13 + fVar17 * fVar17;
			if ((fVar15 != 0.0) && ((fVar6 = fVar6 * fVar14 * dt, fVar6 < 0.0 || (fVar6 * fVar6 < fVar15))))
			{
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar15 = SQRT(fVar15);
				fVar7 = fVar8 + (fVar13 / fVar15) * fVar6;
				fVar9 = fVar10 + (fVar17 / fVar15) * fVar6;
				fVar11 = fVar12 + (fVar16 / fVar15) * fVar6;
			}
			lVar2 = func_0x02614ff8(float___TypeInfo,3);
			if (lVar2 != 0) {
				if ((*(int *)(lVar2 + 0x18) != 0) && (*(float *)(lVar2 + 0x20) = takeoffSpeed, cVar1 = cRam000000000639d598, *(int *)(lVar2 + 0x18) != 1)) {
					*(float *)(lVar2 + 0x24) = f.airDriftSpeed * speedScale;
					if (cVar1 == '\0') {
						func_0x02614fd4(&System_Math_TypeInfo);
						cRam000000000639d598 = '\x01';
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					uVar3 = (uint)*(ulong *)(lVar2 + 0x18);
					if (2 < uVar3) {
						fVar6 = *(float *)(lVar2 + 0x20);
						*(float *)(lVar2 + 0x28) = SQRT(fVar12 * fVar12 + fVar8 * fVar8 + fVar10 * fVar10);
						if (1 < (int)uVar3) {
							lVar4 = (*(ulong *)(lVar2 + 0x18) & 0xffffffff) - 1;
							pfVar5 = (float *)(lVar2 + 0x24);
							do {
								fVar12 = *pfVar5;
								if (*pfVar5 <= fVar6) {
									fVar12 = fVar6;
								}
								fVar6 = fVar12;
								lVar4 = lVar4 + -1;
								pfVar5 = pfVar5 + 1;
							} while (lVar4 != 0);
						}
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar14 = SQRT(fVar7 * fVar7 + fVar9 * fVar9 + fVar11 * fVar11);
						fVar12 = fVar11;
						fVar10 = fVar9;
						fVar8 = fVar7;
						if (fVar6 < fVar14) {
							fVar6 = fVar6 / fVar14;
							fVar8 = fVar7 * fVar6;
							fVar10 = fVar9 * fVar6;
							fVar12 = fVar11 * fVar6;
						}
						goto LAB_02aa0aec;
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	public static float AirShotPower(GameFeel f, Vector3 shotDirFlat, Vector3 bodyVelFlat)
	{
		long lVar1;
		long lVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		float fVar3;
		float fVar4;
		Il2CppClass *pIVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar4 = bodyVelFlat.z;
		fVar7 = bodyVelFlat.x;
		fVar6 = shotDirFlat.z;
		fVar3 = shotDirFlat.x;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (f != null) {
			fVar10 = SQRT(fVar7 * fVar7 + fVar4 * fVar4);
			fVar8 = 1.0;
			if ((f.airShotMinSpeed < fVar10) && (fVar9 = fVar3 * fVar3 + fVar6 * fVar6, 1e-06 <= fVar9)) {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088(System_Math_TypeInfo,method);
				}
				fVar9 = SQRT(fVar9);
				if (fVar9 <= 1e-05) {
					pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
					fVar6 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
				}
				else {
					pIVar5 = CONCAT44(0.0 / fVar9,fVar3 / fVar9);
					fVar6 = fVar6 / fVar9;
				}
				fVar8 = (fVar4 / fVar10) * fVar6 + (fVar7 / fVar10) * SUB84(pIVar5,0) + (0.0 / fVar10) * (float)((ulong)pIVar5 >> 0x20);
				fVar3 = ((0.0 / fVar10) * 0.0 + fVar6 * (fVar7 / fVar10)) - (fVar4 / fVar10) * SUB84(pIVar5,0);
				fVar6 = f.airShotMinSpeed;
				lVar1 = 0xe0;
				if (fVar8 <= 0.0) {
					lVar1 = 0xe4;
				}
				lVar2 = 0xec;
				if (fVar3 <= 0.0) {
					lVar2 = 0xe8;
				}
				fVar7 = fVar6 + 0.01;
				if (fVar6 + 0.01 <= f.airShotFullSpeed) {
					fVar7 = f.airShotFullSpeed;
				}
				fVar4 = 0.0;
				if (((fVar6 != fVar7) && (fVar6 = (fVar10 - fVar6) / (fVar7 - fVar6), 0.0 <= fVar6)) && (fVar4 = fVar6, 1.0 < fVar6)) {
					fVar4 = 1.0;
				}
				fVar6 = f.airShotMaxAdjust;
				fVar4 = (fVar8 * fVar8 * (*(float *)((long)&f.klass + lVar1) + -1.0) + fVar3 * fVar3 * (*(float *)((long)&f.klass + lVar2) + -1.0)) * fVar4;
				fVar8 = -fVar6;
				if ((-fVar6 <= fVar4) && (fVar8 = fVar4, fVar6 < fVar4)) {
					fVar8 = fVar6;
				}
				fVar8 = fVar8 + 1.0;
			}
			return fVar8;
		}
		ThrowNullReferenceException();
	}
}

