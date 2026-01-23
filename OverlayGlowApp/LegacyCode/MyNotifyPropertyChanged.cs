using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace OverlayGlowApp.LegacyCode
{
    /// <summary>
    /// Utility methods for reflection and property names.
    /// </summary>
    public static class MyMethods
    {
        /// <summary>
        /// Increments i if shouldInc is true.
        /// </summary>
        public static int IncIfTrue(ref int i, bool shouldInc)
        {
            if (shouldInc)
            {
                i++;
            }
            return i;
        }

        /// <summary>
        /// Returns the name of the property.
        /// Example: GetPropertyName(() => Property);
        /// </summary>
        public static string GetPropertyName<T>(Expression<Func<T>> property)
        {
            if (property.Body is UnaryExpression unary)
            {
                if (unary.Operand is MemberExpression member)
                    return member.Member.Name;
            }
            else if (property.Body is MemberExpression member)
            {
                return member.Member.Name;
            }

            throw new ArgumentException("Invalid property expression");
        }
    }

    /// <summary>
    /// Base class implementing INotifyPropertyChanged for MVVM.
    /// </summary>
    public class MyNotifyPropertyChanged : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region Notify Methods

        /// <summary>
        /// Notifies listeners that a property value has changed.
        /// Automatically gets property name if not provided.
        /// </summary>
        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Notifies listeners using PropertyChangedEventArgs.
        /// </summary>
        protected void NotifyPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Notifies listeners using a lambda expression for property.
        /// Example: NotifyPropertyChanged(() => MyProperty);
        /// </summary>
        protected void NotifyPropertyChanged<T>(Expression<Func<T>> property)
        {
            string name = MyMethods.GetPropertyName(property);
            NotifyPropertyChanged(name);
        }

        #endregion
    }
}
