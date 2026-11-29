namespace Zeke.Projectiles
{
    public interface IProjectileTrigger
    {
        public void Enter(Projectile projectile);

        public void Exit(Projectile projectile);
    }
}