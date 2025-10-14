using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegEx___Validator
{
    class classRegExValidator
    {
        string Expression, Test;
        public classRegExValidator(string Expression, string Test)
        {
            this.Expression = Expression;
            this.Test = Test;
        }

        public string Validate()
        {
            try
            {
                if (Regex.IsMatch(Test, Expression))
                {
                    return string.Format("'{0}' to '{1}' match.'", Expression, Test);
                }
                else
                {
                    return string.Format("'{0}' to '{1}' doesn't match.'", Expression, Test);
                }
            }
            catch (Exception)
            {
                return string.Format("'{0}' and '{1}' got an error.", Expression, Test);
            }
        }
    }
}
