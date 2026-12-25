using System.Collections.Generic;
using UnityEngine;
using System;
using Zeke.Tags;

namespace Zeke.DamageSystem
{
    public readonly struct DamageableEventSource
    {
        public static DamageableEventSource None => new DamageableEventSource(null, null, EmptyTags);

        public readonly GameObject dealer;
        public readonly GameObject cause;
        public readonly IReadOnlyList<Tag> tags;

        private static readonly IReadOnlyList<Tag> EmptyTags = Array.Empty<Tag>();

        public DamageableEventSource(GameObject dealer) : this(dealer, null, EmptyTags) { }

        public DamageableEventSource(GameObject dealer, GameObject cause) : this(dealer, cause, EmptyTags) { }

        public DamageableEventSource(GameObject dealer, GameObject cause, IReadOnlyList<Tag> tags)
        {
            this.dealer = dealer;
            this.cause = cause;

            this.tags = tags ?? EmptyTags;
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