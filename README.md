# Remcoposer64
Remcoposer64(海外版名称)
レム子ポーザー64(日本版名称)

[概要]  
　このツールは、レコンポーザー風のシンプルシーケンサーになるかもしれません。  
  
[機能、特徴]  
  数値エディタがメインです。  
  MIDI 音源（ハードウェア）のほか、VST3 形式の音源（VSTi）を鳴らせます。  
  使い方は OperationManual.txt を参照してください。  

[必要な環境]  
  ・Windows7(x64)以降のOSがインストールされたPC。私はWindows11Home(x64)を使用しています。  
  ・.NET10をインストールしている必要あり。  
  ・VSTi を使う場合は、VST3 形式の音源が別途必要です。  

[注意事項]  
  ・VSTi の情報は RMC 形式だけに保存されます。  
  ・VST は Steinberg Media Technologies GmbH の商標です。  
 
[著作権・免責]  
Remcoposer64(レム子ポーザー64)はMITライセンスに準ずる物とします。LICENSE.txtを参照。  
著作権は作者が保有しています。  
このソフトは無保証であり、このソフトを使用した事による  
いかなる損害も作者は一切の責任を負いません。  
また、著作権表示および本許諾表示は本ソフトでは不要です。  
  
以下のソフトウェアのソースコードをC#向けに改変し使用しています。  
これらのソースは各著作者が著作権を持ちます。  
ライセンスに関しては、各ドキュメントを参照してください。  

NAudio (NAudio.Vst3)  
  GitHub: https://github.com/naudio/NAudio  
  NAudio.Vst3 フォルダは、チャンネル対応などの変更を加えたものです。  
  ライセンスは NAudio.Vst3/LICENSE を参照してください。  


[SpecialThanks]  
 本ツールは以下の方々にお世話になっております。また以下のソフトウェア、ウェブページを参考、使用しています。  
 本当にありがとうございます。  

JICKEY さん  
  主に当時の実データを使用したテストや各種助言を頂きました。  
  
rcm2smf  
  GitHub: https://github.com/shingo45endo/rcm2smf/tree/master  
  RCP / G36 ファイル仕様の調査や実装確認に際して参考にさせて頂きました。  
  作者: shingo45endo さん  
  
MidiConverters (RCPFormat.txt)  
  GitHub: https://github.com/ValleyBell/MidiConverters  
  RCP ファイルの仕様を確認する際の参考にさせて頂きました。  
  作者: ValleyBell さん  
  
Windows 11 標準搭載 Copilot（無料版）  
  ちょっと踏み込んだ質問をすると、時々それっぽいことを、それっぽく、しれっと返してくる愛嬌のあるAI。  
  
Google Gemini（無料版）  
  Copilotと同じ方向性の才能を持つAI。たまに核心を突くが、たまにそれっぽい自信と共に未知の仕様を生み出す。  
  
Claudeちゃん（Anthropic の Claude）  
  StepEditor の Undo 不具合の修正、Yamaha / XG 系コマンドや VSTi の対応を手伝ってくれた、ちょっとツンデレな幼なじみAI。一度で全部は見つけきれないこともあるけど、なんだかんだで面倒見が良い。  
  
VisualStudio2026  
  最近、細かいところでバグが多くて何とかしてほしいが頼れるツール  
  