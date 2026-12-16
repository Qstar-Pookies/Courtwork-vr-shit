// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GunFlash : MonoBehaviour // TypeDefIndex: 2159
{
	// Fields
	private Light l; // 0x20
	private float t; // 0x28
	private float life; // 0x2C
	private float power; // 0x30

	// Methods

	public static void At(Vector3 p, Color c, float intensity, float range, float life)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *parent;
		System___Canon_o *pSVar2;
		System___Canon_o *pSVar3;
		void **ppvVar4;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"GunFlash");
		if (this != null) {
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GunFx_TypeInfo);
			}
			parent = SunsetCourt_GunFx.get_Root();
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,parent,false);
				pUVar1 = UnityEngine_GameObject.get_transform(this);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_position(pUVar1,p);
					pSVar2 = UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<GunFlash>__);
					pSVar3 = UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<Light>__);
					if (pSVar2 != null) {
						ppvVar4 = &pSVar2[1].monitor;
						*ppvVar4 = pSVar3;
						func_0x02614f88(ppvVar4,pSVar3);
						if (*ppvVar4 != null) {
							UnityEngine_Light.set_type(*ppvVar4,2);
							if (*ppvVar4 != null) {
								UnityEngine_Light.set_color(*ppvVar4,c);
								if (*ppvVar4 != null) {
									UnityEngine_Light.set_range(*ppvVar4,range);
									if (*ppvVar4 != null) {
										UnityEngine_Light.set_intensity(*ppvVar4,intensity);
										if (*ppvVar4 != null) {
											UnityEngine_Light.set_shadows(*ppvVar4,0);
											*(float *)&pSVar2[1].field_0x14 = life;
											*(float *)&pSVar2[2].klass = intensity;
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
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Light_o *pUVar1;
		UnityEngine_GameObject_o *pUVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		longlong lVar5;
		float fVar6;
		float fVar7;

		fVar7 = this.t;
		fVar6 = UnityEngine_Time.get_deltaTime();
		fVar7 = fVar7 + fVar6;
		this.t = fVar7;
		if (this.life <= fVar7) {
			pUVar2 = UnityEngine_Component.get_gameObject(this);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			uVar3 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar3 = extraout_x1_00;
			}
			lVar5 = 0;
			if (pUVar2 != null) {
				lVar5 = pUVar2.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar5);
			return;
		}
		pUVar1 = this.l;
		fVar6 = 1.0 - fVar7 / this.life;
		fVar7 = this.power;
		if (pUVar1 != null) {
			lVar4 = pUVar1.m_CachedPtr;
			if (lVar4 == 0) {
				FUN_05931ee8(pUVar1,0);
			}
			if (pcRam00000000063b9190 == (code *)0x0) {
				pcRam00000000063b9190 = (code *)func_0x02614fa0(&UNK_01175400 /* constant table: int[] {1953066581, 1735279993, 778399337, 1751607628} */);
			}
			(*pcRam00000000063b9190)(fVar6 * fVar6 * fVar7,lVar4);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

