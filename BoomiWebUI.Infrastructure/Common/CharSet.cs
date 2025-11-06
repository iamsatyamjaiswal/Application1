/*-----------------------------------------------------------------
File Name       :  CharSet.cs
Created By      :  Navin kumar  
Created on      :  Sep-2017
Revision History:  
------------------------------------------------------------------*/

namespace BoomiWebUI.Infrastructure.Common
{/// <summary>
/// use for character set.
/// </summary>
    public static class CharSet
    {
        #region Properties

        /// <summary>
        /// Gets or sets the authentication mode.
        /// </summary>
        /// <value>
        /// The authentication mode.
        /// </value>
        public static string AuthenticationMode { get; set; }

        #endregion

        #region Method

        /// <summary>
        /// Gets the character set.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns></returns>
        public static string GetCharSet(int index)
        {
            string[] strCharSet = new string[15];
            strCharSet[0] = "0123456789";    //  'Positive
            strCharSet[1] = "0123456789.";   //  'PositiveDecimal
            strCharSet[2] = "0123456789-";   //  'Negative
            strCharSet[3] = "0123456789.-";  //  'NegativeDecimal
            strCharSet[4] = "0123456789-/";  //  'Dates
            strCharSet[5] = "0123456789- ()"; //        'Phone
            strCharSet[6] = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";//     'Alphabet
            strCharSet[7] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz "; //     'AlphabetSpace            
            strCharSet[8] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz01234567890-";  //  'AlphabetNumeric            
            strCharSet[9] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz01234567890- "; //  'AlphabetNumericSpace            
            strCharSet[10] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz01234567890_- ";// 'AlphaNumericUnderscoreHyphanSpace            
            strCharSet[11] = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-_,@.;-"; //'EMail
            strCharSet[12] = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-_,@.;-: "; //'Address
            strCharSet[13] = "ABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-_ ";  // 'FileName
            strCharSet[14] = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-/_ ()[]+:"; // AlphaNumericSplChar 
            strCharSet[14] = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -/ _.#&%*"; //AlphaNumericWithWildCard
            return strCharSet[index];

        }

        #endregion

        #region Enum        
        /// <summary>
        /// character type 
        /// </summary>
        public enum CharType
        {
            Positive = 0,
            PositiveDecimal = 1,
            Negative = 2,
            NegativeDecimal = 3,
            Dates = 4,
            Phone = 5,
            Alphabet = 6,
            AlphabetSpace = 7,
            AlphabetNumeric = 8,
            AlphabetNumericSpace = 9,
            AlphaNumericUnderscoreHyphanSpace = 10,
            EMail = 11,
            Address = 12,
            FileName = 13,
            AlphaNumericSplChar = 14,
            AlphaNumericWithWildCard = 15
        }

        #endregion
    }
}
