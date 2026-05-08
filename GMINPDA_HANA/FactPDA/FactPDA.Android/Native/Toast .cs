using Android.Widget; 
using Android.App; 
using FactPDA.Droid; 
  
 
[assembly: Xamarin.Forms.Dependency(typeof(MessageAndroid))] 
namespace FactPDA.Droid
{ 
 	public class MessageAndroid : IMessage 
 	{ 
  		public void LongAlert(string message)
  		{
            Android.Widget.Toast.MakeText(Application.Context, message, ToastLength.Long).Show(); 
  		} 
  
 		public void ShortAlert(string message)
  		{
            Android.Widget.Toast.MakeText(Application.Context, message, ToastLength.Short).Show(); 
  		} 
  	} 
} 
