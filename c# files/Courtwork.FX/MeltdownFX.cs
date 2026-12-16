// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct MeltdownFX.Strand // TypeDefIndex: 2692
{
	// Fields
	[Tooltip("Where it hangs from (local, metres).")]
	public Vector3 anchor; // 0x0
	[Tooltip("Radius where it joins the goo above (m).")]
	public float attach; // 0xC
	[Tooltip("Longest stretch before the drop snaps off (m).")]
	public float maxLength; // 0x10
	[Tooltip("Radius of the drop at its end (m).")]
	public float bulb; // 0x14
	[Tooltip("Seconds per drip.")]
	public float period; // 0x18
	[Tooltip("Phase offset (s).")]
	public float offset; // 0x1C
	[Tooltip("Seconds after the blast before it starts oozing.")]
	public float startTime; // 0x20
	[Tooltip("Hangs under the backboard: follows the backboard probe.")]
	public bool onBoard; // 0x24
}

// Namespace: 
private enum MeltdownFX.Phase // TypeDefIndex: 2693
{
	// Fields
	public int value__; // 0x0
	public const MeltdownFX.Phase Idle = 0;
	public const MeltdownFX.Phase Hold = 1;
	public const MeltdownFX.Phase Evaporate = 2;
	public const MeltdownFX.Phase Fading = 3;
	public const MeltdownFX.Phase Done = 4;
}

// Namespace: Courtwork.FX
[DisallowMultipleComponent]
public sealed class MeltdownFX : MonoBehaviour, IHoopFX, ICourtFX // TypeDefIndex: 2694
{
	// Fields
	public const int MaxStrands = 32;
	[Header("Timing")]
	[Tooltip("Seconds from the blast until the acid starts to boil away.")]
	[SerializeField]
	[Min(0.5)]
	private float holdDuration; // 0x20
	[Tooltip("Ignore Hold Duration and keep dripping until Collapse() is called.")]
	[SerializeField]
	private bool holdUntilCollapse; // 0x24
	[Tooltip("Play automatically when the object is enabled in Play mode (off: the game calls Play() after setting the scale).")]
	[SerializeField]
	private bool playOnEnable; // 0x25
	[Tooltip("Destroy the GameObject once everything has faded (Play mode only).")]
	[SerializeField]
	private bool destroyWhenDone; // 0x26
	[Header("Placement")]
	[Tooltip("Rim height above the floor in metres, used when no floor collider is found under the hoop.")]
	[SerializeField]
	[Min(0.5)]
	private float rimHeight; // 0x28
	[Tooltip("Distance from the rim centre to the backboard face the board pieces were authored at (m).")]
	[SerializeField]
	[Min(0.1)]
	private float boardDistance; // 0x2C
	[Header("Parts (wired by Courtwork > FX > Rebuild Meltdown FX Assets)")]
	[SerializeField]
	private ParticleSystem[] blastSystems; // 0x30
	[SerializeField]
	private ParticleSystem[] loopSystems; // 0x38
	[SerializeField]
	private ParticleSystem[] evaporateSystems; // 0x40
	[SerializeField]
	private ParticleSystem dropSystem; // 0x48
	[SerializeField]
	private ParticleSystem[] allSystems; // 0x50
	[SerializeField]
	private Transform groundAnchor; // 0x58
	[SerializeField]
	private Transform boardAnchor; // 0x60
	[SerializeField]
	private Renderer coatRenderer; // 0x68
	[SerializeField]
	private Renderer netRenderer; // 0x70
	[SerializeField]
	private Renderer strandRenderer; // 0x78
	[SerializeField]
	private Renderer puddleRenderer; // 0x80
	[SerializeField]
	private Renderer boardRenderer; // 0x88
	[SerializeField]
	private Renderer boardGlow; // 0x90
	[SerializeField]
	private Renderer groundGlow; // 0x98
	[SerializeField]
	private Renderer groundShade; // 0xA0
	[SerializeField]
	private MeltdownFX.Strand[] strands; // 0xA8
	private const float CoatInTime = 0.22;
	private const float NetFlowStart = 0.04;
	private const float NetFlowTime = 0.9;
	private const float BoardSplatTime = 0.14;
	private const float BoardRunTime = 2.8;
	private const float PuddleStart = 0.36;
	private const float PuddleTime = 1.3;
	private const float EvaporateTime = 1.4;
	private const float StainFadeTime = 1.3;
	private const float MaxFadeTime = 1.8;
	private const float ClampEvery = 0.12;
	private const float Snap = 0.8;
	private const float MinLength = 0.012;
	private static readonly int DissolveId; // 0x0
	private static readonly int FlowId; // 0x4
	private static readonly int SwellId; // 0x8
	private static readonly int SpreadId; // 0xC
	private static readonly int FadeId; // 0x10
	private static readonly int StrandAId; // 0x14
	private static readonly int StrandBId; // 0x18
	private static readonly int StrandCId; // 0x1C
	private readonly List<ParticleSystem> running; // 0xB0
	private readonly Vector4[] strandA; // 0xB8
	private readonly Vector4[] strandB; // 0xC0
	private readonly Vector4[] strandC; // 0xC8
	private int[] lastSnap; // 0xD0
	private ParticleSystem.Particle[] particleBuffer; // 0xD8
	private MaterialPropertyBlock block; // 0xE0
	private MeltdownFX.Phase phase; // 0xE8
	private float phaseTime; // 0xEC
	private float age; // 0xF0
	private float evapStartAge; // 0xF4
	private float nextClamp; // 0xF8
	private float evap; // 0xFC
	private float stain; // 0x100
	private float boardShift; // 0x104
	private bool boardFound; // 0x108
	private bool manualSimulation; // 0x109
	private static bool suppressAutoPlay; // 0x20

	// Properties
	public bool IsPlaying { get; }
	public bool IsFinished { get; }
	public float Age { get; }
	public bool Ending { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(undefined1 *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[2].interfaceType = 0;
		return;
	}

	public bool get_IsPlaying()
	{
		return (this.phase & 0xfffffffbU) != 0;
	}

	public bool get_IsFinished()
	{
		return this.phase == 4;
	}

	public float get_Age()
	{
		return this.age;
	}

	public bool get_Ending()
	{
		return this.phase - 2U < 3;
	}

	public static MeltdownFX Spawn(MeltdownFX prefab, Vector3 rimCenter, Quaternion facing, float scale = 1)
	{
		MethodInfo *method_00;
		bool bVar1;
		UnityEngine_Transform_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		Courtwork_FX_MeltdownFX_o *__this_00;
		float fVar3;
		UnityEngine_Vector3_o value;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(prefab,null);
		if (bVar1) {
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Debug.LogError("MeltdownFX.Spawn: no prefab given.");
			__this_00 = 0x0;
		}
		else {
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = Method_UnityEngine_Object_Instantiate<MeltdownFX>__;
			*(undefined1 *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[2].interfaceType = 1;
			__this_00 =  UnityEngine_Object.Instantiate<__Canon>(prefab,rimCenter,facing, method_00);
			*(undefined1 *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[2].interfaceType = 0;
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar3 = 0.01;
			if (0.01 <= scale) {
				fVar3 = scale;
			}
			value.z = fVar3 * *(float *)((long)&pIVar2[1].interfaceType + 4);
			value.y = fVar3 * *(float *)&pIVar2[1].interfaceType;
			value.x = fVar3 * *(float *)&pIVar2.field_0xc;
			UnityEngine_Transform.set_localScale(this,value);
			Courtwork_FX_MeltdownFX.Restart(__this_00,false,method_01);
		}
		return __this_00;
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar6;
		ulong uVar7;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar8;
		UnityEngine_ParticleSystem_o *pUVar9;
		System_Int32_array **ppSVar10;
		long lVar11;
		UnityEngine_ParticleSystem_array *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		if (this.playOnEnable != false) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar2 = UnityEngine_Application.get_isPlaying();
			if (bVar2) {
				if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(char *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[2].interfaceType == '\0') {
					pMVar5 = 0x0;
					pSVar6 = this.running;
					UStack_48.m_ParticleSystem = 0x0;
					this.manualSimulation = false;
					if (pSVar6 != null) {
						uVar1 = pSVar6._size;
						method_01 = (ulong)uVar1;
						pSVar6._size = 0;
						pSVar6._version = pSVar6._version + 1;
						if (0 < (int)uVar1) {
							System_Array.Clear(pSVar6._items,0,uVar1);
							pMVar5 = extraout_x1_01;
						}
						this.phaseTime = 0.0;
						this.age = 0.0;
						this.phase = 1;
						this.evap = 0.0;
						this.stain = 1.0;
						Courtwork_FX_MeltdownFX.FitToCourt(this,pMVar5);
						pUVar12 = this.evaporateSystems;
						if (pUVar12 != null) {
							if ((int)pUVar12.Length < 1) {
								bVar2 = false;
							}
							else {
								bVar2 = false;
								uVar13 = 0;
								uVar7 = pUVar12.Length & 0xffffffff;
								do {
									if (uVar7 <= uVar13) goto LAB_029c6188;
									pUVar9 = pUVar12[uVar13];
									if (!bVar2) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar2 = true;
									}
									bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
									if (bVar3) {
										if (pUVar9 == null) goto LAB_029c6154;
										method_01 = 0x0;
										UnityEngine_ParticleSystem.Stop(pUVar9,true,0);
									}
									uVar1 = (uint)pUVar12.Length;
									uVar7 = (ulong)uVar1;
									uVar13 = uVar13 + 1;
								} while ((long)uVar13 < (long)(int)uVar1);
							}
							pUVar12 = this.loopSystems;
							if (pUVar12 != null) {
								if (0 < (int)pUVar12.Length) {
									uVar13 = 0;
									uVar7 = pUVar12.Length & 0xffffffff;
									do {
										if (uVar7 <= uVar13) goto LAB_029c6188;
										pUVar9 = pUVar12[uVar13];
										if (!bVar2) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = true;
										}
										bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
										if (bVar3) {
											if (pUVar9 == null) goto LAB_029c6154;
											UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar9);
											method_01 = 0x0;
											UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
											Courtwork_FX_MeltdownFX.StartSystem(this,pUVar9,method_01);
										}
										uVar1 = (uint)pUVar12.Length;
										uVar7 = (ulong)uVar1;
										uVar13 = uVar13 + 1;
									} while ((long)uVar13 < (long)(int)uVar1);
								}
								pUVar12 = this.blastSystems;
								if (pUVar12 != null) {
									if (0 < (int)pUVar12.Length) {
										uVar13 = 0;
										uVar7 = pUVar12.Length & 0xffffffff;
										do {
											if (uVar7 <= uVar13) goto LAB_029c6188;
											Courtwork_FX_MeltdownFX.StartSystem(this,pUVar12[uVar13],method_01);
											uVar1 = (uint)pUVar12.Length;
											uVar7 = (ulong)uVar1;
											uVar13 = uVar13 + 1;
										} while ((long)uVar13 < (long)(int)uVar1);
									}
									Courtwork_FX_MeltdownFX.StartSystem(this,this.dropSystem,method_01);
									if (this.strands != null) {
										pSVar4 =  func_0x02614ff8(int_.TypeInfo,(int)this.strands.Length);
										ppSVar10 = &this.lastSnap;
										*ppSVar10 = pSVar4;
										func_0x02614f88(ppSVar10,pSVar4);
										pCVar8 = this.strands;
										if (pCVar8 != null) {
											lVar11 = 0;
											pMVar5 = extraout_x1_02;
											uVar13 = 0;
											do {
												uVar1 = (uint)pCVar8.Length;
												if ((long)(int)uVar1 <= (long)uVar13) {
													Courtwork_FX_MeltdownFX.UpdateStrands(this,pMVar5);
													Courtwork_FX_MeltdownFX.ApplyVisuals(this,method_00);
													return;
												}
												if (uVar1 <= uVar13) {
		LAB_029c6188:
													ThrowIndexOutOfRangeException();
												}
												pSVar4 = *ppSVar10;
												fVar14 = *(float *)((long)&pCVar8[0].period + lVar11);
												fVar16 = *(float *)((long)&pCVar8[0].offset + lVar11);
												fVar15 = 0.05;
												if (0.05 <= fVar14) {
													fVar15 = fVar14;
												}
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
													pMVar5 = extraout_x1_04;
												}
												if (pSVar4 == null) break;
												if ((uint)pSVar4.Length <= uVar13) goto LAB_029c6188;
												lVar11 = lVar11 + 0x28;
												pSVar4[uVar13] = (int)(float)(int)(fVar16 / fVar15 + -0.8);
												pCVar8 = this.strands;
												uVar13 = uVar13 + 1;
											} while (pCVar8 != null);
										}
									}
								}
							}
						}
					}
		LAB_029c6154:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		undefined8 uVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		undefined8 extraout_x1_06;
		undefined8 extraout_x1_07;
		MethodInfo *in_x2;
		uint uVar8;
		long lVar9;
		UnityEngine_MaterialPropertyBlock_o **ppUVar10;
		longlong lVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;

		if (this.manualSimulation != false) {
			return;
		}
		fVar12 = UnityEngine_Time.get_deltaTime();
		fVar12 = (float)NEON_fminnm(fVar12,0x3dcccccd);
		method_00 = extraout_x1;
		uVar8 = this.phase;
		if ((uVar8 | 4) == 4) {
			return;
		}
		uVar14 = this.phaseTime;
		uVar16 = this.age;
		fVar15 = 0.0;
		if (0.0 <= fVar12) {
			fVar15 = fVar12;
		}
		this.phaseTime = fVar15 + (float)uVar14;
		this.age = fVar15 + (float)uVar16;
		if (this.manualSimulation == false) {
			bVar2 = true;
		LAB_029c5c50:
			if (((uVar8 & 0xfffffffe) == 2) && (fVar12 = this.age, this.nextClamp <= fVar12)) {
				fVar15 = (this.evapStartAge + 1.4 + 1.3) - fVar12;
				this.nextClamp = fVar12 + 0.12;
				fVar12 = 0.3;
				if (0.3 <= fVar15) {
					fVar12 = fVar15;
				}
				Courtwork_FX_MeltdownFX.CutLifetimes(this,fVar12,method_00);
				uVar8 = this.phase;
				method_00 = extraout_x1_03;
			}
			if (uVar8 == 3) {
				fVar15 = this.phaseTime;
				fVar13 = fVar15 / 1.3;
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
					fVar12 = 1.0;
				}
				this.stain = 1.0 - fVar12;
				if ((1.3 <= fVar15) && ((1.8 <= fVar15 || (iVar3 = Courtwork_FX_MeltdownFX.LiveParticleCount(this,method_00), method_00 = extraout_x1_05, iVar3 == 0)))) {
					this.stain = 0.0;
					this.phase = 4;
					Courtwork_FX_MeltdownFX.ApplyVisuals(this,method_00);
					if (this.destroyWhenDone == false) {
						return;
					}
					if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Application.get_isPlaying();
					if (!bVar1) {
						return;
					}
					pUVar5 = UnityEngine_Component.get_gameObject(this);
					if ((bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					uVar6 = 0;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar6 = extraout_x1_07;
					}
					lVar11 = 0;
					if (pUVar5 != null) {
						lVar11 = pUVar5.m_CachedPtr;
					}
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b9db8 == (code *)0x0) {
						pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam00000000063b9db8)(0,lVar11);
					return;
				}
			}
			else if (uVar8 == 2) {
				fVar15 = this.phaseTime / 1.4;
				fVar12 = 0.0;
				if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
					fVar12 = 1.0;
				}
				this.evap = fVar12;
				if (1.4 <= this.phaseTime) {
					this.phase = 3;
					this.phaseTime = 0.0;
					this.evap = 1.0;
				}
			}
			else if (((uVar8 == 1) && (this.holdUntilCollapse == false)) && (this.holdDuration <= this.age)) {
				Courtwork_FX_MeltdownFX.BeginEvaporate(this,method_00);
				method_00 = extraout_x1_04;
			}
			Courtwork_FX_MeltdownFX.UpdateStrands(this,method_00);
			fVar15 = this.age / 0.22;
			fVar12 = 0.0;
			if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
				fVar12 = 1.0;
			}
			fVar15 = this.evap;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar13 = 0.0;
			if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
				fVar13 = 1.0;
			}
			fVar17 = this.age;
			fVar13 = 1.0 - fVar13;
			fVar12 = (float)func_0x05c33a20(fVar17 * -6.0);
			fVar17 = (float)func_0x05c33a80(fVar17 * 24.0);
			fVar17 = fVar17 * fVar12 * 0.03;
			fVar13 = fVar13 * fVar13 * fVar13 + -1.0 + 1.0;
			fVar12 = -0.006;
			if (-0.006 <= fVar17) {
				fVar12 = fVar17;
			}
			if (fVar13 <= this.evap) {
				fVar13 = this.evap;
			}
			Courtwork_FX_MeltdownFX.SetGoo(this,this.coatRenderer,fVar13,2.0,fVar12,in_x2);
			fVar13 = (this.age + -0.04) / 0.9;
			fVar12 = 0.0;
			if ((0.0 <= fVar13) && (fVar12 = 1.0, fVar13 <= 1.0)) {
				fVar12 = fVar13;
			}
			fVar12 = 1.0 - fVar12;
			Courtwork_FX_MeltdownFX.SetGoo(this,this.netRenderer,this.evap,(1.0 - fVar12 * fVar12 * fVar12) * 1.3,0.0, in_x2);
			fVar12 = this.age;
			if (0.14 <= fVar12) {
				fVar13 = (fVar12 + -0.14) / 2.8;
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = 1.0, fVar13 <= 1.0)) {
					fVar12 = fVar13;
				}
				fVar13 = 1.0 - (1.0 - fVar12) * (1.0 - fVar12);
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
					fVar12 = 1.0;
				}
				fVar12 = fVar12 * 0.71999997 + 0.3;
			}
			else {
				fVar12 = fVar12 / 0.14;
				fVar13 = 0.0;
				if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
					fVar13 = 1.0;
				}
				fVar13 = 1.0 - fVar13;
				fVar12 = (1.0 - fVar13 * fVar13 * fVar13) * 0.3;
			}
			Courtwork_FX_MeltdownFX.SetSurface(this,this.boardRenderer,fVar12,this.evap,this.stain,in_x2);
			fVar12 = 0.0;
			if (0.36 <= this.age) {
				fVar13 = this.age + -0.36;
				fVar17 = fVar13 / 1.3;
				fVar12 = 0.0;
				if ((0.0 <= fVar17) && (fVar12 = 1.0, fVar17 <= 1.0)) {
					fVar12 = fVar17;
				}
				fVar17 = (fVar13 + -1.3) / 3.0;
				fVar12 = 1.0 - fVar12;
				fVar13 = 0.0;
				if ((0.0 <= fVar17) && (fVar13 = fVar17, 1.0 < fVar17)) {
					fVar13 = 1.0;
				}
				fVar12 = (1.0 - fVar12 * fVar12 * fVar12) + fVar13 * 0.03;
			}
			fVar15 = 1.0 - fVar15;
			Courtwork_FX_MeltdownFX.SetSurface(this,this.puddleRenderer,fVar12,this.evap,this.stain,in_x2);
			fVar18 = this.age;
			fVar17 = (float)func_0x05c33a20(fVar18 * -4.5);
			fVar18 = fVar18 / 0.05;
			fVar13 = 0.0;
			if ((0.0 <= fVar18) && (fVar13 = fVar18, 1.0 < fVar18)) {
				fVar13 = 1.0;
			}
			fVar18 = 0.0;
			if (this.boardFound != false) {
				fVar18 = 1.0;
			}
			Courtwork_FX_MeltdownFX.SetFade(this,this.boardGlow,fVar13 * (fVar15 * 0.45 + fVar17 * 1.6) * fVar18,in_x2);
			fVar13 = 0.0;
			if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
				fVar13 = 1.0;
			}
			Courtwork_FX_MeltdownFX.SetFade(this,this.groundGlow,(fVar15 * 0.75 + 0.25) * fVar13 * this.stain,in_x2);
			pUVar4 = this.groundShade;
			fVar13 = (this.age + -0.2) / 0.9;
			fVar12 = 0.0;
			if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
				fVar12 = 1.0;
			}
			fVar12 = (fVar15 * 0.55 + 0.45) * fVar12 * this.stain;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
			if (!bVar2) {
				return;
			}
			if (pUVar4 != null) {
				UnityEngine_Renderer.set_enabled(pUVar4,0.001 < fVar12);
				bVar2 = UnityEngine_Renderer.get_enabled(pUVar4);
				if (!bVar2) {
					return;
				}
				ppUVar10 = &this.block;
				pUVar7 = *ppUVar10;
				if (pUVar7 == null) {
					pUVar7 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
					UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
					*ppUVar10 = pUVar7;
					func_0x02614f88(ppUVar10,pUVar7);
					pUVar7 = *ppUVar10;
				}
				UnityEngine_Renderer.GetPropertyBlock(pUVar4,pUVar7);
				pUVar7 = *ppUVar10;
				if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pUVar7 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1]. interfaceType,fVar12);
					pUVar7 = *ppUVar10;
					if (pUVar4 == null) {
						ThrowNullReferenceException(0,pUVar7,0);
					}
					lVar9 = pUVar4.m_CachedPtr;
					if (lVar9 != 0) {
						lVar11 = 0;
						if (pUVar7 != null) {
							lVar11 = pUVar7.m_Ptr;
						}
						if (pcRam00000000063b8c98 == (code *)0x0) {
							pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam00000000063b8c98)(lVar9,lVar11);
						return;
					}
					FUN_05931ee8(pUVar4,0);
				}
			}
			ThrowNullReferenceException();
		}
		__this_00 = this.running;
		if (__this_00 != null) {
			iVar3 = 0;
			bVar2 = false;
			do {
				if (__this_00._size <= iVar3) {
					uVar8 = this.phase;
					bVar2 = !bVar2;
					goto LAB_029c5c50;
				}
				in_x2 = 0x0;
				pUVar4 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar3, 0x0);
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar1 = UnityEngine_Object.op_Implicit(pUVar4);
				method_00 = extraout_x1_01;
				if (bVar1) {
					if ((this.running == null) || (__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(this.running,iVar3, 0x0), __this_01 == null)) break;
					in_x2 = 0x0;
					UnityEngine_ParticleSystem.Simulate(__this_01,fVar15,true,false,false);
					method_00 = extraout_x1_02;
				}
				__this_00 = this.running;
				iVar3 = iVar3 + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void Play()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar6;
		ulong uVar7;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar8;
		UnityEngine_ParticleSystem_o *pUVar9;
		System_Int32_array **ppSVar10;
		long lVar11;
		UnityEngine_ParticleSystem_array *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		pMVar5 = 0x0;
		pSVar6 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = false;
		if (pSVar6 != null) {
			uVar1 = pSVar6._size;
			method_01 = (ulong)uVar1;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar6._items,0,uVar1);
				pMVar5 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.evap = 0.0;
			this.stain = 1.0;
			Courtwork_FX_MeltdownFX.FitToCourt(this,pMVar5);
			pUVar12 = this.evaporateSystems;
			if (pUVar12 != null) {
				if ((int)pUVar12.Length < 1) {
					bVar2 = false;
				}
				else {
					bVar2 = false;
					uVar13 = 0;
					uVar7 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar13) goto LAB_029c6188;
						pUVar9 = pUVar12[uVar13];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
						if (bVar3) {
							if (pUVar9 == null) goto LAB_029c6154;
							method_01 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar9,true,0);
						}
						uVar1 = (uint)pUVar12.Length;
						uVar7 = (ulong)uVar1;
						uVar13 = uVar13 + 1;
					} while ((long)uVar13 < (long)(int)uVar1);
				}
				pUVar12 = this.loopSystems;
				if (pUVar12 != null) {
					if (0 < (int)pUVar12.Length) {
						uVar13 = 0;
						uVar7 = pUVar12.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar13) goto LAB_029c6188;
							pUVar9 = pUVar12[uVar13];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
							if (bVar3) {
								if (pUVar9 == null) goto LAB_029c6154;
								UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar9);
								method_01 = 0x0;
								UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar9,method_01);
							}
							uVar1 = (uint)pUVar12.Length;
							uVar7 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					pUVar12 = this.blastSystems;
					if (pUVar12 != null) {
						if (0 < (int)pUVar12.Length) {
							uVar13 = 0;
							uVar7 = pUVar12.Length & 0xffffffff;
							do {
								if (uVar7 <= uVar13) goto LAB_029c6188;
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar12[uVar13],method_01);
								uVar1 = (uint)pUVar12.Length;
								uVar7 = (ulong)uVar1;
								uVar13 = uVar13 + 1;
							} while ((long)uVar13 < (long)(int)uVar1);
						}
						Courtwork_FX_MeltdownFX.StartSystem(this,this.dropSystem,method_01);
						if (this.strands != null) {
							pSVar4 =  func_0x02614ff8(int_.TypeInfo,(int)this.strands.Length);
							ppSVar10 = &this.lastSnap;
							*ppSVar10 = pSVar4;
							func_0x02614f88(ppSVar10,pSVar4);
							pCVar8 = this.strands;
							if (pCVar8 != null) {
								lVar11 = 0;
								pMVar5 = extraout_x1_01;
								uVar13 = 0;
								do {
									uVar1 = (uint)pCVar8.Length;
									if ((long)(int)uVar1 <= (long)uVar13) {
										Courtwork_FX_MeltdownFX.UpdateStrands(this,pMVar5);
										Courtwork_FX_MeltdownFX.ApplyVisuals(this,method_00);
										return;
									}
									if (uVar1 <= uVar13) {
		LAB_029c6188:
										ThrowIndexOutOfRangeException();
									}
									pSVar4 = *ppSVar10;
									fVar14 = *(float *)((long)&pCVar8[0].period + lVar11);
									fVar16 = *(float *)((long)&pCVar8[0].offset + lVar11);
									fVar15 = 0.05;
									if (0.05 <= fVar14) {
										fVar15 = fVar14;
									}
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar5 = extraout_x1_03;
									}
									if (pSVar4 == null) break;
									if ((uint)pSVar4.Length <= uVar13) goto LAB_029c6188;
									lVar11 = lVar11 + 0x28;
									pSVar4[uVar13] = (int)(float)(int)(fVar16 / fVar15 + -0.8);
									pCVar8 = this.strands;
									uVar13 = uVar13 + 1;
								} while (pCVar8 != null);
							}
						}
					}
				}
			}
		}
		LAB_029c6154:
		ThrowNullReferenceException();
	}

	public void PlayEditorPreview()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		MethodInfo *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar6;
		ulong uVar7;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar8;
		UnityEngine_ParticleSystem_o *pUVar9;
		System_Int32_array **ppSVar10;
		long lVar11;
		UnityEngine_ParticleSystem_array *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		pMVar5 = 0x1;
		pSVar6 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = true;
		if (pSVar6 != null) {
			uVar1 = pSVar6._size;
			method_01 = (ulong)uVar1;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar6._items,0,uVar1);
				pMVar5 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.evap = 0.0;
			this.stain = 1.0;
			Courtwork_FX_MeltdownFX.FitToCourt(this,pMVar5);
			pUVar12 = this.evaporateSystems;
			if (pUVar12 != null) {
				if ((int)pUVar12.Length < 1) {
					bVar2 = false;
				}
				else {
					bVar2 = false;
					uVar13 = 0;
					uVar7 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar13) goto LAB_029c6188;
						pUVar9 = pUVar12[uVar13];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
						if (bVar3) {
							if (pUVar9 == null) goto LAB_029c6154;
							method_01 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar9,true,0);
						}
						uVar1 = (uint)pUVar12.Length;
						uVar7 = (ulong)uVar1;
						uVar13 = uVar13 + 1;
					} while ((long)uVar13 < (long)(int)uVar1);
				}
				pUVar12 = this.loopSystems;
				if (pUVar12 != null) {
					if (0 < (int)pUVar12.Length) {
						uVar13 = 0;
						uVar7 = pUVar12.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar13) goto LAB_029c6188;
							pUVar9 = pUVar12[uVar13];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
							if (bVar3) {
								if (pUVar9 == null) goto LAB_029c6154;
								UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar9);
								method_01 = 0x0;
								UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar9,method_01);
							}
							uVar1 = (uint)pUVar12.Length;
							uVar7 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					pUVar12 = this.blastSystems;
					if (pUVar12 != null) {
						if (0 < (int)pUVar12.Length) {
							uVar13 = 0;
							uVar7 = pUVar12.Length & 0xffffffff;
							do {
								if (uVar7 <= uVar13) goto LAB_029c6188;
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar12[uVar13],method_01);
								uVar1 = (uint)pUVar12.Length;
								uVar7 = (ulong)uVar1;
								uVar13 = uVar13 + 1;
							} while ((long)uVar13 < (long)(int)uVar1);
						}
						Courtwork_FX_MeltdownFX.StartSystem(this,this.dropSystem,method_01);
						if (this.strands != null) {
							pSVar4 =  func_0x02614ff8(int_.TypeInfo,(int)this.strands.Length);
							ppSVar10 = &this.lastSnap;
							*ppSVar10 = pSVar4;
							func_0x02614f88(ppSVar10,pSVar4);
							pCVar8 = this.strands;
							if (pCVar8 != null) {
								lVar11 = 0;
								pMVar5 = extraout_x1_01;
								uVar13 = 0;
								do {
									uVar1 = (uint)pCVar8.Length;
									if ((long)(int)uVar1 <= (long)uVar13) {
										Courtwork_FX_MeltdownFX.UpdateStrands(this,pMVar5);
										Courtwork_FX_MeltdownFX.ApplyVisuals(this,method_00);
										return;
									}
									if (uVar1 <= uVar13) {
		LAB_029c6188:
										ThrowIndexOutOfRangeException();
									}
									pSVar4 = *ppSVar10;
									fVar14 = *(float *)((long)&pCVar8[0].period + lVar11);
									fVar16 = *(float *)((long)&pCVar8[0].offset + lVar11);
									fVar15 = 0.05;
									if (0.05 <= fVar14) {
										fVar15 = fVar14;
									}
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar5 = extraout_x1_03;
									}
									if (pSVar4 == null) break;
									if ((uint)pSVar4.Length <= uVar13) goto LAB_029c6188;
									lVar11 = lVar11 + 0x28;
									pSVar4[uVar13] = (int)(float)(int)(fVar16 / fVar15 + -0.8);
									pCVar8 = this.strands;
									uVar13 = uVar13 + 1;
								} while (pCVar8 != null);
							}
						}
					}
				}
			}
		}
		LAB_029c6154:
		ThrowNullReferenceException();
	}

	public void Collapse()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		ulong uVar4;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar5;
		ulong uVar6;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		if (this.phase != 1) {
			return;
		}
		pUVar5 = this.loopSystems;
		UStack_48.m_ParticleSystem = 0x0;
		this.phase = 2;
		this.phaseTime = 0.0;
		this.evapStartAge = this.age;
		this.nextClamp = this.age + 0.12;
		if (pUVar5 != null) {
			if (0 < (int)pUVar5.Length) {
				bVar2 = false;
				uVar6 = 0;
				uVar4 = pUVar5.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar6) goto LAB_029c6300;
					__this_00 = pUVar5[uVar6];
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					method = extraout_x1_00;
					if (bVar3) {
						if (__this_00 == null) goto LAB_029c6304;
						UStack_48 = UnityEngine_ParticleSystem.get_emission(__this_00);
						in_x2 = 0x0;
						UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,false);
						method = extraout_x1_01;
					}
					uVar1 = (uint)pUVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			pUVar5 = this.evaporateSystems;
			if (pUVar5 != null) {
				if (0 < (int)pUVar5.Length) {
					uVar6 = 0;
					uVar4 = pUVar5.Length & 0xffffffff;
					do {
						if (uVar4 <= uVar6) {
		LAB_029c6300:
							ThrowIndexOutOfRangeException();
						}
						Courtwork_FX_MeltdownFX.StartSystem(this,pUVar5[uVar6],in_x2);
						uVar1 = (uint)pUVar5.Length;
						uVar4 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
						method = extraout_x1_02;
					} while ((long)uVar6 < (long)(int)uVar1);
				}
				Courtwork_FX_MeltdownFX.CutLifetimes(this,1.4,method);
				return;
			}
		}
		LAB_029c6304:
		ThrowNullReferenceException();
	}

	private void Restart(bool simulateManually)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar6;
		ulong uVar7;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar8;
		UnityEngine_ParticleSystem_o *pUVar9;
		System_Int32_array **ppSVar10;
		long lVar11;
		UnityEngine_ParticleSystem_array *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		pMVar5 = (ulong)simulateManually;
		pSVar6 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = simulateManually;
		if (pSVar6 != null) {
			uVar1 = pSVar6._size;
			method_01 = (ulong)uVar1;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar6._items,0,uVar1);
				pMVar5 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.evap = 0.0;
			this.stain = 1.0;
			Courtwork_FX_MeltdownFX.FitToCourt(this,pMVar5);
			pUVar12 = this.evaporateSystems;
			if (pUVar12 != null) {
				if ((int)pUVar12.Length < 1) {
					bVar2 = false;
				}
				else {
					bVar2 = false;
					uVar13 = 0;
					uVar7 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar13) goto LAB_029c6188;
						pUVar9 = pUVar12[uVar13];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
						if (bVar3) {
							if (pUVar9 == null) goto LAB_029c6154;
							method_01 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar9,true,0);
						}
						uVar1 = (uint)pUVar12.Length;
						uVar7 = (ulong)uVar1;
						uVar13 = uVar13 + 1;
					} while ((long)uVar13 < (long)(int)uVar1);
				}
				pUVar12 = this.loopSystems;
				if (pUVar12 != null) {
					if (0 < (int)pUVar12.Length) {
						uVar13 = 0;
						uVar7 = pUVar12.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar13) goto LAB_029c6188;
							pUVar9 = pUVar12[uVar13];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar9);
							if (bVar3) {
								if (pUVar9 == null) goto LAB_029c6154;
								UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar9);
								method_01 = 0x0;
								UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar9,method_01);
							}
							uVar1 = (uint)pUVar12.Length;
							uVar7 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					pUVar12 = this.blastSystems;
					if (pUVar12 != null) {
						if (0 < (int)pUVar12.Length) {
							uVar13 = 0;
							uVar7 = pUVar12.Length & 0xffffffff;
							do {
								if (uVar7 <= uVar13) goto LAB_029c6188;
								Courtwork_FX_MeltdownFX.StartSystem(this,pUVar12[uVar13],method_01);
								uVar1 = (uint)pUVar12.Length;
								uVar7 = (ulong)uVar1;
								uVar13 = uVar13 + 1;
							} while ((long)uVar13 < (long)(int)uVar1);
						}
						Courtwork_FX_MeltdownFX.StartSystem(this,this.dropSystem,method_01);
						if (this.strands != null) {
							pSVar4 =  func_0x02614ff8(int_.TypeInfo,(int)this.strands.Length);
							ppSVar10 = &this.lastSnap;
							*ppSVar10 = pSVar4;
							func_0x02614f88(ppSVar10,pSVar4);
							pCVar8 = this.strands;
							if (pCVar8 != null) {
								lVar11 = 0;
								pMVar5 = extraout_x1_01;
								uVar13 = 0;
								do {
									uVar1 = (uint)pCVar8.Length;
									if ((long)(int)uVar1 <= (long)uVar13) {
										Courtwork_FX_MeltdownFX.UpdateStrands(this,pMVar5);
										Courtwork_FX_MeltdownFX.ApplyVisuals(this,method_00);
										return;
									}
									if (uVar1 <= uVar13) {
		LAB_029c6188:
										ThrowIndexOutOfRangeException();
									}
									pSVar4 = *ppSVar10;
									fVar14 = *(float *)((long)&pCVar8[0].period + lVar11);
									fVar16 = *(float *)((long)&pCVar8[0].offset + lVar11);
									fVar15 = 0.05;
									if (0.05 <= fVar14) {
										fVar15 = fVar14;
									}
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar5 = extraout_x1_03;
									}
									if (pSVar4 == null) break;
									if ((uint)pSVar4.Length <= uVar13) goto LAB_029c6188;
									lVar11 = lVar11 + 0x28;
									pSVar4[uVar13] = (int)(float)(int)(fVar16 / fVar15 + -0.8);
									pCVar8 = this.strands;
									uVar13 = uVar13 + 1;
								} while (pCVar8 != null);
							}
						}
					}
				}
			}
		}
		LAB_029c6154:
		ThrowNullReferenceException();
	}

	private void FitToCourt()
	{
		UnityEngine_Vector3_o *pUVar1;
		float fVar2;
		undefined1 auVar3 [12];
		UnityEngine_Vector3_c *pUVar4;
		bool bVar5;
		bool bVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_RaycastHit_array *pUVar8;
		UnityEngine_GameObject_o *__this_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		ulong uVar10;
		uint uVar11;
		ulong uVar12;
		float *pfVar13;
		UnityEngine_Transform_o *__this_01;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o direction;
		float fStack_bc;
		UnityEngine_RaycastHit_o UStack_b0;
		UnityEngine_Vector3_o UStack_7c;

		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_Collider.m_rawData = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		pUVar7 = UnityEngine_Component.get_transform(this);
		if (pUVar7 != null) {
			UVar22 = UnityEngine_Transform.get_position(pUVar7);
			fVar15 = UVar22.y;
			pUVar7 = UnityEngine_Component.get_transform(this);
			if (pUVar7 != null) {
				UVar23 = UnityEngine_Transform.get_lossyScale(pUVar7);
				fVar2 = 0.01;
				if (0.01 <= UVar23.y) {
					fVar2 = UVar23.y;
				}
				pUVar7 = UnityEngine_Component.get_transform(this);
				if (pUVar7 != null) {
					UVar23 = UnityEngine_Transform.get_forward(pUVar7);
					fVar20 = UVar23.z;
					fVar19 = UVar23.y;
					fStack_bc = UVar23.x;
					pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar16 = (float)pIVar9[1].offset;
					fVar14 = *(float *)&pIVar9[1].field_0xc;
					fVar17 = *(float *)&pIVar9[2].interfaceType;
					fVar18 = fVar17 * fVar17 + fVar16 * fVar16 + fVar14 * fVar14;
					if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar18) {
						fVar18 = (fVar20 * fVar17 + fStack_bc * fVar16 + fVar19 * fVar14) / fVar18;
						fStack_bc = fStack_bc - fVar16 * fVar18;
						fVar19 = fVar19 - fVar14 * fVar18;
						fVar20 = fVar20 - fVar17 * fVar18;
					}
					fVar14 = fStack_bc * fStack_bc + fVar19 * fVar19 + fVar20 * fVar20;
					if (fVar14 <= 0.0001) {
						fStack_bc = (float)pIVar9[4].offset;
						fVar19 = *(float *)&pIVar9[4].field_0xc;
						fVar20 = *(float *)&pIVar9[5].interfaceType;
					}
					else {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar14 = SQRT(fVar14);
						if (fVar14 <= 1e-05) {
							pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fStack_bc = *(float *)&pIVar9.interfaceType;
							fVar19 = *(float *)((long)&pIVar9.interfaceType + 4);
							fVar20 = (float)pIVar9.offset;
						}
						else {
							fStack_bc = fStack_bc / fVar14;
							fVar19 = fVar19 / fVar14;
							fVar20 = fVar20 / fVar14;
						}
					}
					pUVar7 = this.groundAnchor;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar6 = UnityEngine_Object.op_Implicit(pUVar7);
					if (bVar6) {
						pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar14 = fVar2 * 0.6;
						fVar16 = fVar2 * this.rimHeight;
						pUVar1 = ((long)&pIVar9[2].interfaceType + 4);
						fVar17 = pUVar1.x;
						fVar21 = (float)pIVar9[2].offset;
						fVar18 = *(float *)&pIVar9[2].field_0xc;
						UVar23 = *pUVar1;
						if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						origin.y = fVar15 + fVar14 * fVar21;
						origin.x = UVar22.x + fVar14 * fVar17;
						origin.z = UVar22.z + fVar14 * fVar18;
						pUVar8 = UnityEngine_Physics.RaycastAll(origin,UVar23,fVar16 + 1.0,-1,1);
						if (pUVar8 == null) goto LAB_029c6828;
						uVar11 = (uint)pUVar8.Length;
						fVar16 = fVar15 - fVar16;
						fVar18 = fVar16;
						if (0 < (int)uVar11) {
							uVar10 = (ulong)(uVar11 & ((int)uVar11 >> 0x1f ^ 0xffffffffU));
							uVar12 = pUVar8.Length & 0xffffffff;
							do {
								pfVar13 = &pUVar8[0].m_Normal.y;
								fVar17 = pUVar8[0].m_Point.y;
								fVar21 = ABS(fVar17 - fVar16);
								bVar5 = false;
								if ((0.8 <= *pfVar13) && (bVar5 = false, !NAN(fVar21) && !NAN(fVar14))) {
									bVar5 = fVar21 < fVar14;
								}
								if (bVar5) {
									fVar14 = fVar21;
									fVar18 = fVar17;
								}
								uVar10 = uVar10 - 1;
								uVar12 = uVar12 - 1;
								pUVar8 = pfVar13;
							} while (uVar10 != 0);
						}
						__this_01 = this.groundAnchor;
						pUVar7 = UnityEngine_Component.get_transform(this);
						if (pUVar7 == null) goto LAB_029c6828;
						UVar23 = UnityEngine_Transform.get_eulerAngles(pUVar7);
						UStack_7c.x = 0.0;
						UStack_7c.z = 0.0;
						UStack_7c.y = UVar23.y * 0.017453292;
						rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_7c);
						if (__this_01 == null) goto LAB_029c6828;
						UVar22.y = fVar2 * 0.012 + fVar18;
						UnityEngine_Transform.SetPositionAndRotation(__this_01,UVar22,rotation);
					}
					pUVar4 = UnityEngine_Vector3_TypeInfo;
					this.boardShift = 0.0;
					pIVar9 = pUVar4.interfaceOffsets;
					fVar14 = fVar2 * 0.25;
					fVar16 = (float)pIVar9[1].offset;
					fVar18 = *(float *)&pIVar9[1].field_0xc;
					fVar17 = *(float *)&pIVar9[2].interfaceType;
					if ((!bVar6) && (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					UVar23.y = fVar15 + fVar14 * fVar18;
					UVar23.x = UVar22.x + fVar14 * fVar16;
					UVar23.z = UVar22.z + fVar14 * fVar17;
					direction.y = -fVar19;
					direction.x = -fStack_bc;
					direction.z = -fVar20;
					bVar6 = UnityEngine_Physics.Raycast(UVar23,direction,&UStack_b0,fVar2 * 1.2,-1,1);
					if (bVar6) {
						fVar15 = fVar20 * UStack_b0.m_Normal.z + fStack_bc * UStack_b0.m_Normal.x + fVar19 * UStack_b0.m_Normal.y;
						this.boardFound = 0.7 < fVar15;
						if (0.7 < fVar15) {
							this.boardShift = this.boardDistance - UStack_b0.m_Distance / fVar2;
						}
					}
					else {
						this.boardFound = false;
					}
					bVar6 = UnityEngine_Object.op_Implicit(this.boardAnchor);
					if (!bVar6) {
						return;
					}
					if (this.boardAnchor != null) {
						auVar3._4_8_ = 0;
						auVar3._0_4_ = this.boardShift;
						UnityEngine_Transform.set_localPosition(this.boardAnchor,(UnityEngine_Vector3_o)(auVar3 << 0x40));
						if ((this.boardAnchor != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.boardAnchor), __this_00 != null)) {
							UnityEngine_GameObject.SetActive(__this_00,this.boardFound);
							return;
						}
					}
				}
			}
		}
		LAB_029c6828:
		ThrowNullReferenceException();
	}

	private void StartSystem(ParticleSystem ps)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_ParticleSystem_o **ppUVar4;
		System_Collections_Generic_List_ParticleSystem__o *pSVar5;
		UnityEngine_ParticleSystem_array *pUVar6;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(ps);
		if (!bVar3) {
			return;
		}
		if (this.manualSimulation == false) {
			if (ps == null) goto LAB_029c69a4;
			UnityEngine_ParticleSystem.Clear(ps,true);
			UnityEngine_ParticleSystem.Play(ps,true);
		}
		else {
			if (ps == null) goto LAB_029c69a4;
			UnityEngine_ParticleSystem.Simulate(ps,0.0,true,true,false);
		}
		if (this.running != null) {
			bVar3 = System_Collections_Generic_List<__Canon>.Contains(this.running, ps,  Method_System_Collections_Generic_List<ParticleSystem>_Contains__);
			pMVar2 = Method_System_Collections_Generic_List<ParticleSystem>_Add__;
			if (bVar3) {
				return;
			}
			pSVar5 = this.running;
			if (pSVar5 != null) {
				pUVar6 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pUVar6 != null) {
					uVar1 = pSVar5._size;
					if (uVar1 < (uint)pUVar6.Length) {
						pSVar5._size = uVar1 + 1;
						ppUVar4 = pUVar6.m_Items + (int)uVar1;
						*ppUVar4 = ps;
					}
					else {
						uVar1 = pSVar5._size;
						FUN_036d462c(pSVar5,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(pMVar2 + 0x38) + 0x58) + 0x38) + 0x60));
						pUVar6 = pSVar5._items;
						pSVar5._size = uVar1 + 1;
						ppUVar4 = pUVar6.m_Items + (int)uVar1;
						*ppUVar4 = ps;
					}
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)ppUVar4 >> 0xc & 0x3f), ((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
			}
		}
		LAB_029c69a4:
		ThrowNullReferenceException();
	}

	private void BeginEvaporate()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		ulong uVar4;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar5;
		ulong uVar6;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		pUVar5 = this.loopSystems;
		UStack_48.m_ParticleSystem = 0x0;
		this.phase = 2;
		this.phaseTime = 0.0;
		this.evapStartAge = this.age;
		this.nextClamp = this.age + 0.12;
		if (pUVar5 != null) {
			if (0 < (int)pUVar5.Length) {
				bVar2 = false;
				uVar6 = 0;
				uVar4 = pUVar5.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar6) goto LAB_029c6300;
					__this_00 = pUVar5[uVar6];
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					method = extraout_x1_00;
					if (bVar3) {
						if (__this_00 == null) goto LAB_029c6304;
						UStack_48 = UnityEngine_ParticleSystem.get_emission(__this_00);
						in_x2 = 0x0;
						UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,false);
						method = extraout_x1_01;
					}
					uVar1 = (uint)pUVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			pUVar5 = this.evaporateSystems;
			if (pUVar5 != null) {
				if (0 < (int)pUVar5.Length) {
					uVar6 = 0;
					uVar4 = pUVar5.Length & 0xffffffff;
					do {
						if (uVar4 <= uVar6) {
		LAB_029c6300:
							ThrowIndexOutOfRangeException();
						}
						Courtwork_FX_MeltdownFX.StartSystem(this,pUVar5[uVar6],in_x2);
						uVar1 = (uint)pUVar5.Length;
						uVar4 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
						method = extraout_x1_02;
					} while ((long)uVar6 < (long)(int)uVar1);
				}
				Courtwork_FX_MeltdownFX.CutLifetimes(this,1.4,method);
				return;
			}
		}
		LAB_029c6304:
		ThrowNullReferenceException();
	}

	private void CutLifetimes(float maxRemaining)
	{
		bool bVar1;
		ulonglong uVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		UnityEngine_ParticleSystem_Particle_array *pUVar6;
		ulong uVar7;
		long lVar8;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar9;
		ulong uVar10;

		pUVar9 = this.allSystems;
		if (pUVar9 != null) {
			if (0 < (int)pUVar9.Length) {
				bVar1 = false;
				uVar10 = 0;
				uVar7 = pUVar9.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar10) {
		LAB_029c7940:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = pUVar9[uVar10];
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					if (bVar3) {
						if (__this_00 == null) goto LAB_029c7944;
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
						if ((iVar4 != 0) && (iVar4 = System_Array.IndexOf<__Canon>(this.evaporateSystems, __this_00, Method_System_Array_IndexOf<ParticleSystem>__), iVar4 < 0)) {
							if ((this.particleBuffer == null) || (uVar2 = this.particleBuffer.Length, iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00), (int)uVar2 < iVar4)) {
								iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
								uVar5 = iVar4 - 1U | (int)(iVar4 - 1U) >> 0x10;
								uVar5 = uVar5 | (int)uVar5 >> 8;
								uVar5 = uVar5 | (int)uVar5 >> 4;
								uVar5 = uVar5 | (int)uVar5 >> 2;
								pUVar6 =  func_0x02614ff8(UnityEngine_ParticleSystem_Particle___TypeInfo, (uVar5 | (int)uVar5 >> 1) + 1);
								this.particleBuffer = pUVar6;
								func_0x02614f88(&this.particleBuffer,pUVar6);
							}
							uVar5 = UnityEngine_ParticleSystem.GetParticles(__this_00,this.particleBuffer);
							if (0 < (int)uVar5) {
								uVar7 = 0;
								lVar8 = 0x8c;
								do {
									pUVar6 = this.particleBuffer;
									if (pUVar6 == null) goto LAB_029c7944;
									if ((uint)pUVar6.Length <= uVar7) goto LAB_029c7940;
									if (maxRemaining < *(float *)((long)pUVar6.m_Items + lVar8 + -0x20)) {
										*(float *)((long)pUVar6.m_Items + lVar8 + -0x20) = maxRemaining;
									}
									uVar7 = uVar7 + 1;
									lVar8 = lVar8 + 0x84;
								} while (uVar5 != uVar7);
							}
							UnityEngine_ParticleSystem.SetParticles(__this_00,this.particleBuffer,uVar5);
						}
					}
					uVar5 = (uint)pUVar9.Length;
					uVar7 = (ulong)uVar5;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar5);
			}
			return;
		}
		LAB_029c7944:
		ThrowNullReferenceException();
	}

	public void Tick(float dt)
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		undefined8 uVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		undefined8 extraout_x1_05;
		undefined8 extraout_x1_06;
		MethodInfo *in_x2;
		uint uVar8;
		long lVar9;
		UnityEngine_MaterialPropertyBlock_o **ppUVar10;
		longlong lVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;

		uVar8 = this.phase;
		if ((uVar8 | 4) == 4) {
			return;
		}
		uVar14 = this.phaseTime;
		uVar16 = this.age;
		fVar12 = 0.0;
		if (0.0 <= dt) {
			fVar12 = dt;
		}
		this.phaseTime = fVar12 + (float)uVar14;
		this.age = fVar12 + (float)uVar16;
		if (this.manualSimulation == false) {
			bVar2 = true;
		LAB_029c5c50:
			if (((uVar8 & 0xfffffffe) == 2) && (fVar12 = this.age, this.nextClamp <= fVar12)) {
				fVar15 = (this.evapStartAge + 1.4 + 1.3) - fVar12;
				this.nextClamp = fVar12 + 0.12;
				fVar12 = 0.3;
				if (0.3 <= fVar15) {
					fVar12 = fVar15;
				}
				Courtwork_FX_MeltdownFX.CutLifetimes(this,fVar12,method);
				uVar8 = this.phase;
				method = extraout_x1_02;
			}
			if (uVar8 == 3) {
				fVar15 = this.phaseTime;
				fVar13 = fVar15 / 1.3;
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
					fVar12 = 1.0;
				}
				this.stain = 1.0 - fVar12;
				if ((1.3 <= fVar15) && ((1.8 <= fVar15 || (iVar3 = Courtwork_FX_MeltdownFX.LiveParticleCount(this,method), method = extraout_x1_04, iVar3 == 0)))) {
					this.stain = 0.0;
					this.phase = 4;
					Courtwork_FX_MeltdownFX.ApplyVisuals(this,method);
					if (this.destroyWhenDone == false) {
						return;
					}
					if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Application.get_isPlaying();
					if (!bVar1) {
						return;
					}
					pUVar5 = UnityEngine_Component.get_gameObject(this);
					if ((bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					uVar6 = 0;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar6 = extraout_x1_06;
					}
					lVar11 = 0;
					if (pUVar5 != null) {
						lVar11 = pUVar5.m_CachedPtr;
					}
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b9db8 == (code *)0x0) {
						pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam00000000063b9db8)(0,lVar11);
					return;
				}
			}
			else if (uVar8 == 2) {
				fVar15 = this.phaseTime / 1.4;
				fVar12 = 0.0;
				if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
					fVar12 = 1.0;
				}
				this.evap = fVar12;
				if (1.4 <= this.phaseTime) {
					this.phase = 3;
					this.phaseTime = 0.0;
					this.evap = 1.0;
				}
			}
			else if (((uVar8 == 1) && (this.holdUntilCollapse == false)) && (this.holdDuration <= this.age)) {
				Courtwork_FX_MeltdownFX.BeginEvaporate(this,method);
				method = extraout_x1_03;
			}
			Courtwork_FX_MeltdownFX.UpdateStrands(this,method);
			fVar15 = this.age / 0.22;
			fVar12 = 0.0;
			if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
				fVar12 = 1.0;
			}
			fVar15 = this.evap;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar13 = 0.0;
			if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
				fVar13 = 1.0;
			}
			fVar17 = this.age;
			fVar13 = 1.0 - fVar13;
			fVar12 = (float)func_0x05c33a20(fVar17 * -6.0);
			fVar17 = (float)func_0x05c33a80(fVar17 * 24.0);
			fVar17 = fVar17 * fVar12 * 0.03;
			fVar13 = fVar13 * fVar13 * fVar13 + -1.0 + 1.0;
			fVar12 = -0.006;
			if (-0.006 <= fVar17) {
				fVar12 = fVar17;
			}
			if (fVar13 <= this.evap) {
				fVar13 = this.evap;
			}
			Courtwork_FX_MeltdownFX.SetGoo(this,this.coatRenderer,fVar13,2.0,fVar12,in_x2);
			fVar13 = (this.age + -0.04) / 0.9;
			fVar12 = 0.0;
			if ((0.0 <= fVar13) && (fVar12 = 1.0, fVar13 <= 1.0)) {
				fVar12 = fVar13;
			}
			fVar12 = 1.0 - fVar12;
			Courtwork_FX_MeltdownFX.SetGoo(this,this.netRenderer,this.evap,(1.0 - fVar12 * fVar12 * fVar12) * 1.3,0.0, in_x2);
			fVar12 = this.age;
			if (0.14 <= fVar12) {
				fVar13 = (fVar12 + -0.14) / 2.8;
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = 1.0, fVar13 <= 1.0)) {
					fVar12 = fVar13;
				}
				fVar13 = 1.0 - (1.0 - fVar12) * (1.0 - fVar12);
				fVar12 = 0.0;
				if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
					fVar12 = 1.0;
				}
				fVar12 = fVar12 * 0.71999997 + 0.3;
			}
			else {
				fVar12 = fVar12 / 0.14;
				fVar13 = 0.0;
				if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
					fVar13 = 1.0;
				}
				fVar13 = 1.0 - fVar13;
				fVar12 = (1.0 - fVar13 * fVar13 * fVar13) * 0.3;
			}
			Courtwork_FX_MeltdownFX.SetSurface(this,this.boardRenderer,fVar12,this.evap,this.stain,in_x2);
			fVar12 = 0.0;
			if (0.36 <= this.age) {
				fVar13 = this.age + -0.36;
				fVar17 = fVar13 / 1.3;
				fVar12 = 0.0;
				if ((0.0 <= fVar17) && (fVar12 = 1.0, fVar17 <= 1.0)) {
					fVar12 = fVar17;
				}
				fVar17 = (fVar13 + -1.3) / 3.0;
				fVar12 = 1.0 - fVar12;
				fVar13 = 0.0;
				if ((0.0 <= fVar17) && (fVar13 = fVar17, 1.0 < fVar17)) {
					fVar13 = 1.0;
				}
				fVar12 = (1.0 - fVar12 * fVar12 * fVar12) + fVar13 * 0.03;
			}
			fVar15 = 1.0 - fVar15;
			Courtwork_FX_MeltdownFX.SetSurface(this,this.puddleRenderer,fVar12,this.evap,this.stain,in_x2);
			fVar18 = this.age;
			fVar17 = (float)func_0x05c33a20(fVar18 * -4.5);
			fVar18 = fVar18 / 0.05;
			fVar13 = 0.0;
			if ((0.0 <= fVar18) && (fVar13 = fVar18, 1.0 < fVar18)) {
				fVar13 = 1.0;
			}
			fVar18 = 0.0;
			if (this.boardFound != false) {
				fVar18 = 1.0;
			}
			Courtwork_FX_MeltdownFX.SetFade(this,this.boardGlow,fVar13 * (fVar15 * 0.45 + fVar17 * 1.6) * fVar18,in_x2);
			fVar13 = 0.0;
			if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
				fVar13 = 1.0;
			}
			Courtwork_FX_MeltdownFX.SetFade(this,this.groundGlow,(fVar15 * 0.75 + 0.25) * fVar13 * this.stain,in_x2);
			pUVar4 = this.groundShade;
			fVar13 = (this.age + -0.2) / 0.9;
			fVar12 = 0.0;
			if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
				fVar12 = 1.0;
			}
			fVar12 = (fVar15 * 0.55 + 0.45) * fVar12 * this.stain;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
			if (!bVar2) {
				return;
			}
			if (pUVar4 != null) {
				UnityEngine_Renderer.set_enabled(pUVar4,0.001 < fVar12);
				bVar2 = UnityEngine_Renderer.get_enabled(pUVar4);
				if (!bVar2) {
					return;
				}
				ppUVar10 = &this.block;
				pUVar7 = *ppUVar10;
				if (pUVar7 == null) {
					pUVar7 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
					UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
					*ppUVar10 = pUVar7;
					func_0x02614f88(ppUVar10,pUVar7);
					pUVar7 = *ppUVar10;
				}
				UnityEngine_Renderer.GetPropertyBlock(pUVar4,pUVar7);
				pUVar7 = *ppUVar10;
				if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pUVar7 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1]. interfaceType,fVar12);
					pUVar7 = *ppUVar10;
					if (pUVar4 == null) {
						ThrowNullReferenceException(0,pUVar7,0);
					}
					lVar9 = pUVar4.m_CachedPtr;
					if (lVar9 != 0) {
						lVar11 = 0;
						if (pUVar7 != null) {
							lVar11 = pUVar7.m_Ptr;
						}
						if (pcRam00000000063b8c98 == (code *)0x0) {
							pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam00000000063b8c98)(lVar9,lVar11);
						return;
					}
					FUN_05931ee8(pUVar4,0);
				}
			}
			ThrowNullReferenceException();
		}
		__this_00 = this.running;
		if (__this_00 != null) {
			iVar3 = 0;
			bVar2 = false;
			do {
				if (__this_00._size <= iVar3) {
					uVar8 = this.phase;
					bVar2 = !bVar2;
					goto LAB_029c5c50;
				}
				in_x2 = 0x0;
				pUVar4 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar3, 0x0);
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar1 = UnityEngine_Object.op_Implicit(pUVar4);
				method = extraout_x1_00;
				if (bVar1) {
					if ((this.running == null) || (__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(this.running,iVar3, 0x0), __this_01 == null)) break;
					in_x2 = 0x0;
					UnityEngine_ParticleSystem.Simulate(__this_01,fVar12,true,false,false);
					method = extraout_x1_01;
				}
				__this_00 = this.running;
				iVar3 = iVar3 + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private int LiveParticleCount()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_ParticleSystem_array *pUVar5;
		int iVar6;
		UnityEngine_ParticleSystem_o *exists;
		long lVar7;
		ulong uVar8;

		pUVar5 = this.allSystems;
		if (pUVar5 != null) {
			iVar6 = 0;
			bVar2 = false;
			lVar7 = 4;
			do {
				uVar1 = (uint)pUVar5.Length;
				uVar8 = lVar7 - 4;
				if ((long)(int)uVar1 <= (long)uVar8) {
					return iVar6;
				}
				if (uVar1 <= uVar8) {
		LAB_029c7a2c:
					ThrowIndexOutOfRangeException();
				}
				exists = pUVar5[lVar7 + -4];
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Implicit(exists);
				if (bVar3) {
					pUVar5 = this.allSystems;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar8) goto LAB_029c7a2c;
					if (pUVar5[lVar7 + -4] == null) break;
					iVar4 = UnityEngine_ParticleSystem.get_particleCount(pUVar5[lVar7 + -4]);
					iVar6 = iVar4 + iVar6;
				}
				pUVar5 = this.allSystems;
				lVar7 = lVar7 + 1;
			} while (pUVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void UpdateStrands()
	{
		int iVar1;
		bool bVar2;
		System_Int32_array *pSVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		UnityEngine_Renderer_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar6;
		UnityEngine_Vector4_array *pUVar7;
		UnityEngine_Vector4_o *pUVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		long lVar10;
		UnityEngine_Object_o *exists;
		System_Int32_array **ppSVar11;
		UnityEngine_MaterialPropertyBlock_o **ppUVar12;
		int iVar13;
		ulong uVar14;
		long lVar15;
		long lVar16;
		float fVar17;
		float fVar18;
		Il2CppClass *pIVar19;
		float fVar20;
		undefined8 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o localPosition;
		float fStack_c8;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;

		exists = this.strandRenderer;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar2) {
			return;
		}
		if (this.strands != null) {
			ppSVar11 = &this.lastSnap;
			if (*ppSVar11 != null) {
				uVar14 = this.strands.Length;
				fVar26 = this.evap;
				iVar1 = this.phase;
				iVar13 = (int)uVar14;
				if ((int)(*ppSVar11).Length != iVar13) {
					pSVar3 = func_0x02614ff8(int___TypeInfo,uVar14 & 0xffffffff);
					*ppSVar11 = pSVar3;
					func_0x02614f88(ppSVar11,pSVar3);
				}
				fVar26 = 1.0 - fVar26;
				uVar14 = 0;
				bVar2 = false;
				fStack_c8 = 0.05;
				lVar15 = -0x500;
				lVar16 = -0x200;
				do {
					if ((long)uVar14 < (long)iVar13) {
						pCVar6 = this.strands;
						if (pCVar6 == null) goto LAB_029c7300;
						if ((uint)pCVar6.Length <= uVar14) goto LAB_029c7304;
						fVar27 = *(float *)((long)&pCVar6[0x20].anchor.x + lVar15);
						fVar30 = *(float *)((long)&pCVar6[0x20].anchor.y + lVar15);
						fVar31 = *(float *)((long)&pCVar6[0x20].anchor.z + lVar15);
						fVar24 = *(float *)((long)&pCVar6[0x20].attach + lVar15);
						fVar25 = *(float *)((long)&pCVar6[0x20].maxLength + lVar15);
						fVar23 = *(float *)((long)&pCVar6[0x20].bulb + lVar15);
						fVar17 = *(float *)((long)&pCVar6[0x20].period + lVar15);
						fVar28 = *(float *)((long)&pCVar6[0x20].offset + lVar15);
						fVar20 = *(float *)((long)&pCVar6[0x20].startTime + lVar15);
						if (((&pCVar6[0x20].onBoard)[lVar15] & 1U) == 0) {
							fVar20 = this.age - fVar20;
							if ((fVar20 <= 0.0) || (fVar26 <= 0.001)) {
		LAB_029c6df0:
								pUVar7 = this.strandA;
								if (pUVar7 != null) {
									if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
									*(float *)((long)&pUVar7[0x20].x + lVar16) = fVar27;
									*(float *)((long)&pUVar7[0x20].y + lVar16) = fVar30;
									*(float *)((long)&pUVar7[0x20].z + lVar16) = fVar31;
									*(undefined4 *)((long)&pUVar7[0x20].w + lVar16) = 0;
									pUVar7 = this.strandB;
									if (pUVar7 != null) {
										if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
										*(undefined8 *)((long)&pUVar7[0x20].z + lVar16) = 0;
										*(undefined8 *)((long)&pUVar7[0x20].x + lVar16) = 0x3a03126f00000000;
										pUVar7 = this.strandC;
										if (pUVar7 != null) {
											if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
											pIVar9 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
											uVar22 = *(undefined4 *)&pIVar9.interfaceType;
											uVar21 = *(undefined8 *)((long)&pIVar9.interfaceType + 4);
											fVar17 = *(float *)&pIVar9.field_0xc;
											lVar10 = (long)&(((pUVar7.m_Items + -2)).obj). klass + lVar16;
											pUVar8 = (lVar10 + 0x220);
											goto LAB_029c6e68;
										}
									}
								}
								goto LAB_029c7300;
							}
						}
						else {
							fVar20 = this.age - fVar20;
							fVar31 = fVar31 + this.boardShift;
							if (((fVar20 <= 0.0) || (fVar26 <= 0.001)) || (this.boardFound == false)) goto LAB_029c6df0;
						}
						fVar29 = fStack_c8;
						if (0.05 <= fVar17) {
							fVar29 = fVar17;
						}
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar18 = fVar20 / 0.35;
						fVar17 = 0.0;
						if ((0.0 <= fVar18) && (fVar17 = fVar18, 1.0 < fVar18)) {
							fVar17 = 1.0;
						}
						if (!bVar2) {
							if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						fVar18 = 0.0;
						if ((0.0 <= fVar17) && (fVar18 = fVar17, 1.0 < fVar17)) {
							fVar18 = 1.0;
						}
						fVar29 = (fVar28 + fVar20) / fVar29;
						fVar17 = fVar29 - (float)(int)fVar29;
						if (0.8 <= fVar17) {
							fVar28 = (fVar17 + -0.8) / 0.19999999;
							fVar17 = (float)func_0x05c33a20(fVar28 * -5.5);
							fVar20 = (float)func_0x05c33a80(fVar28 * 14.0);
							fStack_b8 = 0.0;
							if (0.0 <= fVar20) {
								fStack_b8 = fVar20;
							}
							fStack_bc = 0.0;
							fVar20 = 0.0;
							if ((0.0 <= fVar28) && (fVar20 = fVar28, 1.0 < fVar28)) {
								fVar20 = 1.0;
							}
							fStack_b8 = fVar25 * 0.32 * fVar17 * fStack_b8;
							fStack_b4 = fVar20 * 0.14999998 + 0.3;
						}
						else {
							fVar17 = fVar17 / 0.8;
							fVar20 = (float)func_0x05c33a90(fVar17,0x400ccccd);
							fStack_b8 = 0.0;
							if ((0.0 <= fVar20) && (fStack_b8 = fVar20, 1.0 < fVar20)) {
								fStack_b8 = 1.0;
							}
							fVar28 = (float)func_0x05c33a90(fVar17,0x3f19999a);
							fVar20 = 0.0;
							if ((0.0 <= fVar28) && (fVar20 = fVar28, 1.0 < fVar28)) {
								fVar20 = 1.0;
							}
							fVar28 = (fVar17 + -0.7) / 0.3;
							fVar17 = 0.0;
							if ((0.0 <= fVar28) && (fVar17 = fVar28, 1.0 < fVar28)) {
								fVar17 = 1.0;
							}
							fStack_b8 = (fVar25 + -0.012) * fStack_b8;
							fStack_b4 = fVar20 * 0.55 + 0.45;
							fStack_bc = fVar17 * fVar17 * (3.0 - (fVar17 + fVar17)) * 0.55;
						}
						fVar20 = this.age;
						fVar17 = (float)func_0x05c33a30((float)(int)uVar14 * 1.9 + fVar20 * 2.6);
						fVar20 = (float)func_0x05c33a80((float)(int)uVar14 * 2.7 + fVar20 * 2.1);
						pSVar3 = this.lastSnap;
						if (pSVar3 == null) goto LAB_029c7300;
						if ((uint)pSVar3.Length <= uVar14) {
		LAB_029c7304:
							ThrowIndexOutOfRangeException();
						}
						fVar18 = 1.0 - fVar18;
						fVar28 = 1.0 - fVar18 * fVar18 * fVar18;
						if (((pSVar3[uVar14] < (int)(float)(int)(fVar29 + -0.8)) && (pSVar3[uVar14] = (int)(float)(int)(fVar29 + -0.8), iVar1 == 1)) && (0.99 < fVar28)) {
							fVar18 = (fVar26 * fVar25) / 0.3;
							fVar29 = 0.0;
							if ((0.0 <= fVar18) && (fVar29 = fVar18, 1.0 < fVar18)) {
								fVar29 = 1.0;
							}
							localPosition.y = fVar30 - fVar26 * fVar25;
							localPosition.x = fVar27 + fVar29 * fVar17 * 0.012 * fVar29;
							localPosition.z = fVar31 + fVar29 * fVar20 * 0.01 * fVar29;
							Courtwork_FX_MeltdownFX.EmitDrop(this,localPosition,fVar26 * fVar23 * 3.5,method_00);
						}
						fVar28 = fVar26 * fVar28;
						pUVar7 = this.strandA;
						fVar25 = 0.0;
						if ((0.0 <= fVar28) && (fVar25 = fVar28, 1.0 < fVar28)) {
							fVar25 = 1.0;
						}
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						*(float *)((long)&pUVar7[0x20].x + lVar16) = fVar27;
						*(float *)((long)&pUVar7[0x20].y + lVar16) = fVar30;
						*(float *)((long)&pUVar7[0x20].z + lVar16) = fVar31;
						*(float *)((long)&pUVar7[0x20].w + lVar16) = fVar24 * (fVar25 * 0.6 + 0.4);
						fVar24 = 0.0;
						if ((0.0 <= fVar28) && (fVar24 = fVar28, 1.0 < fVar28)) {
							fVar24 = 1.0;
						}
						fVar24 = fVar23 * fStack_b4 * (fVar24 * 0.65 + 0.35);
						pUVar7 = this.strandB;
						fVar23 = 0.0005;
						if (0.0005 <= fVar24) {
							fVar23 = fVar24;
						}
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						*(float *)((long)&pUVar7[0x20].y + lVar16) = fVar23;
						*(float *)((long)&pUVar7[0x20].z + lVar16) = fVar17 * 0.012;
						*(float *)((long)&pUVar7[0x20].w + lVar16) = fVar20 * 0.01;
						*(float *)((long)&pUVar7[0x20].x + lVar16) = fVar28 * (fStack_b8 + 0.012);
						pUVar7 = this.strandC;
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						uVar21 = 0;
						fVar17 = 0.0;
						pUVar8 = pUVar7.m_Items + uVar14;
						*(float *)((long)&pUVar7[0x20].x + lVar16) = fStack_bc;
					}
					else {
						pUVar7 = this.strandA;
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						pIVar19 = UnityEngine_Vector4_TypeInfo.interfaceOffsets.interfaceType;
						*(undefined8 *)((long)&pUVar7[0x20].z + lVar16) = *(undefined8 *)&UnityEngine_Vector4_TypeInfo.interfaceOffsets.offset;
						*(Il2CppClass **)((long)&pUVar7[0x20].x + lVar16) = pIVar19;
						pUVar7 = this.strandB;
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						*(undefined8 *)((long)&pUVar7[0x20].z + lVar16) = 0;
						*(undefined8 *)((long)&pUVar7[0x20].x + lVar16) = 0x3a03126f00000000;
						pUVar7 = this.strandC;
						if (pUVar7 == null) goto LAB_029c7300;
						if ((uint)pUVar7.Length <= uVar14) goto LAB_029c7304;
						pIVar9 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
						uVar22 = *(undefined4 *)&pIVar9.interfaceType;
						uVar21 = *(undefined8 *)((long)&pIVar9.interfaceType + 4);
						fVar17 = *(float *)&pIVar9.field_0xc;
						lVar10 = (long)&(((pUVar7.m_Items + -2)).obj).klass + lVar16;
						pUVar8 = pUVar7.m_Items + uVar14;
		LAB_029c6e68:
						*(undefined4 *)(lVar10 + 0x220) = uVar22;
					}
					lVar16 = lVar16 + 0x10;
					uVar14 = uVar14 + 1;
					lVar15 = lVar15 + 0x28;
					pUVar8.y = (float)(int)uVar21;
					pUVar8.z = (float)(int)((ulong)uVar21 >> 0x20);
					pUVar8.w = fVar17;
				} while (lVar16 != 0);
				ppUVar12 = &this.block;
				if (*ppUVar12 == null) {
					pUVar4 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
					UnityEngine_MaterialPropertyBlock.ctor(pUVar4);
					*ppUVar12 = pUVar4;
					func_0x02614f88(ppUVar12,pUVar4);
				}
				if (this.strandRenderer != null) {
					UnityEngine_Renderer.GetPropertyBlock(this.strandRenderer,*ppUVar12);
					pUVar4 = *ppUVar12;
					if ((!bVar2) && (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					if (pUVar4 != null) {
						UnityEngine_MaterialPropertyBlock.SetVectorArray(pUVar4,*(int *)((long)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1]. interfaceType + 4),this.strandA);
						if (this.block != null) {
							UnityEngine_MaterialPropertyBlock.SetVectorArray(this.block,Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].offset, this.strandB);
							if (this.block != null) {
								UnityEngine_MaterialPropertyBlock.SetVectorArray(this.block, *(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].field_0xc, this.strandC);
								if (this.block != null) {
									UnityEngine_MaterialPropertyBlock.SetFloat(this.block, *(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets. interfaceType,this.evap * 0.85);
									if (this.strandRenderer != null) {
										UnityEngine_Renderer.SetPropertyBlock(this.strandRenderer,this.block);
										pUVar5 = this.strandRenderer;
										if (pUVar5 != null) {
											if (pUVar5 == null) {
												ThrowNullReferenceException(0,0.001 < fVar26,0);
											}
											lVar16 = pUVar5.m_CachedPtr;
											if (lVar16 == 0) {
												FUN_05931ee8(pUVar5,0);
											}
											if (pcRam00000000063b8cb8 == (code *)0x0) {
												pcRam00000000063b8cb8 = (code *)func_0x02614fa0(&UNK_011839db /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
											}
											(*pcRam00000000063b8cb8)(lVar16,0.001 < fVar26);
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
		LAB_029c7300:
		ThrowNullReferenceException();
	}

	private void EmitDrop(Vector3 localPosition, float size)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_ParticleSystem_o *pUVar2;
		float fVar3;
		UnityEngine_Vector3_o value;
		UnityEngine_ParticleSystem_EmitParams_o UStack_170;
		undefined1 uStack_52;

		pUVar2 = this.dropSystem;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(pUVar2);
		if (bVar1) {
			func_0x05c33a50(&UStack_170.m_StartLifetimeSet,0,0x90);
			UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_170.m_StartLifetimeSet, localPosition);
			value.x = UnityEngine_Random.Range(-0.12,0.12);
			fVar3 = UnityEngine_Random.Range(-0.12,0.12);
			value.y = -0.5;
			value.z = fVar3;
			UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_170.m_StartLifetimeSet,value);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_170.m_StartLifetimeSet,size);
			pUVar2 = this.dropSystem;
			uStack_52 = 0;
			func_0x05c33a00(&UStack_170,&UStack_170.m_StartLifetimeSet,0x90);
			UnityEngine_ParticleSystem.Emit(pUVar2,&UStack_170,1);
		}
		return;
	}

	private void ApplyVisuals()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *exists;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		MethodInfo *in_x2;
		long lVar3;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		longlong lVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar6 = this.age / 0.22;
		fVar8 = 0.0;
		if ((0.0 <= fVar6) && (fVar8 = fVar6, 1.0 < fVar6)) {
			fVar8 = 1.0;
		}
		fVar6 = this.evap;
		if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_FX_MeltdownFX_TypeInfo,method);
		}
		fVar7 = 0.0;
		if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
			fVar7 = 1.0;
		}
		fVar9 = this.age;
		fVar7 = 1.0 - fVar7;
		fVar8 = (float)func_0x05c33a20(fVar9 * -6.0);
		fVar9 = (float)func_0x05c33a80(fVar9 * 24.0);
		fVar9 = fVar9 * fVar8 * 0.03;
		fVar7 = fVar7 * fVar7 * fVar7 + -1.0 + 1.0;
		fVar8 = -0.006;
		if (-0.006 <= fVar9) {
			fVar8 = fVar9;
		}
		if (fVar7 <= this.evap) {
			fVar7 = this.evap;
		}
		Courtwork_FX_MeltdownFX.SetGoo(this,this.coatRenderer,fVar7,2.0,fVar8,in_x2);
		fVar7 = (this.age + -0.04) / 0.9;
		fVar8 = 0.0;
		if ((0.0 <= fVar7) && (fVar8 = 1.0, fVar7 <= 1.0)) {
			fVar8 = fVar7;
		}
		fVar8 = 1.0 - fVar8;
		Courtwork_FX_MeltdownFX.SetGoo(this,this.netRenderer,this.evap,(1.0 - fVar8 * fVar8 * fVar8) * 1.3,0.0,in_x2);
		fVar8 = this.age;
		if (0.14 <= fVar8) {
			fVar7 = (fVar8 + -0.14) / 2.8;
			fVar8 = 0.0;
			if ((0.0 <= fVar7) && (fVar8 = 1.0, fVar7 <= 1.0)) {
				fVar8 = fVar7;
			}
			fVar7 = 1.0 - (1.0 - fVar8) * (1.0 - fVar8);
			fVar8 = 0.0;
			if ((0.0 <= fVar7) && (fVar8 = fVar7, 1.0 < fVar7)) {
				fVar8 = 1.0;
			}
			fVar8 = fVar8 * 0.71999997 + 0.3;
		}
		else {
			fVar8 = fVar8 / 0.14;
			fVar7 = 0.0;
			if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
				fVar7 = 1.0;
			}
			fVar7 = 1.0 - fVar7;
			fVar8 = (1.0 - fVar7 * fVar7 * fVar7) * 0.3;
		}
		Courtwork_FX_MeltdownFX.SetSurface(this,this.boardRenderer,fVar8,this.evap,this.stain,in_x2);
		fVar8 = 0.0;
		if (0.36 <= this.age) {
			fVar7 = this.age + -0.36;
			fVar9 = fVar7 / 1.3;
			fVar8 = 0.0;
			if ((0.0 <= fVar9) && (fVar8 = 1.0, fVar9 <= 1.0)) {
				fVar8 = fVar9;
			}
			fVar9 = (fVar7 + -1.3) / 3.0;
			fVar8 = 1.0 - fVar8;
			fVar7 = 0.0;
			if ((0.0 <= fVar9) && (fVar7 = fVar9, 1.0 < fVar9)) {
				fVar7 = 1.0;
			}
			fVar8 = (1.0 - fVar8 * fVar8 * fVar8) + fVar7 * 0.03;
		}
		fVar6 = 1.0 - fVar6;
		Courtwork_FX_MeltdownFX.SetSurface(this,this.puddleRenderer,fVar8,this.evap,this.stain,in_x2);
		fVar10 = this.age;
		fVar9 = (float)func_0x05c33a20(fVar10 * -4.5);
		fVar10 = fVar10 / 0.05;
		fVar7 = 0.0;
		if ((0.0 <= fVar10) && (fVar7 = fVar10, 1.0 < fVar10)) {
			fVar7 = 1.0;
		}
		fVar10 = 0.0;
		if (this.boardFound != false) {
			fVar10 = 1.0;
		}
		Courtwork_FX_MeltdownFX.SetFade(this,this.boardGlow,fVar7 * (fVar6 * 0.45 + fVar9 * 1.6) * fVar10,in_x2);
		fVar7 = 0.0;
		if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
			fVar7 = 1.0;
		}
		Courtwork_FX_MeltdownFX.SetFade(this,this.groundGlow,(fVar6 * 0.75 + 0.25) * fVar7 * this.stain,in_x2);
		exists = this.groundShade;
		fVar7 = (this.age + -0.2) / 0.9;
		fVar8 = 0.0;
		if ((0.0 <= fVar7) && (fVar8 = fVar7, 1.0 < fVar7)) {
			fVar8 = 1.0;
		}
		fVar8 = (fVar6 * 0.55 + 0.45) * fVar8 * this.stain;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar1) {
			return;
		}
		if (exists != null) {
			UnityEngine_Renderer.set_enabled(exists,0.001 < fVar8);
			bVar1 = UnityEngine_Renderer.get_enabled(exists);
			if (!bVar1) {
				return;
			}
			ppUVar4 = &this.block;
			pUVar2 = *ppUVar4;
			if (pUVar2 == null) {
				pUVar2 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
				*ppUVar4 = pUVar2;
				func_0x02614f88(ppUVar4,pUVar2);
				pUVar2 = *ppUVar4;
			}
			UnityEngine_Renderer.GetPropertyBlock(exists,pUVar2);
			pUVar2 = *ppUVar4;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].interfaceType,fVar8);
				pUVar2 = *ppUVar4;
				if (exists == null) {
					ThrowNullReferenceException(0,pUVar2,0);
				}
				lVar3 = exists.m_CachedPtr;
				if (lVar3 != 0) {
					lVar5 = 0;
					if (pUVar2 != null) {
						lVar5 = pUVar2.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar3,lVar5);
					return;
				}
				FUN_05931ee8(exists,0);
			}
		}
		ThrowNullReferenceException();
	}

	private void SetGoo(Renderer r, float dissolve, float flow, float swell)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		long lVar3;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		longlong lVar5;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(r);
		if (!bVar1) {
			return;
		}
		if (r != null) {
			bVar1 = false;
			if ((0.001 < flow) && (bVar1 = false, !NAN(dissolve))) {
				bVar1 = dissolve < 0.995;
			}
			UnityEngine_Renderer.set_enabled(r,bVar1);
			bVar1 = UnityEngine_Renderer.get_enabled(r);
			if (!bVar1) {
				return;
			}
			ppUVar4 = &this.block;
			pUVar2 = *ppUVar4;
			if (pUVar2 == null) {
				pUVar2 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
				*ppUVar4 = pUVar2;
				func_0x02614f88(ppUVar4,pUVar2);
				pUVar2 = *ppUVar4;
			}
			UnityEngine_Renderer.GetPropertyBlock(r,pUVar2);
			pUVar2 = *ppUVar4;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.interfaceType, dissolve);
				if (*ppUVar4 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar4,*(int *)((long)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets. interfaceType + 4),flow);
					if (*ppUVar4 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar4,Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.offset,swell);
						pUVar2 = *ppUVar4;
						if (r == null) {
							ThrowNullReferenceException(0,pUVar2,0);
						}
						lVar3 = r.m_CachedPtr;
						if (lVar3 != 0) {
							lVar5 = 0;
							if (pUVar2 != null) {
								lVar5 = pUVar2.m_Ptr;
							}
							if (pcRam00000000063b8c98 == (code *)0x0) {
								pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam00000000063b8c98)(lVar3,lVar5);
							return;
						}
						FUN_05931ee8(r,0);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetSurface(Renderer r, float spread, float dissolve, float fade)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		long lVar5;
		UnityEngine_MaterialPropertyBlock_o **ppUVar6;
		longlong lVar7;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(r);
		if (!bVar3) {
			return;
		}
		if (r != null) {
			bVar3 = false;
			bVar1 = true;
			bVar2 = false;
			if (0.001 < fade) {
				bVar3 = false;
				bVar1 = false;
				bVar2 = true;
				if (!NAN(spread)) {
					bVar3 = spread < 0.001;
					bVar1 = spread == 0.001;
					bVar2 = false;
				}
			}
			UnityEngine_Renderer.set_enabled(r,!bVar1 && bVar3 == bVar2);
			bVar3 = UnityEngine_Renderer.get_enabled(r);
			if (!bVar3) {
				return;
			}
			ppUVar6 = &this.block;
			pUVar4 = *ppUVar6;
			if (pUVar4 == null) {
				pUVar4 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar4);
				*ppUVar6 = pUVar4;
				func_0x02614f88(ppUVar6,pUVar4);
				pUVar4 = *ppUVar6;
			}
			UnityEngine_Renderer.GetPropertyBlock(r,pUVar4);
			pUVar4 = *ppUVar6;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar4 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.field_0xc, spread);
				if (*ppUVar6 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar6,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets. interfaceType,dissolve);
					if (*ppUVar6 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar6,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1]. interfaceType,fade);
						pUVar4 = *ppUVar6;
						if (r == null) {
							ThrowNullReferenceException(0,pUVar4,0);
						}
						lVar5 = r.m_CachedPtr;
						if (lVar5 != 0) {
							lVar7 = 0;
							if (pUVar4 != null) {
								lVar7 = pUVar4.m_Ptr;
							}
							if (pcRam00000000063b8c98 == (code *)0x0) {
								pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam00000000063b8c98)(lVar5,lVar7);
							return;
						}
						FUN_05931ee8(r,0);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetFade(Renderer r, float fade)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		long lVar3;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		longlong lVar5;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(r);
		if (!bVar1) {
			return;
		}
		if (r != null) {
			UnityEngine_Renderer.set_enabled(r,0.001 < fade);
			bVar1 = UnityEngine_Renderer.get_enabled(r);
			if (!bVar1) {
				return;
			}
			ppUVar4 = &this.block;
			pUVar2 = *ppUVar4;
			if (pUVar2 == null) {
				pUVar2 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
				*ppUVar4 = pUVar2;
				func_0x02614f88(ppUVar4,pUVar2);
				pUVar2 = *ppUVar4;
			}
			UnityEngine_Renderer.GetPropertyBlock(r,pUVar2);
			pUVar2 = *ppUVar4;
			if (*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].interfaceType,fade);
				pUVar2 = *ppUVar4;
				if (r == null) {
					ThrowNullReferenceException(0,pUVar2,0);
				}
				lVar3 = r.m_CachedPtr;
				if (lVar3 != 0) {
					lVar5 = 0;
					if (pUVar2 != null) {
						lVar5 = pUVar2.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar3,lVar5);
					return;
				}
				FUN_05931ee8(r,0);
			}
		}
		ThrowNullReferenceException();
	}

	private static float Smooth01(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static float EaseOutCubic(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		fVar1 = 1.0 - fVar1;
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	private static float EaseOutQuad(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		return 1.0 - (1.0 - fVar1) * (1.0 - fVar1);
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		UnityEngine_ParticleSystem_array *pUVar2;
		Courtwork_FX_MeltdownFX_Strand_array *pCVar3;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;
		UnityEngine_Vector4_array *pUVar4;
		System_Int32_array *pSVar5;

		pIVar1 = UnityEngine_ParticleSystem___TypeInfo;
		this.holdDuration = 4.8;
		this.destroyWhenDone = true;
		this.rimHeight = 3.05;
		this.boardDistance = 0.367;
		pUVar2 = func_0x02614ff8(pIVar1,0);
		this.blastSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.loopSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.evaporateSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.allSystems = pUVar2;
		func_0x02614f88();
		pCVar3 =  func_0x02614ff8(Courtwork_FX_MeltdownFX_Strand___TypeInfo,0);
		this.strands = pCVar3;
		func_0x02614f88();
		__this_00 =  func_0x02615454(System_Collections_Generic_List<ParticleSystem>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,0x20, Method_System_Collections_Generic_List<ParticleSystem>__ctor__);
		this.running = __this_00;
		func_0x02614f88(&this.running,__this_00);
		pUVar4 = func_0x02614ff8(UnityEngine_Vector4___TypeInfo,0x20);
		this.strandA = pUVar4;
		func_0x02614f88();
		pUVar4 = func_0x02614ff8(UnityEngine_Vector4___TypeInfo,0x20);
		this.strandB = pUVar4;
		func_0x02614f88();
		pUVar4 = func_0x02614ff8(UnityEngine_Vector4___TypeInfo,0x20);
		this.strandC = pUVar4;
		func_0x02614f88();
		pSVar5 = func_0x02614ff8(int___TypeInfo,0);
		this.lastSnap = pSVar5;
		func_0x02614f88();
		this.boardFound = true;
		this.stain = 1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		System_String_o *pSVar1;
		int iVar2;

		iVar2 = UnityEngine_Shader.PropertyToID("_Dissolve");
		*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.interfaceType = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID("_Flow");
		*(int *)((long)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID("_Swell");
		pSVar1 = "_Spread";
		Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.offset = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Fade";
		*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets.field_0xc = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_StrandA";
		*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].interfaceType = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_StrandB";
		*(int *)((long)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].interfaceType + 4) = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_StrandC";
		Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].offset = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		*(int *)&Courtwork_FX_MeltdownFX_TypeInfo.interfaceOffsets[1].field_0xc = iVar2;
		return;
	}
}

