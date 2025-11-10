using ArkBlock.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using System;
using System.Numerics;
using System.Threading.Tasks;


namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region 정렬/삭제/검색/정보
        private void DeleteAll_Click(object sender, RoutedEventArgs e)
        {
            MainCanvas.Children.Clear();
            Items.Clear();

            SaveCanvasToProject();
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            float top = 50;
            foreach (var item in Items)
            {
                AnimateMove(item, 50, top);
                top += (float)item.Height + 20;

                foreach (var conn in item.Connections)
                    UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);
            }
        }

        private async void AnimateMove(CanvasItem item, float newLeft, float newTop)
        {
            var visual = ElementCompositionPreview.GetElementVisual(item.Element);
            var anim = visual.Compositor.CreateVector3KeyFrameAnimation();
            anim.InsertKeyFrame(1f, new Vector3(newLeft, newTop, 0));
            anim.Duration = TimeSpan.FromSeconds(0.3);
            visual.StartAnimation(nameof(visual.Offset), anim);

            item.Left = newLeft;
            item.Top = newTop;

            await Task.Delay(310);

            MainCanvas.DispatcherQueue.TryEnqueue(() =>
            {
                foreach (var conn in item.Connections)
                    UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);
            });
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = SearchBox.Text.ToLower();
            foreach (ListViewItem item in DatasetListView.Items)
            {
                if (item.Content is StackPanel sp && sp.Children[0] is TextBlock tb)
                    item.Visibility = tb.Text.ToLower().Contains(query) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void InfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                InfoCard.Visibility = Visibility.Visible;
                InfoTitle.Text = btn.Tag?.ToString();
                InfoText.Text = $"{btn.Tag} 데이터셋 설명";
            }
        }
        private void CloseInfo_Click(object sender, RoutedEventArgs e) =>
            InfoCard.Visibility = Visibility.Collapsed;

        private void OpenPreprocessingPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProject != null && _currentUser != null)
            {
                Frame.Navigate(typeof(PreprocessingPage), (_currentProject, _currentUser));
            }
        }
        #endregion
    }
}
