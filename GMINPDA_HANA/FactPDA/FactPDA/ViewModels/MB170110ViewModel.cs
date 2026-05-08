using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;
using Xamarin.Forms;
using static FactPDA.CodeHelp;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 모바일 공지사항 상세조회
    /// </summary>
    public class MB170110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB170110> Items { get; set; }

        // 선택값 중요 (MB170100에서 선택한 값)
        public MB170100 SelectedItemMaster { get; set; }

        // 선택값 저장
        MB170110 _SelectedItem = new MB170110();
        public MB170110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 생성자
        public MB170110ViewModel()
        {
            Title = "공지사항 상세조회";
            Items = new ObservableCollection<MB170110>();
            SelectedItem = new MB170110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
        }

    }
}
