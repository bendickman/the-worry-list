using System.Linq.Expressions;
using TheWorryList.Application.Features.Profiles;
using TheWorryList.Domain;

namespace TheWorryList.Application.Features.WorryItems
{
    /// <summary>
    /// Explicit mappings for worry items. The projection is an expression so EF Core
    /// translates it to SQL and only the selected columns are read.
    /// </summary>
    public static class WorryItemMappings
    {
        public static readonly Expression<Func<WorryItem, WorryItemDto>> ToDto = wi => new WorryItemDto
        {
            Id = wi.Id,
            CreatedDate = wi.CreatedDate,
            ModifiedDate = wi.ModifiedDate,
            IsComplete = wi.IsComplete,
            IsDeleted = wi.IsDeleted,
            Situation = wi.Situation,
            Emotions = wi.Emotions,
            AnxietyLevel = wi.AnxietyLevel,
            Thoughts = wi.Thoughts,
            Beliefs = wi.Beliefs,
            ThinkingStyle = wi.ThinkingStyle,
            PositiveResponse = wi.PositiveResponse,
            Actions = wi.Actions,
            User = new Profile
            {
                UserName = wi.AppUser.UserName,
                DisplayName = wi.AppUser.DisplayName,
                Bio = wi.AppUser.Bio,
            },
        };

        /// <summary>
        /// Copies the fields a user can edit onto a tracked entity.
        /// </summary>
        public static void ApplyUpdate(this WorryItem target, WorryItem source)
        {
            target.IsComplete = source.IsComplete;
            target.Situation = source.Situation;
            target.Emotions = source.Emotions;
            target.AnxietyLevel = source.AnxietyLevel;
            target.Thoughts = source.Thoughts;
            target.Beliefs = source.Beliefs;
            target.ThinkingStyle = source.ThinkingStyle;
            target.PositiveResponse = source.PositiveResponse;
            target.Actions = source.Actions;
            target.ModifiedDate = DateTime.UtcNow;
        }
    }
}
