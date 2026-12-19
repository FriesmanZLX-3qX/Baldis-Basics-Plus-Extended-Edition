using Steamworks;

namespace BaldisBasicsPlusExtendedEdition.Helpers
{
#pragma warning disable IDE1006 //go away pls thank you
    public static class MathHelper
    {
        extension(int value)
        {
            public double factorial 
            { 
                get
                {
                    int result = 1;
                    for (int i = 1; i < value; i++)
                    {
                        result *= i;
                    }
                    return result;
                }
            }
        }
    }
}
