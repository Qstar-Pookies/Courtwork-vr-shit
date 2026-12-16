// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Courtwork
[DisallowMultipleComponent]
public class CourtworkPlayerModel : MonoBehaviour // TypeDefIndex: 2676
{
	// Fields
	public Animator animator; // 0x20
	public LODGroup lodGroup; // 0x28
	[Header("Renderers")]
	[Tooltip("The body with the skin under the default outfit removed, one per LOD.")]
	public SkinnedMeshRenderer[] bodyTrimmed; // 0x30
	[Tooltip("The complete body (LOD0 detail): shown when a garment is off.")]
	public SkinnedMeshRenderer bodyFull; // 0x38
	public SkinnedMeshRenderer[] hair; // 0x40
	public SkinnedMeshRenderer[] top; // 0x48
	public SkinnedMeshRenderer[] shorts; // 0x50
	[Header("Measured at scale 1 (metres)")]
	public float eyeHeight; // 0x58
	public float standingHeight; // 0x5C
	public float heightWithHair; // 0x60
	public float shoulderHeight; // 0x64
	public float wingspan; // 0x68
	public float armLength; // 0x6C
	[Header("Head (model space, scale 1; zero = CourtworkPlayerSkin's built-in values for the first Blender model)")]
	[Tooltip("The middle of the head: what is cut away from your own headset view.")]
	public Vector3 headCentre; // 0x70
	[Tooltip("The head's half sizes (the cut is an ellipsoid of these).")]
	public Vector3 headRadii; // 0x7C
	[Tooltip("Between the eyes: used when the model has no eye bones.")]
	public Vector3 eyePoint; // 0x88
	[Header("Avatar gear (CourtworkPlayerSkin)")]
	[Tooltip("Keep drawing the code-built avatar's head wear (hair, hats, glasses) and feet (shoes, socks, sleeves) on this model.")]
	public bool keepAvatarGear; // 0x94
	[Tooltip("Scale of the avatar's head wear on this model's head, about the eyes (the avatar's cartoon head is bigger). 0 or 1 = unscaled.")]
	public float wearScale; // 0x98
	[Tooltip("The model's own skin colour in its paint (sRGB). Alpha > 0: the base map's alpha marks the skin, and CourtworkPlayerSkin tints it to the player's Style skin tone (the tint is the tone over this colour).")]
	public Color skinBase; // 0x9C
	[Tooltip("Where the scaled head wear sits from the eyes' fit, in the head's own axes (x right, y up, z forward), metres at model scale 1.")]
	public Vector3 wearOffset; // 0xAC
	private bool topOn; // 0xB8
	private bool shortsOn; // 0xB9

	// Methods

	public float ScaleForEyeHeight(float playerEyeHeight)
	{
		float fVar1;

		fVar1 = playerEyeHeight / this.eyeHeight;
		if (this.eyeHeight <= 0.01) {
			fVar1 = 1.0;
		}
		return fVar1;
	}

	public float ScaleForWingspan(float playerWingspan)
	{
		float fVar1;

		fVar1 = playerWingspan / this.wingspan;
		if (this.wingspan <= 0.01) {
			fVar1 = 1.0;
		}
		return fVar1;
	}

	public void SetOutfit(bool showTop, bool showShorts)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_LODGroup_o *pUVar5;
		ulong uVar6;
		UnityEngine_Object_o *pUVar7;
		long lVar8;
		char cVar9;
		UnityEngine_SkinnedMeshRenderer_array *pUVar10;
		int iVar11;
		ulong uVar12;

		this.topOn = showTop;
		this.shortsOn = showShorts;
		if (this.topOn == false) {
			cVar9 = '\0';
		}
		else {
			cVar9 = this.shortsOn;
		}
		pUVar10 = this.bodyTrimmed;
		if (pUVar10 == null) {
		LAB_029a78c0:
			pUVar7 = this.bodyFull;
		LAB_029a78c8:
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		else {
			iVar11 = (int)pUVar10.Length;
			if (iVar11 < 1) goto LAB_029a78c0;
			uVar12 = 0;
			bVar3 = false;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,cVar9 != '\0');
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
			pUVar7 = this.bodyFull;
			if (iVar11 < 1) goto LAB_029a78c8;
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar3) {
			if ((this.bodyFull == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.bodyFull), pUVar4 == null)) goto LAB_029a7a48;
			UnityEngine_GameObject.SetActive(pUVar4,cVar9 == '\0');
		}
		pUVar10 = this.top;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.topOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		pUVar10 = this.shorts;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) {
		LAB_029a7a4c:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.shortsOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.lodGroup,null);
		if (!bVar3) {
			return;
		}
		pUVar5 = this.lodGroup;
		if (pUVar5 != null) {
			if (pUVar5 == null) {
				ThrowNullReferenceException(0,-(uint)(cVar9 != '\0'),0);
			}
			lVar8 = pUVar5.m_CachedPtr;
			if (lVar8 != 0) {
				if (pcRam00000000063b90f8 == (code *)0x0) {
					pcRam00000000063b90f8 = (code *)func_0x02614fa0(&UNK_01147280 /* constant table: int[] {1953066581, 1735279993, 778399337, 1195659084} */);
				}
				(*pcRam00000000063b90f8)(lVar8,-(uint)(cVar9 != '\0'));
				return;
			}
			FUN_05931ee8(pUVar5,0);
		}
		LAB_029a7a48:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_LODGroup_o *pUVar5;
		ulong uVar6;
		UnityEngine_Object_o *pUVar7;
		long lVar8;
		char cVar9;
		UnityEngine_SkinnedMeshRenderer_array *pUVar10;
		int iVar11;
		ulong uVar12;

		if (this.topOn == false) {
			cVar9 = '\0';
		}
		else {
			cVar9 = this.shortsOn;
		}
		pUVar10 = this.bodyTrimmed;
		if (pUVar10 == null) {
		LAB_029a78c0:
			pUVar7 = this.bodyFull;
		LAB_029a78c8:
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		else {
			iVar11 = (int)pUVar10.Length;
			if (iVar11 < 1) goto LAB_029a78c0;
			uVar12 = 0;
			bVar3 = false;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,cVar9 != '\0');
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
			pUVar7 = this.bodyFull;
			if (iVar11 < 1) goto LAB_029a78c8;
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar3) {
			if ((this.bodyFull == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.bodyFull), pUVar4 == null)) goto LAB_029a7a48;
			UnityEngine_GameObject.SetActive(pUVar4,cVar9 == '\0');
		}
		pUVar10 = this.top;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.topOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		pUVar10 = this.shorts;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) {
		LAB_029a7a4c:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.shortsOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.lodGroup,null);
		if (!bVar3) {
			return;
		}
		pUVar5 = this.lodGroup;
		if (pUVar5 != null) {
			if (pUVar5 == null) {
				ThrowNullReferenceException(0,-(uint)(cVar9 != '\0'),0);
			}
			lVar8 = pUVar5.m_CachedPtr;
			if (lVar8 != 0) {
				if (pcRam00000000063b90f8 == (code *)0x0) {
					pcRam00000000063b90f8 = (code *)func_0x02614fa0(&UNK_01147280 /* constant table: int[] {1953066581, 1735279993, 778399337, 1195659084} */);
				}
				(*pcRam00000000063b90f8)(lVar8,-(uint)(cVar9 != '\0'));
				return;
			}
			FUN_05931ee8(pUVar5,0);
		}
		LAB_029a7a48:
		ThrowNullReferenceException();
	}

	private void Apply()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_LODGroup_o *pUVar5;
		ulong uVar6;
		UnityEngine_Object_o *pUVar7;
		long lVar8;
		char cVar9;
		UnityEngine_SkinnedMeshRenderer_array *pUVar10;
		int iVar11;
		ulong uVar12;

		if (this.topOn == false) {
			cVar9 = '\0';
		}
		else {
			cVar9 = this.shortsOn;
		}
		pUVar10 = this.bodyTrimmed;
		if (pUVar10 == null) {
		LAB_029a78c0:
			pUVar7 = this.bodyFull;
		LAB_029a78c8:
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		else {
			iVar11 = (int)pUVar10.Length;
			if (iVar11 < 1) goto LAB_029a78c0;
			uVar12 = 0;
			bVar3 = false;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,cVar9 != '\0');
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
			pUVar7 = this.bodyFull;
			if (iVar11 < 1) goto LAB_029a78c8;
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar3) {
			if ((this.bodyFull == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.bodyFull), pUVar4 == null)) goto LAB_029a7a48;
			UnityEngine_GameObject.SetActive(pUVar4,cVar9 == '\0');
		}
		pUVar10 = this.top;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) goto LAB_029a7a4c;
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.topOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		pUVar10 = this.shorts;
		if ((pUVar10 != null) && (0 < (int)pUVar10.Length)) {
			uVar12 = 0;
			uVar6 = pUVar10.Length & 0xffffffff;
			do {
				if (uVar6 <= uVar12) {
		LAB_029a7a4c:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = pUVar10[uVar12];
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					if ((pUVar7 == null) || (pUVar4 = UnityEngine_Component.get_gameObject(pUVar7), pUVar4 == null)) goto LAB_029a7a48;
					UnityEngine_GameObject.SetActive(pUVar4,this.shortsOn);
				}
				uVar1 = (uint)pUVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.lodGroup,null);
		if (!bVar3) {
			return;
		}
		pUVar5 = this.lodGroup;
		if (pUVar5 != null) {
			if (pUVar5 == null) {
				ThrowNullReferenceException(0,-(uint)(cVar9 != '\0'),0);
			}
			lVar8 = pUVar5.m_CachedPtr;
			if (lVar8 != 0) {
				if (pcRam00000000063b90f8 == (code *)0x0) {
					pcRam00000000063b90f8 = (code *)func_0x02614fa0(&UNK_01147280 /* constant table: int[] {1953066581, 1735279993, 778399337, 1195659084} */);
				}
				(*pcRam00000000063b90f8)(lVar8,-(uint)(cVar9 != '\0'));
				return;
			}
			FUN_05931ee8(pUVar5,0);
		}
		LAB_029a7a48:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.topOn = true;
		this.shortsOn = true;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

