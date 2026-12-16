// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum StreetFX.Motion // TypeDefIndex: 2698
{
	// Fields
	public int value__; // 0x0
	public const StreetFX.Motion Tag = 0;
	public const StreetFX.Motion Splash = 1;
	public const StreetFX.Motion Speaker = 2;
	public const StreetFX.Motion Cone = 3;
	public const StreetFX.Motion Vinyl = 4;
	public const StreetFX.Motion Bars = 5;
	public const StreetFX.Motion Chain = 6;
	public const StreetFX.Motion Medal = 7;
	public const StreetFX.Motion Skyline = 8;
	public const StreetFX.Motion Sunset = 9;
	public const StreetFX.Motion Ball = 10;
	public const StreetFX.Motion Crown = 11;
	public const StreetFX.Motion Feather = 12;
	public const StreetFX.Motion Floor = 13;
	public const StreetFX.Motion Halo = 14;
	public const StreetFX.Motion Spiral = 15;
	public const StreetFX.Motion Saucer = 16;
	public const StreetFX.Motion Tractor = 17;
	public const StreetFX.Motion Lift = 18;
	public const StreetFX.Motion Blaze = 19;
	public const StreetFX.Motion Flake = 20;
	public const StreetFX.Motion Aurora = 21;
	public const StreetFX.Motion Fountain = 22;
	public const StreetFX.Motion Gate = 23;
	public const StreetFX.Motion Eclipse = 24;
	public const StreetFX.Motion Eye = 25;
	public const StreetFX.Motion Blades = 26;
	public const StreetFX.Motion Seal = 27;
	public const StreetFX.Motion Coin = 28;
	public const StreetFX.Motion Garland = 29;
	public const StreetFX.Motion Tree = 30;
	public const StreetFX.Motion Bird = 31;
	public const StreetFX.Motion Wing = 32;
	public const StreetFX.Motion Bolt = 33;
	public const StreetFX.Motion Bough = 34;
	public const StreetFX.Motion Bloom = 35;
	public const StreetFX.Motion Wake = 36;
	public const StreetFX.Motion Veil = 37;
	public const StreetFX.Motion Flood = 38;
	public const StreetFX.Motion Sleigh = 39;
	public const StreetFX.Motion Parcel = 40;
	public const StreetFX.Motion Lid = 41;
	public const StreetFX.Motion Frost = 42;
	public const StreetFX.Motion Peppermint = 43;
	public const StreetFX.Motion Charge = 44;
	public const StreetFX.Motion Beam = 45;
	public const StreetFX.Motion Cyclone = 46;
	public const StreetFX.Motion Impact = 47;
	public const StreetFX.Motion HaloSky = 48;
	public const StreetFX.Motion Comet = 49;
	public const StreetFX.Motion Converge = 50;
	public const StreetFX.Motion PulseRing = 51;
	public const StreetFX.Motion Aftershock = 52;
	public const StreetFX.Motion Flare = 53;
	public const StreetFX.Motion Arc = 54;
	public const StreetFX.Motion Crest = 55;
	public const StreetFX.Motion Shock = 56;
	public const StreetFX.Motion Crack = 57;
	public const StreetFX.Motion Crater = 58;
	public const StreetFX.Motion Rubble = 59;
}

// Namespace: 
[Serializable]
public struct StreetFX.Part // TypeDefIndex: 2699
{
	// Fields
	public Renderer mesh; // 0x0
	public StreetFX.Motion motion; // 0x8
	public Vector3 anchor; // 0xC
	public float delay; // 0x18
	public float side; // 0x1C
	public float index; // 0x20
}

// Namespace: Courtwork.FX
public sealed class StreetFX : MonoBehaviour, ICourtFX // TypeDefIndex: 2700
{
	// Fields
	private float courtWidth; // 0x20
	private float courtLength; // 0x24
	private float hoopScale; // 0x28
	private Transform hoopRoot; // 0x30
	private List<Renderer> hidden; // 0x38
	private static readonly Dictionary<Renderer, StreetFX> Owners; // 0x0
	[HideInInspector]
	public Material pullMaterial; // 0x40
	private static readonly int Pull; // 0x8
	private static readonly int Focus; // 0xC
	private static StreetFX gravityOwner; // 0x10
	[TupleElementNames(new[] { "source", "copy" })]
	private readonly List<ValueTuple<MeshRenderer, MeshRenderer>> pulled; // 0x48
	private bool collected; // 0x50
	private float pull; // 0x54
	[HideInInspector]
	public StreetFX.Part[] parts; // 0x58
	[HideInInspector]
	public ParticleSystem[] emitters; // 0x60
	[HideInInspector]
	public Transform ground; // 0x68
	[HideInInspector]
	public AudioSource sound; // 0x70
	[HideInInspector]
	public float hold; // 0x78
	[CompilerGenerated]
	private float <Age>k__BackingField; // 0x7C
	[CompilerGenerated]
	private bool <IsFinished>k__BackingField; // 0x80
	private bool preview; // 0x81
	private bool playing; // 0x82
	private float exit; // 0x84
	private MaterialPropertyBlock block; // 0x88
	private static readonly int Beat; // 0x18
	private static readonly int Fade; // 0x1C

	// Properties
	public float Age { get; set; }
	public bool IsFinished { get; set; }
	public bool Ending { get; }

	// Methods

	private void FitEncore()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_array *pUVar6;
		System___Canon_array *collection;
		long *plVar7;
		undefined8 *puVar8;
		UnityEngine_Object_o *exists;
		UnityEngine_Transform_o *__this_01;
		System_String_o *__this_02;
		MethodInfo *extraout_x1;
		Courtwork_FX_StreetFX_Part_array *pCVar9;
		Il2CppImage *pIVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		ulong uVar12;
		int *piVar13;
		UnityEngine_Transform_o **ppUVar14;
		Il2CppClass *__this_03;
		long lVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o origin;
		UnityEngine_SceneManagement_Scene_o UStack_c8;
		UnityEngine_RaycastHit_o UStack_c0;

		pCVar9 = this.parts;
		UStack_c8.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		UStack_c0.m_Collider.m_rawData = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		if (pCVar9 == null) goto LAB_029c8f54;
		if (pCVar9.Length == 0) {
			return;
		}
		if ((int)pCVar9.Length == 0) {
		LAB_029c8cbc:
			ThrowIndexOutOfRangeException();
		}
		if (pCVar9[0].motion < 0xf) {
			return;
		}
		Courtwork_FX_StreetFX.RestoreHoop(this,method);
		ppUVar14 = &this.hoopRoot;
		*ppUVar14 = 0x0;
		this.hoopScale = 1.0;
		this.courtWidth = 14.0;
		this.courtLength = 26.0;
		func_0x02614f88(ppUVar14,0);
		pUVar5 = UnityEngine_Component.get_transform(this);
		if (pUVar5 == null) goto LAB_029c8f54;
		UVar21 = UnityEngine_Transform.get_lossyScale(pUVar5);
		if (UVar21.y < 0.9) {
			this.courtWidth = 8.0;
			this.courtLength = 5.0;
			return;
		}
		pCVar9 = this.parts;
		if (pCVar9 == null) goto LAB_029c8f54;
		if ((int)pCVar9.Length == 0) goto LAB_029c8cbc;
		uVar1 = pCVar9[0].motion;
		if (0x2c < uVar1) {
			return;
		}
		if ((1L << ((ulong)uVar1 & 0x3f) & 0x104000090000U) == 0) {
			return;
		}
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(0x3f666666,UVar21.y,UVar21.z);
		}
		if ((this.preview == false) && (__this_03 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType, __this_03 != null)) {
			pIVar10 = __this_03.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(System_Collections_Generic_ICollection_HoopRim__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<HoopRim>_TypeInfo) {
						pIVar10 = pIVar10 + (long)*piVar13 * 0x10 + 0x130;
						goto LAB_029c8900;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(__this_03,System_Collections_Generic_ICollection<HoopRim>_TypeInfo,0);
		LAB_029c8900:
			iVar4 = (**(code **)pIVar10)(__this_03,*(undefined8 *)(pIVar10 + 8));
			if (iVar4 == 0) goto LAB_029c8910;
		}
		else {
		LAB_029c8910:
			__this_03 = func_0x02615454(System_Collections_Generic_List<HoopRim>_TypeInfo);
			System_Collections_Generic_List<__Canon>.ctor(__this_03, Method_System_Collections_Generic_List<HoopRim>__ctor__);
			__this_00 = UnityEngine_Component.get_gameObject(this);
			if (__this_00 == null) goto LAB_029c8f54;
			UStack_c8 = UnityEngine_GameObject.get_scene(__this_00);
			pUVar6 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_c8);
			if (pUVar6 == null) goto LAB_029c8f54;
			uVar1 = (uint)pUVar6.Length;
			if (0 < (int)uVar1) {
				lVar15 = 0;
				do {
					if (uVar1 <= (uint)lVar15) goto LAB_029c8cbc;
					if ((pUVar6[lVar15] == null) || (collection = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar6[lVar15],  Method_UnityEngine_GameObject_GetComponentsInChildren<HoopRim>__), __this_03 == null)) goto LAB_029c8f54;
					System_Collections_Generic_List<__Canon>.AddRange(__this_03, collection, Method_System_Collections_Generic_List<HoopRim>_AddRange__);
					uVar1 = (uint)pUVar6.Length;
					lVar15 = lVar15 + 1;
				} while ((int)lVar15 < (int)uVar1);
			}
		}
		if (__this_03 != null) {
			pIVar10 = __this_03.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_HoopRim__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerable<HoopRim>_TypeInfo) {
						pIVar10 = pIVar10 + (long)*piVar13 * 0x10 + 0x130;
						goto LAB_029c8a1c;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(__this_03,System_Collections_Generic_IEnumerable<HoopRim>_TypeInfo,0);
		LAB_029c8a1c:
			plVar7 = (long *)(**(code **)pIVar10)(__this_03,*(undefined8 *)(pIVar10 + 8));
			bVar3 = false;
			fVar18 = 35.0;
			do {
				fVar17 = fVar18;
				lVar15 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar15 + 0x126);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar15 + 0x90) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar15 + (long)*piVar13 * 0x10 + 0x130);
							goto LAB_029c8adc;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *)func_0x0265150c(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029c8adc:
				uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar12 & 1) == 0) {
					if (plVar7 == (long *)0x0) goto LAB_029c8dec;
					lVar15 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar15 + 0x126);
					if (uVar12 == 0) goto LAB_029c8dc4;
					piVar13 = (int *)(*(long *)(lVar15 + 0x90) + 8);
					goto LAB_029c8dac;
				}
				lVar15 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar15 + 0x126);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar15 + 0x90) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_HoopRim__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<HoopRim>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar15 + (long)*piVar13 * 0x10 + 0x130);
							goto LAB_029c8b40;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *) func_0x0265150c(plVar7,System_Collections_Generic_IEnumerator<HoopRim>_TypeInfo,0);
		LAB_029c8b40:
				exists = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Implicit(exists);
				fVar18 = fVar17;
				if (bVar2) {
					pUVar5 = UnityEngine_Component.get_transform(this);
					__this_01 = UnityEngine_Component.get_transform(exists);
					UVar21 = UnityEngine_Transform.get_position(__this_01);
					UVar21 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar21);
					fVar18 = UVar21.z;
					fVar19 = UVar21.x;
					if (fVar18 * fVar18 + fVar19 * fVar19 + UVar21.y * UVar21.y < 0.04) {
						pUVar5 = UnityEngine_Component.get_transform(exists);
						pUVar5 = UnityEngine_Transform.get_parent(pUVar5);
						*ppUVar14 = pUVar5;
						func_0x02614f88(ppUVar14);
						while (bVar2 = UnityEngine_Object.op_Implicit(*ppUVar14), bVar2) {
							__this_02 = UnityEngine_Object.get_name(*ppUVar14);
							bVar2 = System_String.StartsWith(__this_02,"RimHinge");
							if (!bVar2) break;
							pUVar5 = UnityEngine_Transform.get_parent(*ppUVar14);
							*ppUVar14 = pUVar5;
							func_0x02614f88(ppUVar14);
						}
						UVar21 = UnityEngine_Transform.get_localPosition(this.ground);
						fVar16 = UVar21.y / -3.03;
						fVar20 = 0.8;
						if ((0.8 <= fVar16) && (fVar20 = fVar16, 1.15 < fVar16)) {
							fVar20 = 1.15;
						}
						this.hoopScale = fVar20;
					}
					bVar2 = false;
					if ((fVar18 < fVar17) && (bVar2 = false, !NAN(ABS(fVar19)))) {
						bVar2 = ABS(fVar19) < 1.0;
					}
					if (!(bool)(bVar2 & 5.0 < fVar18)) {
						fVar18 = fVar17;
					}
				}
			} while( true );
		}
		LAB_029c8f54:
		ThrowNullReferenceException();
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_029c8dac:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar15 + (long)*piVar13 * 0x10 + 0x130);
				goto LAB_029c8de0;
			}
		}
		LAB_029c8dc4:
		puVar8 = (undefined8 *)func_0x0265150c(plVar7,System_IDisposable_TypeInfo,0);
		LAB_029c8de0:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_029c8dec:
		if (35.0 <= fVar17) {
			fVar17 = this.courtLength;
		}
		else {
			this.courtLength = fVar17;
		}
		fVar17 = fVar17 * 0.62;
		fVar18 = 8.0;
		if ((8.0 <= fVar17) && (fVar18 = fVar17, 15.0 < fVar17)) {
			fVar18 = 15.0;
		}
		this.courtWidth = fVar18;
		pUVar5 = UnityEngine_Component.get_transform(this);
		if (pUVar5 != null) {
			UVar21 = UnityEngine_Transform.get_position(pUVar5);
			pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar18 = (float)pIVar11[1].offset;
			fVar17 = *(float *)&pIVar11[1].field_0xc;
			fVar19 = *(float *)&pIVar11[2].interfaceType;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 != null) {
				direction = UnityEngine_Transform.get_right(pUVar5);
				fVar20 = this.courtWidth;
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				origin.y = UVar21.y + fVar17;
				origin.x = UVar21.x + fVar18;
				origin.z = UVar21.z + fVar19;
				bVar3 = UnityEngine_Physics.Raycast(origin,direction,&UStack_c0,fVar20 * 0.5,-1,1);
				if (!bVar3) {
					return;
				}
				if (UStack_c0.m_Distance <= 3.0) {
					return;
				}
				this.courtWidth = UStack_c0.m_Distance + UStack_c0.m_Distance + -0.25;
				return;
			}
		}
		goto LAB_029c8f54;
	}

	private void HideHoop()
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		ushort uVar6;
		System_Collections_Generic_List_Renderer__o *pSVar7;
		System___Canon_array *pSVar8;
		System_String_o *__this_00;
		Il2CppClass *pIVar9;
		MethodInfo *extraout_x1;
		System_String_o *b;
		System_String_o **ppSVar10;
		UnityEngine_Renderer_array *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Object_o *__this_01;
		uint uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;

		pUVar12 = this.hoopRoot;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Implicit(pUVar12);
		if ((bVar4) && (this.hidden == null)) {
			pSVar7 =  func_0x02615454(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<__Canon>.ctor(pSVar7, Method_System_Collections_Generic_List<Renderer>__ctor__);
			this.hidden = pSVar7;
			func_0x02614f88(&this.hidden,pSVar7);
			if ((this.hoopRoot == null) || (pSVar8 = UnityEngine_Component.GetComponentsInChildren<__Canon>(this.hoopRoot,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__), pSVar8 == null)) {
		LAB_029c988c:
				ThrowNullReferenceException();
			}
			uVar2 = (uint)pSVar8.Length;
			if (0 < (int)uVar2) {
				bVar4 = false;
				uVar13 = 0;
				do {
					if (uVar2 <= uVar13) goto LAB_029c9890;
					__this_01 = pSVar8[(int)uVar13];
					if ((__this_01 == null) || (pUVar12 = UnityEngine_Component.get_transform(__this_01), pUVar12 == null)) goto LAB_029c988c;
					UVar17 = UnityEngine_Transform.get_position(pUVar12);
					pUVar12 = UnityEngine_Component.get_transform(this);
					if (pUVar12 == null) goto LAB_029c988c;
					UVar18 = UnityEngine_Transform.get_position(pUVar12);
					fVar14 = UVar17.x - UVar18.x;
					fVar15 = UVar17.y - UVar18.y;
					fVar16 = UVar17.z - UVar18.z;
					if ((3.0 < fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15) || (__this_00 = UnityEngine_Object.get_name(__this_01), __this_00 == null)) goto LAB_029c9858;
					iVar1 = __this_00._stringLength;
					if (iVar1 < 9) {
						if (iVar1 < 6) {
							if (iVar1 == 3) {
								uVar6 = System_String.get_Chars(__this_00,0);
								if (uVar6 == 0x4e) {
									ppSVar10 = &"Net";
								}
								else {
									if (uVar6 != 0x52) goto LAB_029c9858;
									ppSVar10 = &"Rim";
								}
							}
							else {
								if (iVar1 != 5) goto LAB_029c9858;
								ppSVar10 = &"Glass";
							}
						}
						else if (iVar1 == 6) {
							uVar6 = System_String.get_Chars(__this_00,0);
							if (uVar6 == 0x42) {
								ppSVar10 = &"Border";
							}
							else {
								if (uVar6 != 0x54) goto LAB_029c9858;
								ppSVar10 = &"Target";
							}
						}
						else if (iVar1 == 7) {
							ppSVar10 = &"RopeNet";
						}
						else {
							if (iVar1 != 8) goto LAB_029c9858;
							uVar6 = System_String.get_Chars(__this_00,0);
							if (uVar6 == 0x43) {
								ppSVar10 = &"ChainNet";
							}
							else if (uVar6 == 0x48) {
								ppSVar10 = &"Hoop_Far";
							}
							else {
								if (uVar6 != 0x52) goto LAB_029c9858;
								ppSVar10 = &"RimMount";
							}
						}
						goto LAB_029c9748;
					}
					if (iVar1 < 0xe) {
						if (iVar1 == 9) {
							ppSVar10 = &"Backboard";
		LAB_029c9748:
							b = *ppSVar10;
							goto LAB_029c974c;
						}
						if (iVar1 == 10) {
							uVar6 = System_String.get_Chars(__this_00,9);
							if (uVar6 == 0x31) {
								ppSVar10 = &"Board_LOD1";
							}
							else if (uVar6 == 0x32) {
								ppSVar10 = &"Board_LOD2";
							}
							else {
								if (uVar6 != 0x74) goto LAB_029c9858;
								ppSVar10 = &"RimBracket";
							}
							goto LAB_029c9748;
						}
						if (iVar1 == 0xb) {
							uVar6 = System_String.get_Chars(__this_00,0);
							if (uVar6 == 0x42) {
								ppSVar10 = &"BoardLights";
							}
							else {
								if (uVar6 != 0x52) goto LAB_029c9858;
								ppSVar10 = &"RimAssembly";
							}
							goto LAB_029c9748;
						}
					}
					else {
						if (iVar1 == 0xe) {
							ppSVar10 = &"BackboardFrame";
							goto LAB_029c9748;
						}
						b = "RimAssembly_Far";
						if (iVar1 != 0xf) {
							if (iVar1 != 0x10) goto LAB_029c9858;
							uVar6 = System_String.get_Chars(__this_00,0xf);
							if (uVar6 == 0x31) {
								ppSVar10 = &"RimAssembly_LOD1";
							}
							else if (uVar6 == 0x32) {
								ppSVar10 = &"RimAssembly_LOD2";
							}
							else {
								if (uVar6 != 0x67) goto LAB_029c9858;
								ppSVar10 = &"BackboardPadding";
							}
							goto LAB_029c9748;
						}
		LAB_029c974c:
						bVar5 = System_String.op_Equality(__this_00,b);
						if (bVar5) {
							bVar5 = UnityEngine_Renderer.get_forceRenderingOff(__this_01);
							if (bVar5) {
								if (!bVar4) {
									if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar4 = true;
								}
								pIVar9 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
								if (pIVar9 == null) goto LAB_029c988c;
								bVar5 = System_Collections_Generic_Dictionary<__Canon,___Canon>.ContainsKey(pIVar9, __this_01,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_ContainsKey__);
								if (!bVar5) goto LAB_029c9858;
							}
							else if (!bVar4) {
								if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar4 = true;
							}
							pIVar9 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
							if (pIVar9 == null) goto LAB_029c988c;
							System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pIVar9, __this_01,this,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_set_Item__);
							pMVar3 = Method_System_Collections_Generic_List<Renderer>_Add__;
							pSVar7 = this.hidden;
							if (pSVar7 == null) goto LAB_029c988c;
							pUVar11 = pSVar7._items;
							pSVar7._version = pSVar7._version + 1;
							if (pUVar11 == null) goto LAB_029c988c;
							uVar2 = pSVar7._size;
							if (uVar2 < (uint)pUVar11.Length) {
								pSVar7._size = uVar2 + 1;
								if ((uint)pUVar11.Length <= uVar2) {
		LAB_029c9890:
									ThrowIndexOutOfRangeException();
								}
								pUVar11[(int)uVar2] = __this_01;
								func_0x02614f88(pUVar11.m_Items + (int)uVar2,__this_01);
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar7, __this_01, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
							}
							UnityEngine_Renderer.set_forceRenderingOff(__this_01,true);
						}
					}
		LAB_029c9858:
					uVar2 = (uint)pSVar8.Length;
					uVar13 = uVar13 + 1;
				} while ((int)uVar13 < (int)uVar2);
			}
		}
		return;
	}

	private void OnDisable()
	{
		int length;
		Courtwork_FX_StreetFX_c *pCVar1;
		undefined8 exists;
		undefined8 exists_00;
		bool bVar2;
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *pSVar3;
		Il2CppClass *pIVar4;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		char cStack_70;
		undefined7 uStack_6f;
		UnityEngine_Object_o *pUStack_68;
		undefined1 auStack_60 [40];
		UnityEngine_Object_o *pUStack_38;

		Courtwork_FX_StreetFX.RestoreHoop(this,method);
		auStack_60._24_8_ = 0x0;
		auStack_60._16_8_ = 0x0;
		auStack_60._8_8_ = (void *)0x0;
		auStack_60._0_8_ = 0x0;
		pUStack_38 = 0x0;
		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar4,this);
		pCVar1 = Courtwork_FX_StreetFX_TypeInfo;
		if (bVar2) {
			Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
			func_0x02614f88(pCVar1.interfaceOffsets + 1,0);
		}
		if (this.pulled != null) {
			System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_80, this.pulled,null);
			auStack_60._8_8_ = pvStack_78;
			auStack_60._16_8_ = CONCAT71(uStack_6f,cStack_70);
			pvStack_78 = (void *)0x0;
			cStack_70 = '\0';
			auStack_60._0_8_ = auStack_80;
			auStack_60._24_8_ = pUStack_68;
			auStack_80 = (undefined1  [8])auStack_60;
			while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_60, 0x0), exists_00 = auStack_60._24_8_, exists = auStack_60._16_8_, bVar2) {
				pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
				bVar2 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar4, auStack_60._16_8_,(System___Canon_o **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TryGetValue__);
				if ((bVar2) && (bVar2 = UnityEngine_Object.op_Equality(pUStack_38,this), bVar2)) {
					pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pIVar4, exists,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_Remove__);
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						UnityEngine_Renderer.set_forceRenderingOff(exists,false);
					}
				}
				bVar2 = UnityEngine_Object.op_Implicit(exists_00);
				if (bVar2) {
					UnityEngine_Renderer.set_enabled(exists_00,false);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
			if (cStack_70 != '\0') {
				FUN_0264fc44();
			}
			pSVar3 = this.pulled;
			if (pSVar3 != null)
			{
				length = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		int length;
		Courtwork_FX_StreetFX_c *pCVar1;
		undefined8 exists;
		undefined8 exists_00;
		bool bVar2;
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *pSVar3;
		Il2CppClass *pIVar4;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		char cStack_70;
		undefined7 uStack_6f;
		UnityEngine_Object_o *pUStack_68;
		undefined1 auStack_60 [40];
		UnityEngine_Object_o *pUStack_38;

		Courtwork_FX_StreetFX.RestoreHoop(this,method);
		auStack_60._24_8_ = 0x0;
		auStack_60._16_8_ = 0x0;
		auStack_60._8_8_ = (void *)0x0;
		auStack_60._0_8_ = 0x0;
		pUStack_38 = 0x0;
		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar4,this);
		pCVar1 = Courtwork_FX_StreetFX_TypeInfo;
		if (bVar2) {
			Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
			func_0x02614f88(pCVar1.interfaceOffsets + 1,0);
		}
		if (this.pulled != null) {
			System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_80, this.pulled,null);
			auStack_60._8_8_ = pvStack_78;
			auStack_60._16_8_ = CONCAT71(uStack_6f,cStack_70);
			pvStack_78 = (void *)0x0;
			cStack_70 = '\0';
			auStack_60._0_8_ = auStack_80;
			auStack_60._24_8_ = pUStack_68;
			auStack_80 = (undefined1  [8])auStack_60;
			while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_60, 0x0), exists_00 = auStack_60._24_8_, exists = auStack_60._16_8_, bVar2) {
				pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
				bVar2 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar4, auStack_60._16_8_,(System___Canon_o **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TryGetValue__);
				if ((bVar2) && (bVar2 = UnityEngine_Object.op_Equality(pUStack_38,this), bVar2)) {
					pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pIVar4, exists,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_Remove__);
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						UnityEngine_Renderer.set_forceRenderingOff(exists,false);
					}
				}
				bVar2 = UnityEngine_Object.op_Implicit(exists_00);
				if (bVar2) {
					UnityEngine_Renderer.set_enabled(exists_00,false);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
			if (cStack_70 != '\0') {
				FUN_0264fc44();
			}
			pSVar3 = this.pulled;
			if (pSVar3 != null)
			{
				length = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void RestoreHoop()
	{
		bool bVar1;
		bool bVar2;
		System_Object_array *exists;
		UnityEngine_Object_o *x;
		bool bVar3;
		Il2CppClass *pIVar4;
		System_Collections_Generic_List_Renderer__o **ppSVar5;
		undefined1 auStack_98 [8];
		undefined8 uStack_90;
		char cStack_88;
		undefined7 uStack_87;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		System_Object_array *pSStack_70;
		UnityEngine_Object_o *pUStack_58;

		auStack_80 = (undefined1  [8])0x0;
		pvStack_78 = (void *)0x0;
		ppSVar5 = &this.hidden;
		pSStack_70 = 0x0;
		pUStack_58 = 0x0;
		if (*ppSVar5 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_98, *ppSVar5,null);
			pvStack_78 = uStack_90;
			pSStack_70 = CONCAT71(uStack_87,cStack_88);
			bVar2 = false;
			bVar1 = false;
			uStack_90._0_4_ = 0;
			uStack_90._4_4_ = 0;
			auStack_80 = auStack_98;
			cStack_88 = '\0';
			auStack_98 = (undefined1  [8])auStack_80;
			while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_80, 0x0), exists = pSStack_70, bVar3) {
				if (!bVar1) {
					if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
				bVar3 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar4, exists,(System___Canon_o **)&pUStack_58,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TryGetValue__);
				x = pUStack_58;
				if (bVar3) {
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,this);
					if (!bVar3) {
						bVar3 = UnityEngine_Object.op_Implicit(exists);
						if (bVar3) {
							UnityEngine_Renderer.set_forceRenderingOff(exists,false);
						}
						pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
						System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pIVar4, exists,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_Remove__);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_98, 0x0);
			if (cStack_88 != '\0') {
				FUN_0264fc44();
			}
			*ppSVar5 = 0x0;
			func_0x02614f88(ppSVar5,0);
		}
		return;
	}

	private static float ChargeSize(float t)
	{
		float fVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined8 uVar7;

		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar1 = t / 1.25;
		fVar6 = 0.0;
		if ((0.0 <= fVar1) && (fVar6 = 1.0, fVar1 <= 1.0)) {
			fVar6 = fVar1;
		}
		fVar2 = (t + -1.23) / 0.26;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = 1.0, fVar2 <= 1.0)) {
			fVar1 = fVar2;
		}
		fVar4 = (t + -1.22) * 4.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar4) && (fVar2 = 1.0, fVar4 <= 1.0)) {
			fVar2 = fVar4;
		}
		fVar5 = (t + -1.49) / 0.18999994;
		fVar4 = 0.0;
		if ((0.0 <= fVar5) && (fVar4 = 1.0, fVar5 <= 1.0)) {
			fVar4 = fVar5;
		}
		uVar3 = NEON_fmov(0x40400000,4);
		fVar5 = (float)NEON_fminnm(t,0x3fbeb852);
		fVar5 = (float)func_0x05c33a30((fVar5 * 1.4 + fVar5 * fVar5 * 1.6) * 6.2831855);
		uVar7 = NEON_fmov(0x3f800000,4);
		fVar2 = fVar2 * fVar2 * (float)uVar3 - fVar2 * fVar2 * (fVar2 + fVar2);
		fVar4 = fVar4 * fVar4 * (float)((ulong)uVar3 >> 0x20) - fVar4 * fVar4 * (fVar4 + fVar4);
		fVar6 = fVar6 * fVar6 * 3.0 - fVar6 * fVar6 * (fVar6 + fVar6);
		fVar1 = fVar1 * fVar1 * 3.0 - fVar1 * fVar1 * (fVar1 + fVar1);
		fVar6 = fVar6 + (1.0 - fVar6) * 0.0;
		return (fVar6 * 1.45 + 0.12) * (fVar5 * 0.067 * fVar6 * (1.0 - (fVar1 + (1.0 - fVar1) * 0.0)) + 1.0) * (1.0 - (fVar2 + ((float)uVar7 - fVar2) * 0.0) * 0.2) * ((fVar4 + ((float)((ulong)uVar7 >> 0x20) - fVar4) * 0.0) * 0.6 + 1.0);
	}

	private void EncorePose(StreetFX.Part part, float t, float closing)
	{
		UnityEngine_Renderer_o *pUVar1;
		UnityEngine_Renderer_o *__this_00;
		bool bVar2;
		MethodInfo *pMVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *method_00;
		int iVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		UnityEngine_Renderer_o *__this_01;
		float fVar7;
		float fVar8;
		float extraout_s0;
		float fVar9;
		float fVar10;
		float extraout_s0_00;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o localPosition;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o localRotation;
		UnityEngine_Vector4_o value_00;
		float fStack_dc;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		undefined8 uStack_88;
		float fStack_80;
		UnityEngine_Vector3_o UStack_7c;

		fStack_c8 = (part.anchor).z;
		fStack_80 = 0.0;
		uStack_88 = 0;
		fVar17 = t - part.delay;
		fStack_dc = (part.anchor).x;
		fStack_94 = (part.anchor).y;
		pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fStack_d4 = *(float *)&pIVar6.interfaceType;
		fVar14 = *(float *)((long)&pIVar6.interfaceType + 4);
		fVar7 = (float)pIVar6.offset;
		fStack_cc = *(float *)&pIVar6.field_0xc;
		fStack_c4 = *(float *)&pIVar6[1].interfaceType;
		fStack_d0 = *(float *)((long)&pIVar6[1].interfaceType + 4);
		fVar8 = part.side;
		fVar16 = part.index;
		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar12 = fVar17 / 0.65;
		fVar10 = 0.0;
		if ((0.0 <= fVar12) && (fVar10 = 1.0, fVar12 <= 1.0)) {
			fVar10 = fVar12;
		}
		fVar12 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
		fVar19 = t * 4.0;
		fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
		pMVar3 = func_0x05c33a30(fVar19);
		iVar5 = part.motion;
		fVar10 = fVar12;
		switch(iVar5) {
		case 0xf:
			fVar7 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.91,pMVar3);
			fVar10 = (t + -4.25) / 1.31;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar12 = fVar17 / 0.72;
			fVar10 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar12) && (fVar14 = 1.0, fVar12 <= 1.0)) {
				fVar14 = fVar12;
			}
			fVar10 = (extraout_s0 * 0.035 + 1.0) * fVar7 * (1.0 - (fVar10 + (1.0 - fVar10) * 0.0));
			fVar7 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = (float)func_0x05c33a30(fVar17 * 2.2);
			fVar7 = fVar8 * (fVar14 * 8.0 + closing * 110.0 + fVar17 * 48.0 + (fVar7 + (1.0 - fVar7) * 0.0) * 90.0);
			fVar14 = (float)func_0x05c33a30(t * 1.8);
			fVar14 = fVar14 * 13.0;
			break;
		case 0x10:
			fVar14 = 0.0;
			if ((0.0 <= t) && (fVar14 = 1.0, t <= 1.0)) {
				fVar14 = t;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar7 = (t + -3.03) / 0.8800001;
			fVar19 = 1.0 - (fVar14 + (1.0 - fVar14) * 0.0);
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar7 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar10 = (t + -0.56) / 0.88000005;
			fVar7 = fVar7 + (1.0 - fVar7) * 0.0;
			fVar8 = fVar7 * 8.0 + fVar19 * -7.0;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = (float)func_0x05c33a30((fVar14 + (1.0 - fVar14) * 0.0) * -3.1415927);
			fVar12 = fVar19 + fVar7;
			fVar10 = extraout_s0 * 0.09 + fVar12 * 0.7 + fVar14 * 0.18;
			fStack_c8 = fStack_c8 + fVar12 + fVar12;
			fVar14 = (float)func_0x05c33a30(t * 3.0);
			fVar12 = 1.0 - fVar7;
			fVar7 = fVar14 * 3.0 + fVar7 * 32.0 + fVar19 * -26.0;
			fVar14 = t * 104.0;
			goto code_r0x029cc0a4;
		case 0x11:
			fVar8 = fVar17 / 0.34;
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
				fVar14 = fVar8;
			}
			fVar10 = (t + -2.67) / 0.37999988;
			fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fStack_d0 = (fVar8 + (1.0 - fVar8) * 0.0) * (1.0 - (fVar14 + (1.0 - fVar14) * 0.0));
			fVar14 = t * 110.0;
			fVar10 = 1.0;
			fStack_cc = fStack_d0;
			if (fStack_d0 < 0.01) {
				fVar10 = 0.0;
			}
			break;
		case 0x12:
			fVar8 = (t + -1.21) / 1.6299999;
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
				fVar14 = fVar8;
			}
			fVar10 = (t + -4.43) / 0.69000006;
			fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar10 = 0.0;
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = fVar14 + (1.0 - fVar14) * 0.0;
			if (((5.12 <= t) || (t < 1.21)) || (0.0 <= this.exit)) {
				Courtwork_FX_StreetFX.RestoreHoop(this,method_00);
			}
			else {
				Courtwork_FX_StreetFX.HideHoop(this,method_00);
				fVar12 = (fVar8 + -0.46) / 0.53999996;
				fVar10 = 0.0;
				if ((0.0 <= fVar12) && (fVar10 = 1.0, fVar12 <= 1.0)) {
					fVar10 = fVar12;
				}
				fVar19 = fVar14 / 0.52;
				fVar12 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
				fVar10 = 0.0;
				if ((0.0 <= fVar19) && (fVar10 = 1.0, fVar19 <= 1.0)) {
					fVar10 = fVar19;
				}
				fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
				fVar10 = this.hoopScale * ((1.0 - (fVar12 + (1.0 - fVar12) * 0.0)) + fVar10 + (1.0 - fVar10) * 0.0);
			}
			fStack_94 = (fVar8 - fVar14) * 1.97;
			fStack_c8 = (fVar8 - fVar14) * 0.48;
			fVar14 = (fVar8 + fVar14) * 360.0;
			break;
		case 0x13:
			fVar10 = fVar17 / 0.36;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fStack_cc = this.courtWidth;
			fStack_d0 = this.courtLength;
			fVar10 = 1.0;
			fStack_c4 = (1.0 - closing) * (fVar8 + (1.0 - fVar8) * 0.0);
			break;
		case 0x14:
			fVar10 = Courtwork_FX_StreetFX.Pop(fVar17 / 1.23,pMVar3);
			fVar10 = (1.0 - closing) * fVar10;
			fVar7 = fVar8 * (t * 22.0 + (1.0 - fVar10) * 95.0);
			fVar8 = (float)func_0x05c33a30(t + t + fVar16);
			fVar14 = fVar8 * 29.0;
			fVar12 = (float)func_0x05c33a30(t * 3.0 + fVar16);
			fStack_94 = fStack_94 + fVar12 * 0.14;
			fStack_dc = fStack_dc + fVar8 * 0.27;
			fVar8 = (float)func_0x05c33a80(t * 1.72 + fVar16);
			fStack_c8 = fStack_c8 + fVar8 * 0.17;
			fStack_d4 = (float)func_0x05c33a30(t * 2.6 + fVar16 * 1.7);
			fStack_d4 = fStack_d4 * 13.0;
			break;
		case 0x15:
			fVar10 = 1.0;
			fStack_c4 = (1.0 - closing) * fVar12;
			break;
		case 0x16:
			fVar14 = 0.0;
			if (0.0 <= fVar17) {
				fVar14 = fVar17;
			}
			fVar14 = fVar14 - (float)(int)(fVar14 / 1.67) * 1.67;
			fVar12 = 0.0;
			if ((0.0 <= fVar14) && (fVar12 = fVar14, 1.67 < fVar14)) {
				fVar12 = 1.67;
			}
			fVar12 = fVar12 / 1.67;
			fVar14 = (float)func_0x05c33a90(fVar12,0x3f3ae148);
			fVar19 = (float)func_0x05c33a30(fVar14 * 3.1415927);
			fVar10 = (fVar12 + -0.37) / 0.59;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar10 = fVar12 / 0.09;
			fVar18 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar10 = fVar16 * (fVar12 * 1.44 + 0.16);
			fVar11 = (fVar12 + -0.68) / 0.32;
			fVar9 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar12 = 0.0;
			if ((0.0 <= fVar11) && (fVar12 = 1.0, fVar11 <= 1.0)) {
				fVar12 = fVar11;
			}
			fStack_c4 = (fVar16 * (fVar19 + 0.04)) / fVar10;
			fStack_94 = fStack_94 + (fVar18 + (1.0 - fVar18) * 0.0) * -2.62;
			fVar14 = fVar17 * fVar8 * 50.0;
			fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar8 = 1.0 - (fVar9 + (1.0 - fVar9) * 0.0);
			fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
			if (fVar8 <= fVar12) {
				fVar8 = fVar12;
			}
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x17:
			fVar14 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.82,pMVar3);
			fStack_94 = fStack_94 + ((1.0 - fVar14) + closing) * -4.0;
			fVar14 = fVar8 * -19.0;
			fVar10 = 1.0;
			break;
		case 0x18:
		case 0x19:
		case 0x1a:
			fVar12 = fVar17 / 0.93;
			fVar10 = 0.0;
			if ((0.0 <= fVar12) && (fVar10 = 1.0, fVar12 <= 1.0)) {
				fVar10 = fVar12;
			}
			fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar19 = (float)func_0x05c33a30(t * 3.0);
			fVar18 = (fVar17 + -0.25) / 1.2;
			fVar12 = 0.0;
			if ((0.0 <= fVar18) && (fVar12 = 1.0, fVar18 <= 1.0)) {
				fVar12 = fVar18;
			}
			fVar10 = (1.0 - closing) * (fVar10 + (1.0 - fVar10) * 0.0);
			fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar12 = (float)func_0x05c33a30((fVar12 + (1.0 - fVar12) * 0.0) * 3.1415927);
			fStack_94 = fStack_94 + fVar19 * 0.075 + fVar12 * 0.12;
			if (iVar5 == 0x19) {
				fVar12 = (fVar17 + -0.02) / 0.72;
				fVar8 = 0.0;
				if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
					fVar8 = fVar12;
				}
				fVar12 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
				fVar8 = (fVar17 + -2.23) * 11.0;
				fVar19 = (float)func_0x05c33a20(-(fVar8 * fVar8));
				fVar18 = (t + -4.96) / 0.7199998;
				fVar8 = 0.0;
				if ((0.0 <= fVar18) && (fVar8 = 1.0, fVar18 <= 1.0)) {
					fVar8 = fVar18;
				}
				fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
				fStack_c4 = (fVar19 * -0.93 + 1.0) * (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
				if (fStack_c4 < 0.01) {
					fVar10 = 0.0;
				}
			}
			else if (iVar5 == 0x1a) {
				fVar7 = fVar8 * (t * 19.0 + (1.0 - fVar10) * 80.0);
			}
			break;
		case 0x1b:
			fVar10 = fVar17 / 1.23;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar10 = (1.0 - closing) * fVar16 * (fVar14 + (1.0 - fVar14) * 0.0);
			fVar14 = fVar8 * (t * 18.0 + fVar10 * 60.0);
			break;
		case 0x1c:
			fVar8 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.75,pMVar3);
			fVar7 = fVar17 / 0.68;
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar10 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar12 = (float)func_0x05c33a30(t * 2.9);
			fVar7 = (t + -4.5) / 0.8499999;
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar19 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fStack_d4 = (float)func_0x05c33a80(t * 2.2);
			fVar7 = (float)func_0x05c33a30(t * 3.1);
			fVar18 = (t + -4.85) / 0.59000015;
			fVar14 = 0.0;
			if ((0.0 <= fVar18) && (fVar14 = 1.0, fVar18 <= 1.0)) {
				fVar14 = fVar18;
			}
			fVar7 = fVar7 * 7.0;
			fVar18 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = fVar12 * 32.0 + (1.0 - (fVar10 + (1.0 - fVar10) * 0.0)) * 360.0 + (fVar19 + (1.0 - fVar19) * 0.0) * 90.0;
			fStack_d4 = fStack_d4 * -13.0;
			fStack_94 = extraout_s0 * 0.16 + fStack_94;
			fVar10 = fVar8 * (1.0 - (fVar18 + (1.0 - fVar18) * 0.0));
			break;
		case 0x1d:
		case 0x1e:
			fVar8 = 0.0;
			if ((0.0 <= fVar17) && (fVar8 = 1.0, fVar17 <= 1.0)) {
				fVar8 = fVar17;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar10 = (1.0 - closing) * (fVar8 + (1.0 - fVar8) * 0.0);
			if (iVar5 == 0x1e) {
				fVar8 = fVar17 / 1.35;
				fVar14 = 0.0;
				if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
					fVar14 = fVar8;
				}
				fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar12 = (fVar17 + -0.48) / 0.88;
				fVar14 = 0.0;
				if ((0.0 <= fVar12) && (fVar14 = 1.0, fVar12 <= 1.0)) {
					fVar14 = fVar12;
				}
				fVar12 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = fVar17 * 34.0 + (fVar8 + (1.0 - fVar8) * 0.0) * 42.0;
				fVar8 = (float)func_0x05c33a30((fVar12 + (1.0 - fVar12) * 0.0) * 3.1415927);
				fStack_c4 = fStack_c4 + fVar8 * 0.09;
				break;
			}
			if (part.delay <= 0.5) break;
			fVar8 = (float)func_0x05c33a30(t * 3.0);
			fVar8 = fVar8 * 0.07 * fVar10;
			goto code_r0x029cc86c;
		case 0x1f:
		case 0x20:
			fVar10 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.88,pMVar3);
			fVar18 = (t + -4.63) / 1.31;
			fVar12 = 0.0;
			if ((0.0 <= fVar18) && (fVar12 = 1.0, fVar18 <= 1.0)) {
				fVar12 = fVar18;
			}
			fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fStack_94 = fStack_94 + extraout_s0 * 0.2 + (fVar12 + (1.0 - fVar12) * 0.0) * 3.0;
			if (part.motion == 0x20) {
				fVar12 = fVar19 + fVar16 * -0.45;
				fVar14 = (float)func_0x05c33a30(fVar12);
				fVar7 = (float)func_0x05c33a30(fVar12 + fVar12);
				fVar7 = fVar8 * (fVar14 * 16.0 + fVar7 * 3.0 + (1.0 - fVar10) * -35.0);
				fStack_d4 = (float)func_0x05c33a80(fVar12 + -0.38);
				fStack_d4 = fStack_d4 * 8.0;
				fVar14 = (float)func_0x05c33a80(fVar19);
				fVar14 = fVar14 * fVar8 * 14.0;
			}
			break;
		case 0x21:
			fVar10 = fVar17 - (float)(int)(fVar17 / 1.14) * 1.14;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = fVar10, 1.14 < fVar10)) {
				fVar8 = 1.14;
			}
			fVar12 = fVar8 / 0.064;
			fVar10 = 0.0;
			if ((0.0 <= fVar12) && (fVar10 = 1.0, fVar12 <= 1.0)) {
				fVar10 = fVar12;
			}
			fVar12 = (fVar8 + -0.075) / 0.34499997;
			fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
				fVar8 = fVar12;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar10 = (fVar10 + (1.0 - fVar10) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
			fStack_c4 = 1.0 / fVar10;
			break;
		case 0x22:
		case 0x23:
			fVar7 = 0.0;
			if ((0.0 <= fVar17) && (fVar7 = 1.0, fVar17 <= 1.0)) {
				fVar7 = fVar17;
			}
			fVar7 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar10 = (1.0 - closing) * (fVar7 + (1.0 - fVar7) * 0.0);
			fVar7 = (float)func_0x05c33a30(t + t);
			fVar7 = fVar8 * (fVar7 + fVar7 + (1.0 - fVar10) * -21.0);
			if (iVar5 == 0x23) {
				fVar12 = (fVar17 + -0.14) / 0.96000004;
				fVar14 = 0.0;
				if ((0.0 <= fVar12) && (fVar14 = 1.0, fVar12 <= 1.0)) {
					fVar14 = fVar12;
				}
				fVar12 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
				fVar14 = (float)func_0x05c33a30(fVar17 * 3.0 + fVar16);
				fVar10 = fVar10 * (fVar14 * 0.035 + 1.0) * (fVar12 * 0.36 + 0.64);
				fVar14 = fVar8 * 18.0 * (1.0 - fVar12);
			}
			break;
		case 0x24:
			fVar10 = fVar17 / 1.83;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar10 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar10 = fVar10 + (1.0 - fVar10) * 0.0;
			fVar12 = (fVar10 + -0.42) / 0.58000004;
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
				fVar8 = fVar12;
			}
			fVar10 = fVar16 * fVar10;
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar12 = (1.0 - fVar8) * 0.0;
			goto code_r0x029cd4e8;
		case 0x25:
			fVar10 = fVar17 / 1.15;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar10 = 1.0;
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fStack_c4 = (1.0 - closing) * (fVar8 + (1.0 - fVar8) * 0.0);
			fVar8 = (1.0 - fStack_c4) * -2.65;
		code_r0x029cc86c:
			fStack_94 = fStack_94 + fVar8;
			break;
		case 0x26:
			fVar10 = (fVar17 + -0.28) / 2.1000001;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar12 = (fVar17 + -4.05) / 2.1899996;
			fVar10 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
				fVar8 = fVar12;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = (1.0 - closing) * (fVar10 + (1.0 - fVar10) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
			fVar12 = fVar8 / 0.36;
			fVar10 = 1.0;
			if (fVar8 <= 0.001) {
				fVar10 = 0.0;
			}
			fVar19 = 0.0;
			if ((0.0 <= fVar12) && (fVar19 = 1.0, fVar12 <= 1.0)) {
				fVar19 = fVar12;
			}
			fStack_cc = this.courtWidth + 0.95;
			fStack_d0 = this.courtLength + 1.2;
			fStack_94 = fVar8 * 0.79 + -0.15;
			fStack_c8 = this.courtLength * 0.5;
			fVar8 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
			fStack_c4 = 1.0;
			fVar8 = 1.0 - (fVar8 + (1.0 - fVar8) * 0.0);
			goto code_r0x029cd150;
		case 0x27:
			fVar7 = fVar17 / 1.68;
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar7 = (fVar17 + -4.24) / 1.8100004;
			fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar7 = (float)func_0x05c33a30(fVar17 * -1.56);
			fVar8 = (1.0 - (fVar8 + (1.0 - fVar8) * 0.0)) * 7.0 + (fVar14 + (1.0 - fVar14) * 0.0) * -8.0 + fVar7 * 0.75;
			fStack_d4 = (float)func_0x05c33a30(fVar17 * 3.0);
			fVar7 = (fVar17 + -4.2) / 1.6800003;
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar10 = fStack_d4 * 0.27 + (fVar14 + (1.0 - fVar14) * 0.0) * 0.48;
			fStack_d4 = fStack_d4 * 5.0;
			fVar7 = (float)func_0x05c33a80(fVar17 * 3.0);
			fVar7 = fVar7 * -6.0;
			fVar14 = (float)func_0x05c33a30(fVar17 * 1.78);
			fVar14 = fVar14 * -17.0;
		code_r0x029cc0a4:
			fStack_94 = fStack_94 + fVar10;
			fStack_dc = fStack_dc + fVar8;
			fVar10 = fVar12;
			break;
		case 0x28:
		case 0x29:
			fVar10 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.86,pMVar3);
			fVar10 = *(float *)(&UNK_01108ba8 /* constant table: float[] {0.84, 1.14, -0.49, -0.05} or int[] {1062668861, 1066527621, -1090854584, -1119040307} */ + (ulong)(fVar8 == 0.0) * 4) * fVar10;
			fVar12 = (float)func_0x05c33a30(fVar17 * 3.0);
			fStack_94 = fStack_94 + fVar12 * 0.11;
			fVar14 = (float)func_0x05c33a30(fVar17 + fVar17);
			fVar14 = fVar8 * 19.0 + fVar14 * 22.0;
			if (part.motion == 0x29) {
				fVar19 = (fVar17 + -1.21) / 0.56999993;
				fVar7 = 0.0;
				if ((0.0 <= fVar19) && (fVar7 = 1.0, fVar19 <= 1.0)) {
					fVar7 = fVar19;
				}
				fVar18 = (fVar17 + -4.13) / 0.8499999;
				fVar19 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
				fVar7 = 0.0;
				if ((0.0 <= fVar18) && (fVar7 = 1.0, fVar18 <= 1.0)) {
					fVar7 = fVar18;
				}
				fVar7 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
				fVar18 = (fVar17 + -4.98) / 0.34000015;
				fVar19 = (fVar19 + (1.0 - fVar19) * 0.0) * (1.0 - (fVar7 + (1.0 - fVar7) * 0.0));
				fVar7 = 0.0;
				if ((0.0 <= fVar18) && (fVar7 = 1.0, fVar18 <= 1.0)) {
					fVar7 = fVar18;
				}
				fVar7 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
				fVar18 = (float)func_0x05c33a30((fVar7 + (1.0 - fVar7) * 0.0) * 3.1415927);
				fVar11 = (float)func_0x05c33a30(fVar17 * 5.0);
				fVar7 = 1.0;
				if (fVar8 != 0.0) {
					fVar7 = fVar8;
				}
				fStack_94 = fStack_94 + fVar10 * 0.666 + (fVar11 * 0.18 + 1.12) * fVar19 + fVar18 * 0.065;
				fVar7 = (fVar12 * 11.0 + 368.0) * fVar7 * fVar19;
			}
			break;
		case 0x2a:
			fVar8 = Courtwork_FX_StreetFX.Pop(fVar17 / 1.11,pMVar3);
			fVar7 = (float)func_0x05c33a30(t * 2.36);
			fVar10 = fVar17 / 0.96;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = closing * 95.0 + fVar7 * 30.0 + (1.0 - (fVar14 + (1.0 - fVar14) * 0.0)) * 360.0;
			fVar7 = (float)func_0x05c33a30(t * 3.0);
			fVar7 = fVar7 * 8.0;
			fStack_94 = extraout_s0 * 0.16 + fStack_94;
			fVar10 = (1.0 - closing) * fVar8;
			break;
		case 0x2b:
			fVar8 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.82,pMVar3);
			if (0.0 < fVar16) {
				fVar14 = (float)func_0x05c33a30(t * 2.1);
				fVar14 = t * 1.53 + fVar14 * 0.23 + fVar16 * 3.1415927 * 0.5;
				func_0x05c33a10(fVar14,&fStack_8c,&fStack_90);
				fStack_dc = fStack_90 * 2.45;
				fStack_94 = fStack_94 + fStack_8c * 1.5;
				fVar14 = (float)func_0x05c33a30(fVar14 + fVar14);
				fStack_c8 = fStack_c8 + fVar14 * 0.44;
			}
			fVar7 = 82.0;
			if (fVar16 != 0.0) {
				fVar7 = -118.0;
			}
			fVar7 = fVar7 * t;
			fVar14 = (float)func_0x05c33a30(t + t + fVar16);
			fVar14 = fVar14 * 26.0;
			fVar10 = (1.0 - closing) * fVar8;
			break;
		case 0x2c:
			fVar10 = Courtwork_FX_StreetFX.ChargeSize(t,pMVar3);
			fVar8 = t / 1.49;
			fVar7 = 0.0;
			if ((0.0 <= fVar8) && (fVar7 = 1.0, fVar8 <= 1.0)) {
				fVar7 = fVar8;
			}
			fVar8 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar12 = (float)func_0x05c33a30(t * 3.1);
			fVar19 = (t + -1.55) / 0.54999995;
			fVar7 = 0.0;
			if ((0.0 <= fVar19) && (fVar7 = 1.0, fVar19 <= 1.0)) {
				fVar7 = fVar19;
			}
			fVar19 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar19 = fVar19 + (1.0 - fVar19) * 0.0;
			fVar7 = t * 73.0 + (fVar8 + (1.0 - fVar8) * 0.0) * 150.0;
			fStack_94 = fVar12 * 0.05 + fStack_94;
			if (closing <= fVar19) {
				closing = fVar19;
			}
			break;
		case 0x2d:
		case 0x2e:
			fVar12 = fVar17 / 0.12;
			fVar10 = 0.0;
			if ((0.0 <= fVar12) && (fVar10 = 1.0, fVar12 <= 1.0)) {
				fVar10 = fVar12;
			}
			fVar19 = (t + -5.32) / 1.3499999;
			fVar12 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar10 = 0.0;
			if ((0.0 <= fVar19) && (fVar10 = 1.0, fVar19 <= 1.0)) {
				fVar10 = fVar19;
			}
			fVar19 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar10 = 0.0;
			if (0.0 <= fVar17) {
				fVar10 = fVar17;
			}
			fVar12 = (1.0 - closing) * (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar19 + (1.0 - fVar19) * 0.0));
			fVar10 = (float)func_0x05c33a20(fVar10 * -6.0);
			fVar19 = (t + -4.51) * 4.0;
			fVar19 = (float)func_0x05c33a20(-(fVar19 * fVar19));
			fVar18 = (float)func_0x05c33a30(t * 11.0);
			fVar11 = (float)func_0x05c33a30(t * 4.3 + 1.0);
			if (iVar5 == 0x2e) {
				fVar9 = fVar17 / 0.48;
				fVar14 = 0.0;
				if ((0.0 <= fVar9) && (fVar14 = 1.0, fVar9 <= 1.0)) {
					fVar14 = fVar9;
				}
				fVar9 = fVar17 / 0.64;
				fStack_c4 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = 0.0;
				if ((0.0 <= fVar9) && (fVar14 = 1.0, fVar9 <= 1.0)) {
					fVar14 = fVar9;
				}
				fVar13 = (fVar17 + -2.45) / 1.1099999;
				fVar9 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = 0.0;
				if ((0.0 <= fVar13) && (fVar14 = 1.0, fVar13 <= 1.0)) {
					fVar14 = fVar13;
				}
				fStack_c4 = fStack_c4 + (1.0 - fStack_c4) * 0.0;
				fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = fVar8 * (fVar17 * 136.0 + (fVar9 + (1.0 - fVar9) * 0.0) * 42.0 + (fVar14 + (1.0 - fVar14) * 0.0) * 74.0);
			}
			else {
				fVar9 = fVar17 / 0.42;
				fVar8 = 0.0;
				if ((0.0 <= fVar9) && (fVar8 = fVar9, 1.0 < fVar9)) {
					fVar8 = 1.0;
				}
				fStack_c4 = (float)func_0x05c33a90(1.0 - fVar8,0x40400000);
				fStack_c4 = 1.0 - fStack_c4;
			}
			fStack_d0 = (fVar11 * 0.025 + fVar18 * 0.035 + fVar19 * 0.42 + fVar10 * 0.55 + 1.0) * fVar12;
			fVar10 = 1.0;
			fStack_cc = fStack_d0;
			if (fVar12 < 0.005) {
				fVar10 = 0.0;
			}
			break;
		case 0x2f:
			fVar10 = fVar17 / 2.72;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = fVar10, 1.0 < fVar10)) {
				fVar8 = 1.0;
			}
			fVar12 = (float)func_0x05c33a90(1.0 - fVar8,0x400ccccd);
			fVar12 = 1.0 - fVar12;
			fVar19 = (fVar12 + -0.69) / 0.31;
			fVar10 = (this.courtLength + 2.0) * fVar12;
			fVar8 = 0.0;
			if ((0.0 <= fVar19) && (fVar8 = 1.0, fVar19 <= 1.0)) {
				fVar8 = fVar19;
			}
			fStack_c4 = (fVar12 * -0.66 + 1.0) / fVar10;
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x30:
			fVar10 = fVar17 / 0.58;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar10 = (1.0 - closing) * (fVar8 + (1.0 - fVar8) * 0.0);
			fVar8 = this.courtLength;
			if (fVar16 == 0.0) {
				fStack_c8 = fVar8 * 0.5;
				fVar14 = t * 27.0;
				fStack_d0 = 1.0;
				if (fVar8 / 24.0 <= 1.0) {
					fStack_d0 = fVar8 / 24.0;
				}
				fStack_cc = fStack_d0;
				fStack_c4 = 1.0;
				if (fVar8 / 25.0 <= 1.0) {
					fStack_c4 = fVar8 / 25.0;
				}
				break;
			}
			fStack_d0 = fVar8 / 26.45;
			fStack_cc = this.courtWidth / 15.0;
			fVar8 = (float)func_0x05c33a30(t * 3.4);
			fVar8 = fVar8 * fVar8 * 0.46;
			fVar12 = 0.39;
		code_r0x029cd4e8:
			if (closing <= fVar8 + fVar12) {
				closing = fVar8 + fVar12;
			}
			break;
		case 0x31:
			fVar10 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.94,pMVar3);
			fVar7 = fVar8 * t * 137.0 + fVar16 * 72.0;
			fVar14 = (float)func_0x05c33a30(t * 1.69 + fVar16);
			fVar14 = fVar8 * 47.0 * fVar14;
			fStack_d4 = (float)func_0x05c33a80(fVar16 + t);
			fStack_d4 = fStack_d4 * 24.0;
			fVar8 = (float)func_0x05c33a30(t + t + fVar16 * 0.52);
			fStack_94 = fStack_94 + fVar8 * 0.25;
			fVar8 = (float)func_0x05c33a30(t * 2.8 + fVar16);
			fStack_c8 = fStack_c8 + fVar8 * 0.16;
			fVar10 = (1.0 - closing) * fVar10;
			break;
		case 0x32:
			fVar10 = (fVar17 + -0.22) / 1.3299999;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = 1.0, fVar10 <= 1.0)) {
				fVar14 = fVar10;
			}
			fVar12 = fVar17 / 0.41;
			fVar10 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar12) && (fVar14 = 1.0, fVar12 <= 1.0)) {
				fVar14 = fVar12;
			}
			fVar10 = 1.0 - (fVar10 + (1.0 - fVar10) * 0.0);
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fStack_d0 = this.courtWidth / 15.0;
			fVar12 = 1.0 - (fVar14 + (1.0 - fVar14) * 0.0);
			fVar14 = fVar8 * (fVar17 * 30.0 + fVar17 * fVar17 * 58.0);
			fStack_cc = fStack_d0;
			if (closing <= fVar12) {
				closing = fVar12;
			}
			break;
		case 0x33:
			fVar10 = fVar17 - (float)(int)(fVar17 / 1.59) * 1.59;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = fVar10, 1.59 < fVar10)) {
				fVar14 = 1.59;
			}
			fVar14 = fVar14 / 1.59;
			fVar10 = fVar14 / 0.13;
			fVar12 = 0.0;
			if ((0.0 <= fVar10) && (fVar12 = 1.0, fVar10 <= 1.0)) {
				fVar12 = fVar10;
			}
			fVar10 = fVar14 * 2.66 + 1.03;
			fVar19 = (fVar14 + -0.53) / 0.47000003;
			fVar18 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar12 = 0.0;
			if ((0.0 <= fVar19) && (fVar12 = 1.0, fVar19 <= 1.0)) {
				fVar12 = fVar19;
			}
			fStack_c4 = 1.0 / fVar10;
			fStack_94 = fStack_94 + fVar14 * fVar14 * 15.0;
			fVar14 = fVar8 * fVar17 * 81.0;
			fVar8 = 1.0 - (fVar18 + (1.0 - fVar18) * 0.0);
			fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
			if (fVar8 <= fVar12) {
				fVar8 = fVar12;
			}
			goto code_r0x029cd150;
		case 0x34:
			fVar10 = fVar17 / 2.66;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
				fVar8 = fVar10;
			}
			fVar12 = fVar17 / 0.49;
			fVar10 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
				fVar8 = fVar12;
			}
			fVar19 = (fVar17 + -2.18) / 0.71000004;
			fVar12 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = 0.0;
			if ((0.0 <= fVar19) && (fVar8 = 1.0, fVar19 <= 1.0)) {
				fVar8 = fVar19;
			}
			fStack_c8 = (this.courtLength + -0.8) * (fVar10 + (1.0 - fVar10) * 0.0) + 0.8;
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fStack_cc = this.courtWidth / 15.0;
			fVar10 = (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
			break;
		case 0x35:
			fVar10 = (t + -0.3) / 1.05;
			fVar7 = 0.0;
			if ((0.0 <= fVar10) && (fVar7 = 1.0, fVar10 <= 1.0)) {
				fVar7 = fVar10;
			}
			fVar19 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar10 = (float)func_0x05c33a30((t + t + t * 2.4 * t) * 6.2831855);
			fVar12 = (t + -1.45) / 0.109999895;
			fVar7 = 0.0;
			if ((0.0 <= fVar12) && (fVar7 = 1.0, fVar12 <= 1.0)) {
				fVar7 = fVar12;
			}
			fVar12 = (t + -1.56) / 0.44000006;
			fVar18 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar18 = fVar18 + (1.0 - fVar18) * 0.0;
			fVar7 = 0.0;
			if ((0.0 <= fVar12) && (fVar7 = 1.0, fVar12 <= 1.0)) {
				fVar7 = fVar12;
			}
			fVar12 = (t + -1.62) / 0.38;
			fVar11 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar7 = 0.0;
			if ((0.0 <= fVar12) && (fVar7 = 1.0, fVar12 <= 1.0)) {
				fVar7 = fVar12;
			}
			fVar10 = (fVar10 * 0.14 + 0.82) * (fVar19 + (1.0 - fVar19) * 0.0) * (1.0 - fVar18) + fVar18 * ((fVar11 + (1.0 - fVar11) * 0.0) * -0.5 + 2.3);
			fVar12 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
			fVar7 = fVar8 * (t * 34.0 + fVar18 * 90.0);
			fVar8 = fVar12 + (1.0 - fVar12) * 0.0;
		code_r0x029cd150:
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x36:
			fVar12 = t * 4.2 + fVar16 * 0.37;
			fVar19 = (float)(int)fVar12;
			fVar12 = fVar12 - fVar19;
			fVar10 = 0.0;
			if ((0.0 <= fVar12) && (fVar10 = fVar12, 1.0 < fVar12)) {
				fVar10 = 1.0;
			}
			fVar18 = fVar10 / 0.24;
			fVar12 = 0.0;
			if ((0.0 <= fVar18) && (fVar12 = 1.0, fVar18 <= 1.0)) {
				fVar12 = fVar18;
			}
			fVar18 = (fVar10 + -0.32) / 0.64;
			fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar10 = 0.0;
			if ((0.0 <= fVar18) && (fVar10 = 1.0, fVar18 <= 1.0)) {
				fVar10 = fVar18;
			}
			fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar10 = (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar10 + (1.0 - fVar10) * 0.0));
			if (fVar8 == 0.0) {
				fVar8 = Courtwork_FX_StreetFX.ChargeSize(t,pMVar3);
				fVar12 = (t + -0.15) / 0.70000005;
				fVar7 = 0.0;
				if ((0.0 <= fVar12) && (fVar7 = 1.0, fVar12 <= 1.0)) {
					fVar7 = fVar12;
				}
				fVar18 = (t + -1.47) / 0.13;
				fVar12 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
				fVar7 = 0.0;
				if ((0.0 <= fVar18) && (fVar7 = 1.0, fVar18 <= 1.0)) {
					fVar7 = fVar18;
				}
				fVar18 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
				if (closing <= 1.0 - fVar10) {
					closing = 1.0 - fVar10;
				}
				fVar7 = fVar19 * 137.5;
				fVar10 = (fVar10 * 0.16 + 0.84) * fVar8 * (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar18 + (1.0 - fVar18) * 0.0));
			}
			else {
				fVar8 = fVar17 * 4.0;
				fVar14 = 0.0;
				if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
					fVar14 = fVar8;
				}
				fVar8 = (t + -5.1) / 1.2000003;
				fVar12 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = 0.0;
				if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
					fVar14 = fVar8;
				}
				fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar14 = (t + -4.51) * 4.0;
				fVar18 = (float)func_0x05c33a20(-(fVar14 * fVar14));
				fVar11 = 1.0 - closing;
				if (closing <= 1.0 - fVar10) {
					closing = 1.0 - fVar10;
				}
				fVar14 = fVar16 * 120.0 + fVar19 * 97.0;
				fVar10 = (fVar10 * 0.16 + 0.84) * (fVar18 * 0.4 + 1.0) * fVar11 * (fVar12 + (1.0 - fVar12) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
			}
			break;
		case 0x37:
			fVar8 = fVar17 / 0.42;
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = fVar8, 1.0 < fVar8)) {
				fVar14 = 1.0;
			}
			pMVar3 = func_0x05c33a90(1.0 - fVar14,0x40400000);
			fVar14 = 0.0;
			if (0.0 <= fVar17 + -0.42) {
				fVar14 = fVar17 + -0.42;
			}
			fVar10 = Courtwork_FX_StreetFX.Pop(fVar17 / 0.14,pMVar3);
			fVar12 = (float)func_0x05c33a30(fVar17 * 31.0);
			fVar19 = (fVar17 + -0.38) / 0.66999996;
			fVar8 = 0.0;
			if ((0.0 <= fVar19) && (fVar8 = 1.0, fVar19 <= 1.0)) {
				fVar8 = fVar19;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			fStack_94 = fStack_94 + fVar14 * 24.0 + (1.0 - extraout_s0_00) * 65.0;
			fVar10 = (fVar12 * 0.12 + 1.0) * fVar10;
			fVar14 = fVar17 * 230.0;
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x38:
			fVar10 = fVar17 / 0.6;
			fVar14 = 0.0;
			if ((0.0 <= fVar10) && (fVar14 = fVar10, 1.0 < fVar10)) {
				fVar14 = 1.0;
			}
			fVar14 = (float)func_0x05c33a90(1.0 - fVar14,0x40400000);
			fVar19 = (fVar17 + -0.15) / 0.47;
			fVar10 = fVar16 * (1.0 - fVar14) + 0.45;
			fVar12 = 0.0;
			if ((0.0 <= fVar19) && (fVar12 = 1.0, fVar19 <= 1.0)) {
				fVar12 = fVar19;
			}
			fStack_c4 = (((1.0 - fVar14) * -0.73 + 1.0) * 1.3) / fVar10;
			fVar14 = fVar8 * fVar17 * 70.0;
			fVar8 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x39:
			fVar10 = fVar17 / 0.28;
			fVar8 = 0.0;
			if ((0.0 <= fVar10) && (fVar8 = fVar10, 1.0 < fVar10)) {
				fVar8 = 1.0;
			}
			fVar8 = (float)func_0x05c33a90(1.0 - fVar8,0x40400000);
			fVar12 = (t + -5.6) / 0.9000001;
			fVar10 = 0.01;
			if (0.01 <= 1.0 - fVar8) {
				fVar10 = 1.0 - fVar8;
			}
			fVar8 = 0.0;
			if ((0.0 <= fVar12) && (fVar8 = 1.0, fVar12 <= 1.0)) {
				fVar8 = fVar12;
			}
			fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			if (closing <= fVar8) {
				closing = fVar8;
			}
			break;
		case 0x3a:
			fVar8 = (t + -1.43) / 0.100000024;
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
				fVar14 = fVar8;
			}
			fVar8 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar10 = (t + -4.51) * 4.0;
			fVar14 = 0.0;
			if (0.0 <= t + -1.49) {
				fVar14 = t + -1.49;
			}
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
			fVar12 = (float)func_0x05c33a20(-(fVar10 * fVar10));
			fVar19 = t / 1.45;
			fVar10 = 0.0;
			if ((0.0 <= fVar19) && (fVar10 = 1.0, fVar19 <= 1.0)) {
				fVar10 = fVar19;
			}
			fVar18 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
			fVar11 = (float)func_0x05c33a20(fVar14 * -5.0);
			fVar10 = 0.0;
			if ((0.0 <= fVar8) && (fVar10 = fVar8, 1.0 < fVar8)) {
				fVar10 = 1.0;
			}
			fVar14 = 0.0;
			if ((0.0 <= fVar19) && (fVar14 = 1.0, fVar19 <= 1.0)) {
				fVar14 = fVar19;
			}
			fVar19 = (fVar18 + (1.0 - fVar18) * 0.0) * 0.5 + 0.3;
			fVar15 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar18 = (float)func_0x05c33a30(t * 9.0);
			fVar9 = (float)func_0x05c33a30(t * 7.0);
			fVar13 = (t + -1.6) / 1.6;
			fVar14 = 0.0;
			if ((0.0 <= fVar13) && (fVar14 = 1.0, fVar13 <= 1.0)) {
				fVar14 = fVar13;
			}
			fVar13 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar18 = fVar18 * 0.1 + (fVar15 + (1.0 - fVar15) * 0.0) * -0.5 + 0.8;
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = fVar8, 1.0 < fVar8)) {
				fVar14 = 1.0;
			}
			fVar8 = (t + -5.4) / 1.0999999;
			fVar18 = fVar18 + (((fVar9 * 0.1 + 0.15 + (fVar13 + (1.0 - fVar13) * 0.0) * 0.25) - fVar12 * 0.2) - fVar18) * fVar14;
			if (closing <= fVar18) {
				closing = fVar18;
			}
			fVar14 = 0.0;
			if ((0.0 <= fVar8) && (fVar14 = 1.0, fVar8 <= 1.0)) {
				fVar14 = fVar8;
			}
			fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = fVar14 + (1.0 - fVar14) * 0.0;
			if (closing <= fVar14) {
				closing = fVar14;
			}
			fVar14 = t * 20.0;
			fVar10 = fVar19 + ((fVar12 * 0.2 + fVar11 * 0.4 + 1.0) - fVar19) * fVar10;
			break;
		case 0x3b:
			uStack_88 = (ulong)(uint)fStack_dc;
			fStack_80 = fStack_c8 + -0.73;
			fVar14 = fStack_dc * fStack_dc + fStack_80 * fStack_80;
			fVar7 = 0.0001;
			if (fVar14 <= 0.0001) {
				pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar10 = (float)pIVar6[4].offset;
				fVar14 = *(float *)&pIVar6[4].field_0xc;
				fVar7 = *(float *)&pIVar6[5].interfaceType;
			}
			else {
				fVar10 = (float)func_0x02793018(&uStack_88,0);
			}
			fVar18 = fVar16 * 0.06;
			uStack_88 = CONCAT44(fVar14,fVar10);
			fVar19 = fVar18 + 0.08;
			fVar12 = 0.0;
			if (fVar19 != 1.3) {
				fVar19 = (t - fVar19) / (1.3 - fVar19);
				fVar12 = 0.0;
				if ((0.0 <= fVar19) && (fVar12 = 1.0, fVar19 <= 1.0)) {
					fVar12 = fVar19;
				}
			}
			fVar19 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
			fVar12 = 0.0;
			if (0.0 <= t + -1.49) {
				fVar12 = t + -1.49;
			}
			fVar19 = fVar19 + (1.0 - fVar19) * 0.0;
			fStack_80 = fVar7;
			fVar11 = (float)func_0x05c33a30(t * 2.7 + fVar16 * 1.9);
			fVar19 = fStack_94 + (fVar16 * 0.11 + 0.45) * fVar19 + fVar11 * fVar19 * 0.08;
			if (0.0 < fVar12) {
				fVar11 = fVar16 * 0.35 + 3.2;
				fVar19 = fVar12 * (fVar16 * 0.45 + 6.5) + fVar12 * fVar12 * -4.9 + fVar19 + fVar11 * fVar12 * fVar14;
				fStack_dc = fStack_dc + fVar11 * fVar12 * fVar10;
				fStack_c8 = fStack_c8 + fVar11 * fVar12 * fVar7;
				if (fVar19 <= fStack_94) {
					fVar19 = fStack_94;
				}
			}
			fStack_94 = fVar19;
			fVar7 = fVar18 + 0.04;
			fVar14 = 0.0;
			if (fVar7 != fVar18 + 0.45) {
				fVar7 = (t - fVar7) / ((fVar18 + 0.45) - fVar7);
				fVar14 = 0.0;
				if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
					fVar14 = fVar7;
				}
			}
			fVar7 = (fVar12 + -1.0) / 0.70000005;
			fVar10 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar14 = 0.0;
			if ((0.0 <= fVar7) && (fVar14 = 1.0, fVar7 <= 1.0)) {
				fVar14 = fVar7;
			}
			fVar7 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
			fVar7 = fVar7 + (1.0 - fVar7) * 0.0;
			fStack_d4 = fVar12 * 380.0 + (fVar16 * 11.0 + 35.0) * t;
			fVar14 = fVar12 * fVar8 * 240.0 + fVar8 * t * (fVar16 * 7.0 + 28.0);
			if (closing <= fVar7) {
				closing = fVar7;
			}
			fVar7 = fVar12 * 0.0 + fVar8 * t * 19.0;
			fVar10 = fVar10 + (1.0 - fVar10) * 0.0;
		}
		__this_01 = part.mesh;
		iVar5 = 0x43;
		if (0.0 <= fVar17) {
			iVar5 = 0;
		}
		pUVar1 = __this_01;
		__this_00 = 0x0;
		if (0.0 <= fVar17) {
			pUVar1 = 0x0;
			__this_00 = __this_01;
		}
		if (iVar5 == 0x43) {
			bVar2 = false;
			__this_00 = pUVar1;
		}
		else {
			if (iVar5 != 0) {
				return;
			}
			if (0.005 < fVar10) {
				bVar2 = closing < 0.999;
			}
			else {
				bVar2 = false;
			}
		}
		if ((__this_00 != null) && (UnityEngine_Renderer.set_enabled(__this_00,bVar2), __this_01 != null)) {
			bVar2 = UnityEngine_Renderer.get_enabled(__this_01);
			if (!bVar2) {
				return;
			}
			pUVar4 = UnityEngine_Component.get_transform(__this_01);
			UStack_7c.x = fStack_d4 * 0.017453292;
			UStack_7c.y = fVar14 * 0.017453292;
			UStack_7c.z = fVar7 * 0.017453292;
			localRotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_7c);
			if (pUVar4 != null) {
				localPosition.y = fStack_94;
				localPosition.x = fStack_dc;
				localPosition.z = fStack_c8;
				UnityEngine_Transform.SetLocalPositionAndRotation(pUVar4,localPosition,localRotation);
				pUVar4 = UnityEngine_Component.get_transform(__this_01);
				if (pUVar4 != null) {
					value.z = fVar10 * fStack_d0;
					value.y = fVar10 * fStack_c4;
					value.x = fVar10 * fStack_cc;
					UnityEngine_Transform.set_localScale(pUVar4,value);
					if (this.block != null) {
						value_00.y = fVar17;
						value_00.x = t;
						value_00.w = fVar16;
						value_00.z = closing;
						UnityEngine_MaterialPropertyBlock.SetVector(this.block,Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset, value_00);
						UnityEngine_Renderer.SetPropertyBlock(__this_01,this.block);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Scenery(MeshRenderer r)
	{
		ushort *puVar1;
		ushort *puVar2;
		int iVar3;
		bool bVar4;
		ushort uVar5;
		System_String_o *pSVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		long lVar9;
		undefined8 uVar10;
		ulong uVar11;
		ulong uVar12;
		long lVar13;
		System_String_o **ppSVar14;

		if (r == null) goto LAB_029ce008;
		pSVar6 = UnityEngine_Object.get_name(r);
		if (pSVar6 == null) goto LAB_029cdec0;
		iVar3 = pSVar6._stringLength;
		if (iVar3 < 0xb) {
			if (iVar3 < 8) {
				if (iVar3 == 3) {
					ppSVar14 = &"Net";
				}
				else if (iVar3 == 5) {
					uVar5 = System_String.get_Chars(pSVar6,0);
					if (uVar5 < 0x48) {
						if (uVar5 == 0x46) {
							ppSVar14 = &"Fence";
						}
						else {
							if (uVar5 != 0x47) goto LAB_029cdec0;
							ppSVar14 = &"Glass";
						}
					}
					else if (uVar5 < 0x53) {
						if (uVar5 == 0x4c) {
							ppSVar14 = &"Lamps";
						}
						else {
							if (uVar5 != 0x50) goto LAB_029cdec0;
							ppSVar14 = &"Props";
						}
					}
					else if (uVar5 == 0x53) {
						ppSVar14 = &"Seats";
					}
					else {
						if (uVar5 != 0x54) goto LAB_029cdec0;
						ppSVar14 = &"Trees";
					}
				}
				else {
					if (iVar3 != 7) goto LAB_029cdec0;
					ppSVar14 = &"RopeNet";
				}
			}
			else if (iVar3 == 8) {
				uVar5 = System_String.get_Chars(pSVar6,0);
				if (uVar5 < 0x47) {
					if (uVar5 == 0x43) {
						ppSVar14 = &"ChainNet";
					}
					else {
						if (uVar5 != 0x46) goto LAB_029cdec0;
						ppSVar14 = &"FenceCut";
					}
				}
				else if (uVar5 == 0x48) {
					ppSVar14 = &"Hoop_Far";
				}
				else if (uVar5 == 0x52) {
					ppSVar14 = &"RimMount";
				}
				else {
					if (uVar5 != 0x54) goto LAB_029cdec0;
					ppSVar14 = &"TreesCut";
				}
			}
			else if (iVar3 == 9) {
				uVar5 = System_String.get_Chars(pSVar6,0);
				if (uVar5 == 0x42) {
					ppSVar14 = &"Backboard";
				}
				else {
					if (uVar5 != 0x57) goto LAB_029cdec0;
					ppSVar14 = &"WallMount";
				}
			}
			else {
				if (iVar3 != 10) goto LAB_029cdec0;
				uVar5 = System_String.get_Chars(pSVar6,0);
				if (uVar5 == 0x42) {
					bVar4 = System_String.op_Equality(pSVar6,"Board_LOD1");
					if (bVar4) {
						return true;
					}
					ppSVar14 = &"Board_LOD2";
				}
				else if (uVar5 == 0x43) {
					ppSVar14 = &"CourtPaint";
				}
				else {
					if (uVar5 != 0x52) goto LAB_029cdec0;
					ppSVar14 = &"RimBracket";
				}
			}
		LAB_029cdeac:
			bVar4 = System_String.op_Equality(pSVar6,*ppSVar14);
			if (bVar4) {
				return true;
			}
		}
		else {
			if (iVar3 < 0x10) {
				if (iVar3 == 0xb) {
					uVar5 = System_String.get_Chars(pSVar6,0);
					if (uVar5 == 0x42) {
						ppSVar14 = &"BoardLights";
					}
					else if (uVar5 == 0x52) {
						ppSVar14 = &"RimAssembly";
					}
					else {
						if (uVar5 != 0x53) goto LAB_029cdec0;
						ppSVar14 = &"SupportPole";
					}
				}
				else if (iVar3 == 0xe) {
					ppSVar14 = &"BackboardFrame";
				}
				else {
					if (iVar3 != 0xf) goto LAB_029cdec0;
					uVar5 = System_String.get_Chars(pSVar6,10);
					if (uVar5 == 0x4d) {
						ppSVar14 = &"ScoreboardModel";
					}
					else if (uVar5 == 0x50) {
						ppSVar14 = &"ScoreboardPosts";
					}
					else {
						if (uVar5 != 0x79) goto LAB_029cdec0;
						ppSVar14 = &"RimAssembly_Far";
					}
				}
				goto LAB_029cdeac;
			}
			if (iVar3 == 0x10) {
				uVar5 = System_String.get_Chars(pSVar6,0xf);
				if (uVar5 < 0x33) {
					if (uVar5 == 0x31) {
						ppSVar14 = &"RimAssembly_LOD1";
					}
					else {
						if (uVar5 != 0x32) goto LAB_029cdec0;
						ppSVar14 = &"RimAssembly_LOD2";
					}
				}
				else if (uVar5 == 0x67) {
					ppSVar14 = &"BackboardPadding";
				}
				else {
					if (uVar5 != 0x6b) goto LAB_029cdec0;
					ppSVar14 = &"SupportFramework";
				}
				goto LAB_029cdeac;
			}
			if (iVar3 == 0x11) {
				ppSVar14 = &"ScoreboardHousing";
				goto LAB_029cdeac;
			}
			if (iVar3 == 0x15) {
				uVar5 = System_String.get_Chars(pSVar6,0x14);
				if (uVar5 == 0x31) {
					ppSVar14 = &"SupportStructure_LOD1";
				}
				else {
					if (uVar5 != 0x32) goto LAB_029cdec0;
					ppSVar14 = &"SupportStructure_LOD2";
				}
				goto LAB_029cdeac;
			}
		}
		LAB_029cdec0:
		pSVar6 = UnityEngine_Object.get_name(r);
		if (pSVar6 != null) {
			bVar4 = System_String.StartsWith(pSVar6,"Sign_");
			if (!bVar4) {
				pUVar7 =  UnityEngine_Component.GetComponentInParent<__Canon>(r,  Method_UnityEngine_Component_GetComponentInParent<Scoreboard>__);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Implicit(pUVar7);
				if (!bVar4) {
					pUVar7 =  UnityEngine_Component.GetComponentInParent<__Canon>(r,  Method_UnityEngine_Component_GetComponentInParent<StreetTraffic>__);
					bVar4 = UnityEngine_Object.op_Implicit(pUVar7);
					if (!bVar4) {
						pUVar8 = UnityEngine_Component.get_transform(r);
						if (pUVar8 != null) {
							pUVar8 = UnityEngine_Transform.get_parent(pUVar8);
							bVar4 = UnityEngine_Object.op_Implicit(pUVar8);
							if (!bVar4) {
								return false;
							}
							pUVar8 = UnityEngine_Component.get_transform(r);
							if (((pUVar8 != null) && (pUVar8 = UnityEngine_Transform.get_parent(pUVar8), pUVar8 != null)) && (pSVar6 = UnityEngine_Object.get_name(pUVar8), pSVar6 != null)) {
								bVar4 = System_String.StartsWith(pSVar6,"Hoop_");
								if (bVar4) {
									return true;
								}
								pUVar8 = UnityEngine_Component.get_transform(r);
								if ((pUVar8 != null) && (pUVar8 = UnityEngine_Transform.get_parent(pUVar8), pUVar8 != null)) {
									pSVar6 = UnityEngine_Object.get_name(pUVar8);
									if (pSVar6 == "Backboard") {
										return true;
									}
									if (pSVar6 == null) {
										return false;
									}
									if ("Backboard" == null) {
										return false;
									}
									if (pSVar6._stringLength != "Backboard"._stringLength) {
										return false;
									}
									lVar13 = (long)pSVar6._stringLength << 1;
									puVar1 = &pSVar6._firstChar;
									puVar2 = &"Backboard"._firstChar;
									if (puVar1 != puVar2) {
										lVar9 = FUN_048f03bc(0,0,lVar13,0);
										uVar10 = FUN_048f03c8(lVar13,0);
										uVar11 = FUN_048f03d4(uVar10,0);
										if (7 < uVar11) {
											lVar13 = FUN_048f03e8(uVar10,8,0);
											while( true ) {
												uVar11 = FUN_048f03d4(lVar13,0);
												uVar12 = FUN_048f03d4(lVar9,0);
												if (uVar11 <= uVar12) {
													return *(long *)((long)puVar1 + lVar13) == *(long *)((long)puVar2 + lVar13);
												}
												uVar11 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar9), *(undefined8 *)((long)puVar2 + lVar9),0);
												if ((uVar11 & 1) != 0) break;
												lVar9 = FUN_048f03e0(lVar9,8,0);
											}
											return false;
										}
										uVar11 = FUN_048f03d4(uVar10,0);
										uVar12 = FUN_048f03d4(lVar9,0);
										if (uVar12 < uVar11) {
											do {
												bVar4 = *(char *)((long)puVar1 + lVar9) == *(char *)((long)puVar2 + lVar9);
												if (!bVar4) {
													return bVar4;
												}
												lVar9 = FUN_048f03e0(lVar9,1,0);
												uVar11 = FUN_048f03d4(uVar10,0);
												uVar12 = FUN_048f03d4(lVar9,0);
											} while (uVar12 < uVar11);
											return bVar4;
										}
									}
									return true;
								}
							}
						}
						goto LAB_029ce008;
					}
				}
			}
			return true;
		}
		LAB_029ce008:
		ThrowNullReferenceException();
	}

	private void Gather()
	{
		uint uVar1;
		System_ValueTuple___Canon____Canon__o item;
		System_ValueTuple___Canon____Canon__o item_00;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Courtwork_FX_StreetFX_c *pCVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_GameObject_array *pUVar8;
		UnityEngine_Object_o *pUVar9;
		System___Canon_array *pSVar10;
		System_String_o *pSVar11;
		UnityEngine_SceneManagement_Scene_o scene;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Mesh_o *pUVar13;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_array *value;
		long lVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar15;
		System_ValueTuple_MeshRenderer__MeshRenderer__array *pSVar16;
		ulong uVar17;
		Il2CppClass *pIVar18;
		UnityEngine_Object_o *pUVar19;
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *pSVar20;
		UnityEngine_Material_o **ppUVar21;
		UnityEngine_Material_o *pUVar22;
		ulong uVar23;
		uint uVar24;
		undefined8 uVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Bounds_o UStack_b0;
		System_ValueTuple___Canon____Canon__o SStack_98;
		UnityEngine_MeshFilter_o *pUStack_88;
		UnityEngine_SceneManagement_Scene_o UStack_78;

		pCVar6 = Courtwork_FX_StreetFX_TypeInfo;
		this.collected = true;
		UStack_78.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		pUStack_88 = 0x0;
		if (*(int *)&pCVar6.field_0xdc == 0) {
			func_0x02615088(pCVar6,method);
			pCVar6 = Courtwork_FX_StreetFX_TypeInfo;
			method = extraout_x1_00;
		}
		pIVar18 = pCVar6.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Implicit(pIVar18);
		if ((bVar3) && (bVar3 = UnityEngine_Object.op_Inequality( Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType, this), bVar3)) {
			pIVar18 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar18 == null) goto LAB_029ce7d0;
			Courtwork_FX_StreetFX.ReleaseGravity(pIVar18,method_00);
		}
		pCVar6 = Courtwork_FX_StreetFX_TypeInfo;
		Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType = this;
		func_0x02614f88(pCVar6.interfaceOffsets + 1,this);
		pUVar7 = UnityEngine_Component.get_gameObject(this);
		if (pUVar7 != null) {
			UStack_78 = UnityEngine_GameObject.get_scene(pUVar7);
			pUVar8 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_78);
			if (pUVar8 != null) {
				if (0 < (int)pUVar8.Length) {
					bVar3 = false;
					uVar23 = 0;
					uVar15 = pUVar8.Length & 0xffffffff;
					do {
						if (uVar15 <= uVar23) {
		LAB_029ce7d4:
							ThrowIndexOutOfRangeException();
						}
						pUVar19 = pUVar8[uVar23];
						pUVar9 =  UnityEngine_Component.get_gameObject(this);
						bVar4 = UnityEngine_Object.op_Equality(pUVar19,pUVar9);
						if (!bVar4) {
							if (pUVar19 == null) goto LAB_029ce7d0;
							pUVar9 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar19,  Method_UnityEngine_GameObject_GetComponent<StreetFX>__);
							bVar4 = UnityEngine_Object.op_Implicit(pUVar9);
							if (!bVar4) {
								pSVar10 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar19,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__);
								if (pSVar10 == null) goto LAB_029ce7d0;
								uVar1 = (uint)pSVar10.Length;
								if (0 < (int)uVar1) {
									uVar24 = 0;
									do {
										if (uVar1 <= uVar24) goto LAB_029ce7d4;
										pUVar9 = pSVar10[(int)uVar24];
										if (pUVar9 == null) goto LAB_029ce7d0;
										bVar4 = UnityEngine_Renderer.get_enabled(pUVar9);
										if ((((bVar4) && (bVar4 = UnityEngine_Renderer.get_forceRenderingOff(pUVar9), !bVar4)) && (bVar4 = Courtwork_FX_StreetFX.Scenery(pUVar9,method_01), bVar4)) && (bVar4 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar9, (System___Canon_o **)&pUStack_88,  Method_UnityEngine_Component_TryGetComponent<MeshFilter>__), bVar4)) {
											if (pUStack_88 == null) goto LAB_029ce7d0;
											pUVar19 =  UnityEngine_MeshFilter.get_sharedMesh(pUStack_88);
											bVar4 = UnityEngine_Object.op_Implicit(pUVar19);
											if (bVar4) {
												pSVar11 = UnityEngine_Object.get_name(pUVar9);
												if (pSVar11 == null) goto LAB_029ce7d0;
												bVar4 = System_String.EndsWith(pSVar11,"Cut");
												if (bVar4) {
		LAB_029ce37c:
													pSVar20 = this.pulled;
													SStack_98.Item1 = 0x0;
													SStack_98.Item2 = 0x0;
													System_ValueTuple<__Canon,___Canon>.ctor(&SStack_98,pUVar9,0x0, 0x0);
													pMVar2 = Method_System_Collections_Generic_List<ValueTuple<MeshRenderer,_MeshRenderer>>_Add__;
													if (pSVar20 == null) goto LAB_029ce7d0;
													pSVar16 = pSVar20._items;
													item.Item2 = SStack_98.Item2;
													item.Item1 = SStack_98.Item1;
													pSVar20._version = pSVar20._version + 1;
													if (pSVar16 == null) goto LAB_029ce7d0;
													uVar1 = pSVar20._size;
													if (uVar1 < (uint)pSVar16.Length) {
														pSVar20._size = uVar1 + 1;
														if ((uint)pSVar16.Length <= uVar1) goto LAB_029ce7d4;
														pSVar16[(int)uVar1].Item1 = SStack_98.Item1;
														pSVar16[(int)uVar1].Item2 = SStack_98.Item2;
														func_0x02614f88(pSVar16.m_Items + (int)uVar1,0);
													}
													else {
														System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.AddWithResize(pSVar20,item, *(MethodInfo_345EC5C **)(*(long *)(pMVar2 + 0x38) + 0x58));
													}
												}
												else {
													pSVar11 = UnityEngine_Object.get_name(pUVar9);
													if (pSVar11 == null) goto LAB_029ce7d0;
													bVar4 = System_String.EndsWith(pSVar11,"_Far");
													if (bVar4) goto LAB_029ce37c;
													pSVar11 = UnityEngine_Object.get_name(pUVar9);
													if (pSVar11 == null) goto LAB_029ce7d0;
													bVar4 = System_String.Contains(pSVar11,"_LOD");
													if (bVar4) goto LAB_029ce37c;
													pUVar19 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
													UnityEngine_GameObject.ctor(pUVar19,"Gravity echo");
													pUVar7 = UnityEngine_Component.get_gameObject(this);
													if (pUVar7 == null) goto LAB_029ce7d0;
													scene = UnityEngine_GameObject.get_scene(pUVar7);
													if (!bVar3) {
														if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
															func_0x02615088();
														}
														bVar3 = true;
													}
													UnityEngine_SceneManagement_SceneManager.MoveGameObjectToScene(pUVar19,scene);
													if (pUVar19 == null) goto LAB_029ce7d0;
													pUVar12 = UnityEngine_GameObject.get_transform(pUVar19);
													parent = UnityEngine_Component.get_transform(this);
													if (pUVar12 == null) goto LAB_029ce7d0;
													UnityEngine_Transform.SetParent(pUVar12,parent,false);
													if (this.preview != false) {
														UnityEngine_Object.set_hideFlags(pUVar19,0x34);
													}
													__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar19,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
													if ((pUStack_88 == null) || (pUVar13 = UnityEngine_MeshFilter.get_sharedMesh(pUStack_88), __this_00 == null)) goto LAB_029ce7d0;
													UnityEngine_MeshFilter.set_sharedMesh(__this_00,pUVar13);
													__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar19,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
													if (__this_01 == null) goto LAB_029ce7d0;
													UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
													UnityEngine_Renderer.set_receiveShadows(__this_01,false);
													UnityEngine_Renderer.set_allowOcclusionWhenDynamic(__this_01,false);
													UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
													UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
													if ((pUStack_88 == null) || (pUVar13 = UnityEngine_MeshFilter.get_sharedMesh(pUStack_88), pUVar13 == null)) goto LAB_029ce7d0;
													iVar5 = UnityEngine_Mesh.get_subMeshCount(pUVar13);
													value =  func_0x02614ff8(UnityEngine_Material___TypeInfo,iVar5);
													if (value == null) goto LAB_029ce7d0;
													if (0 < (int)value.Length) {
														uVar15 = 0;
														uVar17 = value.Length & 0xffffffff;
														ppUVar21 = value.m_Items;
														do {
															pUVar22 = this.pullMaterial;
															if (pUVar22 != null) {
																lVar14 = func_0x0261508c(pUVar22,((value.obj).klass).element_class);
																if (lVar14 == 0) {
																	uVar25 = func_0x0261549c();
																	FUN_02615078(uVar25,0);
																}
																uVar17 = (ulong)(uint)value.Length;
															}
															if (uVar17 <= uVar15) goto LAB_029ce7d4;
															*ppUVar21 = pUVar22;
															func_0x02614f88(ppUVar21,pUVar22);
															uVar1 = (uint)value.Length;
															uVar17 = (ulong)uVar1;
															uVar15 = uVar15 + 1;
															ppUVar21 = ppUVar21 + 1;
														} while ((long)uVar15 < (long)(int)uVar1);
													}
													UnityEngine_Renderer.set_sharedMaterials(__this_01,value);
													pUVar12 = UnityEngine_Component.get_transform(this);
													if (pUVar12 == null) goto LAB_029ce7d0;
													UVar26 = UnityEngine_Transform.get_position(pUVar12);
													UStack_b0.m_Center.z = UVar26.z;
													UStack_b0.m_Center.y = UVar26.y;
													UStack_b0.m_Center.x = UVar26.x;
													uVar25 = *(undefined8 *) &UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
													UStack_b0.m_Extents.x = (float)uVar25 * 140.0 * 0.5;
													UStack_b0.m_Extents.y = (float)((ulong)uVar25 >> 0x20) * 140.0 * 0.5;
													UStack_b0.m_Extents.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 140.0 * 0.5;
													UnityEngine_Renderer.set_bounds(__this_01,&UStack_b0);
													pSVar20 = this.pulled;
													SStack_98.Item1 = 0x0;
													SStack_98.Item2 = 0x0;
													System_ValueTuple<__Canon,___Canon>.ctor(&SStack_98,pUVar9, __this_01,null);
													pMVar2 = Method_System_Collections_Generic_List<ValueTuple<MeshRenderer,_MeshRenderer>>_Add__;
													if (pSVar20 == null) goto LAB_029ce7d0;
													pSVar16 = pSVar20._items;
													item_00.Item2 = SStack_98.Item2;
													item_00.Item1 = SStack_98.Item1;
													pSVar20._version = pSVar20._version + 1;
													if (pSVar16 == null) goto LAB_029ce7d0;
													uVar1 = pSVar20._size;
													if (uVar1 < (uint)pSVar16.Length) {
														pSVar20._size = uVar1 + 1;
														if ((uint)pSVar16.Length <= uVar1) goto LAB_029ce7d4;
														pSVar16[(int)uVar1].Item1 = SStack_98.Item1;
														pSVar16[(int)uVar1].Item2 = SStack_98.Item2;
														func_0x02614f88(pSVar16.m_Items + (int)uVar1,0);
													}
													else {
														System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.AddWithResize(pSVar20,item_00, *(MethodInfo_345EC5C **)(*(long *)(pMVar2 + 0x38) + 0x58));
													}
												}
												pIVar18 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
												if (pIVar18 == null) goto LAB_029ce7d0;
												System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pIVar18, pUVar9,this,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_set_Item__);
												UnityEngine_Renderer.set_forceRenderingOff(pUVar9,true);
											}
										}
										uVar1 = (uint)pSVar10.Length;
										uVar24 = uVar24 + 1;
									} while ((int)uVar24 < (int)uVar1);
								}
							}
						}
						uVar1 = (uint)pUVar8.Length;
						uVar15 = (ulong)uVar1;
						uVar23 = uVar23 + 1;
					} while ((long)uVar23 < (long)(int)uVar1);
				}
				return;
			}
		}
		LAB_029ce7d0:
		ThrowNullReferenceException();
	}

	private void GravityTick(float age, float dt)
	{
		int iVar1;
		Courtwork_FX_StreetFX_c *pCVar2;
		undefined1 exists [8];
		UnityEngine_Object_o *exists_00;
		undefined8 exists_01;
		undefined8 __this_00;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *pSVar5;
		Il2CppClass *pIVar6;
		UnityEngine_Material_o *exists_02;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector4_o value;
		System_Collections_Generic_List_T__o *apSStack_150 [2];
		System_Collections_Generic_List_T__c *pSStack_140;
		UnityEngine_Object_o *pUStack_138;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		System_Collections_Generic_List_T__o *apSStack_110 [2];
		System_Collections_Generic_List_T__c *pSStack_100;
		UnityEngine_Object_o *pUStack_f8;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		UnityEngine_Object_o *pUStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		System_Collections_Generic_List_Enumerator_T__o *pSStack_88;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		undefined1 auStack_70 [8];
		UnityEngine_Object_o *pUStack_68;
		undefined1 auStack_60 [16];
		UnityEngine_Object_o *pUStack_38;

		exists_02 = this.pullMaterial;
		pUStack_68 = 0x0;
		auStack_70 = (undefined1  [8])0x0;
		auStack_60._8_8_ = (void *)0x0;
		auStack_60._0_8_ = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Implicit(exists_02);
		if (!bVar3) {
			return;
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			UVar11 = UnityEngine_Transform.get_lossyScale(pUVar4);
			if (UVar11.y < 0.9) {
				return;
			}
			if (((0.36 < age) && (this.collected == false)) && (this.exit < 0.0)) {
				Courtwork_FX_StreetFX.Gather(this,method_00);
			}
			if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Inequality( Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType, this);
			if (bVar3) {
				return;
			}
			if (this.exit < 0.0) {
				fVar9 = (age + -0.36) / 3.06;
				fVar8 = 0.0;
				if ((0.0 <= fVar9) && (fVar8 = 1.0, fVar9 <= 1.0)) {
					fVar8 = fVar9;
				}
				fVar10 = (age + -3.95) / 1.1899998;
				fVar9 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
				fVar8 = 0.0;
				if ((0.0 <= fVar10) && (fVar8 = 1.0, fVar10 <= 1.0)) {
					fVar8 = fVar10;
				}
				fVar8 = fVar8 * fVar8 * 3.0 - fVar8 * fVar8 * (fVar8 + fVar8);
				fVar8 = (fVar9 + (1.0 - fVar9) * 0.0) * (1.0 - (fVar8 + (1.0 - fVar8) * 0.0));
			}
			else {
				fVar8 = this.pull;
				fVar9 = -(dt * 2.5);
				if (0.0 <= 0.0 - fVar8) {
					fVar9 = dt * 2.5;
				}
				if (ABS(0.0 - fVar8) <= dt * 2.5) {
					this.pull = 0.0;
					goto Courtwork_FX_StreetFX__ReleaseGravity;
				}
				fVar8 = fVar8 + fVar9;
			}
			this.pull = fVar8;
			if ((fVar8 <= 0.0001) && (0.0 <= this.exit || 5.0 <= age)) {
		Courtwork_FX_StreetFX__ReleaseGravity:
				auStack_60._8_8_ = (void *)0x0;
				auStack_60._0_8_ = 0x0;
				pUStack_38 = 0x0;
				if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar6 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pIVar6,this);
				pCVar2 = Courtwork_FX_StreetFX_TypeInfo;
				if (bVar3) {
					Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
					func_0x02614f88(pCVar2.interfaceOffsets + 1,0);
				}
				if (this.pulled != null) {
					System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_80, this.pulled,null);
					exists_00 = pUStack_68;
					exists = auStack_70;
					auStack_60._8_8_ = pvStack_78;
					pvStack_78 = (void *)0x0;
					auStack_70 = (undefined1  [8])((ulong)auStack_70 & 0xffffffffffffff00);
					auStack_60._0_8_ = auStack_80;
					auStack_80 = (undefined1  [8])auStack_60;
					while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_60, 0x0), bVar3) {
						pIVar6 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
						bVar3 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar6, exists,(System___Canon_o **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TryGetValue__);
						if ((bVar3) && (bVar3 = UnityEngine_Object.op_Equality(pUStack_38,this), bVar3)) {
							pIVar6 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
							System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pIVar6, exists,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_Remove__);
							bVar3 = UnityEngine_Object.op_Implicit(exists);
							if (bVar3) {
								UnityEngine_Renderer.set_forceRenderingOff(exists,false);
							}
						}
						bVar3 = UnityEngine_Object.op_Implicit(exists_00);
						if (bVar3) {
							UnityEngine_Renderer.set_enabled(exists_00,false);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
					if (auStack_70[0] != '\0') {
						FUN_0264fc44();
					}
					pSVar5 = this.pulled;
					if (pSVar5 !=  0x0) {
						iVar1 = pSVar5._size;
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						if (0 < iVar1) {
							System_Array.Clear(pSVar5._items,0,iVar1);
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
			if (this.block != null) {
				UnityEngine_MaterialPropertyBlock.Clear(this.block);
				pUVar7 = this.block;
				iVar1 = *(int *)&Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.field_0xc;
				pUVar4 = UnityEngine_Component.get_transform(this);
				if ((pUVar4 != null) && (value._0_12_ = UnityEngine_Transform.TransformPoint(pUVar4,(UnityEngine_Vector3_o) (ZEXT812(0x3f0ccccd3fb1eb85) << 0x20)), pUVar7 != null)) {
					value.w = 0.0;
					UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,iVar1,value);
					if (this.block != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(this.block,Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.offset, this.pull);
						if (this.pulled != null) {
							System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(&SStack_d0,this.pulled, 0x0);
							pSStack_88 = auStack_70;
							auStack_80 = (undefined1  [8])0x0;
							pUStack_68 = SStack_d0._8_8_;
							auStack_70 = (undefined1  [8])SStack_d0._list;
							auStack_60._8_8_ = pUStack_b8;
							auStack_60._0_8_ = SStack_d0._current;
							pvStack_78 = (void *)((ulong)pvStack_78 & 0xffffffffffffff00);
							do {
								do {
									bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_70, 0x0);
									__this_00 = auStack_60._8_8_;
									exists_01 = auStack_60._0_8_;
									if (!bVar3) {
										System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(pSStack_88,null);
										if ((char)pvStack_78 == '\0') {
											return;
										}
										FUN_0264fc44();
									}
									bVar3 = UnityEngine_Object.op_Implicit(auStack_60._8_8_);
								} while (!bVar3);
								bVar3 = UnityEngine_Object.op_Implicit(exists_01);
								if (bVar3) {
									bVar3 = UnityEngine_Renderer.get_enabled(exists_01);
									if (!bVar3) goto LAB_029ceb5c;
									__this_01 = UnityEngine_Component.get_gameObject(exists_01);
									bVar3 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
									if (!bVar3) goto LAB_029ceb5c;
									bVar3 = this.pull < 0.998;
								}
								else {
		LAB_029ceb5c:
									bVar3 = false;
								}
								UnityEngine_Renderer.set_enabled(__this_00,bVar3);
								bVar3 = UnityEngine_Renderer.get_enabled(__this_00);
								if (bVar3) {
									pUVar7 = this.block;
									UnityEngine_Renderer.get_localToWorldMatrix(apSStack_110, exists_01);
									SStack_d0._8_8_ = apSStack_110[1];
									SStack_d0._list = apSStack_110[0];
									pUStack_b8 = pUStack_f8;
									SStack_d0._current = pSStack_100;
									fStack_a8 = fStack_e8;
									fStack_a4 = fStack_e4;
									fStack_b0 = fStack_f0;
									fStack_ac = fStack_ec;
									fStack_98 = fStack_d8;
									fStack_94 = fStack_d4;
									fStack_a0 = fStack_e0;
									fStack_9c = fStack_dc;
									apSStack_150[1] = apSStack_110[1];
									apSStack_150[0] = apSStack_110[0];
									pUStack_138 = pUStack_f8;
									pSStack_140 = pSStack_100;
									fStack_128 = fStack_e8;
									fStack_124 = fStack_e4;
									fStack_130 = fStack_f0;
									fStack_12c = fStack_ec;
									fStack_118 = fStack_d8;
									fStack_114 = fStack_d4;
									fStack_120 = fStack_e0;
									fStack_11c = fStack_dc;
									UnityEngine_MaterialPropertyBlock.SetMatrix(pUVar7,"_Source",apSStack_150);
									UnityEngine_Renderer.SetPropertyBlock(__this_00,this.block);
								}
							} while( true );
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ReleaseGravity()
	{
		int length;
		Courtwork_FX_StreetFX_c *pCVar1;
		undefined8 exists;
		undefined8 exists_00;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *pSVar3;
		Il2CppClass *pIVar4;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		char cStack_70;
		undefined7 uStack_6f;
		UnityEngine_Object_o *pUStack_68;
		undefined1 auStack_60 [32];
		UnityEngine_Object_o *pUStack_38;

		auStack_60._24_8_ = 0x0;
		auStack_60._16_8_ = 0x0;
		auStack_60._8_8_ = (void *)0x0;
		auStack_60._0_8_ = 0x0;
		pUStack_38 = 0x0;
		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_FX_StreetFX_TypeInfo,method);
			method = extraout_x1_00;
		}
		pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar4,this);
		pCVar1 = Courtwork_FX_StreetFX_TypeInfo;
		if (bVar2) {
			Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
			func_0x02614f88(pCVar1.interfaceOffsets + 1,0);
		}
		if (this.pulled != null) {
			System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.GetEnumerator(auStack_80, this.pulled,null);
			auStack_60._8_8_ = pvStack_78;
			auStack_60._16_8_ = CONCAT71(uStack_6f,cStack_70);
			pvStack_78 = (void *)0x0;
			cStack_70 = '\0';
			auStack_60._0_8_ = auStack_80;
			auStack_60._24_8_ = pUStack_68;
			auStack_80 = (undefined1  [8])auStack_60;
			while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<__Canon,___Canon>>.MoveNext(auStack_60, 0x0), exists_00 = auStack_60._24_8_, exists = auStack_60._16_8_, bVar2) {
				pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
				bVar2 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar4, auStack_60._16_8_,(System___Canon_o **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TryGetValue__);
				if ((bVar2) && (bVar2 = UnityEngine_Object.op_Equality(pUStack_38,this), bVar2)) {
					pIVar4 = Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType;
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pIVar4, exists,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>_Remove__);
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						UnityEngine_Renderer.set_forceRenderingOff(exists,false);
					}
				}
				bVar2 = UnityEngine_Object.op_Implicit(exists_00);
				if (bVar2) {
					UnityEngine_Renderer.set_enabled(exists_00,false);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
			if (cStack_70 != '\0') {
				FUN_0264fc44();
			}
			pSVar3 = this.pulled;
			if (pSVar3 != null)
			{
				length = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public float get_Age()
	{
		return this._Age_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Age(float value)
	{
		this._Age_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_IsFinished()
	{
		return this._IsFinished_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsFinished(bool value)
	{
		this._IsFinished_k__BackingField = value;
		return;
	}

	public bool get_Ending()
	{
		return 0.0 <= this.exit;
	}

	public static StreetFX Spawn(StreetFX prefab, Vector3 at, Quaternion facing, float scale = 1)
	{
		Courtwork_FX_StreetFX_o *this;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		UnityEngine_Vector3_o value;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		this =  UnityEngine_Object.Instantiate<__Canon>(prefab,at,facing, Method_UnityEngine_Object_Instantiate<StreetFX>__);
		if ((this != null) && (__this_00 = UnityEngine_Component.get_transform(this), __this_00 != null)) {
			pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			value.z = *(float *)((long)&pIVar1[1].interfaceType + 4) * scale;
			value.y = *(float *)&pIVar1[1].interfaceType * scale;
			value.x = *(float *)&pIVar1.field_0xc * scale;
			UnityEngine_Transform.set_localScale(__this_00,value);
			Courtwork_FX_StreetFX.StartShow(this,false,in_x2);
			return this;
		}
		ThrowNullReferenceException();
	}

	public void Play()
	{
		undefined4 uVar1;
		int iVar2;
		undefined1 auVar3 [12];
		bool value;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		UnityEngine_Renderer_o *pUVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		ulong uVar9;
		uint uVar10;
		ulong uVar11;
		float *pfVar12;
		UnityEngine_MaterialPropertyBlock_o **ppUVar13;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_ParticleSystem_array *pUVar14;
		Courtwork_FX_StreetFX_Part_array *pCVar15;
		uint uVar16;
		undefined4 *puVar17;
		float extraout_s0;
		float fVar18;
		float fVar19;
		float extraout_s0_00;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Quaternion_o UVar39;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o aUStack_b0 [3];
		undefined4 uStack_88;
		float fStack_84;

		ppUVar13 = &this.block;
		this.exit = -1.0;
		this.preview = false;
		this._Age_k__BackingField = 0.0;
		this._IsFinished_k__BackingField = false;
		this.playing = true;
		if (*ppUVar13 == null) {
			__this_00 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			*ppUVar13 = __this_00;
			func_0x02614f88(ppUVar13,__this_00);
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			UVar37 = UnityEngine_Transform.get_lossyScale(pUVar4);
			fVar27 = UVar37.y;
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar38 = UnityEngine_Transform.get_position(pUVar4);
				fVar23 = fVar27 * 0.6;
				_uStack_88 = CONCAT44(UVar38.z,uStack_88);
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar25 = (float)pIVar8[1].offset;
				fVar24 = *(float *)&pIVar8[1].field_0xc;
				fVar21 = *(float *)&pIVar8[2].interfaceType;
				UVar37 = *((long)&pIVar8[2].interfaceType + 4);
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar26 = 1.3;
				origin.y = UVar38.y - fVar23 * fVar24;
				origin.x = UVar38.x - fVar23 * fVar25;
				origin.z = UVar38.z - fVar23 * fVar21;
				pUVar5 = UnityEngine_Physics.RaycastAll(origin,UVar37,fVar27 * 3.1 + 1.3,-1,1);
				if (pUVar5 != null) {
					uVar10 = (uint)pUVar5.Length;
					fVar23 = UVar38.y + fVar27 * -3.05;
					fVar21 = fVar23;
					if (0 < (int)uVar10) {
						uVar9 = (ulong)(uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU));
						uVar11 = pUVar5.Length & 0xffffffff;
						do {
							pfVar12 = &pUVar5[0].m_Normal.y;
							if (uVar11 == 0) goto LAB_029cf1b0;
							fVar24 = pUVar5[0].m_Point.y;
							uVar9 = uVar9 - 1;
							uVar11 = uVar11 - 1;
							fVar25 = ABS(fVar24 - fVar23);
							if (*pfVar12 <= 0.85 || fVar26 <= fVar25) {
								fVar24 = fVar21;
								fVar25 = fVar26;
							}
							fVar26 = fVar25;
							fVar21 = fVar24;
							pUVar5 = pfVar12;
						} while (uVar9 != 0);
					}
					if (this.ground != null) {
						UVar38.y = fVar27 * 0.022 + fVar21;
						UVar38.z = fStack_84;
						UnityEngine_Transform.set_position(this.ground,UVar38);
						Courtwork_FX_StreetFX.ReleaseGravity(this,method_02);
						this.collected = false;
						Courtwork_FX_StreetFX.FitEncore(this,method_03);
						if (this.block != null) {
							UnityEngine_MaterialPropertyBlock.Clear(this.block);
							pUVar14 = this.emitters;
							if (pUVar14 != null) {
								uVar10 = (uint)pUVar14.Length;
								if (0 < (int)uVar10) {
									uVar16 = 0;
									do {
										if (uVar10 <= uVar16) {
		LAB_029cf1b0:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pUVar14[(int)uVar16];
										if ((__this_01 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(__this_01,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar6 == null)) goto LAB_029cf1ac;
										UnityEngine_Renderer.SetPropertyBlock(pUVar6,null);
										UnityEngine_ParticleSystem.Stop(__this_01,true,0);
										UnityEngine_ParticleSystem.Play(__this_01,true);
										uVar10 = (uint)pUVar14.Length;
										uVar16 = uVar16 + 1;
									} while ((int)uVar16 < (int)uVar10);
								}
								if (this.sound != null) {
									UnityEngine_AudioSource.set_volume(this.sound,0.53);
									if (this.sound != null) {
										UnityEngine_AudioSource.Play(this.sound);
										fVar21 = this._Age_k__BackingField;
										fVar27 = this.exit;
										if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar27 = fVar27 / 1.12;
										fVar23 = 0.0;
										if ((0.0 <= fVar27) && (fVar23 = 1.0, fVar27 <= 1.0)) {
											fVar23 = fVar27;
										}
										fVar24 = fVar21 + 0.075;
										fVar24 = fVar24 + (float)(int)(fVar24 + fVar24) * -0.5;
										fVar27 = 0.0;
										if ((0.0 <= fVar24) && (fVar27 = fVar24, 0.5 < fVar24)) {
											fVar27 = 0.5;
										}
										fVar25 = fVar27 / 0.075;
										fVar24 = 0.0;
										if ((0.0 <= fVar25) && (fVar24 = 1.0, fVar25 <= 1.0)) {
											fVar24 = fVar25;
										}
										fVar25 = (fVar27 + -0.075) / 0.29500002;
										fVar27 = 0.0;
										if ((0.0 <= fVar25) && (fVar27 = 1.0, fVar25 <= 1.0)) {
											fVar27 = fVar25;
										}
										if (this.block != null) {
											UnityEngine_MaterialPropertyBlock.Clear(this.block);
											fVar26 = (this.exit + -0.12) / 1.05;
											fVar25 = 0.0;
											if ((0.0 <= fVar26) && (fVar25 = 1.0, fVar26 <= 1.0)) {
												fVar25 = fVar26;
											}
											if (this.block != null) {
												pMVar7 = 0x0;
												fVar26 = fVar27 * fVar27 * 3.0 - fVar27 * fVar27 * (fVar27 + fVar27);
												fVar22 = fVar23 * fVar23 * 3.0 - fVar23 * fVar23 * (fVar23 + fVar23);
												fVar23 = fVar24 * fVar24 * 3.0 - fVar24 * fVar24 * (fVar24 + fVar24);
												fVar27 = fVar25 * fVar25 * 3.0 - fVar25 * fVar25 * (fVar25 + fVar25);
												fVar22 = fVar22 + (1.0 - fVar22) * 0.0;
												fVar24 = 1.0 - fVar22;
												value_01.y = fVar24 * (fVar23 + (1.0 - fVar23) * 0.0) * (1.0 - (fVar26 + (1.0 - fVar26) * 0.0));
												value_01.z = fVar27 + (1.0 - fVar27) * 0.0;
												value_01.x = fVar21;
												value_01.w = 0.0;
												UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
												pCVar15 = this.parts;
												if (pCVar15 != null) {
													fVar27 = (float)func_0x05c33a30();
													fVar23 = (float)func_0x05c33a30(fVar21 + fVar21);
													func_0x05c33a10(fVar21 * 4.0,&fStack_dc,&fStack_e0);
													method_00 = func_0x05c33a30(fVar21 * 1.6);
													if (0 < (int)pCVar15.Length) {
														fVar25 = fVar27 * 0.13;
														uVar9 = 0;
														uVar11 = pCVar15.Length & 0xffffffff;
														puVar17 = (undefined4 *)&pCVar15[0].field_0x24;
														do {
															fVar34 = (float)puVar17[-4];
															fVar28 = (float)puVar17[-3];
															pUVar6 = *(UnityEngine_Renderer_o **)(puVar17 + -9);
															fVar30 = (float)puVar17[-6];
															fVar32 = (float)puVar17[-5];
															iVar2 = puVar17[-7];
															uVar1 = *puVar17;
															fVar31 = (float)puVar17[-2];
															fVar33 = (float)puVar17[-1];
															fVar26 = fVar21 - fVar28;
															fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 + fVar26,method_00);
															if (0xe < iVar2) {
																CStack_d8.mesh = pUVar6;
																CStack_d8.motion = iVar2;
																CStack_d8.anchor.x = fVar30;
																CStack_d8.anchor.y = fVar32;
																CStack_d8.anchor.z = fVar34;
																CStack_d8.delay = fVar28;
																CStack_d8.side = fVar31;
																CStack_d8.index = fVar33;
																CStack_d8._36_4_ = uVar1;
																Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,fVar21,fVar22,pMVar7);
																method_00 = extraout_x0;
																goto LAB_029d002c;
															}
															pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
															fVar20 = *(float *)&pIVar8.interfaceType;
															fVar28 = *(float *)((long)&pIVar8.interfaceType + 4);
															fVar29 = (float)pIVar8.offset;
															fVar35 = *(float *)&pIVar8.field_0xc;
															fStack_128 = *(float *)&pIVar8[1].interfaceType;
															fVar36 = *(float *)((long)&pIVar8[1].interfaceType + 4);
															switch(iVar2) {
															case 0:
																fVar29 = fVar27 + fVar27 + (1.0 - fVar18) * 18.0 + -7.0;
																fStack_128 = value_01.y * 0.08 + fStack_128;
																fVar31 = fVar27 * 0.07 + fVar22 * -0.35;
																goto code_r0x029cfa34;
															case 1:
																fVar31 = fVar26 / 0.38;
																fVar18 = 0.0;
																if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																	fVar18 = fVar31;
																}
																fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
																pMVar7 =  func_0x05c33a30((fVar18 + (1.0 - fVar18) * 0.0) * 3.1415927);
																fVar31 = (fVar26 + -0.35) / 1.55;
																fVar18 = 0.0;
																if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																	fVar18 = fVar31;
																}
																fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
																fVar32 = fVar32 + (fVar18 + (1.0 - fVar18) * 0.0) * -0.19;
																fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
																fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.32,pMVar7);
																fVar29 = extraout_s0 * 9.0 + -10.0;
																fVar35 = fVar35 + extraout_s0_00 * 0.18;
																break;
															case 2:
															case 3:
																fVar30 = fVar30 * fVar24 * fVar18;
																fVar29 = (value_01.y * 4.0 + 12.0) * fVar31;
																fVar28 = fVar31 * -17.0;
																if (iVar2 == 3) {
																	aUStack_b0[0].z = fVar29 * 0.017453292;
																	aUStack_b0[0].x = fVar20 * 0.017453292;
																	aUStack_b0[0].y = fVar28 * 0.017453292;
																	UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
																	auVar3._4_4_ = value_01.y * 0.09 + 0.29;
																	auVar3._0_4_ = 0xbe6b851f;
																	auVar3._8_4_ = 0;
																	UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,(UnityEngine_Vector3_o)(auVar3 << 0x20));
																	fVar30 = fVar30 + fVar18 * UVar37.x;
																	fVar32 = fVar32 + fVar18 * UVar37.y;
																	fVar34 = fVar34 + fVar18 * UVar37.z;
																	fVar18 = (value_01.y * 0.085 + 1.0) * fVar18;
																}
																break;
															case 4:
																fVar31 = fVar26 / 0.9;
																fVar28 = 0.0;
																if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
																	fVar28 = fVar31;
																}
																fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																fVar18 = (value_01.y * 0.07 + 1.0) * fVar18;
																fVar29 = fVar26 * -190.0 + (fVar28 + (1.0 - fVar28) * 0.0) * -70.0;
																fVar28 = fVar23 * 16.0;
																break;
															case 5:
																fStack_128 = fVar24 * fVar18;
																goto code_r0x029cff1c;
															case 6:
																fVar33 = 0.0;
																if (0.0 <= fVar26) {
																	fVar33 = fVar26;
																}
																fVar33 = (float)func_0x05c33a20(fVar33 * -2.6);
																fVar29 = (float)func_0x05c33a30(fVar26 * 10.0);
																fVar32 = fVar32 - fVar22 * 1.6;
																fVar30 = fVar30 + fVar22 * fVar31 * 2.8;
																fVar29 = fVar31 * (fVar22 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar18) * 60.0 + fVar29 * fVar33 * 14.0);
																break;
															case 7:
																fVar31 = fVar26 / 0.95;
																fVar28 = 0.0;
																if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
																	fVar28 = fVar31;
																}
																fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																fVar32 = (fStack_e0 * 0.1 - (fVar22 + fVar22)) + fVar32;
																fVar29 = fStack_dc * 10.0;
																fVar28 = fVar27 * 24.0 + (1.0 - (fVar28 + (1.0 - fVar28) * 0.0)) * 360.0;
																break;
															case 8:
																fStack_128 = fVar22 * -0.95 + 1.0;
		code_r0x029cff1c:
																fVar18 = 1.0;
																break;
															case 9:
																fVar31 = fVar26 / 1.1;
																fVar18 = 0.0;
																if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																	fVar18 = fVar31;
																}
																fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
																fVar18 = fVar18 + (1.0 - fVar18) * 0.0;
																fVar32 = fVar32 - (fVar22 * 1.6 + (1.0 - fVar18) * 1.3);
																break;
															case 10:
																fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.85,method_01);
																fVar28 = (float)func_0x05c33a30(fVar26 + fVar26);
																fVar32 = (fVar25 + fVar32 * fVar18) - fVar22 * 0.7;
																fVar29 = fVar28 * 18.0 + -24.0;
																fVar28 = fVar26 * -220.0;
																break;
															case 0xb:
																fVar29 = fVar23 * 6.0 + -12.0;
																fVar31 = fVar22 + fVar25 + (1.0 - fVar18) * 2.1;
																fVar28 = fVar21 * 26.0;
		code_r0x029cfa34:
																fVar32 = fVar32 + fVar31;
																break;
															case 0xc:
																fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.68,method_01);
																fVar28 = (float)func_0x05c33a30(fVar21 * 3.0 + fVar33 * -0.32);
																fVar19 = (float)func_0x05c33a30(fVar21 + fVar21 + fVar33 * -0.25);
																fVar32 = fVar25 + fVar32;
																fVar29 = fVar31 * ((fVar28 * 7.0 + (1.0 - fVar18) * -57.0 + 26.0 + fVar33 * -12.0) - fVar22 * 53.0);
																fVar35 = fVar22 * -0.72 + 1.0;
																fVar28 = fVar31 * (fVar19 * 8.0 + 9.0);
																break;
															case 0xd:
																fVar18 = 0.0;
																fVar28 = 0.0;
																if (0.0 <= fVar26) {
																	fVar28 = fVar26;
																}
																fVar28 = fVar28 - (float)(int)(fVar28 / 1.5) * 1.5;
																fVar19 = 0.0;
																if ((0.0 <= fVar28) && (fVar19 = fVar28, 1.5 < fVar28)) {
																	fVar19 = 1.5;
																}
																if (0.0 <= fVar26) {
																	fVar18 = (float)func_0x05c33a90(1.0 - fVar19 / 1.5,0x40400000);
																	fVar18 = fVar33 * (1.0 - fVar18);
																}
																fStack_128 = 0.01;
																if (0.01 <= fVar18) {
																	fStack_128 = fVar18;
																}
																if (pUVar6 != null) {
																	UnityEngine_Renderer.set_enabled(pUVar6,0.01 < fVar18);
																	fVar33 = (fVar19 / 1.5 + -0.48) / 0.52;
																	fVar28 = 0.0;
																	if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																		fVar28 = fVar33;
																	}
																	if (this.block != null) {
																		fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																		fVar33 = fVar33 + (1.0 - fVar33) * 0.0;
																		fVar28 = fVar22;
																		if (fVar22 <= fVar33) {
																			fVar28 = fVar33;
																		}
																		value_02.y = value_01.y;
																		value_02.x = fVar21;
																		value_02.z = fVar28;
																		value_02.w = 0.0;
																		UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1]. offset,value_02);
																		UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
																		fVar33 = (this.exit + -0.12) / 1.05;
																		fVar28 = 0.0;
																		if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																			fVar28 = fVar33;
																		}
																		if (this.block != null) {
																			fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																			fStack_128 = 1.0 / fStack_128;
																			fVar28 = fVar21 * fVar31 * 42.0;
																			value_03.z = fVar33 + (1.0 - fVar33) * 0.0;
																			value_03.y = value_01.y;
																			value_03.x = fVar21;
																			value_03.w = 0.0;
																			UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1]. offset,value_03);
																			goto code_r0x029cff4c;
																		}
																	}
																}
																goto LAB_029d0080;
															case 0xe:
																fVar18 = (value_01.y * 0.14 + 1.0) * fVar18;
																fVar29 = fVar27 * 9.0;
																fVar28 = fVar21 * 113.0;
															}
															if (pUVar6 == null) goto LAB_029d0080;
															UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
		code_r0x029cff4c:
															value = false;
															if ((0.0 <= fVar26) && (0.01 < fVar18)) {
																value = this.exit < 1.17;
															}
															pMVar7 = 0x0;
															UnityEngine_Renderer.set_enabled(pUVar6,value);
															pUVar4 = UnityEngine_Component.get_transform(pUVar6);
															aUStack_b0[0].z = fVar29 * 0.017453292;
															aUStack_b0[0].x = fVar20 * 0.017453292;
															aUStack_b0[0].y = fVar28 * 0.017453292;
															UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
															if (pUVar4 == null) goto LAB_029d0080;
															UVar37.y = fVar32;
															UVar37.x = fVar30;
															UVar37.z = fVar34;
															UnityEngine_Transform.SetLocalPositionAndRotation(pUVar4,UVar37,UVar39);
															fVar26 = 0.001;
															if (0.001 <= fVar18) {
																fVar26 = fVar18;
															}
															value_00.x = fVar26 * fVar35;
															value_00.y = fVar26 * fStack_128;
															value_00.z = fVar36 * fVar26;
															UnityEngine_Transform.set_localScale(pUVar4,value_00);
															method_00 = extraout_x0_00;
		LAB_029d002c:
															uVar10 = (uint)pCVar15.Length;
															uVar11 = (ulong)uVar10;
															uVar9 = uVar9 + 1;
															puVar17 = puVar17 + 10;
														} while ((long)uVar9 < (long)(int)uVar10);
													}
													return;
												}
											}
										}
		LAB_029d0080:
										ThrowNullReferenceException();
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029cf1ac:
		ThrowNullReferenceException();
	}

	public void PlayEditorPreview()
	{
		undefined4 uVar1;
		int iVar2;
		undefined1 auVar3 [12];
		bool value;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		UnityEngine_Renderer_o *pUVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		ulong uVar9;
		uint uVar10;
		ulong uVar11;
		float *pfVar12;
		UnityEngine_MaterialPropertyBlock_o **ppUVar13;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_ParticleSystem_array *pUVar14;
		Courtwork_FX_StreetFX_Part_array *pCVar15;
		uint uVar16;
		undefined4 *puVar17;
		float extraout_s0;
		float fVar18;
		float fVar19;
		float extraout_s0_00;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Quaternion_o UVar39;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o aUStack_b0 [3];
		undefined4 uStack_88;
		float fStack_84;

		ppUVar13 = &this.block;
		this.exit = -1.0;
		this.preview = true;
		this._Age_k__BackingField = 0.0;
		this._IsFinished_k__BackingField = false;
		this.playing = true;
		if (*ppUVar13 == null) {
			__this_00 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			*ppUVar13 = __this_00;
			func_0x02614f88(ppUVar13,__this_00);
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			UVar37 = UnityEngine_Transform.get_lossyScale(pUVar4);
			fVar27 = UVar37.y;
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar38 = UnityEngine_Transform.get_position(pUVar4);
				fVar23 = fVar27 * 0.6;
				_uStack_88 = CONCAT44(UVar38.z,uStack_88);
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar25 = (float)pIVar8[1].offset;
				fVar24 = *(float *)&pIVar8[1].field_0xc;
				fVar21 = *(float *)&pIVar8[2].interfaceType;
				UVar37 = *((long)&pIVar8[2].interfaceType + 4);
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar26 = 1.3;
				origin.y = UVar38.y - fVar23 * fVar24;
				origin.x = UVar38.x - fVar23 * fVar25;
				origin.z = UVar38.z - fVar23 * fVar21;
				pUVar5 = UnityEngine_Physics.RaycastAll(origin,UVar37,fVar27 * 3.1 + 1.3,-1,1);
				if (pUVar5 != null) {
					uVar10 = (uint)pUVar5.Length;
					fVar23 = UVar38.y + fVar27 * -3.05;
					fVar21 = fVar23;
					if (0 < (int)uVar10) {
						uVar9 = (ulong)(uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU));
						uVar11 = pUVar5.Length & 0xffffffff;
						do {
							pfVar12 = &pUVar5[0].m_Normal.y;
							if (uVar11 == 0) goto LAB_029cf1b0;
							fVar24 = pUVar5[0].m_Point.y;
							uVar9 = uVar9 - 1;
							uVar11 = uVar11 - 1;
							fVar25 = ABS(fVar24 - fVar23);
							if (*pfVar12 <= 0.85 || fVar26 <= fVar25) {
								fVar24 = fVar21;
								fVar25 = fVar26;
							}
							fVar26 = fVar25;
							fVar21 = fVar24;
							pUVar5 = pfVar12;
						} while (uVar9 != 0);
					}
					if (this.ground != null) {
						UVar38.y = fVar27 * 0.022 + fVar21;
						UVar38.z = fStack_84;
						UnityEngine_Transform.set_position(this.ground,UVar38);
						Courtwork_FX_StreetFX.ReleaseGravity(this,method_02);
						this.collected = false;
						Courtwork_FX_StreetFX.FitEncore(this,method_03);
						if (this.block != null) {
							UnityEngine_MaterialPropertyBlock.Clear(this.block);
							pUVar14 = this.emitters;
							if (pUVar14 != null) {
								uVar10 = (uint)pUVar14.Length;
								if (0 < (int)uVar10) {
									uVar16 = 0;
									do {
										if (uVar10 <= uVar16) {
		LAB_029cf1b0:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pUVar14[(int)uVar16];
										if ((__this_01 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(__this_01,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar6 == null)) goto LAB_029cf1ac;
										UnityEngine_Renderer.SetPropertyBlock(pUVar6,null);
										UnityEngine_ParticleSystem.Simulate(__this_01,0.0,true,true,false);
										uVar10 = (uint)pUVar14.Length;
										uVar16 = uVar16 + 1;
									} while ((int)uVar16 < (int)uVar10);
								}
								fVar21 = this._Age_k__BackingField;
								fVar27 = this.exit;
								if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar27 = fVar27 / 1.12;
								fVar23 = 0.0;
								if ((0.0 <= fVar27) && (fVar23 = 1.0, fVar27 <= 1.0)) {
									fVar23 = fVar27;
								}
								fVar24 = fVar21 + 0.075;
								fVar24 = fVar24 + (float)(int)(fVar24 + fVar24) * -0.5;
								fVar27 = 0.0;
								if ((0.0 <= fVar24) && (fVar27 = fVar24, 0.5 < fVar24)) {
									fVar27 = 0.5;
								}
								fVar25 = fVar27 / 0.075;
								fVar24 = 0.0;
								if ((0.0 <= fVar25) && (fVar24 = 1.0, fVar25 <= 1.0)) {
									fVar24 = fVar25;
								}
								fVar25 = (fVar27 + -0.075) / 0.29500002;
								fVar27 = 0.0;
								if ((0.0 <= fVar25) && (fVar27 = 1.0, fVar25 <= 1.0)) {
									fVar27 = fVar25;
								}
								if (this.block != null) {
									UnityEngine_MaterialPropertyBlock.Clear(this.block);
									fVar26 = (this.exit + -0.12) / 1.05;
									fVar25 = 0.0;
									if ((0.0 <= fVar26) && (fVar25 = 1.0, fVar26 <= 1.0)) {
										fVar25 = fVar26;
									}
									if (this.block != null) {
										pMVar7 = 0x0;
										fVar26 = fVar27 * fVar27 * 3.0 - fVar27 * fVar27 * (fVar27 + fVar27);
										fVar22 = fVar23 * fVar23 * 3.0 - fVar23 * fVar23 * (fVar23 + fVar23);
										fVar23 = fVar24 * fVar24 * 3.0 - fVar24 * fVar24 * (fVar24 + fVar24);
										fVar27 = fVar25 * fVar25 * 3.0 - fVar25 * fVar25 * (fVar25 + fVar25);
										fVar22 = fVar22 + (1.0 - fVar22) * 0.0;
										fVar24 = 1.0 - fVar22;
										value_01.y = fVar24 * (fVar23 + (1.0 - fVar23) * 0.0) * (1.0 - (fVar26 + (1.0 - fVar26) * 0.0));
										value_01.z = fVar27 + (1.0 - fVar27) * 0.0;
										value_01.x = fVar21;
										value_01.w = 0.0;
										UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
										pCVar15 = this.parts;
										if (pCVar15 != null) {
											fVar27 = (float)func_0x05c33a30();
											fVar23 = (float)func_0x05c33a30(fVar21 + fVar21);
											func_0x05c33a10(fVar21 * 4.0,&fStack_dc,&fStack_e0);
											method_00 = func_0x05c33a30(fVar21 * 1.6);
											if (0 < (int)pCVar15.Length) {
												fVar25 = fVar27 * 0.13;
												uVar9 = 0;
												uVar11 = pCVar15.Length & 0xffffffff;
												puVar17 = (undefined4 *)&pCVar15[0].field_0x24;
												do {
													fVar34 = (float)puVar17[-4];
													fVar28 = (float)puVar17[-3];
													pUVar6 = *(UnityEngine_Renderer_o **)(puVar17 + -9);
													fVar30 = (float)puVar17[-6];
													fVar32 = (float)puVar17[-5];
													iVar2 = puVar17[-7];
													uVar1 = *puVar17;
													fVar31 = (float)puVar17[-2];
													fVar33 = (float)puVar17[-1];
													fVar26 = fVar21 - fVar28;
													fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 + fVar26,method_00);
													if (0xe < iVar2) {
														CStack_d8.mesh = pUVar6;
														CStack_d8.motion = iVar2;
														CStack_d8.anchor.x = fVar30;
														CStack_d8.anchor.y = fVar32;
														CStack_d8.anchor.z = fVar34;
														CStack_d8.delay = fVar28;
														CStack_d8.side = fVar31;
														CStack_d8.index = fVar33;
														CStack_d8._36_4_ = uVar1;
														Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,fVar21,fVar22,pMVar7);
														method_00 = extraout_x0;
														goto LAB_029d002c;
													}
													pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
													fVar20 = *(float *)&pIVar8.interfaceType;
													fVar28 = *(float *)((long)&pIVar8.interfaceType + 4);
													fVar29 = (float)pIVar8.offset;
													fVar35 = *(float *)&pIVar8.field_0xc;
													fStack_128 = *(float *)&pIVar8[1].interfaceType;
													fVar36 = *(float *)((long)&pIVar8[1].interfaceType + 4);
													switch(iVar2) {
													case 0:
														fVar29 = fVar27 + fVar27 + (1.0 - fVar18) * 18.0 + -7.0;
														fStack_128 = value_01.y * 0.08 + fStack_128;
														fVar31 = fVar27 * 0.07 + fVar22 * -0.35;
														goto code_r0x029cfa34;
													case 1:
														fVar31 = fVar26 / 0.38;
														fVar18 = 0.0;
														if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
															fVar18 = fVar31;
														}
														fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
														pMVar7 =  func_0x05c33a30((fVar18 + (1.0 - fVar18) * 0.0) * 3.1415927);
														fVar31 = (fVar26 + -0.35) / 1.55;
														fVar18 = 0.0;
														if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
															fVar18 = fVar31;
														}
														fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
														fVar32 = fVar32 + (fVar18 + (1.0 - fVar18) * 0.0) * -0.19;
														fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
														fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.32,pMVar7);
														fVar29 = extraout_s0 * 9.0 + -10.0;
														fVar35 = fVar35 + extraout_s0_00 * 0.18;
														break;
													case 2:
													case 3:
														fVar30 = fVar30 * fVar24 * fVar18;
														fVar29 = (value_01.y * 4.0 + 12.0) * fVar31;
														fVar28 = fVar31 * -17.0;
														if (iVar2 == 3) {
															aUStack_b0[0].z = fVar29 * 0.017453292;
															aUStack_b0[0].x = fVar20 * 0.017453292;
															aUStack_b0[0].y = fVar28 * 0.017453292;
															UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
															auVar3._4_4_ = value_01.y * 0.09 + 0.29;
															auVar3._0_4_ = 0xbe6b851f;
															auVar3._8_4_ = 0;
															UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,(UnityEngine_Vector3_o)(auVar3 << 0x20));
															fVar30 = fVar30 + fVar18 * UVar37.x;
															fVar32 = fVar32 + fVar18 * UVar37.y;
															fVar34 = fVar34 + fVar18 * UVar37.z;
															fVar18 = (value_01.y * 0.085 + 1.0) * fVar18;
														}
														break;
													case 4:
														fVar31 = fVar26 / 0.9;
														fVar28 = 0.0;
														if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
															fVar28 = fVar31;
														}
														fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
														fVar18 = (value_01.y * 0.07 + 1.0) * fVar18;
														fVar29 = fVar26 * -190.0 + (fVar28 + (1.0 - fVar28) * 0.0) * -70.0;
														fVar28 = fVar23 * 16.0;
														break;
													case 5:
														fStack_128 = fVar24 * fVar18;
														goto code_r0x029cff1c;
													case 6:
														fVar33 = 0.0;
														if (0.0 <= fVar26) {
															fVar33 = fVar26;
														}
														fVar33 = (float)func_0x05c33a20(fVar33 * -2.6);
														fVar29 = (float)func_0x05c33a30(fVar26 * 10.0);
														fVar32 = fVar32 - fVar22 * 1.6;
														fVar30 = fVar30 + fVar22 * fVar31 * 2.8;
														fVar29 = fVar31 * (fVar22 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar18) * 60.0 + fVar29 * fVar33 * 14.0);
														break;
													case 7:
														fVar31 = fVar26 / 0.95;
														fVar28 = 0.0;
														if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
															fVar28 = fVar31;
														}
														fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
														fVar32 = (fStack_e0 * 0.1 - (fVar22 + fVar22)) + fVar32;
														fVar29 = fStack_dc * 10.0;
														fVar28 = fVar27 * 24.0 + (1.0 - (fVar28 + (1.0 - fVar28) * 0.0)) * 360.0;
														break;
													case 8:
														fStack_128 = fVar22 * -0.95 + 1.0;
		code_r0x029cff1c:
														fVar18 = 1.0;
														break;
													case 9:
														fVar31 = fVar26 / 1.1;
														fVar18 = 0.0;
														if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
															fVar18 = fVar31;
														}
														fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
														fVar18 = fVar18 + (1.0 - fVar18) * 0.0;
														fVar32 = fVar32 - (fVar22 * 1.6 + (1.0 - fVar18) * 1.3);
														break;
													case 10:
														fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.85,method_01);
														fVar28 = (float)func_0x05c33a30(fVar26 + fVar26);
														fVar32 = (fVar25 + fVar32 * fVar18) - fVar22 * 0.7;
														fVar29 = fVar28 * 18.0 + -24.0;
														fVar28 = fVar26 * -220.0;
														break;
													case 0xb:
														fVar29 = fVar23 * 6.0 + -12.0;
														fVar31 = fVar22 + fVar25 + (1.0 - fVar18) * 2.1;
														fVar28 = fVar21 * 26.0;
		code_r0x029cfa34:
														fVar32 = fVar32 + fVar31;
														break;
													case 0xc:
														fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.68,method_01);
														fVar28 = (float)func_0x05c33a30(fVar21 * 3.0 + fVar33 * -0.32);
														fVar19 = (float)func_0x05c33a30(fVar21 + fVar21 + fVar33 * -0.25);
														fVar32 = fVar25 + fVar32;
														fVar29 = fVar31 * ((fVar28 * 7.0 + (1.0 - fVar18) * -57.0 + 26.0 + fVar33 * -12.0) - fVar22 * 53.0);
														fVar35 = fVar22 * -0.72 + 1.0;
														fVar28 = fVar31 * (fVar19 * 8.0 + 9.0);
														break;
													case 0xd:
														fVar18 = 0.0;
														fVar28 = 0.0;
														if (0.0 <= fVar26) {
															fVar28 = fVar26;
														}
														fVar28 = fVar28 - (float)(int)(fVar28 / 1.5) * 1.5;
														fVar19 = 0.0;
														if ((0.0 <= fVar28) && (fVar19 = fVar28, 1.5 < fVar28)) {
															fVar19 = 1.5;
														}
														if (0.0 <= fVar26) {
															fVar18 = (float)func_0x05c33a90(1.0 - fVar19 / 1.5,0x40400000);
															fVar18 = fVar33 * (1.0 - fVar18);
														}
														fStack_128 = 0.01;
														if (0.01 <= fVar18) {
															fStack_128 = fVar18;
														}
														if (pUVar6 != null) {
															UnityEngine_Renderer.set_enabled(pUVar6,0.01 < fVar18);
															fVar33 = (fVar19 / 1.5 + -0.48) / 0.52;
															fVar28 = 0.0;
															if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																fVar28 = fVar33;
															}
															if (this.block != null) {
																fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																fVar33 = fVar33 + (1.0 - fVar33) * 0.0;
																fVar28 = fVar22;
																if (fVar22 <= fVar33) {
																	fVar28 = fVar33;
																}
																value_02.y = value_01.y;
																value_02.x = fVar21;
																value_02.z = fVar28;
																value_02.w = 0.0;
																UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset, value_02);
																UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
																fVar33 = (this.exit + -0.12) / 1.05;
																fVar28 = 0.0;
																if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																	fVar28 = fVar33;
																}
																if (this.block != null) {
																	fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																	fStack_128 = 1.0 / fStack_128;
																	fVar28 = fVar21 * fVar31 * 42.0;
																	value_03.z = fVar33 + (1.0 - fVar33) * 0.0;
																	value_03.y = value_01.y;
																	value_03.x = fVar21;
																	value_03.w = 0.0;
																	UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1]. offset,value_03);
																	goto code_r0x029cff4c;
																}
															}
														}
														goto LAB_029d0080;
													case 0xe:
														fVar18 = (value_01.y * 0.14 + 1.0) * fVar18;
														fVar29 = fVar27 * 9.0;
														fVar28 = fVar21 * 113.0;
													}
													if (pUVar6 == null) goto LAB_029d0080;
													UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
		code_r0x029cff4c:
													value = false;
													if ((0.0 <= fVar26) && (0.01 < fVar18)) {
														value = this.exit < 1.17;
													}
													pMVar7 = 0x0;
													UnityEngine_Renderer.set_enabled(pUVar6,value);
													pUVar4 = UnityEngine_Component.get_transform(pUVar6);
													aUStack_b0[0].z = fVar29 * 0.017453292;
													aUStack_b0[0].x = fVar20 * 0.017453292;
													aUStack_b0[0].y = fVar28 * 0.017453292;
													UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
													if (pUVar4 == null) goto LAB_029d0080;
													UVar37.y = fVar32;
													UVar37.x = fVar30;
													UVar37.z = fVar34;
													UnityEngine_Transform.SetLocalPositionAndRotation(pUVar4,UVar37,UVar39);
													fVar26 = 0.001;
													if (0.001 <= fVar18) {
														fVar26 = fVar18;
													}
													value_00.x = fVar26 * fVar35;
													value_00.y = fVar26 * fStack_128;
													value_00.z = fVar36 * fVar26;
													UnityEngine_Transform.set_localScale(pUVar4,value_00);
													method_00 = extraout_x0_00;
		LAB_029d002c:
													uVar10 = (uint)pCVar15.Length;
													uVar11 = (ulong)uVar10;
													uVar9 = uVar9 + 1;
													puVar17 = puVar17 + 10;
												} while ((long)uVar9 < (long)(int)uVar10);
											}
											return;
										}
									}
								}
		LAB_029d0080:
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		LAB_029cf1ac:
		ThrowNullReferenceException();
	}

	private void StartShow(bool manual)
	{
		undefined4 uVar1;
		int iVar2;
		undefined1 auVar3 [12];
		bool value;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		UnityEngine_Renderer_o *pUVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		ulong uVar9;
		uint uVar10;
		ulong uVar11;
		float *pfVar12;
		UnityEngine_MaterialPropertyBlock_o **ppUVar13;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_ParticleSystem_array *pUVar14;
		Courtwork_FX_StreetFX_Part_array *pCVar15;
		uint uVar16;
		undefined4 *puVar17;
		float extraout_s0;
		float fVar18;
		float fVar19;
		float extraout_s0_00;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Quaternion_o UVar39;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o aUStack_b0 [3];
		undefined4 uStack_88;
		float fStack_84;

		ppUVar13 = &this.block;
		this.exit = -1.0;
		this.preview = manual;
		this._Age_k__BackingField = 0.0;
		this._IsFinished_k__BackingField = false;
		this.playing = true;
		if (*ppUVar13 == null) {
			__this_00 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			*ppUVar13 = __this_00;
			func_0x02614f88(ppUVar13,__this_00);
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			UVar37 = UnityEngine_Transform.get_lossyScale(pUVar4);
			fVar27 = UVar37.y;
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar38 = UnityEngine_Transform.get_position(pUVar4);
				fVar23 = fVar27 * 0.6;
				_uStack_88 = CONCAT44(UVar38.z,uStack_88);
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar25 = (float)pIVar8[1].offset;
				fVar24 = *(float *)&pIVar8[1].field_0xc;
				fVar21 = *(float *)&pIVar8[2].interfaceType;
				UVar37 = *((long)&pIVar8[2].interfaceType + 4);
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar26 = 1.3;
				origin.y = UVar38.y - fVar23 * fVar24;
				origin.x = UVar38.x - fVar23 * fVar25;
				origin.z = UVar38.z - fVar23 * fVar21;
				pUVar5 = UnityEngine_Physics.RaycastAll(origin,UVar37,fVar27 * 3.1 + 1.3,-1,1);
				if (pUVar5 != null) {
					uVar10 = (uint)pUVar5.Length;
					fVar23 = UVar38.y + fVar27 * -3.05;
					fVar21 = fVar23;
					if (0 < (int)uVar10) {
						uVar9 = (ulong)(uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU));
						uVar11 = pUVar5.Length & 0xffffffff;
						do {
							pfVar12 = &pUVar5[0].m_Normal.y;
							if (uVar11 == 0) goto LAB_029cf1b0;
							fVar24 = pUVar5[0].m_Point.y;
							uVar9 = uVar9 - 1;
							uVar11 = uVar11 - 1;
							fVar25 = ABS(fVar24 - fVar23);
							if (*pfVar12 <= 0.85 || fVar26 <= fVar25) {
								fVar24 = fVar21;
								fVar25 = fVar26;
							}
							fVar26 = fVar25;
							fVar21 = fVar24;
							pUVar5 = pfVar12;
						} while (uVar9 != 0);
					}
					if (this.ground != null) {
						UVar38.y = fVar27 * 0.022 + fVar21;
						UVar38.z = fStack_84;
						UnityEngine_Transform.set_position(this.ground,UVar38);
						Courtwork_FX_StreetFX.ReleaseGravity(this,method_02);
						this.collected = false;
						Courtwork_FX_StreetFX.FitEncore(this,method_03);
						if (this.block != null) {
							UnityEngine_MaterialPropertyBlock.Clear(this.block);
							pUVar14 = this.emitters;
							if (pUVar14 != null) {
								uVar10 = (uint)pUVar14.Length;
								if (0 < (int)uVar10) {
									uVar16 = 0;
									do {
										if (uVar10 <= uVar16) {
		LAB_029cf1b0:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pUVar14[(int)uVar16];
										if ((__this_01 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(__this_01,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar6 == null)) goto LAB_029cf1ac;
										UnityEngine_Renderer.SetPropertyBlock(pUVar6,null);
										if (manual) {
											UnityEngine_ParticleSystem.Simulate(__this_01,0.0,true,true,false);
										}
										else {
											UnityEngine_ParticleSystem.Stop(__this_01,true,0);
											UnityEngine_ParticleSystem.Play(__this_01,true);
										}
										uVar10 = (uint)pUVar14.Length;
										uVar16 = uVar16 + 1;
									} while ((int)uVar16 < (int)uVar10);
								}
								if (manual) {
		LAB_029cf180:
									fVar21 = this._Age_k__BackingField;
									fVar27 = this.exit;
									if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									fVar27 = fVar27 / 1.12;
									fVar23 = 0.0;
									if ((0.0 <= fVar27) && (fVar23 = 1.0, fVar27 <= 1.0)) {
										fVar23 = fVar27;
									}
									fVar24 = fVar21 + 0.075;
									fVar24 = fVar24 + (float)(int)(fVar24 + fVar24) * -0.5;
									fVar27 = 0.0;
									if ((0.0 <= fVar24) && (fVar27 = fVar24, 0.5 < fVar24)) {
										fVar27 = 0.5;
									}
									fVar25 = fVar27 / 0.075;
									fVar24 = 0.0;
									if ((0.0 <= fVar25) && (fVar24 = 1.0, fVar25 <= 1.0)) {
										fVar24 = fVar25;
									}
									fVar25 = (fVar27 + -0.075) / 0.29500002;
									fVar27 = 0.0;
									if ((0.0 <= fVar25) && (fVar27 = 1.0, fVar25 <= 1.0)) {
										fVar27 = fVar25;
									}
									if (this.block != null) {
										UnityEngine_MaterialPropertyBlock.Clear(this.block);
										fVar26 = (this.exit + -0.12) / 1.05;
										fVar25 = 0.0;
										if ((0.0 <= fVar26) && (fVar25 = 1.0, fVar26 <= 1.0)) {
											fVar25 = fVar26;
										}
										if (this.block != null) {
											pMVar7 = 0x0;
											fVar26 = fVar27 * fVar27 * 3.0 - fVar27 * fVar27 * (fVar27 + fVar27);
											fVar22 = fVar23 * fVar23 * 3.0 - fVar23 * fVar23 * (fVar23 + fVar23);
											fVar23 = fVar24 * fVar24 * 3.0 - fVar24 * fVar24 * (fVar24 + fVar24);
											fVar27 = fVar25 * fVar25 * 3.0 - fVar25 * fVar25 * (fVar25 + fVar25);
											fVar22 = fVar22 + (1.0 - fVar22) * 0.0;
											fVar24 = 1.0 - fVar22;
											value_01.y = fVar24 * (fVar23 + (1.0 - fVar23) * 0.0) * (1.0 - (fVar26 + (1.0 - fVar26) * 0.0));
											value_01.z = fVar27 + (1.0 - fVar27) * 0.0;
											value_01.x = fVar21;
											value_01.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
											pCVar15 = this.parts;
											if (pCVar15 != null) {
												fVar27 = (float)func_0x05c33a30();
												fVar23 = (float)func_0x05c33a30(fVar21 + fVar21);
												func_0x05c33a10(fVar21 * 4.0,&fStack_dc,&fStack_e0);
												method_00 = func_0x05c33a30(fVar21 * 1.6);
												if (0 < (int)pCVar15.Length) {
													fVar25 = fVar27 * 0.13;
													uVar9 = 0;
													uVar11 = pCVar15.Length & 0xffffffff;
													puVar17 = (undefined4 *)&pCVar15[0].field_0x24;
													do {
														fVar34 = (float)puVar17[-4];
														fVar28 = (float)puVar17[-3];
														pUVar6 = *(UnityEngine_Renderer_o **)(puVar17 + -9);
														fVar30 = (float)puVar17[-6];
														fVar32 = (float)puVar17[-5];
														iVar2 = puVar17[-7];
														uVar1 = *puVar17;
														fVar31 = (float)puVar17[-2];
														fVar33 = (float)puVar17[-1];
														fVar26 = fVar21 - fVar28;
														fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 + fVar26,method_00);
														if (0xe < iVar2) {
															CStack_d8.mesh = pUVar6;
															CStack_d8.motion = iVar2;
															CStack_d8.anchor.x = fVar30;
															CStack_d8.anchor.y = fVar32;
															CStack_d8.anchor.z = fVar34;
															CStack_d8.delay = fVar28;
															CStack_d8.side = fVar31;
															CStack_d8.index = fVar33;
															CStack_d8._36_4_ = uVar1;
															Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,fVar21,fVar22,pMVar7);
															method_00 = extraout_x0;
															goto LAB_029d002c;
														}
														pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
														fVar20 = *(float *)&pIVar8.interfaceType;
														fVar28 = *(float *)((long)&pIVar8.interfaceType + 4);
														fVar29 = (float)pIVar8.offset;
														fVar35 = *(float *)&pIVar8.field_0xc;
														fStack_128 = *(float *)&pIVar8[1].interfaceType;
														fVar36 = *(float *)((long)&pIVar8[1].interfaceType + 4);
														switch(iVar2) {
														case 0:
															fVar29 = fVar27 + fVar27 + (1.0 - fVar18) * 18.0 + -7.0;
															fStack_128 = value_01.y * 0.08 + fStack_128;
															fVar31 = fVar27 * 0.07 + fVar22 * -0.35;
															goto code_r0x029cfa34;
														case 1:
															fVar31 = fVar26 / 0.38;
															fVar18 = 0.0;
															if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																fVar18 = fVar31;
															}
															fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
															pMVar7 =  func_0x05c33a30((fVar18 + (1.0 - fVar18) * 0.0) * 3.1415927);
															fVar31 = (fVar26 + -0.35) / 1.55;
															fVar18 = 0.0;
															if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																fVar18 = fVar31;
															}
															fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
															fVar32 = fVar32 + (fVar18 + (1.0 - fVar18) * 0.0) * -0.19;
															fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
															fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.32,pMVar7);
															fVar29 = extraout_s0 * 9.0 + -10.0;
															fVar35 = fVar35 + extraout_s0_00 * 0.18;
															break;
														case 2:
														case 3:
															fVar30 = fVar30 * fVar24 * fVar18;
															fVar29 = (value_01.y * 4.0 + 12.0) * fVar31;
															fVar28 = fVar31 * -17.0;
															if (iVar2 == 3) {
																aUStack_b0[0].z = fVar29 * 0.017453292;
																aUStack_b0[0].x = fVar20 * 0.017453292;
																aUStack_b0[0].y = fVar28 * 0.017453292;
																UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
																auVar3._4_4_ = value_01.y * 0.09 + 0.29;
																auVar3._0_4_ = 0xbe6b851f;
																auVar3._8_4_ = 0;
																UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,(UnityEngine_Vector3_o)(auVar3 << 0x20));
																fVar30 = fVar30 + fVar18 * UVar37.x;
																fVar32 = fVar32 + fVar18 * UVar37.y;
																fVar34 = fVar34 + fVar18 * UVar37.z;
																fVar18 = (value_01.y * 0.085 + 1.0) * fVar18;
															}
															break;
														case 4:
															fVar31 = fVar26 / 0.9;
															fVar28 = 0.0;
															if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
																fVar28 = fVar31;
															}
															fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
															fVar18 = (value_01.y * 0.07 + 1.0) * fVar18;
															fVar29 = fVar26 * -190.0 + (fVar28 + (1.0 - fVar28) * 0.0) * -70.0;
															fVar28 = fVar23 * 16.0;
															break;
														case 5:
															fStack_128 = fVar24 * fVar18;
															goto code_r0x029cff1c;
														case 6:
															fVar33 = 0.0;
															if (0.0 <= fVar26) {
																fVar33 = fVar26;
															}
															fVar33 = (float)func_0x05c33a20(fVar33 * -2.6);
															fVar29 = (float)func_0x05c33a30(fVar26 * 10.0);
															fVar32 = fVar32 - fVar22 * 1.6;
															fVar30 = fVar30 + fVar22 * fVar31 * 2.8;
															fVar29 = fVar31 * (fVar22 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar18) * 60.0 + fVar29 * fVar33 * 14.0);
															break;
														case 7:
															fVar31 = fVar26 / 0.95;
															fVar28 = 0.0;
															if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
																fVar28 = fVar31;
															}
															fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
															fVar32 = (fStack_e0 * 0.1 - (fVar22 + fVar22)) + fVar32;
															fVar29 = fStack_dc * 10.0;
															fVar28 = fVar27 * 24.0 + (1.0 - (fVar28 + (1.0 - fVar28) * 0.0)) * 360.0;
															break;
														case 8:
															fStack_128 = fVar22 * -0.95 + 1.0;
		code_r0x029cff1c:
															fVar18 = 1.0;
															break;
														case 9:
															fVar31 = fVar26 / 1.1;
															fVar18 = 0.0;
															if ((0.0 <= fVar31) && (fVar18 = 1.0, fVar31 <= 1.0)) {
																fVar18 = fVar31;
															}
															fVar18 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
															fVar18 = fVar18 + (1.0 - fVar18) * 0.0;
															fVar32 = fVar32 - (fVar22 * 1.6 + (1.0 - fVar18) * 1.3);
															break;
														case 10:
															fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.85,method_01);
															fVar28 = (float)func_0x05c33a30(fVar26 + fVar26);
															fVar32 = (fVar25 + fVar32 * fVar18) - fVar22 * 0.7;
															fVar29 = fVar28 * 18.0 + -24.0;
															fVar28 = fVar26 * -220.0;
															break;
														case 0xb:
															fVar29 = fVar23 * 6.0 + -12.0;
															fVar31 = fVar22 + fVar25 + (1.0 - fVar18) * 2.1;
															fVar28 = fVar21 * 26.0;
		code_r0x029cfa34:
															fVar32 = fVar32 + fVar31;
															break;
														case 0xc:
															fVar18 = Courtwork_FX_StreetFX.Pop(fVar26 / 0.68,method_01);
															fVar28 = (float)func_0x05c33a30(fVar21 * 3.0 + fVar33 * -0.32);
															fVar19 = (float)func_0x05c33a30(fVar21 + fVar21 + fVar33 * -0.25);
															fVar32 = fVar25 + fVar32;
															fVar29 = fVar31 * ((fVar28 * 7.0 + (1.0 - fVar18) * -57.0 + 26.0 + fVar33 * -12.0) - fVar22 * 53.0);
															fVar35 = fVar22 * -0.72 + 1.0;
															fVar28 = fVar31 * (fVar19 * 8.0 + 9.0);
															break;
														case 0xd:
															fVar18 = 0.0;
															fVar28 = 0.0;
															if (0.0 <= fVar26) {
																fVar28 = fVar26;
															}
															fVar28 = fVar28 - (float)(int)(fVar28 / 1.5) * 1.5;
															fVar19 = 0.0;
															if ((0.0 <= fVar28) && (fVar19 = fVar28, 1.5 < fVar28)) {
																fVar19 = 1.5;
															}
															if (0.0 <= fVar26) {
																fVar18 = (float)func_0x05c33a90(1.0 - fVar19 / 1.5,0x40400000);
																fVar18 = fVar33 * (1.0 - fVar18);
															}
															fStack_128 = 0.01;
															if (0.01 <= fVar18) {
																fStack_128 = fVar18;
															}
															if (pUVar6 != null) {
																UnityEngine_Renderer.set_enabled(pUVar6,0.01 < fVar18);
																fVar33 = (fVar19 / 1.5 + -0.48) / 0.52;
																fVar28 = 0.0;
																if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																	fVar28 = fVar33;
																}
																if (this.block != null) {
																	fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																	fVar33 = fVar33 + (1.0 - fVar33) * 0.0;
																	fVar28 = fVar22;
																	if (fVar22 <= fVar33) {
																		fVar28 = fVar33;
																	}
																	value_02.y = value_01.y;
																	value_02.x = fVar21;
																	value_02.z = fVar28;
																	value_02.w = 0.0;
																	UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1]. offset,value_02);
																	UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
																	fVar33 = (this.exit + -0.12) / 1.05;
																	fVar28 = 0.0;
																	if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
																		fVar28 = fVar33;
																	}
																	if (this.block != null) {
																		fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
																		fStack_128 = 1.0 / fStack_128;
																		fVar28 = fVar21 * fVar31 * 42.0;
																		value_03.z = fVar33 + (1.0 - fVar33) * 0.0;
																		value_03.y = value_01.y;
																		value_03.x = fVar21;
																		value_03.w = 0.0;
																		UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1]. offset,value_03);
																		goto code_r0x029cff4c;
																	}
																}
															}
															goto LAB_029d0080;
														case 0xe:
															fVar18 = (value_01.y * 0.14 + 1.0) * fVar18;
															fVar29 = fVar27 * 9.0;
															fVar28 = fVar21 * 113.0;
														}
														if (pUVar6 == null) goto LAB_029d0080;
														UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
		code_r0x029cff4c:
														value = false;
														if ((0.0 <= fVar26) && (0.01 < fVar18)) {
															value = this.exit < 1.17;
														}
														pMVar7 = 0x0;
														UnityEngine_Renderer.set_enabled(pUVar6,value);
														pUVar4 = UnityEngine_Component.get_transform(pUVar6);
														aUStack_b0[0].z = fVar29 * 0.017453292;
														aUStack_b0[0].x = fVar20 * 0.017453292;
														aUStack_b0[0].y = fVar28 * 0.017453292;
														UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_b0);
														if (pUVar4 == null) goto LAB_029d0080;
														UVar37.y = fVar32;
														UVar37.x = fVar30;
														UVar37.z = fVar34;
														UnityEngine_Transform.SetLocalPositionAndRotation(pUVar4,UVar37,UVar39);
														fVar26 = 0.001;
														if (0.001 <= fVar18) {
															fVar26 = fVar18;
														}
														value_00.x = fVar26 * fVar35;
														value_00.y = fVar26 * fStack_128;
														value_00.z = fVar36 * fVar26;
														UnityEngine_Transform.set_localScale(pUVar4,value_00);
														method_00 = extraout_x0_00;
		LAB_029d002c:
														uVar10 = (uint)pCVar15.Length;
														uVar11 = (ulong)uVar10;
														uVar9 = uVar9 + 1;
														puVar17 = puVar17 + 10;
													} while ((long)uVar9 < (long)(int)uVar10);
												}
												return;
											}
										}
									}
		LAB_029d0080:
									ThrowNullReferenceException();
								}
								if (this.sound != null) {
									UnityEngine_AudioSource.set_volume(this.sound,0.53);
									if (this.sound != null) {
										UnityEngine_AudioSource.Play(this.sound);
										goto LAB_029cf180;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029cf1ac:
		ThrowNullReferenceException();
	}

	public void Collapse()
	{
		uint uVar1;
		UnityEngine_ParticleSystem_array *pUVar2;
		long lVar3;

		if ((this.playing != false) && (this.exit < 0.0)) {
			this.exit = 0.0;
			Courtwork_FX_StreetFX.RestoreHoop(this,method);
			pUVar2 = this.emitters;
			if (pUVar2 == null) {
		LAB_029d010c:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pUVar2.Length;
			if (0 < (int)uVar1) {
				lVar3 = 0;
				do {
					if (pUVar2[lVar3] == null) goto LAB_029d010c;
					UnityEngine_ParticleSystem.Stop(pUVar2[lVar3],true,1);
					uVar1 = (uint)pUVar2.Length;
					lVar3 = lVar3 + 1;
				} while ((int)lVar3 < (int)uVar1);
			}
		}
		return;
	}

	private void Update()
	{
		undefined4 uVar1;
		uint uVar2;
		int iVar3;
		undefined1 auVar4 [12];
		Courtwork_FX_StreetFX_c *pCVar5;
		bool value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x0_00;
		UnityEngine_Renderer_o *pUVar6;
		UnityEngine_GameObject_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		undefined8 uVar8;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		MethodInfo *pMVar9;
		ulong uVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		longlong lVar12;
		UnityEngine_ParticleSystem_array *pUVar13;
		long lVar14;
		Courtwork_FX_StreetFX_Part_array *pCVar15;
		ulong uVar16;
		undefined4 *puVar17;
		float fVar18;
		float extraout_s0;
		float fVar19;
		float fVar20;
		float extraout_s0_00;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Quaternion_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o value_03;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o UStack_b0;

		if (this.preview != false) {
			return;
		}
		fVar21 = UnityEngine_Time.get_deltaTime();
		pMVar9 = extraout_x1;
		if (this.playing == false) {
			return;
		}
		fVar22 = this._Age_k__BackingField + fVar21;
		this._Age_k__BackingField = fVar22;
		Courtwork_FX_StreetFX.GravityTick(this,fVar22,fVar21,pMVar9);
		if ((this.hold <= this._Age_k__BackingField) && (this.exit < 0.0)) {
			Courtwork_FX_StreetFX.Collapse(this,method_02);
		}
		if (this.preview != false) {
			pUVar13 = this.emitters;
			if (pUVar13 == null) goto LAB_029d0408;
			uVar2 = (uint)pUVar13.Length;
			if (0 < (int)uVar2) {
				lVar14 = 0;
				do {
					if (uVar2 <= (uint)lVar14) goto LAB_029d040c;
					if (pUVar13[lVar14] == null) goto LAB_029d0408;
					UnityEngine_ParticleSystem.Simulate(pUVar13[lVar14],fVar21,true,false,false);
					uVar2 = (uint)pUVar13.Length;
					lVar14 = lVar14 + 1;
				} while ((int)lVar14 < (int)uVar2);
			}
		}
		pCVar5 = Courtwork_FX_StreetFX_TypeInfo;
		if (this.exit < 0.0) {
		Courtwork_FX_StreetFX__Pose:
			fVar22 = this._Age_k__BackingField;
			fVar21 = this.exit;
			if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar21 = fVar21 / 1.12;
			fVar26 = 0.0;
			if ((0.0 <= fVar21) && (fVar26 = 1.0, fVar21 <= 1.0)) {
				fVar26 = fVar21;
			}
			fVar18 = fVar22 + 0.075;
			fVar18 = fVar18 + (float)(int)(fVar18 + fVar18) * -0.5;
			fVar21 = 0.0;
			if ((0.0 <= fVar18) && (fVar21 = fVar18, 0.5 < fVar18)) {
				fVar21 = 0.5;
			}
			fVar23 = fVar21 / 0.075;
			fVar18 = 0.0;
			if ((0.0 <= fVar23) && (fVar18 = 1.0, fVar23 <= 1.0)) {
				fVar18 = fVar23;
			}
			fVar23 = (fVar21 + -0.075) / 0.29500002;
			fVar21 = 0.0;
			if ((0.0 <= fVar23) && (fVar21 = 1.0, fVar23 <= 1.0)) {
				fVar21 = fVar23;
			}
			if (this.block != null) {
				UnityEngine_MaterialPropertyBlock.Clear(this.block);
				fVar24 = (this.exit + -0.12) / 1.05;
				fVar23 = 0.0;
				if ((0.0 <= fVar24) && (fVar23 = 1.0, fVar24 <= 1.0)) {
					fVar23 = fVar24;
				}
				if (this.block != null) {
					pMVar9 = 0x0;
					fVar24 = fVar21 * fVar21 * 3.0 - fVar21 * fVar21 * (fVar21 + fVar21);
					fVar27 = fVar26 * fVar26 * 3.0 - fVar26 * fVar26 * (fVar26 + fVar26);
					fVar26 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
					fVar21 = fVar23 * fVar23 * 3.0 - fVar23 * fVar23 * (fVar23 + fVar23);
					fVar27 = fVar27 + (1.0 - fVar27) * 0.0;
					fVar18 = 1.0 - fVar27;
					value_00.y = fVar18 * (fVar26 + (1.0 - fVar26) * 0.0) * (1.0 - (fVar24 + (1.0 - fVar24) * 0.0));
					value_00.z = fVar21 + (1.0 - fVar21) * 0.0;
					value_00.x = fVar22;
					value_00.w = 0.0;
					UnityEngine_MaterialPropertyBlock.SetVector(this.block,Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_00);
					pCVar15 = this.parts;
					if (pCVar15 != null) {
						fVar21 = (float)func_0x05c33a30();
						fVar26 = (float)func_0x05c33a30(fVar22 + fVar22);
						func_0x05c33a10(fVar22 * 4.0,&fStack_dc,&fStack_e0);
						method_00 = func_0x05c33a30(fVar22 * 1.6);
						if (0 < (int)pCVar15.Length) {
							fVar23 = fVar21 * 0.13;
							uVar16 = 0;
							uVar10 = pCVar15.Length & 0xffffffff;
							puVar17 = (undefined4 *)&pCVar15[0].field_0x24;
							do {
								fVar34 = (float)puVar17[-4];
								fVar28 = (float)puVar17[-3];
								pUVar6 = *(UnityEngine_Renderer_o **)(puVar17 + -9);
								fVar30 = (float)puVar17[-6];
								fVar32 = (float)puVar17[-5];
								iVar3 = puVar17[-7];
								uVar1 = *puVar17;
								fVar31 = (float)puVar17[-2];
								fVar33 = (float)puVar17[-1];
								fVar24 = fVar22 - fVar28;
								fVar19 = Courtwork_FX_StreetFX.Pop(fVar24 + fVar24,method_00);
								if (0xe < iVar3) {
									CStack_d8.mesh = pUVar6;
									CStack_d8.motion = iVar3;
									CStack_d8.anchor.x = fVar30;
									CStack_d8.anchor.y = fVar32;
									CStack_d8.anchor.z = fVar34;
									CStack_d8.delay = fVar28;
									CStack_d8.side = fVar31;
									CStack_d8.index = fVar33;
									CStack_d8._36_4_ = uVar1;
									Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,fVar22,fVar27,pMVar9);
									method_00 = extraout_x0;
									goto LAB_029d002c;
								}
								pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar25 = *(float *)&pIVar11.interfaceType;
								fVar28 = *(float *)((long)&pIVar11.interfaceType + 4);
								fVar29 = (float)pIVar11.offset;
								fVar35 = *(float *)&pIVar11.field_0xc;
								fStack_128 = *(float *)&pIVar11[1].interfaceType;
								fVar36 = *(float *)((long)&pIVar11[1].interfaceType + 4);
								switch(iVar3) {
								case 0:
									fVar29 = fVar21 + fVar21 + (1.0 - fVar19) * 18.0 + -7.0;
									fStack_128 = value_00.y * 0.08 + fStack_128;
									fVar31 = fVar21 * 0.07 + fVar27 * -0.35;
									goto code_r0x029cfa34;
								case 1:
									fVar31 = fVar24 / 0.38;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									pMVar9 = func_0x05c33a30((fVar19 + (1.0 - fVar19) * 0.0) * 3.1415927);
									fVar31 = (fVar24 + -0.35) / 1.55;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									fVar32 = fVar32 + (fVar19 + (1.0 - fVar19) * 0.0) * -0.19;
									fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar24 / 0.32,pMVar9);
									fVar29 = extraout_s0 * 9.0 + -10.0;
									fVar35 = fVar35 + extraout_s0_00 * 0.18;
									break;
								case 2:
								case 3:
									fVar30 = fVar30 * fVar18 * fVar19;
									fVar29 = (value_00.y * 4.0 + 12.0) * fVar31;
									fVar28 = fVar31 * -17.0;
									if (iVar3 == 3) {
										UStack_b0.z = fVar29 * 0.017453292;
										UStack_b0.x = fVar25 * 0.017453292;
										UStack_b0.y = fVar28 * 0.017453292;
										UVar37 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
										auVar4._4_4_ = value_00.y * 0.09 + 0.29;
										auVar4._0_4_ = 0xbe6b851f;
										auVar4._8_4_ = 0;
										UVar38 = UnityEngine_Quaternion.op_Multiply(UVar37,(UnityEngine_Vector3_o)(auVar4 << 0x20));
										fVar30 = fVar30 + fVar19 * UVar38.x;
										fVar32 = fVar32 + fVar19 * UVar38.y;
										fVar34 = fVar34 + fVar19 * UVar38.z;
										fVar19 = (value_00.y * 0.085 + 1.0) * fVar19;
									}
									break;
								case 4:
									fVar31 = fVar24 / 0.9;
									fVar28 = 0.0;
									if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
										fVar28 = fVar31;
									}
									fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
									fVar19 = (value_00.y * 0.07 + 1.0) * fVar19;
									fVar29 = fVar24 * -190.0 + (fVar28 + (1.0 - fVar28) * 0.0) * -70.0;
									fVar28 = fVar26 * 16.0;
									break;
								case 5:
									fStack_128 = fVar18 * fVar19;
									goto code_r0x029cff1c;
								case 6:
									fVar33 = 0.0;
									if (0.0 <= fVar24) {
										fVar33 = fVar24;
									}
									fVar33 = (float)func_0x05c33a20(fVar33 * -2.6);
									fVar29 = (float)func_0x05c33a30(fVar24 * 10.0);
									fVar32 = fVar32 - fVar27 * 1.6;
									fVar30 = fVar30 + fVar27 * fVar31 * 2.8;
									fVar29 = fVar31 * (fVar27 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar19) * 60.0 + fVar29 * fVar33 * 14.0);
									break;
								case 7:
									fVar31 = fVar24 / 0.95;
									fVar28 = 0.0;
									if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
										fVar28 = fVar31;
									}
									fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
									fVar32 = (fStack_e0 * 0.1 - (fVar27 + fVar27)) + fVar32;
									fVar29 = fStack_dc * 10.0;
									fVar28 = fVar21 * 24.0 + (1.0 - (fVar28 + (1.0 - fVar28) * 0.0)) * 360.0;
									break;
								case 8:
									fStack_128 = fVar27 * -0.95 + 1.0;
		code_r0x029cff1c:
									fVar19 = 1.0;
									break;
								case 9:
									fVar31 = fVar24 / 1.1;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									fVar19 = fVar19 + (1.0 - fVar19) * 0.0;
									fVar32 = fVar32 - (fVar27 * 1.6 + (1.0 - fVar19) * 1.3);
									break;
								case 10:
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar24 / 0.85,method_01);
									fVar28 = (float)func_0x05c33a30(fVar24 + fVar24);
									fVar32 = (fVar23 + fVar32 * fVar19) - fVar27 * 0.7;
									fVar29 = fVar28 * 18.0 + -24.0;
									fVar28 = fVar24 * -220.0;
									break;
								case 0xb:
									fVar29 = fVar26 * 6.0 + -12.0;
									fVar31 = fVar27 + fVar23 + (1.0 - fVar19) * 2.1;
									fVar28 = fVar22 * 26.0;
		code_r0x029cfa34:
									fVar32 = fVar32 + fVar31;
									break;
								case 0xc:
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar24 / 0.68,method_01);
									fVar28 = (float)func_0x05c33a30(fVar22 * 3.0 + fVar33 * -0.32);
									fVar20 = (float)func_0x05c33a30(fVar22 + fVar22 + fVar33 * -0.25);
									fVar32 = fVar23 + fVar32;
									fVar29 = fVar31 * ((fVar28 * 7.0 + (1.0 - fVar19) * -57.0 + 26.0 + fVar33 * -12.0) - fVar27 * 53.0);
									fVar35 = fVar27 * -0.72 + 1.0;
									fVar28 = fVar31 * (fVar20 * 8.0 + 9.0);
									break;
								case 0xd:
									fVar19 = 0.0;
									fVar28 = 0.0;
									if (0.0 <= fVar24) {
										fVar28 = fVar24;
									}
									fVar28 = fVar28 - (float)(int)(fVar28 / 1.5) * 1.5;
									fVar20 = 0.0;
									if ((0.0 <= fVar28) && (fVar20 = fVar28, 1.5 < fVar28)) {
										fVar20 = 1.5;
									}
									if (0.0 <= fVar24) {
										fVar19 = (float)func_0x05c33a90(1.0 - fVar20 / 1.5,0x40400000);
										fVar19 = fVar33 * (1.0 - fVar19);
									}
									fStack_128 = 0.01;
									if (0.01 <= fVar19) {
										fStack_128 = fVar19;
									}
									if (pUVar6 != null) {
										UnityEngine_Renderer.set_enabled(pUVar6,0.01 < fVar19);
										fVar33 = (fVar20 / 1.5 + -0.48) / 0.52;
										fVar28 = 0.0;
										if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
											fVar28 = fVar33;
										}
										if (this.block != null) {
											fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
											fVar33 = fVar33 + (1.0 - fVar33) * 0.0;
											fVar28 = fVar27;
											if (fVar27 <= fVar33) {
												fVar28 = fVar33;
											}
											value_01.y = value_00.y;
											value_01.x = fVar22;
											value_01.z = fVar28;
											value_01.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
											UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
											fVar33 = (this.exit + -0.12) / 1.05;
											fVar28 = 0.0;
											if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
												fVar28 = fVar33;
											}
											if (this.block != null) {
												fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
												fStack_128 = 1.0 / fStack_128;
												fVar28 = fVar22 * fVar31 * 42.0;
												value_02.z = fVar33 + (1.0 - fVar33) * 0.0;
												value_02.y = value_00.y;
												value_02.x = fVar22;
												value_02.w = 0.0;
												UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_02);
												goto code_r0x029cff4c;
											}
										}
									}
									goto LAB_029d0080;
								case 0xe:
									fVar19 = (value_00.y * 0.14 + 1.0) * fVar19;
									fVar29 = fVar21 * 9.0;
									fVar28 = fVar22 * 113.0;
								}
								if (pUVar6 == null) goto LAB_029d0080;
								UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
		code_r0x029cff4c:
								value = false;
								if ((0.0 <= fVar24) && (0.01 < fVar19)) {
									value = this.exit < 1.17;
								}
								pMVar9 = 0x0;
								UnityEngine_Renderer.set_enabled(pUVar6,value);
								__this_00 = UnityEngine_Component.get_transform(pUVar6);
								UStack_b0.z = fVar29 * 0.017453292;
								UStack_b0.x = fVar25 * 0.017453292;
								UStack_b0.y = fVar28 * 0.017453292;
								UVar37 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
								if (__this_00 == null) goto LAB_029d0080;
								UVar38.y = fVar32;
								UVar38.x = fVar30;
								UVar38.z = fVar34;
								UnityEngine_Transform.SetLocalPositionAndRotation(__this_00,UVar38,UVar37);
								fVar24 = 0.001;
								if (0.001 <= fVar19) {
									fVar24 = fVar19;
								}
								value_03.x = fVar24 * fVar35;
								value_03.y = fVar24 * fStack_128;
								value_03.z = fVar36 * fVar24;
								UnityEngine_Transform.set_localScale(__this_00,value_03);
								method_00 = extraout_x0_00;
		LAB_029d002c:
								uVar2 = (uint)pCVar15.Length;
								uVar10 = (ulong)uVar2;
								uVar16 = uVar16 + 1;
								puVar17 = puVar17 + 10;
							} while ((long)uVar16 < (long)(int)uVar2);
						}
						return;
					}
				}
			}
		LAB_029d0080:
			ThrowNullReferenceException();
		}
		fVar21 = this.exit + fVar21;
		this.exit = fVar21;
		if (*(int *)&pCVar5.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar22 = (fVar21 + -0.12) / 1.18;
		fVar21 = 0.0;
		if ((0.0 <= fVar22) && (fVar21 = 1.0, fVar22 <= 1.0)) {
			fVar21 = fVar22;
		}
		fVar21 = fVar21 * fVar21 * 3.0 - fVar21 * fVar21 * (fVar21 + fVar21);
		fVar21 = 1.0 - (fVar21 + (1.0 - fVar21) * 0.0);
		if (this.preview == false) {
			if (this.sound == null) goto LAB_029d0408;
			UnityEngine_AudioSource.set_volume(this.sound,fVar21 * 0.53);
		}
		if (this.block != null) {
			UnityEngine_MaterialPropertyBlock.Clear(this.block);
			if (this.block != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(this.block, *(int *)&Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].field_0xc,fVar21);
				pUVar13 = this.emitters;
				if (pUVar13 != null) {
					uVar2 = (uint)pUVar13.Length;
					if (0 < (int)uVar2) {
						lVar14 = 0;
						do {
							if (uVar2 <= (uint)lVar14) {
		LAB_029d040c:
								ThrowIndexOutOfRangeException();
							}
							if ((pUVar13[lVar14] == null) || (pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(pUVar13[lVar14],  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar6 == null)) goto LAB_029d0408;
							UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
							uVar2 = (uint)pUVar13.Length;
							lVar14 = lVar14 + 1;
						} while ((int)lVar14 < (int)uVar2);
					}
					if (1.35 <= this.exit) {
						this.playing = false;
						this._IsFinished_k__BackingField = true;
						if (this.preview != false) {
							return;
						}
						pUVar7 = UnityEngine_Component.get_gameObject(this);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						uVar8 = 0;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							uVar8 = extraout_x1_02;
						}
						lVar12 = 0;
						if (pUVar7 != null) {
							lVar12 = pUVar7.m_CachedPtr;
						}
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (pcRam00000000063b9db8 == (code *)0x0) {
							pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
						}
						(*pcRam00000000063b9db8)(0,lVar12);
						return;
					}
					goto Courtwork_FX_StreetFX__Pose;
				}
			}
		}
		LAB_029d0408:
		ThrowNullReferenceException();
	}

	public void Tick(float dt)
	{
		undefined4 uVar1;
		uint uVar2;
		int iVar3;
		undefined1 auVar4 [12];
		Courtwork_FX_StreetFX_c *pCVar5;
		bool value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x0_00;
		UnityEngine_Renderer_o *pUVar6;
		UnityEngine_GameObject_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		undefined8 uVar8;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *pMVar9;
		ulong uVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		longlong lVar12;
		UnityEngine_ParticleSystem_array *pUVar13;
		long lVar14;
		Courtwork_FX_StreetFX_Part_array *pCVar15;
		ulong uVar16;
		undefined4 *puVar17;
		float fVar18;
		float extraout_s0;
		float fVar19;
		float fVar20;
		float extraout_s0_00;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Quaternion_o UVar38;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o UStack_b0;

		if (this.playing == false) {
			return;
		}
		fVar21 = this._Age_k__BackingField + dt;
		this._Age_k__BackingField = fVar21;
		Courtwork_FX_StreetFX.GravityTick(this,fVar21,dt,method);
		if ((this.hold <= this._Age_k__BackingField) && (this.exit < 0.0)) {
			Courtwork_FX_StreetFX.Collapse(this,method_02);
		}
		if (this.preview != false) {
			pUVar13 = this.emitters;
			if (pUVar13 == null) goto LAB_029d0408;
			uVar2 = (uint)pUVar13.Length;
			if (0 < (int)uVar2) {
				lVar14 = 0;
				do {
					if (uVar2 <= (uint)lVar14) goto LAB_029d040c;
					if (pUVar13[lVar14] == null) goto LAB_029d0408;
					UnityEngine_ParticleSystem.Simulate(pUVar13[lVar14],dt,true,false,false);
					uVar2 = (uint)pUVar13.Length;
					lVar14 = lVar14 + 1;
				} while ((int)lVar14 < (int)uVar2);
			}
		}
		pCVar5 = Courtwork_FX_StreetFX_TypeInfo;
		if (this.exit < 0.0) {
		Courtwork_FX_StreetFX__Pose:
			fVar26 = this._Age_k__BackingField;
			fVar21 = this.exit;
			if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar21 = fVar21 / 1.12;
			fVar25 = 0.0;
			if ((0.0 <= fVar21) && (fVar25 = 1.0, fVar21 <= 1.0)) {
				fVar25 = fVar21;
			}
			fVar18 = fVar26 + 0.075;
			fVar18 = fVar18 + (float)(int)(fVar18 + fVar18) * -0.5;
			fVar21 = 0.0;
			if ((0.0 <= fVar18) && (fVar21 = fVar18, 0.5 < fVar18)) {
				fVar21 = 0.5;
			}
			fVar22 = fVar21 / 0.075;
			fVar18 = 0.0;
			if ((0.0 <= fVar22) && (fVar18 = 1.0, fVar22 <= 1.0)) {
				fVar18 = fVar22;
			}
			fVar22 = (fVar21 + -0.075) / 0.29500002;
			fVar21 = 0.0;
			if ((0.0 <= fVar22) && (fVar21 = 1.0, fVar22 <= 1.0)) {
				fVar21 = fVar22;
			}
			if (this.block != null) {
				UnityEngine_MaterialPropertyBlock.Clear(this.block);
				fVar23 = (this.exit + -0.12) / 1.05;
				fVar22 = 0.0;
				if ((0.0 <= fVar23) && (fVar22 = 1.0, fVar23 <= 1.0)) {
					fVar22 = fVar23;
				}
				if (this.block != null) {
					pMVar9 = 0x0;
					fVar23 = fVar21 * fVar21 * 3.0 - fVar21 * fVar21 * (fVar21 + fVar21);
					fVar27 = fVar25 * fVar25 * 3.0 - fVar25 * fVar25 * (fVar25 + fVar25);
					fVar25 = fVar18 * fVar18 * 3.0 - fVar18 * fVar18 * (fVar18 + fVar18);
					fVar21 = fVar22 * fVar22 * 3.0 - fVar22 * fVar22 * (fVar22 + fVar22);
					fVar27 = fVar27 + (1.0 - fVar27) * 0.0;
					fVar18 = 1.0 - fVar27;
					value_01.y = fVar18 * (fVar25 + (1.0 - fVar25) * 0.0) * (1.0 - (fVar23 + (1.0 - fVar23) * 0.0));
					value_01.z = fVar21 + (1.0 - fVar21) * 0.0;
					value_01.x = fVar26;
					value_01.w = 0.0;
					UnityEngine_MaterialPropertyBlock.SetVector(this.block,Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
					pCVar15 = this.parts;
					if (pCVar15 != null) {
						fVar21 = (float)func_0x05c33a30();
						fVar25 = (float)func_0x05c33a30(fVar26 + fVar26);
						func_0x05c33a10(fVar26 * 4.0,&fStack_dc,&fStack_e0);
						method_00 = func_0x05c33a30(fVar26 * 1.6);
						if (0 < (int)pCVar15.Length) {
							fVar22 = fVar21 * 0.13;
							uVar16 = 0;
							uVar10 = pCVar15.Length & 0xffffffff;
							puVar17 = (undefined4 *)&pCVar15[0].field_0x24;
							do {
								fVar34 = (float)puVar17[-4];
								fVar28 = (float)puVar17[-3];
								pUVar6 = *(UnityEngine_Renderer_o **)(puVar17 + -9);
								fVar30 = (float)puVar17[-6];
								fVar32 = (float)puVar17[-5];
								iVar3 = puVar17[-7];
								uVar1 = *puVar17;
								fVar31 = (float)puVar17[-2];
								fVar33 = (float)puVar17[-1];
								fVar23 = fVar26 - fVar28;
								fVar19 = Courtwork_FX_StreetFX.Pop(fVar23 + fVar23,method_00);
								if (0xe < iVar3) {
									CStack_d8.mesh = pUVar6;
									CStack_d8.motion = iVar3;
									CStack_d8.anchor.x = fVar30;
									CStack_d8.anchor.y = fVar32;
									CStack_d8.anchor.z = fVar34;
									CStack_d8.delay = fVar28;
									CStack_d8.side = fVar31;
									CStack_d8.index = fVar33;
									CStack_d8._36_4_ = uVar1;
									Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,fVar26,fVar27,pMVar9);
									method_00 = extraout_x0;
									goto LAB_029d002c;
								}
								pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar24 = *(float *)&pIVar11.interfaceType;
								fVar28 = *(float *)((long)&pIVar11.interfaceType + 4);
								fVar29 = (float)pIVar11.offset;
								fVar35 = *(float *)&pIVar11.field_0xc;
								fStack_128 = *(float *)&pIVar11[1].interfaceType;
								fVar36 = *(float *)((long)&pIVar11[1].interfaceType + 4);
								switch(iVar3) {
								case 0:
									fVar29 = fVar21 + fVar21 + (1.0 - fVar19) * 18.0 + -7.0;
									fStack_128 = value_01.y * 0.08 + fStack_128;
									fVar31 = fVar21 * 0.07 + fVar27 * -0.35;
									goto code_r0x029cfa34;
								case 1:
									fVar31 = fVar23 / 0.38;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									pMVar9 = func_0x05c33a30((fVar19 + (1.0 - fVar19) * 0.0) * 3.1415927);
									fVar31 = (fVar23 + -0.35) / 1.55;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									fVar32 = fVar32 + (fVar19 + (1.0 - fVar19) * 0.0) * -0.19;
									fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar23 / 0.32,pMVar9);
									fVar29 = extraout_s0 * 9.0 + -10.0;
									fVar35 = fVar35 + extraout_s0_00 * 0.18;
									break;
								case 2:
								case 3:
									fVar30 = fVar30 * fVar18 * fVar19;
									fVar29 = (value_01.y * 4.0 + 12.0) * fVar31;
									fVar28 = fVar31 * -17.0;
									if (iVar3 == 3) {
										UStack_b0.z = fVar29 * 0.017453292;
										UStack_b0.x = fVar24 * 0.017453292;
										UStack_b0.y = fVar28 * 0.017453292;
										UVar38 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
										auVar4._4_4_ = value_01.y * 0.09 + 0.29;
										auVar4._0_4_ = 0xbe6b851f;
										auVar4._8_4_ = 0;
										UVar37 = UnityEngine_Quaternion.op_Multiply(UVar38,(UnityEngine_Vector3_o)(auVar4 << 0x20));
										fVar30 = fVar30 + fVar19 * UVar37.x;
										fVar32 = fVar32 + fVar19 * UVar37.y;
										fVar34 = fVar34 + fVar19 * UVar37.z;
										fVar19 = (value_01.y * 0.085 + 1.0) * fVar19;
									}
									break;
								case 4:
									fVar31 = fVar23 / 0.9;
									fVar28 = 0.0;
									if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
										fVar28 = fVar31;
									}
									fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
									fVar19 = (value_01.y * 0.07 + 1.0) * fVar19;
									fVar29 = fVar23 * -190.0 + (fVar28 + (1.0 - fVar28) * 0.0) * -70.0;
									fVar28 = fVar25 * 16.0;
									break;
								case 5:
									fStack_128 = fVar18 * fVar19;
									goto code_r0x029cff1c;
								case 6:
									fVar33 = 0.0;
									if (0.0 <= fVar23) {
										fVar33 = fVar23;
									}
									fVar33 = (float)func_0x05c33a20(fVar33 * -2.6);
									fVar29 = (float)func_0x05c33a30(fVar23 * 10.0);
									fVar32 = fVar32 - fVar27 * 1.6;
									fVar30 = fVar30 + fVar27 * fVar31 * 2.8;
									fVar29 = fVar31 * (fVar27 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar19) * 60.0 + fVar29 * fVar33 * 14.0);
									break;
								case 7:
									fVar31 = fVar23 / 0.95;
									fVar28 = 0.0;
									if ((0.0 <= fVar31) && (fVar28 = 1.0, fVar31 <= 1.0)) {
										fVar28 = fVar31;
									}
									fVar28 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
									fVar32 = (fStack_e0 * 0.1 - (fVar27 + fVar27)) + fVar32;
									fVar29 = fStack_dc * 10.0;
									fVar28 = fVar21 * 24.0 + (1.0 - (fVar28 + (1.0 - fVar28) * 0.0)) * 360.0;
									break;
								case 8:
									fStack_128 = fVar27 * -0.95 + 1.0;
		code_r0x029cff1c:
									fVar19 = 1.0;
									break;
								case 9:
									fVar31 = fVar23 / 1.1;
									fVar19 = 0.0;
									if ((0.0 <= fVar31) && (fVar19 = 1.0, fVar31 <= 1.0)) {
										fVar19 = fVar31;
									}
									fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
									fVar19 = fVar19 + (1.0 - fVar19) * 0.0;
									fVar32 = fVar32 - (fVar27 * 1.6 + (1.0 - fVar19) * 1.3);
									break;
								case 10:
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar23 / 0.85,method_01);
									fVar28 = (float)func_0x05c33a30(fVar23 + fVar23);
									fVar32 = (fVar22 + fVar32 * fVar19) - fVar27 * 0.7;
									fVar29 = fVar28 * 18.0 + -24.0;
									fVar28 = fVar23 * -220.0;
									break;
								case 0xb:
									fVar29 = fVar25 * 6.0 + -12.0;
									fVar31 = fVar27 + fVar22 + (1.0 - fVar19) * 2.1;
									fVar28 = fVar26 * 26.0;
		code_r0x029cfa34:
									fVar32 = fVar32 + fVar31;
									break;
								case 0xc:
									fVar19 = Courtwork_FX_StreetFX.Pop(fVar23 / 0.68,method_01);
									fVar28 = (float)func_0x05c33a30(fVar26 * 3.0 + fVar33 * -0.32);
									fVar20 = (float)func_0x05c33a30(fVar26 + fVar26 + fVar33 * -0.25);
									fVar32 = fVar22 + fVar32;
									fVar29 = fVar31 * ((fVar28 * 7.0 + (1.0 - fVar19) * -57.0 + 26.0 + fVar33 * -12.0) - fVar27 * 53.0);
									fVar35 = fVar27 * -0.72 + 1.0;
									fVar28 = fVar31 * (fVar20 * 8.0 + 9.0);
									break;
								case 0xd:
									fVar19 = 0.0;
									fVar28 = 0.0;
									if (0.0 <= fVar23) {
										fVar28 = fVar23;
									}
									fVar28 = fVar28 - (float)(int)(fVar28 / 1.5) * 1.5;
									fVar20 = 0.0;
									if ((0.0 <= fVar28) && (fVar20 = fVar28, 1.5 < fVar28)) {
										fVar20 = 1.5;
									}
									if (0.0 <= fVar23) {
										fVar19 = (float)func_0x05c33a90(1.0 - fVar20 / 1.5,0x40400000);
										fVar19 = fVar33 * (1.0 - fVar19);
									}
									fStack_128 = 0.01;
									if (0.01 <= fVar19) {
										fStack_128 = fVar19;
									}
									if (pUVar6 != null) {
										UnityEngine_Renderer.set_enabled(pUVar6,0.01 < fVar19);
										fVar33 = (fVar20 / 1.5 + -0.48) / 0.52;
										fVar28 = 0.0;
										if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
											fVar28 = fVar33;
										}
										if (this.block != null) {
											fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
											fVar33 = fVar33 + (1.0 - fVar33) * 0.0;
											fVar28 = fVar27;
											if (fVar27 <= fVar33) {
												fVar28 = fVar33;
											}
											value_02.y = value_01.y;
											value_02.x = fVar26;
											value_02.z = fVar28;
											value_02.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_02);
											UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
											fVar33 = (this.exit + -0.12) / 1.05;
											fVar28 = 0.0;
											if ((0.0 <= fVar33) && (fVar28 = 1.0, fVar33 <= 1.0)) {
												fVar28 = fVar33;
											}
											if (this.block != null) {
												fVar33 = fVar28 * fVar28 * 3.0 - fVar28 * fVar28 * (fVar28 + fVar28);
												fStack_128 = 1.0 / fStack_128;
												fVar28 = fVar26 * fVar31 * 42.0;
												value_03.z = fVar33 + (1.0 - fVar33) * 0.0;
												value_03.y = value_01.y;
												value_03.x = fVar26;
												value_03.w = 0.0;
												UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_03);
												goto code_r0x029cff4c;
											}
										}
									}
									goto LAB_029d0080;
								case 0xe:
									fVar19 = (value_01.y * 0.14 + 1.0) * fVar19;
									fVar29 = fVar21 * 9.0;
									fVar28 = fVar26 * 113.0;
								}
								if (pUVar6 == null) goto LAB_029d0080;
								UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
		code_r0x029cff4c:
								value = false;
								if ((0.0 <= fVar23) && (0.01 < fVar19)) {
									value = this.exit < 1.17;
								}
								pMVar9 = 0x0;
								UnityEngine_Renderer.set_enabled(pUVar6,value);
								__this_00 = UnityEngine_Component.get_transform(pUVar6);
								UStack_b0.z = fVar29 * 0.017453292;
								UStack_b0.x = fVar24 * 0.017453292;
								UStack_b0.y = fVar28 * 0.017453292;
								UVar38 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
								if (__this_00 == null) goto LAB_029d0080;
								UVar37.y = fVar32;
								UVar37.x = fVar30;
								UVar37.z = fVar34;
								UnityEngine_Transform.SetLocalPositionAndRotation(__this_00,UVar37,UVar38);
								fVar23 = 0.001;
								if (0.001 <= fVar19) {
									fVar23 = fVar19;
								}
								value_00.x = fVar23 * fVar35;
								value_00.y = fVar23 * fStack_128;
								value_00.z = fVar36 * fVar23;
								UnityEngine_Transform.set_localScale(__this_00,value_00);
								method_00 = extraout_x0_00;
		LAB_029d002c:
								uVar2 = (uint)pCVar15.Length;
								uVar10 = (ulong)uVar2;
								uVar16 = uVar16 + 1;
								puVar17 = puVar17 + 10;
							} while ((long)uVar16 < (long)(int)uVar2);
						}
						return;
					}
				}
			}
		LAB_029d0080:
			ThrowNullReferenceException();
		}
		fVar21 = this.exit + dt;
		this.exit = fVar21;
		if (*(int *)&pCVar5.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar26 = (fVar21 + -0.12) / 1.18;
		fVar21 = 0.0;
		if ((0.0 <= fVar26) && (fVar21 = 1.0, fVar26 <= 1.0)) {
			fVar21 = fVar26;
		}
		fVar21 = fVar21 * fVar21 * 3.0 - fVar21 * fVar21 * (fVar21 + fVar21);
		fVar21 = 1.0 - (fVar21 + (1.0 - fVar21) * 0.0);
		if (this.preview == false) {
			if (this.sound == null) goto LAB_029d0408;
			UnityEngine_AudioSource.set_volume(this.sound,fVar21 * 0.53);
		}
		if (this.block != null) {
			UnityEngine_MaterialPropertyBlock.Clear(this.block);
			if (this.block != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(this.block, *(int *)&Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].field_0xc,fVar21);
				pUVar13 = this.emitters;
				if (pUVar13 != null) {
					uVar2 = (uint)pUVar13.Length;
					if (0 < (int)uVar2) {
						lVar14 = 0;
						do {
							if (uVar2 <= (uint)lVar14) {
		LAB_029d040c:
								ThrowIndexOutOfRangeException();
							}
							if ((pUVar13[lVar14] == null) || (pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(pUVar13[lVar14],  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar6 == null)) goto LAB_029d0408;
							UnityEngine_Renderer.SetPropertyBlock(pUVar6,this.block);
							uVar2 = (uint)pUVar13.Length;
							lVar14 = lVar14 + 1;
						} while ((int)lVar14 < (int)uVar2);
					}
					if (1.35 <= this.exit) {
						this.playing = false;
						this._IsFinished_k__BackingField = true;
						if (this.preview != false) {
							return;
						}
						pUVar7 = UnityEngine_Component.get_gameObject(this);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						uVar8 = 0;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							uVar8 = extraout_x1_01;
						}
						lVar12 = 0;
						if (pUVar7 != null) {
							lVar12 = pUVar7.m_CachedPtr;
						}
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (pcRam00000000063b9db8 == (code *)0x0) {
							pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
						}
						(*pcRam00000000063b9db8)(0,lVar12);
						return;
					}
					goto Courtwork_FX_StreetFX__Pose;
				}
			}
		}
		LAB_029d0408:
		ThrowNullReferenceException();
	}

	private static float Smooth(float a, float b, float t)
	{
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if (((a != b) && (fVar1 = (t - a) / (b - a), 0.0 <= fVar1)) && (fVar2 = 1.0, fVar1 <= 1.0)) {
			fVar2 = fVar1;
		}
		fVar2 = fVar2 * fVar2 * 3.0 - fVar2 * fVar2 * (fVar2 + fVar2);
		return fVar2 + (1.0 - fVar2) * 0.0;
	}

	private static float Pop(float t)
	{
		float fVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		float fVar4;
		float fVar5;

		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar4 = t / 0.64;
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = 1.0, fVar4 <= 1.0)) {
			fVar1 = fVar4;
		}
		fVar5 = (t + -0.64) / 0.36;
		fVar4 = 0.0;
		if ((0.0 <= fVar5) && (fVar4 = 1.0, fVar5 <= 1.0)) {
			fVar4 = fVar5;
		}
		uVar2 = NEON_fmov(0x40400000,4);
		uVar3 = NEON_fmov(0x3f800000,4);
		fVar1 = fVar1 * fVar1 * (float)uVar2 - fVar1 * fVar1 * (fVar1 + fVar1);
		fVar4 = fVar4 * fVar4 * (float)((ulong)uVar2 >> 0x20) - fVar4 * fVar4 * (fVar4 + fVar4);
		return (fVar1 + ((float)uVar3 - fVar1) * 0.0) * 1.074 - (fVar4 + ((float)((ulong)uVar3 >> 0x20) - fVar4) * 0.0) * 0.074;
	}

	private void Pose()
	{
		undefined4 uVar1;
		uint uVar2;
		int iVar3;
		undefined1 auVar4 [12];
		bool value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x0;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x0_00;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar5;
		ulong uVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		UnityEngine_Renderer_o *__this_01;
		Courtwork_FX_StreetFX_Part_array *pCVar8;
		ulong uVar9;
		undefined4 *puVar10;
		float fVar11;
		float extraout_s0;
		float fVar12;
		float fVar13;
		float extraout_s0_00;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float t;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Quaternion_o UVar30;
		float fStack_128;
		float fStack_e0;
		float fStack_dc;
		Courtwork_FX_StreetFX_Part_o CStack_d8;
		UnityEngine_Vector3_o UStack_b0;

		t = this._Age_k__BackingField;
		fVar19 = this.exit;
		if (*(int *)&Courtwork_FX_StreetFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088(Courtwork_FX_StreetFX_TypeInfo,method);
		}
		fVar19 = fVar19 / 1.12;
		fVar17 = 0.0;
		if ((0.0 <= fVar19) && (fVar17 = 1.0, fVar19 <= 1.0)) {
			fVar17 = fVar19;
		}
		fVar11 = t + 0.075;
		fVar11 = fVar11 + (float)(int)(fVar11 + fVar11) * -0.5;
		fVar19 = 0.0;
		if ((0.0 <= fVar11) && (fVar19 = fVar11, 0.5 < fVar11)) {
			fVar19 = 0.5;
		}
		fVar14 = fVar19 / 0.075;
		fVar11 = 0.0;
		if ((0.0 <= fVar14) && (fVar11 = 1.0, fVar14 <= 1.0)) {
			fVar11 = fVar14;
		}
		fVar14 = (fVar19 + -0.075) / 0.29500002;
		fVar19 = 0.0;
		if ((0.0 <= fVar14) && (fVar19 = 1.0, fVar14 <= 1.0)) {
			fVar19 = fVar14;
		}
		if (this.block != null) {
			UnityEngine_MaterialPropertyBlock.Clear(this.block);
			fVar15 = (this.exit + -0.12) / 1.05;
			fVar14 = 0.0;
			if ((0.0 <= fVar15) && (fVar14 = 1.0, fVar15 <= 1.0)) {
				fVar14 = fVar15;
			}
			if (this.block != null) {
				pMVar5 = 0x0;
				fVar15 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
				fVar18 = fVar17 * fVar17 * 3.0 - fVar17 * fVar17 * (fVar17 + fVar17);
				fVar17 = fVar11 * fVar11 * 3.0 - fVar11 * fVar11 * (fVar11 + fVar11);
				fVar19 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
				fVar18 = fVar18 + (1.0 - fVar18) * 0.0;
				fVar11 = 1.0 - fVar18;
				value_01.y = fVar11 * (fVar17 + (1.0 - fVar17) * 0.0) * (1.0 - (fVar15 + (1.0 - fVar15) * 0.0));
				value_01.z = fVar19 + (1.0 - fVar19) * 0.0;
				value_01.x = t;
				value_01.w = 0.0;
				UnityEngine_MaterialPropertyBlock.SetVector(this.block,Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_01);
				pCVar8 = this.parts;
				if (pCVar8 != null) {
					fVar19 = (float)func_0x05c33a30();
					fVar17 = (float)func_0x05c33a30(t + t);
					func_0x05c33a10(t * 4.0,&fStack_dc,&fStack_e0);
					method_00 = func_0x05c33a30(t * 1.6);
					if (0 < (int)pCVar8.Length) {
						fVar14 = fVar19 * 0.13;
						uVar9 = 0;
						uVar6 = pCVar8.Length & 0xffffffff;
						puVar10 = (undefined4 *)&pCVar8[0].field_0x24;
						do {
							fVar26 = (float)puVar10[-4];
							fVar20 = (float)puVar10[-3];
							__this_01 = *(UnityEngine_Renderer_o **)(puVar10 + -9);
							fVar22 = (float)puVar10[-6];
							fVar24 = (float)puVar10[-5];
							iVar3 = puVar10[-7];
							uVar1 = *puVar10;
							fVar23 = (float)puVar10[-2];
							fVar25 = (float)puVar10[-1];
							fVar15 = t - fVar20;
							fVar12 = Courtwork_FX_StreetFX.Pop(fVar15 + fVar15,method_00);
							if (0xe < iVar3) {
								CStack_d8.mesh = __this_01;
								CStack_d8.motion = iVar3;
								CStack_d8.anchor.x = fVar22;
								CStack_d8.anchor.y = fVar24;
								CStack_d8.anchor.z = fVar26;
								CStack_d8.delay = fVar20;
								CStack_d8.side = fVar23;
								CStack_d8.index = fVar25;
								CStack_d8._36_4_ = uVar1;
								Courtwork_FX_StreetFX.EncorePose(this,&CStack_d8,t,fVar18,pMVar5);
								method_00 = extraout_x0;
								goto LAB_029d002c;
							}
							pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar16 = *(float *)&pIVar7.interfaceType;
							fVar20 = *(float *)((long)&pIVar7.interfaceType + 4);
							fVar21 = (float)pIVar7.offset;
							fVar27 = *(float *)&pIVar7.field_0xc;
							fStack_128 = *(float *)&pIVar7[1].interfaceType;
							fVar28 = *(float *)((long)&pIVar7[1].interfaceType + 4);
							switch(iVar3) {
							case 0:
								fVar21 = fVar19 + fVar19 + (1.0 - fVar12) * 18.0 + -7.0;
								fStack_128 = value_01.y * 0.08 + fStack_128;
								fVar23 = fVar19 * 0.07 + fVar18 * -0.35;
								goto code_r0x029cfa34;
							case 1:
								fVar23 = fVar15 / 0.38;
								fVar12 = 0.0;
								if ((0.0 <= fVar23) && (fVar12 = 1.0, fVar23 <= 1.0)) {
									fVar12 = fVar23;
								}
								fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
								pMVar5 = func_0x05c33a30((fVar12 + (1.0 - fVar12) * 0.0) * 3.1415927);
								fVar23 = (fVar15 + -0.35) / 1.55;
								fVar12 = 0.0;
								if ((0.0 <= fVar23) && (fVar12 = 1.0, fVar23 <= 1.0)) {
									fVar12 = fVar23;
								}
								fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
								fVar24 = fVar24 + (fVar12 + (1.0 - fVar12) * 0.0) * -0.19;
								fStack_128 = fStack_128 + extraout_s0_00 * -0.12;
								fVar12 = Courtwork_FX_StreetFX.Pop(fVar15 / 0.32,pMVar5);
								fVar21 = extraout_s0 * 9.0 + -10.0;
								fVar27 = fVar27 + extraout_s0_00 * 0.18;
								break;
							case 2:
							case 3:
								fVar22 = fVar22 * fVar11 * fVar12;
								fVar21 = (value_01.y * 4.0 + 12.0) * fVar23;
								fVar20 = fVar23 * -17.0;
								if (iVar3 == 3) {
									UStack_b0.z = fVar21 * 0.017453292;
									UStack_b0.x = fVar16 * 0.017453292;
									UStack_b0.y = fVar20 * 0.017453292;
									UVar30 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
									auVar4._4_4_ = value_01.y * 0.09 + 0.29;
									auVar4._0_4_ = 0xbe6b851f;
									auVar4._8_4_ = 0;
									UVar29 = UnityEngine_Quaternion.op_Multiply(UVar30,(UnityEngine_Vector3_o)(auVar4 << 0x20));
									fVar22 = fVar22 + fVar12 * UVar29.x;
									fVar24 = fVar24 + fVar12 * UVar29.y;
									fVar26 = fVar26 + fVar12 * UVar29.z;
									fVar12 = (value_01.y * 0.085 + 1.0) * fVar12;
								}
								break;
							case 4:
								fVar23 = fVar15 / 0.9;
								fVar20 = 0.0;
								if ((0.0 <= fVar23) && (fVar20 = 1.0, fVar23 <= 1.0)) {
									fVar20 = fVar23;
								}
								fVar20 = fVar20 * fVar20 * 3.0 - fVar20 * fVar20 * (fVar20 + fVar20);
								fVar12 = (value_01.y * 0.07 + 1.0) * fVar12;
								fVar21 = fVar15 * -190.0 + (fVar20 + (1.0 - fVar20) * 0.0) * -70.0;
								fVar20 = fVar17 * 16.0;
								break;
							case 5:
								fStack_128 = fVar11 * fVar12;
								goto code_r0x029cff1c;
							case 6:
								fVar25 = 0.0;
								if (0.0 <= fVar15) {
									fVar25 = fVar15;
								}
								fVar25 = (float)func_0x05c33a20(fVar25 * -2.6);
								fVar21 = (float)func_0x05c33a30(fVar15 * 10.0);
								fVar24 = fVar24 - fVar18 * 1.6;
								fVar22 = fVar22 + fVar18 * fVar23 * 2.8;
								fVar21 = fVar23 * (fVar18 * 36.0 + fStack_dc * 4.0 + (1.0 - fVar12) * 60.0 + fVar21 * fVar25 * 14.0);
								break;
							case 7:
								fVar23 = fVar15 / 0.95;
								fVar20 = 0.0;
								if ((0.0 <= fVar23) && (fVar20 = 1.0, fVar23 <= 1.0)) {
									fVar20 = fVar23;
								}
								fVar20 = fVar20 * fVar20 * 3.0 - fVar20 * fVar20 * (fVar20 + fVar20);
								fVar24 = (fStack_e0 * 0.1 - (fVar18 + fVar18)) + fVar24;
								fVar21 = fStack_dc * 10.0;
								fVar20 = fVar19 * 24.0 + (1.0 - (fVar20 + (1.0 - fVar20) * 0.0)) * 360.0;
								break;
							case 8:
								fStack_128 = fVar18 * -0.95 + 1.0;
		code_r0x029cff1c:
								fVar12 = 1.0;
								break;
							case 9:
								fVar23 = fVar15 / 1.1;
								fVar12 = 0.0;
								if ((0.0 <= fVar23) && (fVar12 = 1.0, fVar23 <= 1.0)) {
									fVar12 = fVar23;
								}
								fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
								fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
								fVar24 = fVar24 - (fVar18 * 1.6 + (1.0 - fVar12) * 1.3);
								break;
							case 10:
								fVar12 = Courtwork_FX_StreetFX.Pop(fVar15 / 0.85,method_01);
								fVar20 = (float)func_0x05c33a30(fVar15 + fVar15);
								fVar24 = (fVar14 + fVar24 * fVar12) - fVar18 * 0.7;
								fVar21 = fVar20 * 18.0 + -24.0;
								fVar20 = fVar15 * -220.0;
								break;
							case 0xb:
								fVar21 = fVar17 * 6.0 + -12.0;
								fVar23 = fVar18 + fVar14 + (1.0 - fVar12) * 2.1;
								fVar20 = t * 26.0;
		code_r0x029cfa34:
								fVar24 = fVar24 + fVar23;
								break;
							case 0xc:
								fVar12 = Courtwork_FX_StreetFX.Pop(fVar15 / 0.68,method_01);
								fVar20 = (float)func_0x05c33a30(t * 3.0 + fVar25 * -0.32);
								fVar13 = (float)func_0x05c33a30(t + t + fVar25 * -0.25);
								fVar24 = fVar14 + fVar24;
								fVar21 = fVar23 * ((fVar20 * 7.0 + (1.0 - fVar12) * -57.0 + 26.0 + fVar25 * -12.0) - fVar18 * 53.0);
								fVar27 = fVar18 * -0.72 + 1.0;
								fVar20 = fVar23 * (fVar13 * 8.0 + 9.0);
								break;
							case 0xd:
								fVar12 = 0.0;
								fVar20 = 0.0;
								if (0.0 <= fVar15) {
									fVar20 = fVar15;
								}
								fVar20 = fVar20 - (float)(int)(fVar20 / 1.5) * 1.5;
								fVar13 = 0.0;
								if ((0.0 <= fVar20) && (fVar13 = fVar20, 1.5 < fVar20)) {
									fVar13 = 1.5;
								}
								if (0.0 <= fVar15) {
									fVar12 = (float)func_0x05c33a90(1.0 - fVar13 / 1.5,0x40400000);
									fVar12 = fVar25 * (1.0 - fVar12);
								}
								fStack_128 = 0.01;
								if (0.01 <= fVar12) {
									fStack_128 = fVar12;
								}
								if (__this_01 != null) {
									UnityEngine_Renderer.set_enabled(__this_01,0.01 < fVar12);
									fVar25 = (fVar13 / 1.5 + -0.48) / 0.52;
									fVar20 = 0.0;
									if ((0.0 <= fVar25) && (fVar20 = 1.0, fVar25 <= 1.0)) {
										fVar20 = fVar25;
									}
									if (this.block != null) {
										fVar25 = fVar20 * fVar20 * 3.0 - fVar20 * fVar20 * (fVar20 + fVar20);
										fVar25 = fVar25 + (1.0 - fVar25) * 0.0;
										fVar20 = fVar18;
										if (fVar18 <= fVar25) {
											fVar20 = fVar25;
										}
										value_02.y = value_01.y;
										value_02.x = t;
										value_02.z = fVar20;
										value_02.w = 0.0;
										UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_02);
										UnityEngine_Renderer.SetPropertyBlock(__this_01,this.block);
										fVar25 = (this.exit + -0.12) / 1.05;
										fVar20 = 0.0;
										if ((0.0 <= fVar25) && (fVar20 = 1.0, fVar25 <= 1.0)) {
											fVar20 = fVar25;
										}
										if (this.block != null) {
											fVar25 = fVar20 * fVar20 * 3.0 - fVar20 * fVar20 * (fVar20 + fVar20);
											fStack_128 = 1.0 / fStack_128;
											fVar20 = t * fVar23 * 42.0;
											value_03.z = fVar25 + (1.0 - fVar25) * 0.0;
											value_03.y = value_01.y;
											value_03.x = t;
											value_03.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.block, Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset,value_03);
											goto code_r0x029cff4c;
										}
									}
								}
								goto LAB_029d0080;
							case 0xe:
								fVar12 = (value_01.y * 0.14 + 1.0) * fVar12;
								fVar21 = fVar19 * 9.0;
								fVar20 = t * 113.0;
							}
							if (__this_01 == null) goto LAB_029d0080;
							UnityEngine_Renderer.SetPropertyBlock(__this_01,this.block);
		code_r0x029cff4c:
							value = false;
							if ((0.0 <= fVar15) && (0.01 < fVar12)) {
								value = this.exit < 1.17;
							}
							pMVar5 = 0x0;
							UnityEngine_Renderer.set_enabled(__this_01,value);
							__this_00 = UnityEngine_Component.get_transform(__this_01);
							UStack_b0.z = fVar21 * 0.017453292;
							UStack_b0.x = fVar16 * 0.017453292;
							UStack_b0.y = fVar20 * 0.017453292;
							UVar30 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
							if (__this_00 == null) goto LAB_029d0080;
							UVar29.y = fVar24;
							UVar29.x = fVar22;
							UVar29.z = fVar26;
							UnityEngine_Transform.SetLocalPositionAndRotation(__this_00,UVar29,UVar30);
							fVar15 = 0.001;
							if (0.001 <= fVar12) {
								fVar15 = fVar12;
							}
							value_00.x = fVar15 * fVar27;
							value_00.y = fVar15 * fStack_128;
							value_00.z = fVar28 * fVar15;
							UnityEngine_Transform.set_localScale(__this_00,value_00);
							method_00 = extraout_x0_00;
		LAB_029d002c:
							uVar2 = (uint)pCVar8.Length;
							uVar6 = (ulong)uVar2;
							uVar9 = uVar9 + 1;
							puVar10 = puVar10 + 10;
						} while ((long)uVar9 < (long)(int)uVar2);
					}
					return;
				}
			}
		}
		LAB_029d0080:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_MeshRenderer__MeshRenderer___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<ValueTuple<MeshRenderer,_MeshRenderer>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<__Canon,___Canon>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<MeshRenderer,_MeshRenderer>>__ctor__);
		this.pulled = __this_00;
		func_0x02614f88(&this.pulled,__this_00);
		this.exit = -1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		System_String_o *pSVar1;
		int iVar2;
		Il2CppClass *this;

		this =  func_0x02615454(System_Collections_Generic_Dictionary<Renderer,_StreetFX>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(this,  Method_System_Collections_Generic_Dictionary<Renderer,_StreetFX>__ctor__);
		Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.interfaceType = this;
		func_0x02614f88(Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets,this);
		iVar2 = UnityEngine_Shader.PropertyToID("_Pull");
		pSVar1 = "_Focus";
		Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.offset = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Beat";
		*(int *)&Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets.field_0xc = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		pSVar1 = "_Fade";
		Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].offset = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID(pSVar1);
		*(int *)&Courtwork_FX_StreetFX_TypeInfo.interfaceOffsets[1].field_0xc = iVar2;
		return;
	}
}

