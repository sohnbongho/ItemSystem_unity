using UnityEngine;

[System.Serializable]
public class SpawnParticleAction : ItemUseAction
{
    [SerializeField]
    private GameObject particle;

    public override void Use(Item item, Entity user)
    {
        Object.Instantiate(particle, user.transform, false);
    }

    public override object Clone()
    {
        return new SpawnParticleAction() { particle = particle };
    }
}
