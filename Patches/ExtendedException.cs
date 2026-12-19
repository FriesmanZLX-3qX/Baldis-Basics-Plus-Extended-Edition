using System;
namespace BaldisBasicsPlusExtendedEdition.Patches
{
    public class ExtendedException : SystemException
    {
        public ExtendedException(string message) : base("An exception occured in Extended Edition!")
        {

        }
    }
}
