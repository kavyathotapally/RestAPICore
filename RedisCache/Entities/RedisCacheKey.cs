using System;
using System.Collections.Generic;
using System.Text;

namespace RedisCache.Entities
{
    public class RedisCacheKey
    {
        public const string DEFAULT_DELIM = ":";
        private string _namespace;
        private string entityName;
        private int entityVersion;

        private RedisCacheKey(string entityName, string _namespace, int entityVersion)
        {
            this.entityName = entityName;
            this._namespace = _namespace;
            this.entityVersion = entityVersion;
        }

        private string getRedisKey(string[] eVars)
        {
            string[] entityParts = new string[2 + eVars.Length];
            entityParts[0] = this._namespace;
            entityParts[1] = this.entityName + this.entityVersion;
            eVars.CopyTo(entityParts, 2);
            return string.Join(DEFAULT_DELIM, entityParts);
        }

        public class Builder
        {
            private string _namespace;
            private string entityName;
            private int entityVersion;

            public Builder(string entityName)
            {
                this._namespace = "g";
                this.entityName = entityName;
                this.entityVersion = 1;
            }

            public Builder WithNamespace(string _namespace)
            {
                this._namespace = _namespace;
                return this;
            }

            public Builder WithVersion(int entityVersion)
            {
                this.entityVersion = entityVersion;
                return this;
            }

            public string Build(string[] eVars)
            {
                if (string.IsNullOrEmpty(entityName))
                {
                    throw new ArgumentException("Entity name cannot be null or empty.");
                }

                return new RedisCacheKey(entityName, _namespace, entityVersion).getRedisKey(eVars);
            }
        }
    }
}
