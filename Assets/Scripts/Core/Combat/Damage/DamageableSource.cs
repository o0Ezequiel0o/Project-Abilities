using System.Collections.Generic;
using UnityEngine;
using System;
using Zeke.Tags;

namespace Zeke.DamageSystem
{
    public readonly struct DamageableEventSource
    {
        public static DamageableEventSource None => new DamageableEventSource(null, null, Tag.None);

        public readonly GameObject dealer;
        public readonly GameObject cause;
        public readonly IReadOnlyList<Tag> tags;

        public DamageableEventSource(GameObject dealer, IReadOnlyList<Tag> tags) : this(dealer, null, tags) { }

        public DamageableEventSource(GameObject dealer, GameObject cause, IReadOnlyList<Tag> tags)
        {
            this.dealer = dealer;
            this.cause = cause;

            this.tags = tags ?? Tag.None;
        }

        public bool HasTag(Tag tag)
        {
            if (tag == null)
            {
                throw new Exception("Tag cannot be null");
            }

            for (int i = 0; i < tags.Count; i++)
            {
                if (tag == tags[i])
                {
                    return true;
                }
            }

            return false;
        }

        public readonly bool HasTags(IReadOnlyList<Tag> tags)
        {
            if (tags.Count == 0) return false;

            for (int i = 0; i < tags.Count; i++)
            {
                if (!HasTag(tags[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public readonly bool HasAnyTag(IReadOnlyList<Tag> tags)
        {
            if (tags.Count == 0) return false;

            for (int i = 0; i < tags.Count; i++)
            {
                if (HasTag(tags[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}