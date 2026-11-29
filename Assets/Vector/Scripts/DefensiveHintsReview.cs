using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD
    {
        IEnumerator ReviewDefensiveHints(string directory)
        {
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
            foreach(string id in new[]{"DrainBrand","reclaimer","Counterguard"})
            {
                Screen.SetResolution(size.x,size.y,false);game.Begin();game.HoldCheckpointAfterPick=true;ClearLoadoutGesture();
                var d=game.Deck;var sword=d.Acquire(LoadoutCatalog.Find("windkatana"),2);d.Move(sword,PlaceKind.Weapon,0);
                d.Move(d.Acquire(LoadoutCatalog.Find("ArcBolt"),3),PlaceKind.Sequence,2);
                d.Open(DraftKind.Mixed,false);d.Offers[0]=new RewardOffer(LoadoutCatalog.Find(id),1,3);game.SelectOffer(0);
                reviewPointer=new Vector2(-200,-200);for(int i=0;i<12;i++)yield return null;
                var fit=CurrentBuildLink();ReviewCheck(fit!=null,"defensive crossover has a real equipped partner: "+id);
                string hint="WITH "+fit.partner.def.name+"  ·  "+fit.text;
                float width=Mathf.Max(1280,Screen.width/Mathf.Min(Screen.width/1280f,Screen.height/720f));
                ReviewCheck(Style(12).CalcSize(new GUIContent(hint)).x<=width-577,"single-line defensive hint fits "+id+" at "+size.x);
                yield return CapturePresentation(directory,"12-defense-pick-"+id+"-"+size.x);
                var target=ReviewRegion(id=="reclaimer"?PlaceKind.Armor:PlaceKind.Sequence,id=="reclaimer"?0:3);
                string before=d.Loadout;reviewPointer=target.rect.center;yield return null;yield return null;
                ReviewCheck(loadoutHover?.projection?.valid==true&&d.Loadout==before,"defense comparison previews a legal destination without changing order");
                ReviewCheck(inlineComparisonVisible&&!dropRegions.Any(r=>r.rect.Overlaps(comparisonRect)),"defense comparison clears all interaction targets");
                yield return CapturePresentation(directory,"13-defense-compare-"+id+"-"+size.x);
            }
        }
    }
}
