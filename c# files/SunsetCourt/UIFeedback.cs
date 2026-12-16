// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class UIFeedback // TypeDefIndex: 2664
{
	// Fields
	public static VRPlayerRig Rig; // 0x0
	public static bool LeftHand; // 0x8
	private static float lastHover; // 0xC
	private static float lastClick; // 0x10

	// Methods

	private static void Play(Sound s, float volume, float pitch = 1)
	{
		bool bVar1;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		long lVar2;
		float fVar3;
		float fVar4;

		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 =  func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		fVar3 = SunsetCourt_GameSettings.get_UiVolume(method_01);
		fVar3 = fVar3 * volume;
		if (fVar3 <= 0.002) {
			return;
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		SunsetCourt_Sfx.Fire(x,s,fVar3,pitch,method_02);
		fVar4 = 0.0;
		if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (x != null) {
			lVar2 = x.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(x,0);
			}
			if (pcRam00000000063b7a68 == (code *)0x0) {
				pcRam00000000063b7a68 = (code *)func_0x02614fa0(&UNK_01156375 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam00000000063b7a68)(fVar4,lVar2);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private static void Buzz(float amp, float dur)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		Il2CppClass *pIVar2;
		float amplitude;

		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						amplitude = 0.0;
						if ((0.0 <= amp) && (amplitude = amp, 1.0 < amp)) {
							amplitude = 1.0;
						}
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,amplitude,dur);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static float RetroGain(Sound s)
	{
		return 1.0;
	}

	public static void Hover()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar2;
		float fVar3;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (0.035 <= fVar3 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc) {
			fVar3 = UnityEngine_Time.get_unscaledTime();
			*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc = fVar3;
			SunsetCourt_UIFeedback.Play(0x1d,0.16,1.0,method_01);
			pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
			if (bVar1) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar1) {
					pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.08,0.01);
					}
					return;
				}
			}
			return;
		}
		return;
	}

	public static void Press()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.3,0.018);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Click(Sound s = 9, float volume = 0.45)
	{
		bool bVar1;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *method_02;
		long lVar2;
		float fVar3;
		float fVar4;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (fVar3 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets[1].interfaceType < 0.03)
		{
			return;
		}
		fVar3 = UnityEngine_Time.get_unscaledTime();
		*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets[1].interfaceType = fVar3;
		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 = func_0x02615088();
		}
		fVar3 = SunsetCourt_GameSettings.get_UiVolume(method_01);
		fVar3 = fVar3 * volume;
		if (fVar3 <= 0.002) {
			return;
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		SunsetCourt_Sfx.Fire(x,s,fVar3,1.0,method_02);
		fVar4 = 0.0;
		if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (x != null) {
			lVar2 = x.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(x,0);
			}
			if (pcRam00000000063b7a68 == (code *)0x0) {
				pcRam00000000063b7a68 = (code *)func_0x02614fa0(&UNK_01156375 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam00000000063b7a68)(fVar4,lVar2);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	public static void Tab()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *in_x1;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(0x2c,0.42,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.22,0.02);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Back()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *in_x1;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(0x2d,0.4,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.18,0.02);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Toggle(bool on)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		Il2CppClass *pIVar2;
		float pitch;

		pitch = 1.0;
		if (!on) {
			pitch = 0.86;
		}
		SunsetCourt_UIFeedback.Play(0x1e,0.42,pitch,method);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.25,0.02);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Equip()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *in_x1;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(0x2e,0.5,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.35,0.03);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Success()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *in_x1;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(10,0.32,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.45,0.05);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Error()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *in_x1;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(0xc,0.3,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.55,0.06);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Notify()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		SunsetCourt_VRPlayerRig_o *this;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Il2CppClass *pIVar2;

		SunsetCourt_UIFeedback.Play(0x2f,0.5,1.0,in_x1);
		pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			method_00 = SunsetCourt_GameSettings_TypeInfo;
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
			if (bVar1) {
				this =  SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
				if (this != null) {
					SunsetCourt_VRPlayerRig.Haptic(this,true,0.3,0.05,method_01);
					pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar2 != null) {
						if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.3,0.05);
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Open()
	{
		bool bVar1;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *method_02;
		long lVar2;
		float fVar3;
		float fVar4;

		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 = func_0x02615088();
		}
		fVar3 = SunsetCourt_GameSettings.get_UiVolume(method_01);
		fVar3 = fVar3 * 0.32;
		if (fVar3 <= 0.002) {
			return;
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		SunsetCourt_Sfx.Fire(x,0x1f,fVar3,1.0,method_02);
		fVar4 = 0.0;
		if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (x != null) {
			lVar2 = x.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(x,0);
			}
			if (pcRam00000000063b7a68 == (code *)0x0) {
				pcRam00000000063b7a68 = (code *)func_0x02614fa0(&UNK_01156375 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam00000000063b7a68)(fVar4,lVar2);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	public static void Close()
	{
		bool bVar1;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *method_02;
		long lVar2;
		float fVar3;
		float fVar4;

		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 = func_0x02615088();
		}
		fVar3 = SunsetCourt_GameSettings.get_UiVolume(method_01);
		fVar3 = fVar3 * 0.3;
		if (fVar3 <= 0.002) {
			return;
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		SunsetCourt_Sfx.Fire(x,0x20,fVar3,1.0,method_02);
		fVar4 = 0.0;
		if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
			fVar4 = 1.0;
		}
		if (x != null) {
			lVar2 = x.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(x,0);
			}
			if (pcRam00000000063b7a68 == (code *)0x0) {
				pcRam00000000063b7a68 = (code *)func_0x02614fa0(&UNK_01156375 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam00000000063b7a68)(fVar4,lVar2);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	public static void Slider()
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar2;
		float fVar3;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (0.05 <= fVar3 - *(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc) {
			fVar3 = UnityEngine_Time.get_unscaledTime();
			*(float *)&SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.field_0xc = fVar3;
			SunsetCourt_UIFeedback.Play(0x21,0.14,1.25,method_01);
			pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
			if (bVar1) {
				method_00 = SunsetCourt_GameSettings_TypeInfo;
				if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
				if (bVar1) {
					pIVar2 = SunsetCourt_UIFeedback_TypeInfo.interfaceOffsets.interfaceType;
					if ((*(char *)&pIVar2.vtable[7].methodPtr != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.06,0.008);
					}
					return;
				}
			}
			return;
		}
		return;
	}
}

