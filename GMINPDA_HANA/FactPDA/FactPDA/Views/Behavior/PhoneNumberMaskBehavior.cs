using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace FactPDA.Views
{
    public class PhoneNumberMaskBehavior : Behavior<Entry>
    {
        /* 사용법
        <Entry Grid.Row="9" Grid.Column="3" x:Name="txtEND_DT" Text="{Binding strEND_DT}" Keyboard="Numeric">
            <Entry.Behaviors>
                <factv:PhoneNumberMaskBehavior x:Name="strEND_DT_Mask" />
                <factv:EntryLengthValidator MaxLength="12"/>
            </Entry.Behaviors>
        </Entry>
        */

        public static PhoneNumberMaskBehavior Instance = new PhoneNumberMaskBehavior();

        // Attaches when the page is first created.  
        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnEntryTextChanged;
            base.OnAttachedTo(entry);
        }

        // Detaches when the page is destroyed.  
        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnEntryTextChanged;
            base.OnDetachingFrom(entry);
        }

        private void OnEntryTextChanged(object sender, TextChangedEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(args.NewTextValue))
            {
                // If the new value is longer than the old value, the user is  
                if (args.OldTextValue != null && args.NewTextValue.Length < args.OldTextValue.Length)
                    return;

                var value = args.NewTextValue;

                if (value.Length == 3)
                {
                    ((Entry)sender).Text += "-";
                    return;
                }

                if (value.Length == 8)
                {
                    ((Entry)sender).Text += "-";
                    return;
                }

                ((Entry)sender).Text = args.NewTextValue;
            }
        }
    }
}
