// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum ColdBloodedFX.Phase // TypeDefIndex: 2690
{
	// Fields
	public int value__; // 0x0
	public const ColdBloodedFX.Phase Idle = 0;
	public const ColdBloodedFX.Phase Hold = 1;
	public const ColdBloodedFX.Phase Crack = 2;
	public const ColdBloodedFX.Phase Shatter = 3;
	public const ColdBloodedFX.Phase Fading = 4;
	public const ColdBloodedFX.Phase Done = 5;
}

// Namespace: Courtwork.FX
[DisallowMultipleComponent]
public sealed class ColdBloodedFX : MonoBehaviour, ICourtFX // TypeDefIndex: 2691
{
	// Fields
	[Header("Timing")]
	[Tooltip("Seconds from the freeze until the cracks start racing through the ice.")]
	[SerializeField]
	[Min(1.2)]
	private float crackStart; // 0x20
	[Tooltip("Seconds the cracks take to spread before the ice shatters.")]
	[SerializeField]
	[Min(0.2)]
	private float crackDuration; // 0x24
	[Tooltip("Ignore the timing and keep the ice until Collapse() is called.")]
	[SerializeField]
	private bool holdUntilCollapse; // 0x28
	[Tooltip("Play automatically when the object is enabled in Play mode.")]
	[SerializeField]
	private bool playOnEnable; // 0x29
	[Tooltip("Destroy the GameObject once everything has faded (Play mode only).")]
	[SerializeField]
	private bool destroyWhenDone; // 0x2A
	[Header("Placement")]
	[Tooltip("Rim height above the floor in metres, used when no floor collider is found under the hoop.")]
	[SerializeField]
	[Min(0.5)]
	private float rimHeight; // 0x2C
	[Tooltip("Distance from the rim centre to the backboard face the board pieces were authored at (m).")]
	[SerializeField]
	[Min(0.1)]
	private float boardDistance; // 0x30
	[Header("Parts (wired by Courtwork > FX > Rebuild Cold Blooded FX Assets)")]
	[SerializeField]
	private ParticleSystem[] blastSystems; // 0x38
	[SerializeField]
	private ParticleSystem[] loopSystems; // 0x40
	[SerializeField]
	private ParticleSystem[] crackSystems; // 0x48
	[SerializeField]
	private ParticleSystem[] shatterSystems; // 0x50
	[SerializeField]
	private ParticleSystem[] allSystems; // 0x58
	[SerializeField]
	private Transform groundAnchor; // 0x60
	[SerializeField]
	private Transform boardAnchor; // 0x68
	[SerializeField]
	private Renderer[] iceRenderers; // 0x70
	[SerializeField]
	private Renderer[] boardIceRenderers; // 0x78
	[SerializeField]
	private Material iceMaterial; // 0x80
	[SerializeField]
	private Material iceShatterMaterial; // 0x88
	[SerializeField]
	private Renderer floorFrost; // 0x90
	[SerializeField]
	private Renderer boardFrost; // 0x98
	[SerializeField]
	private Renderer groundGlow; // 0xA0
	[SerializeField]
	private Renderer boardGlow; // 0xA8
	[Header("Sound")]
	[SerializeField]
	private AudioSource audioSource; // 0xB0
	[SerializeField]
	private AudioClip freezeClip; // 0xB8
	[SerializeField]
	private AudioClip shatterClip; // 0xC0
	private const float ShatterTime = 1.7;
	private const float MaxFadeTime = 2.5;
	private const float CollapseEarliestShatter = 1.25;
	private const float CollapseCrackTime = 0.4;
	private const float CutRemaining = 0.9;
	private static readonly int AgeId; // 0x0
	private static readonly int CrackId; // 0x4
	private static readonly int ShatterId; // 0x8
	private static readonly int FloorYId; // 0xC
	private static readonly int SpreadId; // 0x10
	private static readonly int DissolveId; // 0x14
	private static readonly int FadeId; // 0x18
	private static bool suppressAutoPlay; // 0x1C
	private readonly List<ParticleSystem> running; // 0xC8
	private ParticleSystem.Particle[] particleBuffer; // 0xD0
	private MaterialPropertyBlock block; // 0xD8
	private ColdBloodedFX.Phase phase; // 0xE0
	private float phaseTime; // 0xE4
	private float age; // 0xE8
	private float crackAt; // 0xEC
	private float shatterAt; // 0xF0
	private float shatterClock; // 0xF4
	private float boardShift; // 0xF8
	private bool boardFound; // 0xFC
	private bool manualSimulation; // 0xFD

	// Properties
	public bool IsPlaying { get; }
	public bool IsFinished { get; }
	public float Age { get; }

	// Methods

	public bool get_IsPlaying()
	{
		return this.phase != 0 && this.phase != 5;
	}

	public bool get_IsFinished()
	{
		return this.phase == 5;
	}

	public float get_Age()
	{
		return this.age;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].field_0xc = 0;
		return;
	}

	public static ColdBloodedFX Spawn(ColdBloodedFX prefab, Vector3 rimCenter, Quaternion facing, float scale = 1)
	{
		MethodInfo *method_00;
		bool bVar1;
		UnityEngine_Transform_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		Courtwork_FX_ColdBloodedFX_o *__this_00;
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
			UnityEngine_Debug.LogError("ColdBloodedFX.Spawn: no prefab given.");
			__this_00 = 0x0;
		}
		else {
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = Method_UnityEngine_Object_Instantiate<ColdBloodedFX>__;
			Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].field_0xc = 1;
			__this_00 =  UnityEngine_Object.Instantiate<__Canon>(prefab,rimCenter,facing, method_00);
			Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].field_0xc = 0;
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar3 = 0.01;
			if (0.01 <= scale) {
				fVar3 = scale;
			}
			value.z = fVar3 * *(float *)((long)&pIVar2[1].interfaceType + 4);
			value.y = fVar3 * *(float *)&pIVar2[1].interfaceType;
			value.x = fVar3 * *(float *)&pIVar2.field_0xc;
			UnityEngine_Transform.set_localScale(this,value);
			Courtwork_FX_ColdBloodedFX.Restart(__this_00,false,method_01);
		}
		return __this_00;
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_ParticleSystem__o *pSVar4;
		ulong uVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_array *pUVar7;
		ulong uVar8;
		UnityEngine_ParticleSystem_EmissionModule_o aUStack_48 [2];

		if (this.playOnEnable != false) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar2 = UnityEngine_Application.get_isPlaying();
			if (bVar2) {
				if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].field_0xc == '\0') {
					method_00 = 0x0;
					pSVar4 = this.running;
					aUStack_48[0].m_ParticleSystem = 0x0;
					this.manualSimulation = false;
					if (pSVar4 != null) {
						uVar1 = pSVar4._size;
						method_02 = (ulong)uVar1;
						pSVar4._size = 0;
						pSVar4._version = pSVar4._version + 1;
						if (0 < (int)uVar1) {
							System_Array.Clear(pSVar4._items,0,uVar1);
							method_00 = extraout_x1_01;
						}
						this.phaseTime = 0.0;
						this.age = 0.0;
						this.phase = 1;
						this.shatterClock = 0.0;
						this.crackAt = this.crackStart;
						this.shatterAt = this.crackStart + this.crackDuration;
						Courtwork_FX_ColdBloodedFX.FitToCourt(this,method_00);
						pUVar7 = this.shatterSystems;
						if (pUVar7 != null) {
							if ((int)pUVar7.Length < 1) {
								bVar2 = false;
							}
							else {
								bVar2 = false;
								uVar8 = 0;
								uVar5 = pUVar7.Length & 0xffffffff;
								do {
									if (uVar5 <= uVar8) goto LAB_029c37b4;
									pUVar6 = pUVar7[uVar8];
									if (!bVar2) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar2 = true;
									}
									bVar3 = UnityEngine_Object.op_Implicit(pUVar6);
									if (bVar3) {
										if (pUVar6 == null) goto LAB_029c37b8;
										method_02 = 0x0;
										UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
									}
									uVar1 = (uint)pUVar7.Length;
									uVar5 = (ulong)uVar1;
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							pUVar7 = this.crackSystems;
							if (pUVar7 != null) {
								if (0 < (int)pUVar7.Length) {
									uVar8 = 0;
									uVar5 = pUVar7.Length & 0xffffffff;
									do {
										if (uVar5 <= uVar8) goto LAB_029c37b4;
										pUVar6 = pUVar7[uVar8];
										if (!bVar2) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = true;
										}
										bVar3 = UnityEngine_Object.op_Implicit(pUVar6);
										if (bVar3) {
											if (pUVar6 == null) goto LAB_029c37b8;
											method_02 = 0x0;
											UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
										}
										uVar1 = (uint)pUVar7.Length;
										uVar5 = (ulong)uVar1;
										uVar8 = uVar8 + 1;
									} while ((long)uVar8 < (long)(int)uVar1);
								}
								pUVar7 = this.loopSystems;
								if (pUVar7 != null) {
									if (0 < (int)pUVar7.Length) {
										uVar8 = 0;
										uVar5 = pUVar7.Length & 0xffffffff;
										do {
											if (uVar5 <= uVar8) goto LAB_029c37b4;
											pUVar6 = pUVar7[uVar8];
											if (!bVar2) {
												if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar2 = true;
											}
											bVar3 = UnityEngine_Object.op_Implicit(pUVar6);
											if (bVar3) {
												if (pUVar6 == null) goto LAB_029c37b8;
												aUStack_48[0] = UnityEngine_ParticleSystem.get_emission(pUVar6);
												method_02 = 0x0;
												UnityEngine_ParticleSystem_EmissionModule.set_enabled(aUStack_48,true);
												Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar6,method_02);
											}
											uVar1 = (uint)pUVar7.Length;
											uVar5 = (ulong)uVar1;
											uVar8 = uVar8 + 1;
										} while ((long)uVar8 < (long)(int)uVar1);
										bVar2 = true;
									}
									pUVar7 = this.blastSystems;
									if (pUVar7 != null) {
										if (0 < (int)pUVar7.Length) {
											uVar8 = 0;
											uVar5 = pUVar7.Length & 0xffffffff;
											do {
												if (uVar5 <= uVar8) {
		LAB_029c37b4:
													ThrowIndexOutOfRangeException();
												}
												Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar7[uVar8],method_02);
												uVar1 = (uint)pUVar7.Length;
												uVar5 = (ulong)uVar1;
												uVar8 = uVar8 + 1;
											} while ((long)uVar8 < (long)(int)uVar1);
										}
										Courtwork_FX_ColdBloodedFX.SetIceMaterial(this,this.iceMaterial,method_02);
										Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,method_01);
										if (this.manualSimulation == false) {
											exists = this.audioSource;
											if ((!bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
												func_0x02615088();
											}
											bVar2 = UnityEngine_Object.op_Implicit(exists);
											if ((bVar2) && (bVar2 = UnityEngine_Object.op_Implicit(this.freezeClip), bVar2)) {
												if (this.audioSource == null) goto LAB_029c37b8;
												UnityEngine_AudioSource.PlayOneShot(this.audioSource,this.freezeClip);
											}
										}
										return;
									}
								}
							}
						}
					}
		LAB_029c37b8:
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
		undefined8 uVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		undefined8 extraout_x1_04;
		undefined8 extraout_x1_05;
		MethodInfo *pMVar8;
		MethodInfo *in_x3;
		long lVar9;
		UnityEngine_Renderer_o *r;
		UnityEngine_MaterialPropertyBlock_o **ppUVar10;
		longlong lVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;

		if (this.manualSimulation != false) {
			return;
		}
		fVar12 = UnityEngine_Time.get_deltaTime();
		fVar12 = (float)NEON_fminnm(fVar12,0x3dcccccd);
		pMVar8 = extraout_x1;
		iVar3 = this.phase;
		if ((iVar3 == 0) || (iVar3 == 5)) {
			return;
		}
		uVar14 = this.phaseTime;
		uVar17 = this.age;
		fVar15 = 0.0;
		if (0.0 <= fVar12) {
			fVar15 = fVar12;
		}
		this.phaseTime = fVar15 + (float)uVar14;
		this.age = fVar15 + (float)uVar17;
		if (this.manualSimulation != false) {
			__this_00 = this.running;
			if (__this_00 != null) {
				iVar3 = 0;
				bVar2 = false;
				do {
					if (__this_00._size <= iVar3) {
						iVar3 = this.phase;
						bVar2 = !bVar2;
						goto LAB_029c3348;
					}
					pUVar4 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar3, 0x0);
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar1 = UnityEngine_Object.op_Implicit(pUVar4);
					pMVar8 = extraout_x1_01;
					if (bVar1) {
						if ((this.running == null) || (__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(this.running,iVar3, 0x0), __this_01 == null)) break;
						in_x3 = 0x0;
						UnityEngine_ParticleSystem.Simulate(__this_01,fVar15,true,false,false);
						pMVar8 = extraout_x1_02;
					}
					__this_00 = this.running;
					iVar3 = iVar3 + 1;
				} while (__this_00 != null);
			}
			ThrowNullReferenceException();
		}
		bVar2 = true;
		LAB_029c3348:
		if (iVar3 < 3) {
			if (iVar3 == 1) {
				if ((this.holdUntilCollapse == false) && (this.crackAt <= this.age)) {
					Courtwork_FX_ColdBloodedFX.BeginCrack(this,pMVar8);
				}
			}
			else if ((iVar3 == 2) && (this.shatterAt <= this.age)) {
				Courtwork_FX_ColdBloodedFX.BeginShatter(this,pMVar8);
			}
		}
		else if (iVar3 == 3) {
			fVar15 = this.age - this.shatterAt;
			fVar12 = 0.0;
			if (0.0 <= fVar15) {
				fVar12 = fVar15;
			}
			this.shatterClock = fVar12;
			if (1.7 <= fVar12) {
				this.phase = 4;
				this.phaseTime = 0.0;
			}
		}
		else if (iVar3 == 4) {
			fVar15 = this.age - this.shatterAt;
			fVar12 = 0.0;
			if (0.0 <= fVar15) {
				fVar12 = fVar15;
			}
			this.shatterClock = fVar12;
			if ((2.5 <= this.phaseTime) || (iVar3 = Courtwork_FX_ColdBloodedFX.LiveParticleCount(this,pMVar8), pMVar8 = extraout_x1_03, iVar3 == 0)) {
				this.phase = 5;
				Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,pMVar8);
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
					uVar6 = extraout_x1_05;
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
		iVar3 = this.phase;
		if (iVar3 == 3) {
			bVar1 = false;
			bVar2 = true;
		}
		else if (iVar3 == 4) {
			bVar2 = true;
			bVar1 = 1.7 <= this.shatterClock;
		}
		else {
			bVar2 = iVar3 == 5;
			if (iVar3 == 1) {
				fVar15 = 0.0;
				bVar1 = false;
				goto LAB_029c40e8;
			}
			if (iVar3 == 5) {
				bVar1 = true;
			}
			else {
				bVar1 = false;
			}
		}
		fVar15 = this.shatterAt - this.crackAt;
		fVar12 = 0.05;
		if (0.05 <= fVar15) {
			fVar12 = fVar15;
		}
		fVar12 = (this.age - this.crackAt) / fVar12;
		fVar15 = 0.0;
		if ((0.0 <= fVar12) && (fVar15 = 1.0, fVar12 <= 1.0)) {
			fVar15 = fVar12;
		}
		LAB_029c40e8:
		if (bVar2) {
			fVar12 = this.shatterClock;
		}
		else {
			fVar12 = 0.0;
		}
		if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar20 = fVar15;
		if (1.0 < fVar15) {
			fVar20 = 1.0;
		}
		fVar19 = fVar12 / 0.9;
		fVar13 = 0.0;
		if (0.0 <= fVar15) {
			fVar13 = fVar20;
		}
		fVar15 = 0.0;
		if ((0.0 <= fVar19) && (fVar15 = fVar19, 1.0 < fVar19)) {
			fVar15 = 1.0;
		}
		fVar15 = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13)) * (1.0 - fVar15 * fVar15 * (3.0 - (fVar15 + fVar15)));
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.iceRenderers,fVar15,fVar12,(bool)(bVar1 ^ 1),in_x3);
		if (bVar1) {
			pMVar8 = 0x0;
		}
		else {
			pMVar8 = (ulong)(this.boardFound != false);
		}
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.boardIceRenderers,fVar15,fVar12,SUB81(pMVar8,0),in_x3);
		fVar13 = this.age;
		fVar19 = (fVar13 + -0.04) / 1.45;
		fVar20 = 0.0;
		if ((0.0 <= fVar19) && (fVar20 = fVar19, 1.0 < fVar19)) {
			fVar20 = 1.0;
		}
		fVar21 = (fVar13 + -0.2) / 1.5;
		fVar20 = 1.0 - fVar20;
		fVar19 = 0.0;
		if ((0.0 <= fVar21) && (fVar19 = fVar21, 1.0 < fVar21)) {
			fVar19 = 1.0;
		}
		fVar19 = 1.0 - fVar19;
		fVar22 = (fVar13 - (this.shatterAt + -0.15)) / 1.15;
		fVar21 = 0.0;
		if ((0.0 <= fVar22) && (fVar21 = fVar22, 1.0 < fVar22)) {
			fVar21 = 1.0;
		}
		fVar22 = 1.0 - fVar20 * fVar20 * fVar20;
		fVar13 = (fVar13 - (this.shatterAt + 0.85)) / 0.9;
		fVar21 = fVar21 * fVar21 * (3.0 - (fVar21 + fVar21));
		fVar20 = 0.0;
		if ((0.0 <= fVar13) && (fVar20 = fVar13, 1.0 < fVar13)) {
			fVar20 = 1.0;
		}
		fVar23 = 1.0 - fVar20 * fVar20 * (3.0 - (fVar20 + fVar20));
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.floorFrost,fVar22,fVar21,fVar23,pMVar8);
		fVar13 = 0.0;
		fVar20 = 0.0;
		if (this.boardFound != false) {
			fVar20 = 1.0;
		}
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.boardFrost,1.0 - fVar19 * fVar19 * fVar19,fVar21,fVar23 * fVar20,pMVar8);
		fVar19 = fVar12 / 0.7;
		fVar20 = 0.0;
		if ((0.0 <= fVar19) && (fVar20 = fVar19, 1.0 < fVar19)) {
			fVar20 = 1.0;
		}
		fVar19 = 0.0;
		fVar21 = this.age;
		if (bVar2) {
			fVar13 = fVar12 / 0.058;
			fVar16 = 0.0;
			if ((0.0 <= fVar13) && (fVar16 = fVar13, 1.0 < fVar13)) {
				fVar16 = 1.0;
			}
			fVar13 = 0.0;
			if (0.0 <= fVar12 + -0.058) {
				fVar13 = fVar12 + -0.058;
			}
			fVar13 = (float)func_0x05c33a20(fVar13 * -4.8);
			fVar18 = (fVar12 + -0.18) / 0.15;
			if ((0.0 <= fVar18) && (fVar19 = fVar18, 1.0 < fVar18)) {
				fVar19 = 1.0;
			}
			fVar18 = (fVar12 + -0.33) / 0.42;
			fVar12 = 0.0;
			if ((0.0 <= fVar18) && (fVar12 = fVar18, 1.0 < fVar18)) {
				fVar12 = 1.0;
			}
			fVar13 = fVar13 * fVar16 * fVar16 * (3.0 - (fVar16 + fVar16)) * 1.48;
			fVar19 = fVar19 * fVar19 * (3.0 - (fVar19 + fVar19)) * 0.25 * (1.0 - fVar12 * fVar12 * (3.0 - (fVar12 + fVar12)));
		}
		fVar16 = fVar21 / 0.085;
		fVar12 = 0.0;
		if ((0.0 <= fVar16) && (fVar12 = fVar16, 1.0 < fVar16)) {
			fVar12 = 1.0;
		}
		r = this.groundGlow;
		fVar22 = fVar22 * 4.0;
		fVar16 = 0.0;
		if ((0.0 <= fVar22) && (fVar16 = fVar22, 1.0 < fVar22)) {
			fVar16 = 1.0;
		}
		fVar22 = (float)func_0x05c33a30(fVar21 * 1.9);
		fVar21 = (float)func_0x05c33a20(fVar21 * -4.2);
		fVar15 = (fVar21 * 1.5 + (1.0 - fVar20 * fVar20 * (3.0 - (fVar20 + fVar20))) * (fVar15 * fVar15 * 0.7 + (fVar22 * 0.5 + 0.5) * 0.12 + 0.4) + fVar13) * fVar12 * fVar12 * (3.0 - (fVar12 + fVar12));
		Courtwork_FX_ColdBloodedFX.SetGlow(this,r,fVar23 * (fVar19 + fVar15) * fVar16 * fVar16 * (3.0 - (fVar16 + fVar16)), pMVar8);
		pUVar4 = this.boardGlow;
		fVar12 = 0.0;
		if (this.boardFound != false) {
			fVar12 = 1.0;
		}
		fVar23 = fVar23 * fVar15 * 0.9 * fVar12;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
		if (!bVar2) {
			return;
		}
		if (pUVar4 != null) {
			UnityEngine_Renderer.set_enabled(pUVar4,0.002 < fVar23);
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
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar7 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset,fVar23);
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

	public void Play()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_ParticleSystem__o *pSVar4;
		ulong uVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_array *pUVar7;
		ulong uVar8;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		method_00 = 0x0;
		pSVar4 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = false;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			method_02 = (ulong)uVar1;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar4._items,0,uVar1);
				method_00 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.shatterClock = 0.0;
			this.crackAt = this.crackStart;
			this.shatterAt = this.crackStart + this.crackDuration;
			Courtwork_FX_ColdBloodedFX.FitToCourt(this,method_00);
			pUVar7 = this.shatterSystems;
			if (pUVar7 != null) {
				if ((int)pUVar7.Length < 1) {
					bVar3 = false;
				}
				else {
					bVar3 = false;
					uVar8 = 0;
					uVar5 = pUVar7.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar8) goto LAB_029c37b4;
						pUVar6 = pUVar7[uVar8];
						if (!bVar3) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar3 = true;
						}
						bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
						if (bVar2) {
							if (pUVar6 == null) goto LAB_029c37b8;
							method_02 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
						}
						uVar1 = (uint)pUVar7.Length;
						uVar5 = (ulong)uVar1;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar1);
				}
				pUVar7 = this.crackSystems;
				if (pUVar7 != null) {
					if (0 < (int)pUVar7.Length) {
						uVar8 = 0;
						uVar5 = pUVar7.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar8) goto LAB_029c37b4;
							pUVar6 = pUVar7[uVar8];
							if (!bVar3) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = true;
							}
							bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
							if (bVar2) {
								if (pUVar6 == null) goto LAB_029c37b8;
								method_02 = 0x0;
								UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
							}
							uVar1 = (uint)pUVar7.Length;
							uVar5 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					pUVar7 = this.loopSystems;
					if (pUVar7 != null) {
						if (0 < (int)pUVar7.Length) {
							uVar8 = 0;
							uVar5 = pUVar7.Length & 0xffffffff;
							do {
								if (uVar5 <= uVar8) goto LAB_029c37b4;
								pUVar6 = pUVar7[uVar8];
								if (!bVar3) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
								if (bVar2) {
									if (pUVar6 == null) goto LAB_029c37b8;
									UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar6);
									method_02 = 0x0;
									UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar6,method_02);
								}
								uVar1 = (uint)pUVar7.Length;
								uVar5 = (ulong)uVar1;
								uVar8 = uVar8 + 1;
							} while ((long)uVar8 < (long)(int)uVar1);
							bVar3 = true;
						}
						pUVar7 = this.blastSystems;
						if (pUVar7 != null) {
							if (0 < (int)pUVar7.Length) {
								uVar8 = 0;
								uVar5 = pUVar7.Length & 0xffffffff;
								do {
									if (uVar5 <= uVar8) {
		LAB_029c37b4:
										ThrowIndexOutOfRangeException();
									}
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar7[uVar8],method_02);
									uVar1 = (uint)pUVar7.Length;
									uVar5 = (ulong)uVar1;
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							Courtwork_FX_ColdBloodedFX.SetIceMaterial(this,this.iceMaterial,method_02);
							Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,method_01);
							if (this.manualSimulation == false) {
								exists = this.audioSource;
								if ((!bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
									func_0x02615088();
								}
								bVar3 = UnityEngine_Object.op_Implicit(exists);
								if ((bVar3) && (bVar3 = UnityEngine_Object.op_Implicit(this.freezeClip), bVar3)) {
									if (this.audioSource == null) goto LAB_029c37b8;
									UnityEngine_AudioSource.PlayOneShot(this.audioSource,this.freezeClip);
								}
							}
							return;
						}
					}
				}
			}
		}
		LAB_029c37b8:
		ThrowNullReferenceException();
	}

	public void PlayEditorPreview()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_ParticleSystem__o *pSVar4;
		ulong uVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_array *pUVar7;
		ulong uVar8;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		method_01 = 0x1;
		pSVar4 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = true;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			method_02 = (ulong)uVar1;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar4._items,0,uVar1);
				method_01 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.shatterClock = 0.0;
			this.crackAt = this.crackStart;
			this.shatterAt = this.crackStart + this.crackDuration;
			Courtwork_FX_ColdBloodedFX.FitToCourt(this,method_01);
			pUVar7 = this.shatterSystems;
			if (pUVar7 != null) {
				if ((int)pUVar7.Length < 1) {
					bVar3 = false;
				}
				else {
					bVar3 = false;
					uVar8 = 0;
					uVar5 = pUVar7.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar8) goto LAB_029c37b4;
						pUVar6 = pUVar7[uVar8];
						if (!bVar3) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar3 = true;
						}
						bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
						if (bVar2) {
							if (pUVar6 == null) goto LAB_029c37b8;
							method_02 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
						}
						uVar1 = (uint)pUVar7.Length;
						uVar5 = (ulong)uVar1;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar1);
				}
				pUVar7 = this.crackSystems;
				if (pUVar7 != null) {
					if (0 < (int)pUVar7.Length) {
						uVar8 = 0;
						uVar5 = pUVar7.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar8) goto LAB_029c37b4;
							pUVar6 = pUVar7[uVar8];
							if (!bVar3) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = true;
							}
							bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
							if (bVar2) {
								if (pUVar6 == null) goto LAB_029c37b8;
								method_02 = 0x0;
								UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
							}
							uVar1 = (uint)pUVar7.Length;
							uVar5 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					pUVar7 = this.loopSystems;
					if (pUVar7 != null) {
						if (0 < (int)pUVar7.Length) {
							uVar8 = 0;
							uVar5 = pUVar7.Length & 0xffffffff;
							do {
								if (uVar5 <= uVar8) goto LAB_029c37b4;
								pUVar6 = pUVar7[uVar8];
								if (!bVar3) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
								if (bVar2) {
									if (pUVar6 == null) goto LAB_029c37b8;
									UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar6);
									method_02 = 0x0;
									UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar6,method_02);
								}
								uVar1 = (uint)pUVar7.Length;
								uVar5 = (ulong)uVar1;
								uVar8 = uVar8 + 1;
							} while ((long)uVar8 < (long)(int)uVar1);
							bVar3 = true;
						}
						pUVar7 = this.blastSystems;
						if (pUVar7 != null) {
							if (0 < (int)pUVar7.Length) {
								uVar8 = 0;
								uVar5 = pUVar7.Length & 0xffffffff;
								do {
									if (uVar5 <= uVar8) {
		LAB_029c37b4:
										ThrowIndexOutOfRangeException();
									}
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar7[uVar8],method_02);
									uVar1 = (uint)pUVar7.Length;
									uVar5 = (ulong)uVar1;
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							Courtwork_FX_ColdBloodedFX.SetIceMaterial(this,this.iceMaterial,method_02);
							Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,method_00);
							if (this.manualSimulation == false) {
								exists = this.audioSource;
								if ((!bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
									func_0x02615088();
								}
								bVar3 = UnityEngine_Object.op_Implicit(exists);
								if ((bVar3) && (bVar3 = UnityEngine_Object.op_Implicit(this.freezeClip), bVar3)) {
									if (this.audioSource == null) goto LAB_029c37b8;
									UnityEngine_AudioSource.PlayOneShot(this.audioSource,this.freezeClip);
								}
							}
							return;
						}
					}
				}
			}
		}
		LAB_029c37b8:
		ThrowNullReferenceException();
	}

	public void Collapse()
	{
		float fVar1;

		if (this.phase == 1) {
			this.holdUntilCollapse = false;
			fVar1 = this.age + 0.05;
			if (fVar1 <= 0.85) {
				fVar1 = 0.85;
			}
			this.crackAt = fVar1;
			this.shatterAt = fVar1 + 0.4;
		}
		return;
	}

	private void Restart(bool simulateManually)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_ParticleSystem__o *pSVar4;
		ulong uVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_array *pUVar7;
		ulong uVar8;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		method_00 = (ulong)simulateManually;
		pSVar4 = this.running;
		UStack_48.m_ParticleSystem = 0x0;
		this.manualSimulation = simulateManually;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			method_02 = (ulong)uVar1;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar4._items,0,uVar1);
				method_00 = extraout_x1_00;
			}
			this.phaseTime = 0.0;
			this.age = 0.0;
			this.phase = 1;
			this.shatterClock = 0.0;
			this.crackAt = this.crackStart;
			this.shatterAt = this.crackStart + this.crackDuration;
			Courtwork_FX_ColdBloodedFX.FitToCourt(this,method_00);
			pUVar7 = this.shatterSystems;
			if (pUVar7 != null) {
				if ((int)pUVar7.Length < 1) {
					bVar3 = false;
				}
				else {
					bVar3 = false;
					uVar8 = 0;
					uVar5 = pUVar7.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar8) goto LAB_029c37b4;
						pUVar6 = pUVar7[uVar8];
						if (!bVar3) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar3 = true;
						}
						bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
						if (bVar2) {
							if (pUVar6 == null) goto LAB_029c37b8;
							method_02 = 0x0;
							UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
						}
						uVar1 = (uint)pUVar7.Length;
						uVar5 = (ulong)uVar1;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar1);
				}
				pUVar7 = this.crackSystems;
				if (pUVar7 != null) {
					if (0 < (int)pUVar7.Length) {
						uVar8 = 0;
						uVar5 = pUVar7.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar8) goto LAB_029c37b4;
							pUVar6 = pUVar7[uVar8];
							if (!bVar3) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = true;
							}
							bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
							if (bVar2) {
								if (pUVar6 == null) goto LAB_029c37b8;
								method_02 = 0x0;
								UnityEngine_ParticleSystem.Stop(pUVar6,true,0);
							}
							uVar1 = (uint)pUVar7.Length;
							uVar5 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					pUVar7 = this.loopSystems;
					if (pUVar7 != null) {
						if (0 < (int)pUVar7.Length) {
							uVar8 = 0;
							uVar5 = pUVar7.Length & 0xffffffff;
							do {
								if (uVar5 <= uVar8) goto LAB_029c37b4;
								pUVar6 = pUVar7[uVar8];
								if (!bVar3) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
								if (bVar2) {
									if (pUVar6 == null) goto LAB_029c37b8;
									UStack_48 = UnityEngine_ParticleSystem.get_emission(pUVar6);
									method_02 = 0x0;
									UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,true);
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar6,method_02);
								}
								uVar1 = (uint)pUVar7.Length;
								uVar5 = (ulong)uVar1;
								uVar8 = uVar8 + 1;
							} while ((long)uVar8 < (long)(int)uVar1);
							bVar3 = true;
						}
						pUVar7 = this.blastSystems;
						if (pUVar7 != null) {
							if (0 < (int)pUVar7.Length) {
								uVar8 = 0;
								uVar5 = pUVar7.Length & 0xffffffff;
								do {
									if (uVar5 <= uVar8) {
		LAB_029c37b4:
										ThrowIndexOutOfRangeException();
									}
									Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar7[uVar8],method_02);
									uVar1 = (uint)pUVar7.Length;
									uVar5 = (ulong)uVar1;
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							Courtwork_FX_ColdBloodedFX.SetIceMaterial(this,this.iceMaterial,method_02);
							Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,method_01);
							if (this.manualSimulation == false) {
								exists = this.audioSource;
								if ((!bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
									func_0x02615088();
								}
								bVar3 = UnityEngine_Object.op_Implicit(exists);
								if ((bVar3) && (bVar3 = UnityEngine_Object.op_Implicit(this.freezeClip), bVar3)) {
									if (this.audioSource == null) goto LAB_029c37b8;
									UnityEngine_AudioSource.PlayOneShot(this.audioSource,this.freezeClip);
								}
							}
							return;
						}
					}
				}
			}
		}
		LAB_029c37b8:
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
						if (pUVar8 == null) goto LAB_029c3d24;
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
						if (pUVar7 == null) goto LAB_029c3d24;
						UVar23 = UnityEngine_Transform.get_eulerAngles(pUVar7);
						UStack_7c.x = 0.0;
						UStack_7c.z = 0.0;
						UStack_7c.y = UVar23.y * 0.017453292;
						rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_7c);
						if (__this_01 == null) goto LAB_029c3d24;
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
		LAB_029c3d24:
		ThrowNullReferenceException();
	}

	private void StartSystem(ParticleSystem ps)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_ParticleSystem_o **ppUVar4;
		UnityEngine_GameObject_o *__this_00;
		System_Collections_Generic_List_ParticleSystem__o *pSVar5;
		UnityEngine_ParticleSystem_array *pUVar6;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(ps);
		if (!bVar3) {
			return;
		}
		if ((ps != null) && (__this_00 = UnityEngine_Component.get_gameObject(ps), __this_00 != null)) {
			bVar3 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
			if (!bVar3) {
				return;
			}
			if (this.manualSimulation == false) {
				UnityEngine_ParticleSystem.Clear(ps,true);
				UnityEngine_ParticleSystem.Play(ps,true);
			}
			else {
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
		}
		ThrowNullReferenceException();
	}

	private void BeginCrack()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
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
		if (pUVar5 != null) {
			if (0 < (int)pUVar5.Length) {
				bVar2 = false;
				uVar6 = 0;
				uVar4 = pUVar5.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar6) goto LAB_029c4718;
					__this_00 = pUVar5[uVar6];
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					if (bVar3) {
						if (__this_00 == null) goto LAB_029c471c;
						UStack_48 = UnityEngine_ParticleSystem.get_emission(__this_00);
						in_x2 = 0x0;
						UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,false);
					}
					uVar1 = (uint)pUVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			pUVar5 = this.crackSystems;
			if (pUVar5 != null) {
				if (0 < (int)pUVar5.Length) {
					uVar6 = 0;
					uVar4 = pUVar5.Length & 0xffffffff;
					do {
						if (uVar4 <= uVar6) {
		LAB_029c4718:
							ThrowIndexOutOfRangeException();
						}
						Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar5[uVar6],in_x2);
						uVar1 = (uint)pUVar5.Length;
						uVar4 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
					} while ((long)uVar6 < (long)(int)uVar1);
				}
				return;
			}
		}
		LAB_029c471c:
		ThrowNullReferenceException();
	}

	private void BeginShatter()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		ulong uVar4;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_Object_o *exists;
		int iVar5;
		UnityEngine_ParticleSystem_array *pUVar6;
		ulong uVar7;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_48;

		pUVar6 = this.crackSystems;
		UStack_48.m_ParticleSystem = 0x0;
		this.phase = 3;
		this.phaseTime = 0.0;
		this.shatterClock = 0.0;
		if (pUVar6 != null) {
			iVar5 = (int)pUVar6.Length;
			if (0 < iVar5) {
				bVar3 = false;
				uVar7 = 0;
				uVar4 = pUVar6.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar7) goto LAB_029c48cc;
					__this_00 = pUVar6[uVar7];
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar2 = UnityEngine_Object.op_Implicit(__this_00);
					if (bVar2) {
						if (__this_00 == null) goto LAB_029c48d0;
						UStack_48 = UnityEngine_ParticleSystem.get_emission(__this_00);
						in_x2 = 0x0;
						UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_48,false);
					}
					uVar1 = (uint)pUVar6.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			Courtwork_FX_ColdBloodedFX.SetIceMaterial(this,this.iceShatterMaterial,in_x2);
			pUVar6 = this.shatterSystems;
			if (pUVar6 != null) {
				method_00 = extraout_x1;
				if (0 < (int)pUVar6.Length) {
					uVar7 = 0;
					uVar4 = pUVar6.Length & 0xffffffff;
					do {
						if (uVar4 <= uVar7) {
		LAB_029c48cc:
							ThrowIndexOutOfRangeException();
						}
						Courtwork_FX_ColdBloodedFX.StartSystem(this,pUVar6[uVar7],in_x2);
						uVar1 = (uint)pUVar6.Length;
						uVar4 = (ulong)uVar1;
						uVar7 = uVar7 + 1;
						method_00 = extraout_x1_00;
					} while ((long)uVar7 < (long)(int)uVar1);
				}
				Courtwork_FX_ColdBloodedFX.CutLifetimes(this,0.9,method_00);
				if (this.manualSimulation == false) {
					exists = this.audioSource;
					if (iVar5 < 1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
					}
					bVar3 = UnityEngine_Object.op_Implicit(exists);
					if ((bVar3) && (bVar3 = UnityEngine_Object.op_Implicit(this.shatterClip), bVar3)) {
						if (this.audioSource == null) goto LAB_029c48d0;
						UnityEngine_AudioSource.PlayOneShot(this.audioSource,this.shatterClip);
					}
				}
				return;
			}
		}
		LAB_029c48d0:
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
		MethodInfo *in_x2;
		ulong uVar7;
		MethodInfo *pMVar8;
		long lVar9;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar10;
		ulong uVar11;

		pUVar10 = this.allSystems;
		if (pUVar10 != null) {
			if (0 < (int)pUVar10.Length) {
				bVar1 = false;
				uVar11 = 0;
				uVar7 = pUVar10.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar11) {
		LAB_029c4aa8:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = pUVar10[uVar11];
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					if (bVar3) {
						if (__this_00 == null) goto LAB_029c4aac;
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
						if ((iVar4 != 0) && (bVar3 = Courtwork_FX_ColdBloodedFX.IsShatterChild(this,__this_00,in_x2), !bVar3)) {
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
							in_x2 = (ulong)uVar5;
							if (0 < (int)uVar5) {
								pMVar8 = 0x0;
								lVar9 = 0x8c;
								do {
									pUVar6 = this.particleBuffer;
									if (pUVar6 == null) goto LAB_029c4aac;
									if ((ulong)(uint)pUVar6.Length <= pMVar8) goto LAB_029c4aa8;
									if (maxRemaining < *(float *)((long)pUVar6.m_Items + lVar9 + -0x20)) {
										*(float *)((long)pUVar6.m_Items + lVar9 + -0x20) = maxRemaining;
									}
									pMVar8 = pMVar8 + 1;
									lVar9 = lVar9 + 0x84;
								} while (in_x2 != pMVar8);
							}
							UnityEngine_ParticleSystem.SetParticles(__this_00,this.particleBuffer,uVar5);
						}
					}
					uVar5 = (uint)pUVar10.Length;
					uVar7 = (ulong)uVar5;
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar5);
			}
			return;
		}
		LAB_029c4aac:
		ThrowNullReferenceException();
	}

	private bool IsShatterChild(ParticleSystem ps)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_ParticleSystem_array *pUVar4;
		UnityEngine_ParticleSystem_o *exists;
		long lVar5;
		ulong uVar6;

		pUVar4 = this.shatterSystems;
		if (pUVar4 != null) {
			bVar2 = false;
			lVar5 = 4;
			do {
				uVar1 = (uint)pUVar4.Length;
				uVar6 = lVar5 - 4;
				if ((long)(int)uVar1 <= (long)uVar6) {
		LAB_029c4ba8:
					return (long)uVar6 < (long)(int)uVar1;
				}
				if (uVar1 <= uVar6) {
		LAB_029c4bcc:
					ThrowIndexOutOfRangeException();
				}
				exists = pUVar4[lVar5 + -4];
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Implicit(exists);
				if (bVar3) {
					if (ps == null) break;
					__this_00 = UnityEngine_Component.get_transform(ps);
					pUVar4 = this.shatterSystems;
					if (pUVar4 == null) break;
					if ((uint)pUVar4.Length <= uVar6) goto LAB_029c4bcc;
					if ((pUVar4[lVar5 + -4] == null) || (parent = UnityEngine_Component.get_transform(pUVar4[lVar5 + -4]), __this_00 == null)) break;
					bVar3 = UnityEngine_Transform.IsChildOf(__this_00,parent);
					if (bVar3) goto LAB_029c4ba8;
				}
				pUVar4 = this.shatterSystems;
				lVar5 = lVar5 + 1;
			} while (pUVar4 != null);
		}
		ThrowNullReferenceException();
	}

	private void SetIceMaterial(Material m)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Renderer_array *pUVar5;
		ulong uVar6;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Implicit(m);
		if (!bVar2) {
			return;
		}
		pUVar5 = this.iceRenderers;
		if (pUVar5 != null) {
			if (0 < (int)pUVar5.Length) {
				uVar6 = 0;
				uVar3 = pUVar5.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar6) goto LAB_029c3ff4;
					pUVar4 = pUVar5[uVar6];
					bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
					if (bVar2) {
						if (pUVar4 == null) goto LAB_029c3ff8;
						UnityEngine_Renderer.set_sharedMaterial(pUVar4,m);
					}
					uVar1 = (uint)pUVar5.Length;
					uVar3 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			pUVar5 = this.boardIceRenderers;
			if (pUVar5 != null) {
				if ((int)pUVar5.Length < 1) {
					return;
				}
				uVar6 = 0;
				uVar3 = pUVar5.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar6) {
		LAB_029c3ff4:
						ThrowIndexOutOfRangeException();
					}
					pUVar4 = pUVar5[uVar6];
					bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
					if (bVar2) {
						if (pUVar4 == null) break;
						UnityEngine_Renderer.set_sharedMaterial(pUVar4,m);
					}
					uVar1 = (uint)pUVar5.Length;
					uVar3 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
					if ((long)(int)uVar1 <= (long)uVar6) {
						return;
					}
				} while( true );
			}
		}
		LAB_029c3ff8:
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
		undefined8 uVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		long lVar8;
		UnityEngine_Renderer_o *r;
		UnityEngine_MaterialPropertyBlock_o **ppUVar9;
		longlong lVar10;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;

		iVar3 = this.phase;
		if ((iVar3 == 0) || (iVar3 == 5)) {
			return;
		}
		uVar13 = this.phaseTime;
		uVar16 = this.age;
		fVar11 = 0.0;
		if (0.0 <= dt) {
			fVar11 = dt;
		}
		this.phaseTime = fVar11 + (float)uVar13;
		this.age = fVar11 + (float)uVar16;
		if (this.manualSimulation != false) {
			__this_00 = this.running;
			if (__this_00 != null) {
				iVar3 = 0;
				bVar2 = false;
				do {
					if (__this_00._size <= iVar3) {
						iVar3 = this.phase;
						bVar2 = !bVar2;
						goto LAB_029c3348;
					}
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
						in_x3 = 0x0;
						UnityEngine_ParticleSystem.Simulate(__this_01,fVar11,true,false,false);
						method = extraout_x1_01;
					}
					__this_00 = this.running;
					iVar3 = iVar3 + 1;
				} while (__this_00 != null);
			}
			ThrowNullReferenceException();
		}
		bVar2 = true;
		LAB_029c3348:
		if (iVar3 < 3) {
			if (iVar3 == 1) {
				if ((this.holdUntilCollapse == false) && (this.crackAt <= this.age)) {
					Courtwork_FX_ColdBloodedFX.BeginCrack(this,method);
				}
			}
			else if ((iVar3 == 2) && (this.shatterAt <= this.age)) {
				Courtwork_FX_ColdBloodedFX.BeginShatter(this,method);
			}
		}
		else if (iVar3 == 3) {
			fVar14 = this.age - this.shatterAt;
			fVar11 = 0.0;
			if (0.0 <= fVar14) {
				fVar11 = fVar14;
			}
			this.shatterClock = fVar11;
			if (1.7 <= fVar11) {
				this.phase = 4;
				this.phaseTime = 0.0;
			}
		}
		else if (iVar3 == 4) {
			fVar14 = this.age - this.shatterAt;
			fVar11 = 0.0;
			if (0.0 <= fVar14) {
				fVar11 = fVar14;
			}
			this.shatterClock = fVar11;
			if ((2.5 <= this.phaseTime) || (iVar3 = Courtwork_FX_ColdBloodedFX.LiveParticleCount(this,method), method = extraout_x1_02, iVar3 == 0)) {
				this.phase = 5;
				Courtwork_FX_ColdBloodedFX.ApplyVisuals(this,method);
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
					uVar6 = extraout_x1_04;
				}
				lVar10 = 0;
				if (pUVar5 != null) {
					lVar10 = pUVar5.m_CachedPtr;
				}
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pcRam00000000063b9db8 == (code *)0x0) {
					pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam00000000063b9db8)(0,lVar10);
				return;
			}
		}
		iVar3 = this.phase;
		if (iVar3 == 3) {
			bVar1 = false;
			bVar2 = true;
		}
		else if (iVar3 == 4) {
			bVar2 = true;
			bVar1 = 1.7 <= this.shatterClock;
		}
		else {
			bVar2 = iVar3 == 5;
			if (iVar3 == 1) {
				fVar14 = 0.0;
				bVar1 = false;
				goto LAB_029c40e8;
			}
			if (iVar3 == 5) {
				bVar1 = true;
			}
			else {
				bVar1 = false;
			}
		}
		fVar14 = this.shatterAt - this.crackAt;
		fVar11 = 0.05;
		if (0.05 <= fVar14) {
			fVar11 = fVar14;
		}
		fVar11 = (this.age - this.crackAt) / fVar11;
		fVar14 = 0.0;
		if ((0.0 <= fVar11) && (fVar14 = 1.0, fVar11 <= 1.0)) {
			fVar14 = fVar11;
		}
		LAB_029c40e8:
		if (bVar2) {
			fVar11 = this.shatterClock;
		}
		else {
			fVar11 = 0.0;
		}
		if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar19 = fVar14;
		if (1.0 < fVar14) {
			fVar19 = 1.0;
		}
		fVar18 = fVar11 / 0.9;
		fVar12 = 0.0;
		if (0.0 <= fVar14) {
			fVar12 = fVar19;
		}
		fVar14 = 0.0;
		if ((0.0 <= fVar18) && (fVar14 = fVar18, 1.0 < fVar18)) {
			fVar14 = 1.0;
		}
		fVar14 = fVar12 * fVar12 * (3.0 - (fVar12 + fVar12)) * (1.0 - fVar14 * fVar14 * (3.0 - (fVar14 + fVar14)));
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.iceRenderers,fVar14,fVar11,(bool)(bVar1 ^ 1),in_x3);
		if (bVar1) {
			method_00 = 0x0;
		}
		else {
			method_00 = (ulong)(this.boardFound != false);
		}
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.boardIceRenderers,fVar14,fVar11,SUB81(method_00,0),in_x3);
		fVar12 = this.age;
		fVar18 = (fVar12 + -0.04) / 1.45;
		fVar19 = 0.0;
		if ((0.0 <= fVar18) && (fVar19 = fVar18, 1.0 < fVar18)) {
			fVar19 = 1.0;
		}
		fVar20 = (fVar12 + -0.2) / 1.5;
		fVar19 = 1.0 - fVar19;
		fVar18 = 0.0;
		if ((0.0 <= fVar20) && (fVar18 = fVar20, 1.0 < fVar20)) {
			fVar18 = 1.0;
		}
		fVar18 = 1.0 - fVar18;
		fVar21 = (fVar12 - (this.shatterAt + -0.15)) / 1.15;
		fVar20 = 0.0;
		if ((0.0 <= fVar21) && (fVar20 = fVar21, 1.0 < fVar21)) {
			fVar20 = 1.0;
		}
		fVar21 = 1.0 - fVar19 * fVar19 * fVar19;
		fVar12 = (fVar12 - (this.shatterAt + 0.85)) / 0.9;
		fVar20 = fVar20 * fVar20 * (3.0 - (fVar20 + fVar20));
		fVar19 = 0.0;
		if ((0.0 <= fVar12) && (fVar19 = fVar12, 1.0 < fVar12)) {
			fVar19 = 1.0;
		}
		fVar22 = 1.0 - fVar19 * fVar19 * (3.0 - (fVar19 + fVar19));
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.floorFrost,fVar21,fVar20,fVar22,method_00);
		fVar12 = 0.0;
		fVar19 = 0.0;
		if (this.boardFound != false) {
			fVar19 = 1.0;
		}
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.boardFrost,1.0 - fVar18 * fVar18 * fVar18,fVar20,fVar22 * fVar19, method_00);
		fVar18 = fVar11 / 0.7;
		fVar19 = 0.0;
		if ((0.0 <= fVar18) && (fVar19 = fVar18, 1.0 < fVar18)) {
			fVar19 = 1.0;
		}
		fVar18 = 0.0;
		fVar20 = this.age;
		if (bVar2) {
			fVar12 = fVar11 / 0.058;
			fVar15 = 0.0;
			if ((0.0 <= fVar12) && (fVar15 = fVar12, 1.0 < fVar12)) {
				fVar15 = 1.0;
			}
			fVar12 = 0.0;
			if (0.0 <= fVar11 + -0.058) {
				fVar12 = fVar11 + -0.058;
			}
			fVar12 = (float)func_0x05c33a20(fVar12 * -4.8);
			fVar17 = (fVar11 + -0.18) / 0.15;
			if ((0.0 <= fVar17) && (fVar18 = fVar17, 1.0 < fVar17)) {
				fVar18 = 1.0;
			}
			fVar17 = (fVar11 + -0.33) / 0.42;
			fVar11 = 0.0;
			if ((0.0 <= fVar17) && (fVar11 = fVar17, 1.0 < fVar17)) {
				fVar11 = 1.0;
			}
			fVar12 = fVar12 * fVar15 * fVar15 * (3.0 - (fVar15 + fVar15)) * 1.48;
			fVar18 = fVar18 * fVar18 * (3.0 - (fVar18 + fVar18)) * 0.25 * (1.0 - fVar11 * fVar11 * (3.0 - (fVar11 + fVar11)));
		}
		fVar15 = fVar20 / 0.085;
		fVar11 = 0.0;
		if ((0.0 <= fVar15) && (fVar11 = fVar15, 1.0 < fVar15)) {
			fVar11 = 1.0;
		}
		r = this.groundGlow;
		fVar21 = fVar21 * 4.0;
		fVar15 = 0.0;
		if ((0.0 <= fVar21) && (fVar15 = fVar21, 1.0 < fVar21)) {
			fVar15 = 1.0;
		}
		fVar21 = (float)func_0x05c33a30(fVar20 * 1.9);
		fVar20 = (float)func_0x05c33a20(fVar20 * -4.2);
		fVar14 = (fVar20 * 1.5 + (1.0 - fVar19 * fVar19 * (3.0 - (fVar19 + fVar19))) * (fVar14 * fVar14 * 0.7 + (fVar21 * 0.5 + 0.5) * 0.12 + 0.4) + fVar12) * fVar11 * fVar11 * (3.0 - (fVar11 + fVar11));
		Courtwork_FX_ColdBloodedFX.SetGlow(this,r,fVar22 * (fVar18 + fVar14) * fVar15 * fVar15 * (3.0 - (fVar15 + fVar15)), method_00);
		pUVar4 = this.boardGlow;
		fVar11 = 0.0;
		if (this.boardFound != false) {
			fVar11 = 1.0;
		}
		fVar22 = fVar22 * fVar14 * 0.9 * fVar11;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
		if (!bVar2) {
			return;
		}
		if (pUVar4 != null) {
			UnityEngine_Renderer.set_enabled(pUVar4,0.002 < fVar22);
			bVar2 = UnityEngine_Renderer.get_enabled(pUVar4);
			if (!bVar2) {
				return;
			}
			ppUVar9 = &this.block;
			pUVar7 = *ppUVar9;
			if (pUVar7 == null) {
				pUVar7 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
				*ppUVar9 = pUVar7;
				func_0x02614f88(ppUVar9,pUVar7);
				pUVar7 = *ppUVar9;
			}
			UnityEngine_Renderer.GetPropertyBlock(pUVar4,pUVar7);
			pUVar7 = *ppUVar9;
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar7 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset,fVar22);
				pUVar7 = *ppUVar9;
				if (pUVar4 == null) {
					ThrowNullReferenceException(0,pUVar7,0);
				}
				lVar8 = pUVar4.m_CachedPtr;
				if (lVar8 != 0) {
					lVar10 = 0;
					if (pUVar7 != null) {
						lVar10 = pUVar7.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar8,lVar10);
					return;
				}
				FUN_05931ee8(pUVar4,0);
			}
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
		LAB_029c4cb4:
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
					if ((uint)pUVar5.Length <= uVar8) goto LAB_029c4cb4;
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

	private void ApplyVisuals()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *exists;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		long lVar5;
		UnityEngine_Renderer_o *r;
		UnityEngine_MaterialPropertyBlock_o **ppUVar6;
		longlong lVar7;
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

		iVar1 = this.phase;
		if (iVar1 == 3) {
			bVar2 = false;
			bVar3 = true;
		}
		else if (iVar1 == 4) {
			bVar3 = true;
			bVar2 = 1.7 <= this.shatterClock;
		}
		else {
			bVar3 = iVar1 == 5;
			if (iVar1 == 1) {
				fVar10 = 0.0;
				bVar2 = false;
				goto LAB_029c40e8;
			}
			if (iVar1 == 5) {
				bVar2 = true;
			}
			else {
				bVar2 = false;
			}
		}
		fVar10 = this.shatterAt - this.crackAt;
		fVar8 = 0.05;
		if (0.05 <= fVar10) {
			fVar8 = fVar10;
		}
		fVar8 = (this.age - this.crackAt) / fVar8;
		fVar10 = 0.0;
		if ((0.0 <= fVar8) && (fVar10 = 1.0, fVar8 <= 1.0)) {
			fVar10 = fVar8;
		}
		LAB_029c40e8:
		if (bVar3) {
			fVar8 = this.shatterClock;
		}
		else {
			fVar8 = 0.0;
		}
		if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_FX_ColdBloodedFX_TypeInfo,method);
		}
		fVar14 = fVar10;
		if (1.0 < fVar10) {
			fVar14 = 1.0;
		}
		fVar13 = fVar8 / 0.9;
		fVar9 = 0.0;
		if (0.0 <= fVar10) {
			fVar9 = fVar14;
		}
		fVar10 = 0.0;
		if ((0.0 <= fVar13) && (fVar10 = fVar13, 1.0 < fVar13)) {
			fVar10 = 1.0;
		}
		fVar10 = fVar9 * fVar9 * (3.0 - (fVar9 + fVar9)) * (1.0 - fVar10 * fVar10 * (3.0 - (fVar10 + fVar10)));
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.iceRenderers,fVar10,fVar8,(bool)(bVar2 ^ 1),in_x3);
		if (bVar2) {
			method_00 = 0x0;
		}
		else {
			method_00 = (ulong)(this.boardFound != false);
		}
		Courtwork_FX_ColdBloodedFX.ApplyIce(this,this.boardIceRenderers,fVar10,fVar8,SUB81(method_00,0),in_x3);
		fVar9 = this.age;
		fVar13 = (fVar9 + -0.04) / 1.45;
		fVar14 = 0.0;
		if ((0.0 <= fVar13) && (fVar14 = fVar13, 1.0 < fVar13)) {
			fVar14 = 1.0;
		}
		fVar15 = (fVar9 + -0.2) / 1.5;
		fVar14 = 1.0 - fVar14;
		fVar13 = 0.0;
		if ((0.0 <= fVar15) && (fVar13 = fVar15, 1.0 < fVar15)) {
			fVar13 = 1.0;
		}
		fVar13 = 1.0 - fVar13;
		fVar16 = (fVar9 - (this.shatterAt + -0.15)) / 1.15;
		fVar15 = 0.0;
		if ((0.0 <= fVar16) && (fVar15 = fVar16, 1.0 < fVar16)) {
			fVar15 = 1.0;
		}
		fVar16 = 1.0 - fVar14 * fVar14 * fVar14;
		fVar9 = (fVar9 - (this.shatterAt + 0.85)) / 0.9;
		fVar15 = fVar15 * fVar15 * (3.0 - (fVar15 + fVar15));
		fVar14 = 0.0;
		if ((0.0 <= fVar9) && (fVar14 = fVar9, 1.0 < fVar9)) {
			fVar14 = 1.0;
		}
		fVar17 = 1.0 - fVar14 * fVar14 * (3.0 - (fVar14 + fVar14));
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.floorFrost,fVar16,fVar15,fVar17,method_00);
		fVar9 = 0.0;
		fVar14 = 0.0;
		if (this.boardFound != false) {
			fVar14 = 1.0;
		}
		Courtwork_FX_ColdBloodedFX.SetFrost(this,this.boardFrost,1.0 - fVar13 * fVar13 * fVar13,fVar15,fVar17 * fVar14, method_00);
		fVar13 = fVar8 / 0.7;
		fVar14 = 0.0;
		if ((0.0 <= fVar13) && (fVar14 = fVar13, 1.0 < fVar13)) {
			fVar14 = 1.0;
		}
		fVar13 = 0.0;
		fVar15 = this.age;
		if (bVar3) {
			fVar9 = fVar8 / 0.058;
			fVar11 = 0.0;
			if ((0.0 <= fVar9) && (fVar11 = fVar9, 1.0 < fVar9)) {
				fVar11 = 1.0;
			}
			fVar9 = 0.0;
			if (0.0 <= fVar8 + -0.058) {
				fVar9 = fVar8 + -0.058;
			}
			fVar9 = (float)func_0x05c33a20(fVar9 * -4.8);
			fVar12 = (fVar8 + -0.18) / 0.15;
			if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
				fVar13 = 1.0;
			}
			fVar12 = (fVar8 + -0.33) / 0.42;
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = fVar12, 1.0 < fVar12)) {
				fVar8 = 1.0;
			}
			fVar9 = fVar9 * fVar11 * fVar11 * (3.0 - (fVar11 + fVar11)) * 1.48;
			fVar13 = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13)) * 0.25 * (1.0 - fVar8 * fVar8 * (3.0 - (fVar8 + fVar8)));
		}
		fVar11 = fVar15 / 0.085;
		fVar8 = 0.0;
		if ((0.0 <= fVar11) && (fVar8 = fVar11, 1.0 < fVar11)) {
			fVar8 = 1.0;
		}
		r = this.groundGlow;
		fVar16 = fVar16 * 4.0;
		fVar11 = 0.0;
		if ((0.0 <= fVar16) && (fVar11 = fVar16, 1.0 < fVar16)) {
			fVar11 = 1.0;
		}
		fVar16 = (float)func_0x05c33a30(fVar15 * 1.9);
		fVar15 = (float)func_0x05c33a20(fVar15 * -4.2);
		fVar10 = (fVar15 * 1.5 + (1.0 - fVar14 * fVar14 * (3.0 - (fVar14 + fVar14))) * (fVar10 * fVar10 * 0.7 + (fVar16 * 0.5 + 0.5) * 0.12 + 0.4) + fVar9) * fVar8 * fVar8 * (3.0 - (fVar8 + fVar8));
		Courtwork_FX_ColdBloodedFX.SetGlow(this,r,fVar17 * (fVar13 + fVar10) * fVar11 * fVar11 * (3.0 - (fVar11 + fVar11)), method_00);
		exists = this.boardGlow;
		fVar8 = 0.0;
		if (this.boardFound != false) {
			fVar8 = 1.0;
		}
		fVar17 = fVar17 * fVar10 * 0.9 * fVar8;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar3) {
			return;
		}
		if (exists != null) {
			UnityEngine_Renderer.set_enabled(exists,0.002 < fVar17);
			bVar3 = UnityEngine_Renderer.get_enabled(exists);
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
			UnityEngine_Renderer.GetPropertyBlock(exists,pUVar4);
			pUVar4 = *ppUVar6;
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar4 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset,fVar17);
				pUVar4 = *ppUVar6;
				if (exists == null) {
					ThrowNullReferenceException(0,pUVar4,0);
				}
				lVar5 = exists.m_CachedPtr;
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
				FUN_05931ee8(exists,0);
			}
		}
		ThrowNullReferenceException();
	}

	private void ApplyIce(Renderer[] renderers, float crack, float shatterSeconds, bool visible)
	{
		int nameID;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		UnityEngine_Transform_o *t;
		MethodInfo *method_00;
		ulong uVar6;
		UnityEngine_MaterialPropertyBlock_o **ppUVar7;
		UnityEngine_Object_o *exists;
		ulong uVar8;
		float value;

		ppUVar7 = &this.block;
		if (*ppUVar7 == null) {
			pUVar5 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar5);
			*ppUVar7 = pUVar5;
			func_0x02614f88(ppUVar7,pUVar5);
		}
		if (renderers != null) {
			if (0 < (int)renderers.Length) {
				bVar3 = false;
				bVar2 = false;
				uVar8 = 0;
				uVar6 = renderers.Length & 0xffffffff;
				do {
					exists = renderers[uVar8];
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar4 = UnityEngine_Object.op_Implicit(exists);
					if (bVar4) {
						if (exists == null) goto LAB_029c4f28;
						UnityEngine_Renderer.set_enabled(exists,visible);
						if (visible) {
							UnityEngine_Renderer.GetPropertyBlock(exists,*ppUVar7);
							pUVar5 = *ppUVar7;
							if (!bVar3) {
								if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = true;
							}
							if (pUVar5 == null) goto LAB_029c4f28;
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets. interfaceType,this.age);
							if (this.block == null) goto LAB_029c4f28;
							UnityEngine_MaterialPropertyBlock.SetFloat(this.block, *(int *)((long)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets. interfaceType + 4),crack);
							if (*ppUVar7 == null) goto LAB_029c4f28;
							method_00 = 0x0;
							UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar7,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.offset, shatterSeconds);
							pUVar5 = this.block;
							nameID = *(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.field_0xc;
							t = UnityEngine_Component.get_transform(exists);
							value = Courtwork_FX_ColdBloodedFX.FloorLocalY(this,t,method_00);
							if (pUVar5 == null) goto LAB_029c4f28;
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,nameID,value);
							UnityEngine_Renderer.SetPropertyBlock(exists,*ppUVar7);
						}
					}
					uVar1 = (uint)renderers.Length;
					uVar6 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			return;
		}
		LAB_029c4f28:
		ThrowNullReferenceException();
	}

	private float FloorLocalY(Transform t)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		pUVar2 = this.groundAnchor;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(pUVar2);
		if (bVar1) {
			if (this.groundAnchor == null) goto LAB_029c53a0;
			UVar4 = UnityEngine_Transform.get_position(this.groundAnchor);
			fVar3 = UVar4.y;
		}
		else {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_029c53a0;
			UVar4 = UnityEngine_Transform.get_position(pUVar2);
			fVar3 = this.rimHeight;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_029c53a0;
			UVar5 = UnityEngine_Transform.get_lossyScale(pUVar2);
			fVar3 = UVar4.y - fVar3 * UVar5.y;
		}
		if (t != null) {
			UVar4 = UnityEngine_Transform.get_position(t);
			UVar4.y = fVar3;
			UVar4 = UnityEngine_Transform.InverseTransformPoint(t,UVar4);
			return UVar4.y;
		}
		LAB_029c53a0:
		ThrowNullReferenceException();
	}

	private void SetFrost(Renderer r, float spread, float dissolve, float fade)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		long lVar5;
		longlong lVar6;
		UnityEngine_MaterialPropertyBlock_o **ppUVar7;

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
			ppUVar7 = &this.block;
			pUVar4 = *ppUVar7;
			if (pUVar4 == null) {
				pUVar4 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar4);
				*ppUVar7 = pUVar4;
				func_0x02614f88(ppUVar7,pUVar4);
				pUVar4 = *ppUVar7;
			}
			UnityEngine_Renderer.GetPropertyBlock(r,pUVar4);
			pUVar4 = *ppUVar7;
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar4 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1]. interfaceType,spread);
				if (*ppUVar7 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar7,*(int *)((long)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1] .interfaceType + 4),dissolve);
					if (*ppUVar7 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar7,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset,fade);
						if (*ppUVar7 != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar7,*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets. interfaceType,this.age);
							pUVar4 = this.block;
							if (r == null) {
								ThrowNullReferenceException(0,pUVar4,0);
							}
							lVar5 = r.m_CachedPtr;
							if (lVar5 != 0) {
								lVar6 = 0;
								if (pUVar4 != null) {
									lVar6 = pUVar4.m_Ptr;
								}
								if (pcRam00000000063b8c98 == (code *)0x0) {
									pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam00000000063b8c98)(lVar5,lVar6);
								return;
							}
							FUN_05931ee8(r,0);
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetGlow(Renderer r, float fade)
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
			UnityEngine_Renderer.set_enabled(r,0.002 < fade);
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
			if (*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset,fade);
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

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		UnityEngine_ParticleSystem_array *pUVar2;
		UnityEngine_Renderer_array *pUVar3;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;

		pIVar1 = UnityEngine_ParticleSystem___TypeInfo;
		this.playOnEnable = true;
		this.destroyWhenDone = true;
		this.crackStart = 4.5;
		this.crackDuration = 0.85;
		this.rimHeight = 3.05;
		this.boardDistance = 0.375;
		pUVar2 = func_0x02614ff8(pIVar1,0);
		this.blastSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.loopSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.crackSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.shatterSystems = pUVar2;
		func_0x02614f88();
		pUVar2 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.allSystems = pUVar2;
		func_0x02614f88();
		pUVar3 = func_0x02614ff8(UnityEngine_Renderer___TypeInfo,0);
		this.iceRenderers = pUVar3;
		func_0x02614f88();
		pUVar3 = func_0x02614ff8(UnityEngine_Renderer___TypeInfo,0);
		this.boardIceRenderers = pUVar3;
		func_0x02614f88();
		__this_00 =  func_0x02615454(System_Collections_Generic_List<ParticleSystem>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,0x20, Method_System_Collections_Generic_List<ParticleSystem>__ctor__);
		this.running = __this_00;
		func_0x02614f88(&this.running,__this_00);
		this.boardFound = true;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		System_String_o *pSVar1;
		int iVar2;

		iVar2 = UnityEngine_Shader.PropertyToID("_Age");
		*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.interfaceType = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID("_Crack");
		*(int *)((long)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID("_Shatter");
		pSVar1 = "_FloorY";
		Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.offset = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Spread";
		*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets.field_0xc = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Dissolve";
		*(int *)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].interfaceType = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Fade";
		*(int *)((long)&Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].interfaceType + 4) = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		Courtwork_FX_ColdBloodedFX_TypeInfo.interfaceOffsets[1].offset = iVar2;
		return;
	}
}

