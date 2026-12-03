namespace AdventOfCode._2026;

public sealed class Day2
{
    private const string Template = "roygbv";

    public object Solve1(string input) => Traverse(input);

    public object Solve2(string input)
    {
        Dictionary<char, int> map = input.CountBy(x => x).ToDictionary();

        StringBuilder optimizedPath = new(input.Length);
        foreach (char c in "rvbgyo")
        {
            if (map.TryGetValue(c, out var count))
                optimizedPath.Append(c, count);
        }

        return Traverse(optimizedPath.ToString());
    }

    private static long Traverse(string path)
    {
        long result = 0L;
        int currentPosition = 0;

        foreach (char c in path)
        {
            int index = Template.IndexOf(c, currentPosition + 1);
            if (index > 0)
            {
                result += index - currentPosition;
                currentPosition = index;
                continue;
            }

            result += Template.Length - currentPosition;
            index = Template.IndexOf(c, currentPosition);
            result += index - currentPosition;
            currentPosition = index;
        }

        return result;
    }

    [Fact]
    public void Test1() => Assert.Equal(16L, Solve1(TestInput));

    [Fact]
    public void Test2() => Assert.Equal(3544L, Solve1(Input));

    [Theory]
    [InlineData(32L, "rybryb")]
    [InlineData(33L, "vrvbvg")]
    [InlineData(55L, "groovyyoyo")]
    [InlineData(103L, "roygbvroygbvroygbv")]
    public void Test3(long expected, string input) => Assert.Equal(expected, Solve2(input));

    [Fact]
    public void Test4() => Assert.Equal(5683L, Solve2(Input));

    private const string TestInput = @"obbvb";

    private const string Input = @"yvrybrryrbobrovvbrbrvovooyvrvrbbbvybborrbrbbbrryoyorbrbybrbvbvbrobrobrvoorbrvyvvvboboborvvvrryrobyovvobbyyyrorryvyvoyovybbrvrvvbyvroyrvvobvobvoyyrrvbooobbvovbvbboroobbvbbvvbryybrooybrvryobroboovrvvrbobbryrobvobbborrovyvvvbrrrybrvvvyrovvvvoororvoobbbbbyvooyvvovvooroovvvrybbvvrrbyvrooororboyyrvooyvboorvobbbbobrrrbvobvvbrvvvorrrvobvyovvvbyrrovbbboroovrroovoyrrrrvooybrbybrbbvboooobvvobyvyrrrbvbobbrybovbbvbvoobbvbrrvbyvobbbboorrvyorvvvvobrrvroovrrrrrbbobbvyrbvvrrvoorvrvrovobybvrbbvbbyvrvbrrbbyooroybbboorrrvbvbvoybyvbbyborrvvrbboyvrrvrbbvybrbvbyvybyybvbrbrvrbyrbrobobrbrovbvvvyvbyobrvobvrvryryvvrbvyrobbovbovryooroybbbvvvbbbbrvybbbrrorvvorrbobyybbrovyvrbbbrorvvyvvvvrrobyvrvbyvbbbrroorvvbvvvbbrrbyrrrbvbvrbrybroboobrrvbbvbrobyrbvbbbvbbybborrvbrrryyrrvbvybyorbbvoyrbyboobrbybroobbvbbbobbybovoooroovvvobyrovrybryovrryyorrbbbrbbyrrrroorrvvbovvvorbbyroybvrrobyvroyoyyrryrorrrbvvbyvobbbovbybyrvrryrvvbobbyobyybroyvvrrvrvboyvorvyyoboobryvbobbbrvbvyvrvyvb";
}
