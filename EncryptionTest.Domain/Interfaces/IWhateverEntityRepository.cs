using EncryptionTest.Domain.Entities;

namespace EncryptionTest.Domain.Interfaces;

public interface IWhateverEntityRepository
{
    Task<WhateverEntity?> InsertWhateverEntityAsync(WhateverEntity whateverEntity);
    Task<List<WhateverEntity>> GetAllWhateverEntitiesAsync();
    Task<WhateverEntity?> GetWhateverEntityByIdAsync(Guid id);
    Task<WhateverEntity> UpdateWhateverEntityAsync(WhateverEntity whateverEntity);
    Task<WhateverEntity?> DeleteWhateverEntityAsync(Guid id);
}