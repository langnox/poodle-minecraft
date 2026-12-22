namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class ReferenceModelTests
{
    [TestMethod]
    [DataRow(32, 36, 58, -18, -30, 8327, 7882, "bcabf0106db6d6e5aa634b06aa9072cbf7d4fee1828946a2ac5e22e08b533a74", "4505fa3f36b7030d6e06d9fea65e0d86abae840854d37dd0cac37205fb7d58a6")]
    [DataRow(48, 54, 87, -27, -45, 27896, 23009, "110e8c54ea7f32b5ccb306d221af85957edd90c8203f07fba8ef1de693b090ec", "389c890a1b41ef7490f19434829696b4cb94becef02ca873d2015e8fa2228c99")]
    [DataRow(64, 72, 114, -36, -59, 66635, 48064, "64aeb13fa8e048c455df40fd92b51b40a5bb9e1ba87805cfd3cd93fc8f617724", "03f636c0de24f026f4e279ac3e7a8d8dfbc83bca0399d841f98febd9698d8169")]
    [DataRow(96, 108, 172, -54, -89, 223924, 128458, "f8a58508e55ef930ca041d45fb730b981671008c7472cf301c32d8f6b661d5ba", "9fe274ca5e1cf34cb468a8ed81dd3982c1b6039a31aa500d2aa64cc0cda50411")]
    [DataRow(128, 142, 228, -71, -118, 531008, 254080, "7cb8ee6063f8aef0860d4eb22e67d766521e41ca3ed5804ab854a5544f20fa86", "40459fbf486b84356d1ef8f35fc46dc809e529d3442156358ac65bf229e627e8")]
    [DataRow(192, 214, 342, -107, -177, 1791784, 655332, "ae6bd706346112758314088ffa81ac41fddc6614491f5254259341aa51fd9208", "18e55915c61c516f6cfec20c06d8b469a6ae912b155a1c4a0275afcfbea64af2")]
    public void Model_equals_the_approved_preview_block_for_block(
        int height, int width, int length, int originX, int originZ, int solidCount, int hollowCount, string solidHash, string hollowHash)
    {
        var (solid, hollow) = Statues.Of(height);

        solid.Size.Should().Be(new GridSize(width, height, length));
        (solid.OriginX, solid.OriginZ).Should().Be((originX, originZ));
        solid.CountMaterials().Values.Sum().Should().Be(solidCount);
        hollow.CountMaterials().Values.Sum().Should().Be(hollowCount);
        Hash(solid).Should().Be(solidHash);
        Hash(hollow).Should().Be(hollowHash);
    }

    private static string Hash(VoxelGrid grid) => Convert.ToHexStringLower(SHA256.HashData(MemoryMarshal.AsBytes(grid.Cells)));
}
