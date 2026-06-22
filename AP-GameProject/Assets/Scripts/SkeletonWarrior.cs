// یک انمی میلی واقعی
public class SkeletonWarrior : MeleeEnemyBase
{
    // این اسکریپت تمام ویژگی‌های حرکت، تعقیب، و پیدا کردن پلیر را از ارث‌بری گرفته است!
    public override void PerformMeleeAttack()
    {
        base.PerformMeleeAttack();
        // انیمیشن یا افکت صدای شمشیر زدن مخصوص اسکلت را اینجا می‌نویسی
    }
}