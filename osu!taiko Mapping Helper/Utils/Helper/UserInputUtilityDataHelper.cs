using osu_taiko_Mapping_Helper.Properties;
using osu_taiko_Mapping_Helper.Models;

namespace osu_taiko_Mapping_Helper.Utils.Helper
{
    internal class UserInputUtilityDataHelper
    {
        /// <summary>
        /// オフセットの入力値をユーザー入力データにセットする処理
        /// </summary>
        /// <param name="userInputUtilityData">入力データ</param>
        /// <param name="offset">オフセット</param>
        /// <returns></returns>
        internal static bool SetOffsetData(UserInputUtilityData userInputUtilityData, 
                                           string offset)
        {
            try
            {
                int retOffset = 0;
                if (offset == string.Empty)
                {
                    //オフセットのフォーマットが間違えている
                    Common.ShowMessageDialog("E_V-EM-9");
                    return false;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(offset, @"^[-+]?[0-9]*\.?[0-9]+$"))
                {
                    //Offsetが数値で指定されていない
                    Common.ShowMessageDialog("E_V-T-15");
                    return false;
                }
                if (!int.TryParse(offset, out retOffset))
                {
                    //Offsetが整数で指定されていない
                    Common.ShowMessageDialog("E_V-T-16");
                    return false;
                }
                // ユーザー入力データにオフセット情報をセットする
                userInputUtilityData.offset = retOffset;
                return true;
            }
            catch (Exception ex)
            {
                Common.WriteErrorMessage("LOG_E-EXCEPTION");
                Common.WriteExceptionMessage(ex);
                return false;
            }
        }
        /// <summary>
        /// タグのバイト数を求める処理<br/>
        /// 譜面に書くのは整えた後の値 (<see cref="NormalizeTags"/>) なので、その UTF-8 のバイト数を返す
        /// </summary>
        /// <param name="tags">タグ</param>
        /// <returns>整えた後の UTF-8 のバイト数</returns>
        internal static int GetTagsByteCount(string tags)
        {
            return System.Text.Encoding.UTF8.GetByteCount(NormalizeTags(tags));
        }
        /// <summary>
        /// タグを譜面に書く形に整える処理<br/>
        /// ・改行コードを取り除く<br/>
        /// ・全角スペースは半角スペースにする<br/>
        /// ・連続した半角スペースは半角スペース1個にする<br/>
        /// ・末尾の半角スペースは取り除く
        /// </summary>
        /// <param name="tags">タグ</param>
        /// <returns>整えた後のタグ</returns>
        internal static string NormalizeTags(string tags)
        {
            string retTags = tags.Replace("\r", string.Empty).Replace("\n", string.Empty);
            retTags = retTags.Replace('　', ' ');
            retTags = System.Text.RegularExpressions.Regex.Replace(retTags, " {2,}", " ");
            return retTags.TrimEnd(' ');
        }
        /// <summary>
        /// タグの入力値をユーザー入力データにセットする処理<br/>
        /// 譜面に書く形に整え (<see cref="NormalizeTags"/>)、UTF-8 で999バイトを上回る場合はエラーにする
        /// </summary>
        /// <param name="userInputUtilityData">入力データ</param>
        /// <param name="tags">タグ</param>
        /// <returns>処理が<br/>・正常終了した場合はtrue<br/>・異常終了した場合はfalse</returns>
        internal static bool SetTagsData(UserInputUtilityData userInputUtilityData,
                                         string tags)
        {
            try
            {
                // タグを譜面に書く形に整える (譜面に書くのは整えた後の値なので、その長さで判定する)
                string retTags = NormalizeTags(tags);
                if (GetTagsByteCount(retTags) > Constants.MAX_TAGS_BYTES)
                {
                    //タグが長すぎる
                    Common.ShowMessageDialog("E_V-C-8");
                    return false;
                }
                // ユーザー入力データにタグをセットする
                userInputUtilityData.tags = retTags;
                return true;
            }
            catch (Exception ex)
            {
                Common.WriteErrorMessage("LOG_E-EXCEPTION");
                Common.WriteExceptionMessage(ex);
                return false;
            }
        }
        /// <summary>
        /// リスナップタイミングの入力値をユーザー入力データにセットする処理<br/>
        /// </summary>
        /// <param name="userInputUtilityData">入力データ</param>
        /// <param name="timingFrom">始点</param>
        /// <param name="timingTo">終点</param>
        /// <returns>処理が<br/>・正常終了した場合はtrue<br/>・異常終了した場合はfalse</returns>
        internal static int SetResnapTimingData(UserInputUtilityData userInputUtilityData,
                                                string timingFrom,
                                                string timingTo)
        {
            try
            {
                int retTimingFrom = 0;
                int retTimingTo = 0;
                // 前回の実行時の設定が残らないよう、全体指定を解除してから判定する
                userInputUtilityData.isAllNotes = false;
                if ((timingFrom == string.Empty) && (timingTo == string.Empty))
                {
                    //タイミングの入力がない
                    if (Common.ShowMessageDialog("I_A-P-4", Constants.DIALOG_OPTION_OKCANCEL))
                    {
                        userInputUtilityData.isAllNotes = true;
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
                if ((timingFrom == string.Empty) || (timingTo == string.Empty))
                {
                    //タイミングの入力がない
                    Common.ShowMessageDialog("E_V-EM-4");
                    return -1;
                }
                if (!Common.ConvertMsTiming(timingFrom, ref retTimingFrom) ||
                    !Common.ConvertMsTiming(timingTo, ref retTimingTo))
                {
                    //タイミングのフォーマットが間違えている
                    Common.ShowMessageDialog("E_V-C-4");
                    return -1;
                }
                if (retTimingFrom > retTimingTo)
                {
                    //タイミングの開始位置が終了位置より大きい
                    Common.ShowMessageDialog("E_V-C-5");
                    return -1;
                }
                // ユーザー入力データにタイミング情報をセットする
                userInputUtilityData.resnapTimingFrom = retTimingFrom;
                userInputUtilityData.resnapTimingTo = retTimingTo;
                return 1;
            }
            catch (Exception ex)
            {
                Common.WriteErrorMessage("LOG_E-EXCEPTION");
                Common.WriteExceptionMessage(ex);
                return -1;
            }
        }
    }
}
