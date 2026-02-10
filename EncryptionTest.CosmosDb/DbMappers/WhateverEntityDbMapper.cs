using EncryptionTest.CosmosDb.DbModels;
using EncryptionTest.Domain.Entities;

namespace EncryptionTest.CosmosDb.DbMappers;

public static class WhateverEntityDbMapper
{
    public static WhateverEntityDbModel ToCosmosDbModel(WhateverEntity whateverEntity)
    {
        ArgumentNullException.ThrowIfNull(whateverEntity);

        return new WhateverEntityDbModel
        {
            Id = whateverEntity.Id,
            Name = whateverEntity.Name,
            Value = whateverEntity.Value
        };
    }

    public static WhateverEntity ToDomainEntity(WhateverEntityDbModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new WhateverEntity
        {
            Id = model.Id,
            Name = model.Name,
            Value = model.Value
        };
    }
}