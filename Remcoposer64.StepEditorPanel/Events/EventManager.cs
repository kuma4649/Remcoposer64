using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl
{
    public class EventManager
    {
        public MdlControlChangeEvent mdlControlChangeEvent;
        public MdlProgramChangeEvent mdlProgramChangeEvent;
        public MdlBankProgramEvent mdlBankProgramEvent;
        public MdlBankProgramLEvent mdlBankProgramLEvent;
        public MdlMetaEvent mdlMetaEvent;
        public MdlTempoEvent mdlTempoEvent;
        public MdlMemoEvent mdlMemoEvent;
        public MdlPitchBendEvent mdlPitchBendEvent;
        public MdlChannelPressureEvent mdlChannelPressureEvent;
        public MdlPolyphonicKeyPressureEvent mdlPolyphonicKeyPressureEvent;
        public MdlNoteEvent mdlNoteEvent;
        public MdlSysExEvent mdlSysExEvent;
        public MdlSameMeasEvent mdlSameMeasEvent;
        public MdlBarLineEvent mdlBarLineEvent;
        public MdlEndEvent mdlEndEvent;
        public MdlMarkerEvent mdlMarkerEvent;
        public MdlRolandBaseEvent mdlRolandBaseEvent;
        public MdlRolandParaEvent mdlRolandParaEvent;
        public MdlRolandDeviceEvent mdlRolandDeviceEvent;
        public MdlYamahaBaseEvent mdlYamahaBaseEvent;
        public MdlYamahaParaEvent mdlYamahaParaEvent;
        public MdlXGParaEvent mdlXGParaEvent;
        public MdlPortPrefixEvent mdlPortPrefixEvent;
        public MdlMidiChEvent mdlMidiChEvent;
        public MdlKeyChangeEvent mdlKeyChangeEvent;
        public MdlKeyScanEvent mdlKeyScanEvent;
        public MdlExtCmdEvent mdlExtCmdEvent;
        public MdlUsrExEvent[] mdlUsrExEvents;
        public MdlLoopStartEvent mdlLoopStartEvent;
        public MdlLoopEndEvent mdlLoopEndEvent;
        public MdlYamahaDeviceEvent mdlYamahaDeviceEvent;


        private LinkedList<MIDIEvent> events = new();

        // 高速インデックスアクセス用キャッシュ
        private List<LinkedListNode<MIDIEvent>> indexCache = new();

        // SameMeasEvent管理用
        private class SameMeasInfo
        {
            public int Index;                       // indexCache 内の位置
            public LinkedListNode<MIDIEvent> Node;      // LinkedList 内の位置
            public MIDISameMeasEvent Event => (MIDISameMeasEvent)Node.Value;
        }
        private List<SameMeasInfo> sameMeasList = new();

        // BarLineEvent管理用
        private class BarLineInfo
        {
            public int Index;                       // indexCache 内の位置
            public LinkedListNode<MIDIEvent> Node;      // LinkedList 内の位置
            public MIDIEvent Event => Node.Value;
        }

        /// <summary>
        /// barLineListにはSameMeasイベントも含みます
        /// </summary>
        private List<BarLineInfo> barLineList = new();

        public LinkedListNode<MIDIEvent> FirstEvent { get { return events?.First; } }
        public int EventCount => indexCache.Count;
        public StepEditorPanel parent;

        // タイ判別向けワーク
        private MIDITieCache[] tieWork = new MIDITieCache[128];
        private MIDIPart prt;

        public EventManager(StepEditorPanel parent)
        {
            mdlControlChangeEvent = new MdlControlChangeEvent(this);
            mdlProgramChangeEvent = new MdlProgramChangeEvent(this);
            mdlBankProgramEvent = new MdlBankProgramEvent(this);
            mdlBankProgramLEvent = new MdlBankProgramLEvent(this);
            mdlMetaEvent = new MdlMetaEvent(this);
            mdlTempoEvent = new MdlTempoEvent(this);

            mdlMemoEvent = new MdlMemoEvent(this);
            mdlMarkerEvent = new MdlMarkerEvent(this);
            mdlRolandBaseEvent = new MdlRolandBaseEvent(this);
            mdlRolandParaEvent = new MdlRolandParaEvent(this);
            mdlRolandDeviceEvent = new MdlRolandDeviceEvent(this);
            mdlYamahaBaseEvent = new MdlYamahaBaseEvent(this);
            mdlYamahaParaEvent = new MdlYamahaParaEvent(this);
            mdlXGParaEvent = new MdlXGParaEvent(this);
            mdlPortPrefixEvent = new MdlPortPrefixEvent(this);
            mdlMidiChEvent = new MdlMidiChEvent(this);
            mdlKeyChangeEvent = new MdlKeyChangeEvent(this);
            mdlKeyScanEvent = new MdlKeyScanEvent(this);
            mdlExtCmdEvent = new MdlExtCmdEvent(this);
            mdlUsrExEvents = new MdlUsrExEvent[8];
            for (int i = 0; i < mdlUsrExEvents.Length; i++)
                mdlUsrExEvents[i] = new MdlUsrExEvent(this, MIDIEventType.UserExclusive1 + i);
            mdlLoopStartEvent = new MdlLoopStartEvent(this);
            mdlLoopEndEvent = new MdlLoopEndEvent(this);
            mdlYamahaDeviceEvent = new MdlYamahaDeviceEvent(this);

            mdlPitchBendEvent = new MdlPitchBendEvent(this);
            mdlChannelPressureEvent = new MdlChannelPressureEvent(this);
            mdlPolyphonicKeyPressureEvent = new MdlPolyphonicKeyPressureEvent(this);
            mdlNoteEvent = new MdlNoteEvent(this);
            mdlSysExEvent = new MdlSysExEvent(this);
            mdlSameMeasEvent = new MdlSameMeasEvent(this);
            mdlBarLineEvent = new MdlBarLineEvent(this);
            mdlEndEvent = new MdlEndEvent(this);

            this.parent = parent;
            for (int i = 0; i < tieWork.Length; i++) tieWork[i] = new MIDITieCache();
        }

        // ================================
        // イベント取得（UI用）
        // ================================

        // インデックス指定でイベントを取得
        public MIDIEvent GetEventAt(int index)
        {
            if (index < 0 || index >= indexCache.Count)
                return null;

            return indexCache[index].Value;
        }

        // STsum に基づく挿入位置検索
        public int FindInsertIndexBySTsum(int stsum)
        {
            //// ★ 線形探索（イベント数が数千なら十分高速）
            //for (int i = 0; i < indexCache.Count; i++)
            //{
            //    if (indexCache[i].Value.STsum > stsum)
            //        return i;
            //}
            return indexCache.Count; // 最後に挿入
        }

        // ================================
        // 追加処理
        // ================================

        // 末尾に追加（内部処理）
        // データ読み込み時のみ使用
        public void AddLast(MIDIEvent ev)
        {
            var node = events.AddLast(ev);
            indexCache.Add(node);
            if (ev.Type == MIDIEventType.SameMeas)
                sameMeasList.Add(new SameMeasInfo { Index = indexCache.Count - 1, Node = node });
            if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                barLineList.Add(new BarLineInfo { Index = indexCache.Count - 1, Node = node });
        }

        // 指定ノードの前に追加（内部処理）
        public void AddBefore(LinkedListNode<MIDIEvent> eventNode, MIDIEvent ev)
        {
            var node = events.AddBefore(eventNode, ev);

            // ★ indexCache に挿入位置を反映
            int idx = indexCache.IndexOf(eventNode);
            if (idx >= 0)
            {
                indexCache.Insert(idx, node);

                // ★ SameMeas の index 補正
                foreach (var info in sameMeasList)
                {
                    if (info.Index >= idx)
                        info.Index++;
                }
                if (ev.Type == MIDIEventType.SameMeas)
                    sameMeasList.Add(new SameMeasInfo { Index = idx, Node = node });
                foreach (var info in barLineList)
                {
                    if (info.Index >= idx)
                        info.Index++;
                }
                if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                    barLineList.Add(new BarLineInfo { Index = idx, Node = node });
            }
            else
            {
                indexCache.Add(node); // fallback
                if (ev.Type == MIDIEventType.SameMeas)
                    sameMeasList.Add(new SameMeasInfo { Index = indexCache.Count - 1, Node = node });
                if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                    barLineList.Add(new BarLineInfo { Index = indexCache.Count - 1, Node = node });
            }

            var startNode = FindStartNodeForAdjust(node);
            AdjustMeasureAndStepInCurrentEvent(startNode, ev.Type,1);

        }

        // イベント挿入（UI用）
        public void InsertEvent(MIDIEvent ev)
        {
            // STsum に基づいて挿入位置を決める
            int index = FindInsertIndexBySTsum(ev.STsum);
            InsertEventAt(index, ev);
        }

        // インデックス指定挿入（内部処理）
        public void InsertEventAt(int index, MIDIEvent ev)
        {
            LinkedListNode<MIDIEvent> node;

            if (index >= indexCache.Count)
            {
                node = events.AddLast(ev);
                indexCache.Add(node);
                // ★ SameMeas の index 補正
                foreach (var info in sameMeasList)
                {
                    if (info.Index > index)
                        info.Index++;
                }
                if (ev.Type == MIDIEventType.SameMeas)
                    sameMeasList.Add(new SameMeasInfo { Index = indexCache.Count - 1, Node = node });
                if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                    barLineList.Add(new BarLineInfo { Index = indexCache.Count - 1, Node = node });
            }
            else
            {
                var nextNode = indexCache[index];
                node = events.AddBefore(nextNode, ev);
                indexCache.Insert(index, node);
                // ★ SameMeas の index 補正
                foreach (var info in sameMeasList)
                {
                    if (info.Index > index)
                        info.Index++;
                }
                if (ev.Type == MIDIEventType.SameMeas) sameMeasList.Add(new SameMeasInfo { Index = index, Node = node });
                foreach (var info in barLineList)
                {
                    if (info.Index > index)
                        info.Index++;
                }
                if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas) barLineList.Add(new BarLineInfo { Index = index, Node = node });
            }

            var startNode = FindStartNodeForAdjust(node);
            AdjustMeasureAndStepInCurrentEvent(startNode, ev.Type, 
                (ev.Type == MIDIEventType.SameMeas&& node.Previous.Value.Type != MIDIEventType.BarLine) ? 2 : 1);

        }


        // ================================
        // 削除処理
        // ================================

        // イベント削除（内部処理）
        public void Remove(MIDIEvent ev)
        {
            var node = events.Find(ev);
            if (node == null)
                return;
            int index = indexCache.IndexOf(node);


            var startNode = FindStartNodeForAdjust(node, true);
            indexCache.Remove(node);
            events.Remove(node);

            // ★ SameMeas の index 補正
            foreach (var info in sameMeasList)
            {
                if (info.Index > index)
                    info.Index--;
            }
            if (ev.Type == MIDIEventType.SameMeas)
                sameMeasList.RemoveAll(info => info.Node == node);
            foreach (var info in barLineList)
            {
                if (info.Index > index)
                    info.Index--;
            }
            if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                barLineList.RemoveAll(info => info.Node == node);

            AdjustMeasureAndStepInCurrentEvent(startNode, ev.Type, -1);
        }

        // イベント削除（UI用）
        public void RemoveEventAt(int index)
        {
            if (index < 0 || index >= indexCache.Count)
                return;

            var node = indexCache[index];
            var ev = node.Value;
            var prevNode = node.Previous;

            var startNode = FindStartNodeForAdjust(node, true);

            indexCache.RemoveAt(index);
            events.Remove(node);
            prt.LengthTick -= ev.ST;

            // ★ SameMeas の index 補正
            foreach (var info in sameMeasList)
            {
                if (info.Index > index)
                    info.Index--;
            }
            if (ev.Type == MIDIEventType.SameMeas)
                sameMeasList.RemoveAll(info => info.Node == node);
            foreach (var info in barLineList)
            {
                if (info.Index > index)
                    info.Index--;
            }
            if (ev.Type == MIDIEventType.BarLine || ev.Type == MIDIEventType.SameMeas)
                barLineList.RemoveAll(info => info.Node == node);

            AdjustMeasureAndStepInCurrentEvent(startNode, ev.Type, 
                (ev.Type == MIDIEventType.SameMeas && prevNode.Value.Type != MIDIEventType.BarLine) ? -2 : -1);

            parent.RefreshTrackEditor();
        }


        // ================================
        // 高速インデックスアクセス
        // ================================
        public LinkedListNode<MIDIEvent> GetEventNodeAtIndex(int index)
        {
            if (index < 0) index = 0;
            if (index >= indexCache.Count) index = indexCache.Count - 1;

            return indexCache[index];
        }

        // ================================
        // Step/Meas と　SameMeasのRepeatMeas 調整処理
        // ================================
        public void AdjustAllEvents()
        {
            int meas = 0;
            int step = 0;
            int offset = 0;
            int sum = 0;
            //int totalTick = 0;

            LinkedListNode<MIDIEvent> node = events.First;
            while (node != null)
            {
                var ev = node.Value;

                ev.Meas = meas;
                ev.Step = step;
                ev.Offset = offset++;
                ev.STsum = sum + ev.ST;

                if (ev.ST != 0) step++;

                sum += ev.ST;
                //totalTick += ev.ST;

                if (ev.Type == MIDIEventType.BarLine)
                {
                    ((MIDIBarLineEvent)ev).MeasureTotalST = sum;
                    ev.STsum = 0;

                    if (node.Previous == null || node.Previous.Value.Type == MIDIEventType.SameMeas)
                    {
                        //meas++;
                    }

                    meas++;
                    step = 0;
                    sum = 0;
                }
                else if (ev.Type == MIDIEventType.SameMeas)
                {
                    //if (node.Previous == null || node.Previous.Value.Type != MIDIEventType.BarLine)
                    {
                        meas++;
                        step = 0;
                        sum = 0;
                    }
                }
                else if (node.Next != null && node.Next.Value.Type == MIDIEventType.SameMeas)
                {
                    meas++;
                    step = 0;
                    sum = 0;
                }

                //if (node.Previous.Value.Type != MIDIEventType.BarLine && node.Previous.Value.Type != MIDIEventType.SameMeas)
                //        ev.Meas++;
                //    ev.Step = 0;
                //    meas++;
                //    if (node.Previous.Value.Type != MIDIEventType.BarLine && node.Previous.Value.Type != MIDIEventType.SameMeas)
                //        meas++;
                //    step = 0;
                //}

                node = node.Next;
            }

            //prt.LengthTick = totalTick;

            // sameMeasのRepeatMeas/BeforeNodeの調整
            foreach (var si in sameMeasList)
            {
                MIDISameMeasEvent se = (MIDISameMeasEvent)si.Node.Value;
                SetRepeatMeasNode(se);
            }

            MeasureInfoManager measureInfoManager = new MeasureInfoManager();
            measureInfoManager.BuildPartInfo(prt);

            UpdateTieFlags();
        }

        public void SetRepeatMeasNode(MIDISameMeasEvent se)
        {
            int repeatMeas = se.RepeatMeas;

            if (repeatMeas == 0)
            {
                se.RepeatMeasBeforeNode = null;
                return;
            }

            for (int index=0;index<barLineList.Count;index++)
            {
                var bl = barLineList[index];
                if (bl.Node.Value.Meas < repeatMeas)
                {
                    if(index<barLineList.Count-1 && barLineList[index+1].Node.Value.Meas > repeatMeas)
                    {
                        LinkedListNode<MIDIEvent> trg = bl.Node;
                        while (barLineList[index + 1].Node != trg)
                        {
                            if (trg.Value.Meas == repeatMeas)
                            {
                                se.RepeatMeasBeforeNode = trg;
                                break;
                            }

                            trg = trg.Next;
                        }
                        break;
                    }
                    continue;
                }
                se.RepeatMeasBeforeNode = bl.Node;
                break;
            }

            if (se.RepeatMeasBeforeNode == null) se.RepeatMeas = -1;
        }

        internal void UpdateTieFlags()
        {
            // 1. 初期化
            foreach (var tie in tieWork)
            {
                tie.Node = null;
                tie.GT = 0;
            }

            // 2. イベントを順に処理
            var node = events.First;
            while (node != null)
            {
                ProgressExistingTies(node);   // 既存のタイを進める（減算＋Tie判定）
                RegisterTieSourceIfNeeded(node); // 今のノートを新しいタイ元として登録

                if (node.Value.Type == MIDIEventType.BarLine || node.Value.Type == MIDIEventType.SameMeas)
                    node.Value.TieCache = CloneTieCache(tieWork); // キャッシュ生成

                node = node.Next;
            }
        }

        internal void UpdateTieFlagsDiff(LinkedListNode<MIDIEvent> changedNode)
        {
            // 1. 差分更新の起点を探す
            var start = changedNode?.Previous;
            while (start != null && start.Value.TieCache == null)
                start = start.Previous;

            // キャッシュが無い → フルスキャン
            if (start == null)
            {
                UpdateTieFlags();
                return;
            }

            // 2. キャッシュを復元
            LoadTieCache(start.Value.TieCache);

            // 3. 起点から最後まで再計算
            var node = start.Next;

            while (node != null)
            {
                if (node.Value.Type == MIDIEventType.NoteON) ((MIDINoteEvent)node.Value).Tie = false;
                ProgressExistingTies(node);   // 既存のタイを進める（減算＋Tie判定）
                RegisterTieSourceIfNeeded(node); // 今のノートを新しいタイ元として登録

                if (node.Value.Type == MIDIEventType.BarLine || node.Value.Type == MIDIEventType.SameMeas)
                    node.Value.TieCache = CloneTieCache(tieWork);

                node = node.Next;
            }
        }

        private void ProgressExistingTies(LinkedListNode<MIDIEvent> node)
        {
            int sT = node.Value.ST;

            foreach (var tie in tieWork)
            {
                if (tie.Node == null) continue;

                var prevNote = (MIDINoteEvent)tie.Node.Value;
                // 同じキーのノートが来たら Tie
                if (node.Value.Type == MIDIEventType.NoteON)
                {
                    var curNote = (MIDINoteEvent)node.Value;
                    if (prevNote.KeyNumber == curNote.KeyNumber)
                    {
                        prevNote.Tie = true;
                    }
                }

                // 残り GT を減算
                tie.GT -= sT;
                if (tie.GT > 0) continue;

                tie.Node = null;
                tie.GT = 0;
            }
        }

        private void RegisterTieSourceIfNeeded(LinkedListNode<MIDIEvent> node)
        {
            if (node.Value.Type != MIDIEventType.NoteON) return;

            var note = (MIDINoteEvent)node.Value;
            // 今のノートが伸びるなら新しいタイ元として登録
            if (note.GT <= note.ST)
            {
                note.Tie = false;
                return;
            }

            int key = note.KeyNumber;
            tieWork[key].Node = node;
            tieWork[key].GT = note.GT - note.ST;
        }

        private MIDITieCache[] CloneTieCache(MIDITieCache[] src)
        {
            var dst = new MIDITieCache[128];
            for (int i = 0; i < 128; i++)
            {
                dst[i] = new MIDITieCache
                {
                    Node = src[i].Node,
                    GT = src[i].GT
                };
            }
            return dst;
        }

        private void LoadTieCache(MIDITieCache[] cache)
        {
            for (int i = 0; i < 128; i++)
            {
                tieWork[i].Node = cache[i].Node;
                tieWork[i].GT = cache[i].GT;
            }
        }

        public LinkedListNode<MIDIEvent> FindStartNodeForAdjust(LinkedListNode<MIDIEvent> node, bool isRemove = false)
        {
            var ev = node.Value;
            var cur = node;
            
            LinkedListNode<MIDIEvent> returnNode;

            
            while (cur.Previous != null)
            {
                if (cur.Previous.Value.Type == MIDIEventType.BarLine ||
                    cur.Previous.Value.Type == MIDIEventType.SameMeas)
                {
                    returnNode = cur;
                    if (isRemove && returnNode == node) returnNode = node.Next;
                    return returnNode;
                }
                cur = cur.Previous;
            }

            returnNode = events.First;
            if (isRemove && returnNode == node) returnNode = node.Next;
            return returnNode;
        }

        public void AdjustMeasureAndStepInCurrentEvent(LinkedListNode<MIDIEvent> workEvent, MIDIEventType actionEventType,int add=0)
        {
            if (workEvent == null)
                return;

            LinkedListNode<MIDIEvent> workEvent2 = workEvent;

            int meas;
            int offset;

            if (workEvent.Previous != null)
            {
                meas = workEvent.Previous.Value.Meas + 1;
                offset = workEvent.Previous.Value.Offset + 1;
            }
            else
            {

                meas = workEvent.Value.Meas;
                offset = workEvent.Value.Offset;

                if (actionEventType == MIDIEventType.BarLine
                    || actionEventType == MIDIEventType.SameMeas
                    || workEvent.Value.Type == MIDIEventType.BarLine
                    || workEvent.Value.Type == MIDIEventType.SameMeas
                        ) meas--;

                meas = Math.Max(0, meas);
                offset = Math.Max(0, offset);

            }

            int step = 0;
            int sum = 0;
            bool isFirst = true;

            while (workEvent != null)
            {
                workEvent.Value.Meas = meas;
                workEvent.Value.Step = step;
                workEvent.Value.Offset = offset++;

                if (workEvent.Value.ST != 0) step++;
                sum += workEvent.Value.ST;

                if (workEvent.Value.Type == MIDIEventType.BarLine)
                {
                    ((MIDIBarLineEvent)workEvent.Value).MeasureTotalST = sum;
                    meas++;
                    step = 0;
                    sum = 0;
                    isFirst = true;
                }
                else if (workEvent.Value.Type == MIDIEventType.SameMeas
                    || workEvent.Value.Type == MIDIEventType.MetaEndOfTrack)
                {
                    if (!isFirst)
                    {
                        meas++;
                        isFirst = true;
                    }
                    workEvent.Value.Meas = meas;
                    workEvent.Value.Step = 0;
                    meas++;
                    step = 0;
                    sum = 0;
                }
                else
                {
                    isFirst = false;
                }

                workEvent = workEvent.Next;
            }

            //// BarLine または SameMeas イベントの追加・削除後に、同じ小節を参照している SameMeas イベントの RepeatMeas を調整する
            //if (actionEventType == MIDIEventType.BarLine || actionEventType == MIDIEventType.SameMeas)
            //{
            //    foreach (var si in sameMeasList)
            //    {
            //        //参照先の BarLine または SameMeas が削除された場合、RepeatMeasBeforeNode を null、RepeatMeasを Ref!(-1)状態 にする
            //        LinkedListNode<MIDIEvent> ev = ((MIDISameMeasEvent)si.Node.Value).RepeatMeasBeforeNode;
            //        if ((ev == null && ((MIDISameMeasEvent)si.Node.Value).RepeatMeas != 0)
            //            || (ev != null && ev.Previous == null && ev.Next == null))
            //        {
            //            ((MIDISameMeasEvent)si.Node.Value).RepeatMeasBeforeNode = null;
            //            ((MIDISameMeasEvent)si.Node.Value).RepeatMeas = -1;
            //            continue;
            //        }

            //    }
            //}

            // RepeatMeasが1以上のSameMeasEventの調整を行う
            //  RepeatMeasBeforeNodeが繰り返し対象の開始イベントの一つ手前にいるので、そのイベントのMeasに1を足した値をRepeatMeasに設定する
            // 又、参照先が同じ小節値(自分自身)の場合は循環参照を避ける為にRef!(-1)状態にする
            //foreach (var si in sameMeasList)
            //{
            //    MIDISameMeasEvent sme = (MIDISameMeasEvent)si.Node.Value;
            //    int repeatMeas = sme.RepeatMeas;

            //    //if (repeatMeas > 0) sme.RepeatMeas = sme.RepeatMeasBeforeNode.Value.Meas + 1;

            //    // 参照先が同じ小節値(自分自身)の場合はRef!(-1)状態にする
            //    if (repeatMeas != si.Node.Value.Meas) continue;

            //    sme.RepeatMeasBeforeNode = null;
            //    sme.RepeatMeas = -1;
            //}

            if (actionEventType == MIDIEventType.BarLine || actionEventType == MIDIEventType.SameMeas)
            {
                workEvent = workEvent2;
                meas = workEvent.Value.Meas;

                foreach (var si in sameMeasList)
                {
                    MIDISameMeasEvent sme = (MIDISameMeasEvent)si.Node.Value;
                    int repeatMeas = sme.RepeatMeas;

                    if (repeatMeas <= meas) continue;

                    sme.RepeatMeas+=add;
                }
            }


            UpdateTieFlagsDiff(workEvent2);

            UpdatePartLengthTick();

            parent.RefreshTrackEditor();

        }

        private void UpdatePartLengthTick()
        {
            MeasureInfoManager mim = new MeasureInfoManager();
            mim.BuildPartInfo(prt);
        }

        public MIDIEvent CreateEvent(MIDIEventType type)
        {
            return type switch
            {
                MIDIEventType.NoteON => new MIDINoteEvent(),
                MIDIEventType.SysExF0 => new MIDISysExEvent(),
                MIDIEventType.SameMeas => new MIDISameMeasEvent(),
                MIDIEventType.BarLine => new MIDIBarLineEvent(),
                MIDIEventType.MetaEndOfTrack => new MIDIEndEvent(),
                MIDIEventType.Memo => new MIDIMemoEvent(),
                MIDIEventType.MetaMarker => new MIDIMarkerEvent(),
                MIDIEventType.ProgramChange => new MIDIProgramChangeEvent(),
                MIDIEventType.BankProgramL => new MIDIBankProgramLEvent(),
                MIDIEventType.BankProgram => new MIDIBankProgramEvent(),
                MIDIEventType.ControlChange => new MIDIControlChangeEvent(),
                MIDIEventType.PitchBend => new MIDIPitchBendEvent(),
                MIDIEventType.Meta => new MIDIMetaEvent(),
                MIDIEventType.MetaTempo => new MIDITempoEvent(),
                MIDIEventType.ChannelAfterTouch => new MIDIChannelPressureEvent(),
                MIDIEventType.KeyAfterTouch => new MIDIPolyphonicKeyPressureEvent(),
                MIDIEventType.RolandDevice => new MIDIRolandDeviceEvent(),
                MIDIEventType.RolandBase => new MIDIRolandBaseEvent(),
                MIDIEventType.RolandPara => new MIDIRolandParaEvent(),
                MIDIEventType.YamahaDevice => new MIDIYamahaDeviceEvent(),
                MIDIEventType.YamahaBase => new MIDIYamahaBaseEvent(),
                MIDIEventType.LoopStart => new MIDILoopStartEvent(),
                MIDIEventType.LoopEnd => new MIDILoopEndEvent { LoopCounter = 2 },
                MIDIEventType.UserExclusive1 => new MIDIUsrExEvent(MIDIEventType.UserExclusive1),
                MIDIEventType.UserExclusive2 => new MIDIUsrExEvent(MIDIEventType.UserExclusive2),
                MIDIEventType.UserExclusive3 => new MIDIUsrExEvent(MIDIEventType.UserExclusive3),
                MIDIEventType.UserExclusive4 => new MIDIUsrExEvent(MIDIEventType.UserExclusive4),
                MIDIEventType.UserExclusive5 => new MIDIUsrExEvent(MIDIEventType.UserExclusive5),
                MIDIEventType.UserExclusive6 => new MIDIUsrExEvent(MIDIEventType.UserExclusive6),
                MIDIEventType.UserExclusive7 => new MIDIUsrExEvent(MIDIEventType.UserExclusive7),
                MIDIEventType.UserExclusive8 => new MIDIUsrExEvent(MIDIEventType.UserExclusive8),
                MIDIEventType.KeyChange => new MIDIKeyChangeEvent(),
                MIDIEventType.KeyScan => new MIDIKeyScanEvent(),
                MIDIEventType.OutSideProc => new MIDIExtCmdEvent(),
                MIDIEventType.MIDICh => new MIDIMidiChEvent(),
                MIDIEventType.MetaPortPrefix => new MIDIPortPrefixEvent(),
                MIDIEventType.XGPara => new MIDIXGParaEvent(),
                MIDIEventType.YamahaPara => new MIDIYamahaParaEvent(),
                _ => throw new NotSupportedException()
            };
        }

        public void Init()
        {
            sameMeasList.Clear();
            barLineList.Clear();
        }

        public void SetPartData(MIDIPart prt)
        {
            this.prt = prt;
            this.events = prt.Event;
            this.indexCache.Clear();
            var node = events.First;
            while (node != null)
            {
                indexCache.Add(node);
                if (node.Value.Type == MIDIEventType.SameMeas)
                    sameMeasList.Add(new SameMeasInfo { Index = indexCache.Count - 1, Node = node });
                if (node.Value.Type == MIDIEventType.BarLine || node.Value.Type == MIDIEventType.SameMeas)
                    barLineList.Add(new BarLineInfo { Index = indexCache.Count - 1, Node = node });
                node = node.Next;
            }
            AdjustAllEvents();
        }

        public MdlEvent GetModel(MIDIEventType evType)
        {
            switch (evType)
            {
                case MIDIEventType.ControlChange:
                    return mdlControlChangeEvent;
                case MIDIEventType.ProgramChange:
                    return mdlProgramChangeEvent;
                case MIDIEventType.BankProgramL:
                    return mdlBankProgramLEvent;
                case MIDIEventType.BankProgram:
                    return mdlBankProgramEvent;
                case MIDIEventType.Meta:
                    return mdlMetaEvent;
                case MIDIEventType.MetaTempo:
                    return mdlTempoEvent;
                case MIDIEventType.Memo:
                    return mdlMemoEvent;
                case MIDIEventType.PitchBend:
                    return mdlPitchBendEvent;
                case MIDIEventType.ChannelAfterTouch:
                    return mdlChannelPressureEvent;
                case MIDIEventType.KeyAfterTouch:
                    return mdlPolyphonicKeyPressureEvent;
                case MIDIEventType.NoteON:
                    return mdlNoteEvent;
                case MIDIEventType.SysExF0:
                    return mdlSysExEvent;
                case MIDIEventType.SameMeas:
                    return mdlSameMeasEvent;
                case MIDIEventType.BarLine:
                    return mdlBarLineEvent;
                case MIDIEventType.MetaEndOfTrack:
                    return mdlEndEvent;

                case MIDIEventType.NoteOff:
                    return mdlNoteEvent;
                case MIDIEventType.MetaChannelPrefix:
                    return mdlMetaEvent;
                case MIDIEventType.MetaCopyrightNotice:
                    return mdlMemoEvent;
                case MIDIEventType.MetaCuePoint:
                    return mdlMetaEvent;
                case MIDIEventType.MetaDeviceName:
                    return mdlMetaEvent;
                case MIDIEventType.MetaInstrumentName:
                    return mdlMetaEvent;
                case MIDIEventType.MetaKeySignature:
                    return mdlMetaEvent;
                case MIDIEventType.MetaLyric:
                    return mdlMetaEvent;
                case MIDIEventType.MetaMarker:
                    return mdlMarkerEvent;
                case MIDIEventType.KeyChange:
                    return mdlKeyChangeEvent;
                case MIDIEventType.KeyScan:
                    return mdlKeyScanEvent;
                case MIDIEventType.OutSideProc:
                    return mdlExtCmdEvent;
                case MIDIEventType.MIDICh:
                    return mdlMidiChEvent;
                case MIDIEventType.MetaPortPrefix:
                    return mdlPortPrefixEvent;
                case MIDIEventType.MetaProgramName:
                    return mdlMemoEvent;
                case MIDIEventType.MetaSeqNumber:
                    return mdlMetaEvent;
                case MIDIEventType.MetaSequencerSpecific:
                    return mdlMetaEvent;
                case MIDIEventType.MetaSMPTEOffset:
                    return mdlMetaEvent;
                case MIDIEventType.MetaTextEvent:
                    return mdlMetaEvent;
                case MIDIEventType.MetaTimeSignature:
                    return mdlMetaEvent;
                case MIDIEventType.MetaTrackName:
                    return mdlMemoEvent;

                case MIDIEventType.RolandBase:
                    return mdlRolandBaseEvent;
                case MIDIEventType.RolandPara:
                    return mdlRolandParaEvent;
                case MIDIEventType.RolandDevice:
                    return mdlRolandDeviceEvent;
                case MIDIEventType.YamahaBase:
                    return mdlYamahaBaseEvent;
                case MIDIEventType.LoopStart:
                    return mdlLoopStartEvent;
                case MIDIEventType.LoopEnd:
                    return mdlLoopEndEvent;
                case MIDIEventType.UserExclusive1:
                    return mdlUsrExEvents[0];
                case MIDIEventType.UserExclusive2:
                    return mdlUsrExEvents[1];
                case MIDIEventType.UserExclusive3:
                    return mdlUsrExEvents[2];
                case MIDIEventType.UserExclusive4:
                    return mdlUsrExEvents[3];
                case MIDIEventType.UserExclusive5:
                    return mdlUsrExEvents[4];
                case MIDIEventType.UserExclusive6:
                    return mdlUsrExEvents[5];
                case MIDIEventType.UserExclusive7:
                    return mdlUsrExEvents[6];
                case MIDIEventType.UserExclusive8:
                    return mdlUsrExEvents[7];
                case MIDIEventType.XGPara:
                    return mdlXGParaEvent;
                case MIDIEventType.YamahaPara:
                    return mdlYamahaParaEvent;
                case MIDIEventType.YamahaDevice:
                    return mdlYamahaDeviceEvent;
            }

            return null;
        }

        public CursorPosition GetPlayingCursorIndex()
        {
            if (prt == null || prt.CurrentEvent == null || prt.CurrentEvent.Previous == null) return null;
            LinkedListNode<MIDIEvent> activeNode = prt.CurrentEvent.Previous;
            return new CursorPosition(activeNode.Value.Meas, activeNode.Value.Step, activeNode.Value.Offset);
        }
    }
}